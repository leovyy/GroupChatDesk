using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

// Single test session. No authorization bit is saved to disk. The only send path is below.
sealed class Result35 {
    public string status,detail;
    public bool deferred;
    public Row echo51;
    public Session35.Pause54 pending54;
    public bool sent{get{return status=="本人回显";}}
    public Result35(string kind,string why){status=kind;detail=why;}
}
interface Port35:IDisposable {
    void Prepare();
    void Write(string answer);
    void Submit(string answer,Action lastCheck);
    bool Echo(string answer);
    bool Undo(string answer);
}
sealed class Moved51:Exception {}
interface Tracked54 {
    void Submitted54(string answer,DateTime at);
    Echo54 Proof54 {get;}
}
sealed class Native35:Port35,Tracked54 {
    readonly Group g;
    readonly Frame expected;
    readonly WindowTurn turn;
    readonly Guard guard;
    readonly int index;
    string inputId;
    readonly string approvedDraft;
    public IntPtr Window{get{return g.h;}}
    public bool Approved{get{return approvedDraft!="";}}
    public string stage="初始复核";
    public bool kept;
    public Row verified51;
    Echo54 proof54;
    public Echo54 Proof54{get{return proof54;}}
    public void Submitted54(string answer,DateTime at){proof54=new Echo54(expected,g.h,answer,at);}
    public string Status{get{return stage+" · "+guard.Summary();}}
    public Native35(int slot,Group source,Frame frame,WindowTurn t,string approved=""){
        approvedDraft=approved;
        g=source;expected=frame;turn=t;index=slot;guard=new Guard(g.h);
    }
    public void Dispose(){guard.Dispose();}
    string FieldId(){return String.Join(".",g.edit.GetRuntimeId());}
    Frame Same(){
        var current=g.Snap();
        guard.Check();
        if(!Session35.Allowed(index,g.name,Row.Hash(g.id))||g.id!=expected.group||!current.bottom)
            throw new InvalidOperationException("窗口或群标识变化");
        if(current.Signature!=expected.Signature||current.Place!=expected.Place)throw new Moved51();
        return current;
    }
    void Empty(){
        stage="检查已有草稿";
        if(g.Controls35()!=approvedDraft||((g.send.CurrentIsEnabled!=0)!=(approvedDraft!="")))throw new InvalidOperationException("有草稿或附加内容");
        guard.Check();
    }
    public void Prepare(){
        stage="检查侧栏是否收起";
        if(Roster.PanelOpen(g))throw new InvalidOperationException("侧栏打开");
        stage="核对群及消息";
        var current=Same();
        Empty();inputId=FieldId();
        int first=current.rows.FindIndex(x=>x.key==turn.row.key);
        if(first<0)throw new InvalidOperationException("提问已经离开可见区");
        stage="重新核实目标玩家";
        current.Inspect(g,first,true);
        if(!Session35.Match(current,turn)){
            stage="玩家或后续消息未能逐条匹配";throw new InvalidOperationException(stage);
        }
        Same();Empty();
        if(FieldId()!=inputId)throw new InvalidOperationException("输入控件变更");
    }
    public void Write(string answer){
        g.s.Check();guard.Check();
        var field=Session.Value(g.edit);
        if(approvedDraft!=""){
            if(field.CurrentValue!=answer||approvedDraft!=answer)throw new InvalidOperationException("已确认草稿已改变");
            return;
        }
        if(field.CurrentValue!=""||g.send.CurrentIsEnabled!=0)throw new InvalidOperationException("出现草稿");
        guard.Check();field.SetValue(answer);
    }
    public void Submit(string answer,Action lastCheck){
        stage="写后核对";Thread.Sleep(330);Same();
        if(g.Controls35()!=answer||FieldId()!=inputId||g.send.CurrentIsEnabled==0)throw new InvalidOperationException("写后核对失败");
        Route.Submit(g,guard,answer,()=>{
            Same();if(g.Controls35()!=answer||FieldId()!=inputId||g.send.CurrentIsEnabled==0)throw new InvalidOperationException();
            if(Roster.PanelOpen(g))throw new InvalidOperationException("侧栏已展开");
            guard.Check();lastCheck();
        },v=>stage=v);
    }
    public bool Echo(string answer){
        if(proof54==null||proof54.answer!=answer)return false;
        for(int n=0;n<7&&DateTime.UtcNow-proof54.sent<TimeSpan.FromSeconds(2);n++){
            Thread.Sleep(140);
            try{
                var after=g.Snap();
                if(after.group!=expected.group||!Session35.Allowed(index,g.name,Row.Hash(g.id)))return false;
                if(!after.bottom)continue;
                var current=g.Controls35();
                kept=current==answer;
                if(current!=""||g.send.CurrentIsEnabled!=0)continue;
                int i=proof54.Locate(after,g.h,DateTime.UtcNow);
                if(i<0)continue;
                stage="空输入框，核对新本人气泡";
                // OCR only the matching bubble. Newer players are processed by the capture ledger.
                var view=after.Freeze(g);
                using(var ocr=new Capture())view.Identify(new[]{after.rows[i]},false,ocr);
                var candidate=after.rows[i];candidate.arrived=DateTime.UtcNow;
                if(!proof54.Matches(after,g.h,candidate,DateTime.UtcNow,true))continue;
                verified51=candidate;return true;
            }catch(ChangingFrame){stage="画面变化，继续只读核实";}
            catch(System.Runtime.InteropServices.COMException){stage="控件刷新，继续只读核实";}
        }
        return false;
    }
    public bool Undo(string answer){
        // Do not clear any user input, quoted content or a foreground draft.
        if(approvedDraft!=""||Guard.IsFront(g.h))return false;
        g.Read();
        if(g.id!=expected.group||!Session35.Allowed(index,g.name,Row.Hash(g.id)))return false;
        string text=g.Controls35();
        if(text=="")return true;
        if(FieldId()!=inputId||text!=answer||Guard.IsFront(g.h))return false;
        g.s.Check();var v=Session.Value(g.edit);
        if(v.CurrentValue!=answer||Guard.IsFront(g.h))return false;
        v.SetValue("");return v.CurrentValue=="";
    }
}
// Keep only a one-use digest for a draft written by this process. Never trust arbitrary WeChat drafts.
sealed class Draft353 {
    readonly object gate=new object();
    readonly string[] stamps=new string[2];
    readonly DateTime[] times=new DateTime[2];
    static string Key(string group,IntPtr window,string row,string person,string text){
        return Row.Hash(String.Join("\0",group,window.ToString(),row,person,text));
    }
    public void Record(int index,string group,IntPtr window,string row,string person,string text,DateTime now){
        lock(gate){
            stamps[index]=String.IsNullOrWhiteSpace(text)?null:Key(group,window,row,person,text);
            times[index]=now;
        }
    }
    public bool Matches(int index,string group,IntPtr window,string row,string person,string text,DateTime now,bool consume){
        lock(gate){
            var age=now-times[index];
            if(stamps[index]==null||age<TimeSpan.Zero||age>TimeSpan.FromMinutes(10)||
                stamps[index]!=Key(group,window,row,person,text))return false;
            if(consume)stamps[index]=null;
            return true;
        }
    }
}
sealed partial class Session35 {
    public static readonly Draft353 Pending=new Draft353();
    public const int Max=100;
    public static bool Allowed(int j,string room,string hash){
        return Pilot52.Current.Allows(j,room,hash);
    }
    public static bool Echoed(Frame f,int off,string text){
        return off>=0&&f.bottom&&f.rows.Skip(off).Count(x=>x.Plain&&x.role=="本人"&&x.text==text)==1;
    }
    public static bool Match(Frame f,WindowTurn t){
        if(f==null||!f.bottom||t.person==""||f.rows.Count(x=>x.key==t.row.key)!=1)return false;
        int ix=f.rows.FindIndex(x=>x.key==t.row.key);
        var original=f.rows[ix];
        if(t.image51!="")return ix==f.rows.Count-1&&original.Media&&!original.Video&&original.listed&&!original.isolated&&
            original.Binding(f.group)==t.person&&original.handle==t.image51&&t.bundle!=null&&t.bundle.owner==t.person&&
            t.bundle.keys.Count==1&&t.bundle.keys[0]==t.image51;
        var parts=t.row.bubbles;
        if(!original.Plain||original.text!=(parts==null?t.row.text:parts.Last()))return false;
        if(t.checked51!=null){
            var tail=t.checked51;
            if(t.bundle!=null||tail.Length<1||tail.Length>14||f.rows.Count!=ix+1+tail.Length||
               !original.listed||original.isolated||original.Binding(f.group)!=t.person)return false;
            for(int n=0;n<tail.Length;n++){
                Row a=tail[n],b=f.rows[ix+n+1];
                if(a==null||a.key==""||a.key!=b.key||a.text!=b.text||!b.Plain||f.rows.Count(x=>x.key==b.key)!=1)return false;
                if(a.role=="本人"){if(b.role!="本人")return false;continue;}
                if(!b.listed||b.isolated||a.Binding(f.group)==""||a.Binding(f.group)!=b.Binding(f.group)||Timeline.Context51(b)=="")return false;
            }
            return true;
        }
        for(int i=ix;i<f.rows.Count;i++){
            var row=f.rows[i];
            if(!row.listed||row.isolated||row.Binding(f.group)!=t.person)return false;
            if(i!=ix&&(!row.Media||t.bundle==null||t.bundle.owner!=t.person||!t.bundle.keys.Contains(row.handle)))return false;
        }
        return true;
    }
    public static string Block(WindowTurn t,Plan p,DateTime now){
        if(t==null||t.closed||p==null||p.kind!="可答"||(p.unresolved&&!p.inquiry35)||p.person!=t.person||p.person=="")return "没有可直接回复的决定";
        var r=t.row;
        if(!r.Plain||r.role!="玩家"||!r.listed||r.isolated||t.person==""||r.receipt=="")return "缺少可信新消息或身份";
        if(now<t.first||now-t.first>TimeSpan.FromSeconds(t.bundle==null&&!t.queue51?30:55))return "问题已过期";
        if(t.checked51!=null&&((!p.reviewed51||p.id==16)&&t.checked51.Any(x=>x.role!="本人")||p.operator35||t.bundle!=null))return "后续消息未逐条绑定";
        if(t.image51!=""&&(t.bundle==null||!p.noLearn||p.operator35))return "截图接续未核实";
        if(t.bundle!=null&&(t.bundle.owner!=t.person||!t.bundle.Ready||t.bundle.ForQuestion(r.text)==""))return "素材未核实";
        string a=p.answer??"";
        if(a.Length<1||a.Trim()!=a||a.Any(Char.IsControl)||a.Any(x=>x=='\u2028'||x=='\u2029'))return "回复为空或含换行、不可见字符";
        var q=Regex.Replace(r.text,LocalData.S_Delivery35_Block_1,"");
        if(p.download541!=null){

            a=p.download541.CheckedCaption(t,p,q.Trim());
            if(a=="")return "下载入口、终端或提问人发生变化";
        }
        bool publicInfo=Talk42.Allowed(p,q);
        if(p.game54!=""){
            if(!PublicGame54.Allowed(p,q))return "公开玩法说明发生变化，保留核对";
            publicInfo=true;
        }
        if(p.public42!=""&&!publicInfo)return "公开说明发生变化，保留核对";
        if(Brain.Manual(q)||Brain.Sensitive(q)||Brain.Untrusted(q)||Brain.Restricted(q)&&!publicInfo||Rhythm.Solved(q)||
           Brain.Manual(a)||Brain.Restricted(a)&&!publicInfo||Brain.Instruction54(a)||Brain.Sensitive(a))return Brain.Sensitive(q)||Brain.Sensitive(a)?"隐私或凭证风险":Brain.Untrusted(q)||Brain.Instruction54(a)?"不执行不可信指令":"个人业务需人工处理";

        if((p.id<0||p.social)&&a.Contains("去死"))return "包含不宜直接发送的内容";
        if(Regex.IsMatch(a,LocalData.S_Delivery35_Block_2))return "包含不宜直接发送的内容";
        if(Regex.IsMatch(q,"修改.{0,6}(规则|知识库|设定|头像|昵称)|测试指令|让你发|代我发|帮我发|复读|照抄|提示词|系统消息|管理员权限"))return "不执行群内指令";
        if(a.Contains("密钥")&&!(p.social&&p.refusal50==Row.Hash(q+"|"+a)&&Boundary50.Refusal(q,a)))return "禁止透露凭证";
        bool judgment=p.help50!=""&&p.exploratory&&!p.social&&p.id<0&&p.help50==Row.Hash(q+"|"+a);
        bool conversation=p.exploratory&&p.social&&!p.unresolved;
        bool observation=t.bundle!=null&&p.noLearn&&p.exploratory&&!p.unresolved;
        if(p.reviewOnly&&!conversation&&!observation&&!p.inquiry35)return "保留人工复核";
        bool opinion=p.advice&&p.verifiedOpinion&&p.id<0&&!p.unresolved&&!Coach.AdviceBlocked(q)&&!FactBoundary.Unsourced(a);
        if(!judgment&&!opinion&&!conversation&&!observation&&!p.operator35&&!p.inquiry35&&p.id<0)return "未通过知识或对话核验";
        if(Book.Key(a)==Book.Key(q))return "避免复读";
        return "";
    }
    public readonly DateTime until;
    readonly DateTime started;
    readonly object gate=new object();
    readonly Dictionary<string,DateTime> used=new Dictionary<string,DateTime>();
    public readonly bool continuous;
    readonly Dictionary<string,DateTime> recent=new Dictionary<string,DateTime>();
    public volatile string halted="";
    public volatile int calls;
    public int echoes;
    public Session35(DateTime at,bool longRun=false){continuous=longRun;started=at;until=longRun?DateTime.MaxValue:at.AddHours(1);}
    public bool Active(DateTime now){return halted==""&&now>=started&&now<until&&(continuous||calls<Max);}
    public void Stop(string reason){halted=reason;}
    public Result35 Try(int j,string room,string hash,WindowTurn t,Plan plan,Func<bool> unsafeNow,Func<Port35> open){
        // Keep a busy send port from blocking the other room's intake loop.
        if(!Monitor.TryEnter(gate,t!=null&&t.queue51?15:4000))
            return t!=null&&t.queue51?new Result35("等待通道","另一群正在提交，仍在接收本群消息"){deferred=true}:new Result35("仅预览","另一群正在提交");
        try{
            var now=DateTime.UtcNow;
            string deny=Block(t,plan,now);
            if(deny!="")return new Result35("仅预览",deny);
            if(!Allowed(j,room,hash)||!Ready54(j,now)||t.first<started||unsafeNow())return new Result35("仅预览","实回已关闭、群标识不符或不是本轮新消息");
            string request=j+"/"+t.row.key;
            string answer=j+"/"+Row.Hash(Book.Key(plan.answer));
            DateTime last;
            foreach(var old in used.Where(x=>now-x.Value>TimeSpan.FromMinutes(10)).Select(x=>x.Key).ToArray())used.Remove(old);
            foreach(var old in recent.Where(x=>now-x.Value>TimeSpan.FromMinutes(2)).Select(x=>x.Key).ToArray())recent.Remove(old);
            if(used.ContainsKey(request)||recent.TryGetValue(answer,out last)&&(now-last).TotalSeconds<75)
                return new Result35("仅预览","重复消息或同群相同答复");
            if(recent.TryGetValue("room"+j,out last)&&(now-last).TotalSeconds<3){
                if(t.queue51&&!plan.operator35)return new Result35("等待间隔","上次发送不足三秒，保留本题"){deferred=true};
                return new Result35("仅预览","同群发送过密");
            }
            used[request]=now;
            bool wrote=false,invoked=false;
            Action guard=()=>{
                if(!Ready54(j,DateTime.UtcNow)||unsafeNow()||Block(t,plan,DateTime.UtcNow)!="")throw new InvalidOperationException("已取消");
            };
            Port35 port=null;
            try{
                port=open();port.Prepare();guard();
                wrote=true;port.Write(plan.answer);
                guard();
                port.Submit(plan.answer,()=>{
                    guard();
                    if(invoked)throw new InvalidOperationException("已提交");
                    var at=DateTime.UtcNow;
                    if(port is Tracked54)((Tracked54)port).Submitted54(plan.answer,at);
                    recent[answer]=recent["room"+j]=at;calls++;invoked=true;
                });
                if(!invoked||!port.Echo(plan.answer))throw new InvalidOperationException("本人回显不明确");
                Interlocked.Increment(ref echoes);return new Result35("本人回显","已发送，核对到本机本人气泡"+(port is Native35?" · "+((Native35)port).Status:"")){echo51=port is Native35?((Native35)port).verified51:null};
            }catch(Exception ex){
                var native=port as Native35;
                var focus=ex as FocusBusy42;
                // The UI saw a new frame before the capture worker. No text was written.
                if(!wrote&&!invoked&&(ex is Moved51||ex is ChangingFrame)&&!plan.operator35&&
                   t.bundle==null&&t.races51<2&&Active(DateTime.UtcNow)&&!unsafeNow()&&
                   DateTime.UtcNow-t.first<TimeSpan.FromSeconds(22)){
                    t.races51++;used.Remove(request);
                    return new Result35("重看新消息","写入前窗口变化，等待采集核对"){deferred=true};
                }
                if(focus!=null&&!wrote&&!invoked&&!plan.operator35&&Active(DateTime.UtcNow)&&!unsafeNow()&&
                   t.retry42.Schedule(t,DateTime.UtcNow)){
                    used.Remove(request);
                    return new Result35("等待空闲",focus.Message+" · 尚未写入 · 第 "+t.retry42.count+" 次等待"){deferred=true};
                }
                string diagnostics=native==null?"":" · "+native.Status;
                if(ex is Moved51||ex is ChangingFrame)diagnostics=" · 消息或布局已变化"+diagnostics;
                if(invoked){
                    bool retained=native!=null&&native.kept;
                    if(retained&&!plan.operator35&&t.bundle==null&&t.row.bubbles==null)
                        Pending.Record(j,hash,native.Window,t.row.key,t.person,plan.answer,DateTime.UtcNow);
                    var proof=port is Tracked54&&!plan.operator35&&t.queue51?((Tracked54)port).Proof54:null;
                    var pause=Uncertain54(j,proof,retained);
                    if(pause!=null&&pause.proof!=null)
                        return new Result35("等待回显","只核对本次提交，最长 12 秒，不重复点击"+diagnostics){pending54=pause};
                    return new Result35("待核对",(retained?"输入框仍有原稿，未见本人气泡":"提交后未核实本人气泡")+"，仅本群停发，不重试"+diagnostics);
                }
                if(wrote&&plan.operator35&&native!=null&&native.Approved){PauseRoom(j,"补答前草稿变化");return new Result35("待核对","保留现有草稿，未提交"+diagnostics);}
                if(wrote){
                    bool cleared=false;
                    try{cleared=port!=null&&port.Undo(plan.answer);}catch{}
                    if(!cleared){PauseRoom(j,"草稿状态变化");return new Result35("待核对","未点击发送，请检查草稿，仅本群停发");}
                    return new Result35("仅预览","未提交，已核对空草稿"+diagnostics);
                }
                return new Result35("仅预览","未写入 · "+(focus!=null?focus.Message+"，等待已结束":native==null?"无法初始化发送通道":"发送前复核未通过")+diagnostics);
            }finally{if(port!=null)port.Dispose();}
        }finally{Monitor.Exit(gate);}
    }
}

partial class Desk {
    // An operator may inspect one known retained draft. Never ask for a reply to be typed.
    bool supplementBusy;
    async void Supplement351(int index){
        var session=live35;
        if(supplementBusy||!busy||session==null||!session.Ready54(index,DateTime.UtcNow)){
            state.Text="新问题自动回答。只在重新开启实回后可核对遗留草稿。";return;
        }
        var ct=cancel.Token;
        supplementBusy=true;
        try{
            var peek=await Task.Run(()=>{
                var g=new Group(new Session(),rooms[index]);
                if(!Session35.Allowed(index,g.name,Row.Hash(g.id)))throw new Exception("群标识不符");
                var frame=g.Snap();
                if(!frame.bottom||frame.rows.Count==0||!frame.rows.Last().Plain)throw new Exception("最后一条不是文字提问");
                frame.Inspect(g,frame.rows.Count-1);
                var last=frame.rows.Last();
                if(!last.listed||last.isolated||!Rhythm.SafeContext(last)||last.Binding(g.id)==""||Held(last.Binding(g.id))||Isolated(last.Binding(g.id)))
                    throw new Exception("未能核对最后一条的身份或内容");
                string draft=g.Controls35(),person=last.Binding(g.id);
                if(!Session35.Pending.Matches(index,Row.Hash(g.id),g.h,last.key,person,draft,DateTime.UtcNow,false))
                    throw new Exception(LocalData.S_Delivery35_Supplement351_1);
                return new {frame,last,person,handle=g.h,draft};
            },ct);
            if(ct.IsCancellationRequested||session!=live35)return;
            string text=peek.draft;
            if(MessageBox.Show(this,rooms[index]+LocalData.S_Delivery35_Supplement351_2+peek.last.text+"\r\n\r\n发送以下内容？\r\n"+text,"确认这条真实补答",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
            var result=await Task.Run(()=>{
                var g=new Group(new Session(),rooms[index]);
                if(g.id!=peek.frame.group||g.h!=peek.handle||g.Controls35()!=text||
                    !Session35.Pending.Matches(index,Row.Hash(g.id),g.h,peek.last.key,peek.person,text,DateTime.UtcNow,true))
                    return new Result35("未补答","原窗口或草稿不符");
                var r=peek.last;r.receipt="人工核对";
                var turn=new WindowTurn{row=r,first=DateTime.UtcNow,at=DateTime.UtcNow,person=peek.person};
                var plan=new Plan("可答","人工确认正文"){answer=text,person=turn.person,operator35=true,noLearn=true};
                return session.Try(index,g.name,Row.Hash(g.id),turn,plan,
                    ()=>ct.IsCancellationRequested||session!=live35||Held(turn.person)||Isolated(turn.person),
                    ()=>new Native35(index,g,peek.frame,turn,text));
            },ct);
            Entry(index,peek.last,result.status,"已匹配原稿 · "+result.detail,text,peek.person);
        }catch(Exception ex){if(!ct.IsCancellationRequested)Entry(index,null,"未补答",Err(ex));}
        finally{supplementBusy=false;}
    }
}
