using System.IO;
using System;
using System.Linq;
using System.Threading;
using System.Collections.Generic;

// After Submit succeeds or may have reached WeChat, all paths are read-only.

sealed class Echo54 {
    public readonly string group,answer;
    public readonly IntPtr window;
    public readonly DateTime sent;
    readonly HashSet<string> prior;
    readonly string tail;
    public Echo54(Frame before,IntPtr handle,string text,DateTime at){
        group=before.group;window=handle;answer=text;sent=at;
        prior=new HashSet<string>(before.rows.Select(x=>x.key));
        tail=before.rows.Count==0?"":before.rows.Last().key;
        if(prior.Count!=before.rows.Count||prior.Contains(""))tail="";
    }
    public bool Within(DateTime now){return now>=sent&&now-sent<=TimeSpan.FromSeconds(12);}
    // Require a unique surviving pre-send boundary and an unambiguous new matching bubble.
    public int Locate(Frame f,IntPtr hwnd,DateTime now){
        if(f==null||!f.bottom||f.group!=group||hwnd!=window||hwnd==IntPtr.Zero||tail==""||!Within(now))return -1;
        int boundary=f.rows.FindIndex(x=>x.key==tail);
        if(boundary<0||f.rows.Count(x=>x.key==tail)!=1)return -1;
        int match=-1;
        for(int n=boundary+1;n<f.rows.Count;n++){
            var r=f.rows[n];
            if(r.key==""||prior.Contains(r.key))return -1;
            if(!r.Plain||r.text!=answer)continue;
            if(match>=0||f.rows.Count(z=>z.key==r.key)!=1)return -1;
            match=n;
        }
        return match;
    }
    public bool Matches(Frame latest,IntPtr hwnd,Row seen,DateTime now,bool empty){
        if(!empty||seen==null||!seen.Plain||seen.role!="本人"||seen.text!=answer||!Within(seen.arrived)||now<seen.arrived)return false;
        int i=Locate(latest,hwnd,now);
        return i>=0&&latest.rows[i].key==seen.key;
    }
}

// A local ambiguity must never disable the other verified test room.
// Manual stop, total limit, budget and shared journal failures remain global.
sealed partial class Session35 {
    internal sealed class Pause54 {
        public readonly string reason;
        public readonly Echo54 proof;
        public Pause54(string why,Echo54 pending=null){reason=why;proof=pending;}
    }
    readonly Pause54[] local54=new Pause54[2];
    public string LocalReason(int j){var x=Volatile.Read(ref local54[j]);return x==null?"":x.reason;}
    public bool Ready54(int j,DateTime now){return Active(now)&&j>=0&&j<Pilot52.Current.Count&&Volatile.Read(ref local54[j])==null;}
    public void PauseRoom(int j,string why){Interlocked.Exchange(ref local54[j],new Pause54(why));}
    internal Pause54 Uncertain54(int j,Echo54 proof,bool retained){
        var p=new Pause54(proof==null?(retained?"草稿仍在，需核对":"回显未确认"):"等待本人回显",proof);
        return Interlocked.CompareExchange(ref local54[j],p,null)==null?p:null;
    }
    internal void Expire54(int j,Pause54 pending,string why){
        if(pending!=null)Interlocked.CompareExchange(ref local54[j],new Pause54(why),pending);
    }
    internal bool Confirm54(int j,Pause54 pending,Frame latest,IntPtr hwnd,Row row,DateTime now,bool empty){
        if(pending==null||pending.proof==null||halted!=""||now<started||now>=until||
           pending.proof.sent<started||!pending.proof.Matches(latest,hwnd,row,now,empty))return false;
        if(Interlocked.CompareExchange(ref local54[j],null,pending)!=pending)return false;
        Interlocked.Increment(ref echoes);
        return true;
    }
    public string Pauses54(){
        var a=new List<string>();
        for(int i=0;i<Pilot52.Current.Count;i++){
            string s=LocalReason(i);
            if(s!="")a.Add((Pilot52.Current.Single?"本群":(i+1)+"群")+" "+s);
        }
        return String.Join(" / ",a);
    }
}

// Ephemeral only. Never persisted, replayed, or carried over a connection break.
sealed class Pending54 {
    public WindowTurn turn;
    public Plan plan;
    public Session35.Pause54 pause;
    public int gaps;
    public bool TryConfirm(Session35 run,int j,Group group,Row seen){
        var proof=pause.proof;
        if(seen==null||seen.role!="本人"||!seen.Plain||seen.text!=proof.answer)return false;
        try{
            var f=group.Snap();
            if(!Session35.Allowed(j,group.name,Row.Hash(group.id)))return false;
            bool empty=group.Controls35()==""&&group.send.CurrentIsEnabled==0;
            return run.Confirm54(j,pause,f,group.h,seen,DateTime.UtcNow,empty);
        }catch(Exception){return false;}
    }
}

// Aggregate, per-run health log for a support operator. No group names, message content or participant IDs.
sealed class Counters54 {
    public int captured,queued,echoed,late,pending,attention;
    public int playerText,selfText,other,passive,silent,hold,review,preview,folded,requeued,modelFail,stale,identity,budget;
    public void Record(string kind,string detail,Row r=null){
        if(kind=="已采集"){
            Interlocked.Increment(ref captured);
            if(r!=null&&r.Plain&&r.role=="玩家")Interlocked.Increment(ref playerText);
            else if(r!=null&&r.Plain&&r.role=="本人")Interlocked.Increment(ref selfText);
            else Interlocked.Increment(ref other);
        }
        if(kind=="待答")Interlocked.Increment(ref queued);
        if(kind=="接续")Interlocked.Increment(ref folded);
        if(kind=="排队中")Interlocked.Increment(ref requeued);
        if(kind=="旁听")Interlocked.Increment(ref passive);
        if(kind=="疑似漏答")Interlocked.Increment(ref silent);
        if(kind=="转人工"||kind=="人工中")Interlocked.Increment(ref hold);
        if(kind=="待核对"||kind=="待补答")Interlocked.Increment(ref review);
        if(kind=="仅预览"||kind=="答复预览"||kind=="参考预览")Interlocked.Increment(ref preview);
        string group=Inbox52.Classify(kind,detail??"");
        if(group=="模型异常")Interlocked.Increment(ref modelFail);
        if(group=="处理超时")Interlocked.Increment(ref stale);
        if(group=="身份未核实")Interlocked.Increment(ref identity);
        if(group=="预算暂停")Interlocked.Increment(ref budget);
        if(kind=="等待回显")Interlocked.Increment(ref pending);
        if(kind=="本人回显"){
            Interlocked.Increment(ref echoed);
            if((detail??"").StartsWith("延迟核实成功"))Interlocked.Increment(ref late);
        }
        if(Inbox52.Urgent(kind))Interlocked.Increment(ref attention);
    }
    public string Summary(){
        return String.Format("采集 {0}（玩家文字 {1}、本人文字 {2}、其他 {3}） · 进入判断 {4} · 本人回显 {5} · 旁听 {6} · 疑似漏答 {7} · 等人工 {8} · 待核对 {9} · 仅预览 {10}",
            captured,playerText,selfText,other,queued,echoed,passive,silent,hold,review,preview);
    }
    public string Events(){
        return String.Format("重排 {0} · 合并重读 {1} · 曾等回显 {2} · 延迟确认 {3} · 模型异常 {4} · 处理超时 {5} · 身份未核实 {6} · 预算暂停 {7} · 提醒事件 {8}",
            requeued,folded,pending,late,modelFail,stale,identity,budget,attention);
    }
}
partial class Desk {
    Counters54[] metrics54={new Counters54(),new Counters54()};
    DateTime saved54;
    bool writeError54;
    void Status54(DateTime now,bool end){
        if(!end&&(!busy||now>=saved54&&now-saved54<TimeSpan.FromSeconds(5)))return;
        saved54=now;
        var s=live35;var cfg=Pilot52.Current;
        var l=new List<string>();
        string modeText=end?"已停止":s==null?"预览":s.Active(now)?"限时或持续实回会话":"实回已结束";
        l.Add(LocalData.S_Recovery54_Status54_1+now.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")+"   "+modeText);
        var costs=Cost52.Local;
        if(costs.day==Cost52.Day(now.ToLocalTime()))l.Add("今日合计估算 "+(Interlocked.Read(ref costs.last)/1000000m).ToString("0.0000")+" / "+cfg.yuan+" 元");
        if(s!=null)l.Add((s.continuous?"持续":s.until.ToLocalTime().ToString("HH:mm:ss"))+"   提交 "+s.calls+"   本人回显 "+s.echoes);
        if(s!=null&&s.previous541>0)l.Add("接续前已确认 "+s.previous541+" 次 · 以下是本进程新增");
        for(int j=0;j<cfg.Count;j++){
            var stamp=new DateTime(Interlocked.Read(ref beats52[j]),DateTimeKind.Utc);
            string flag=end?"已停止":s==null?"预览":s.LocalReason(j)!=""?s.LocalReason(j):!s.Active(now)?"仅预览":
                (now-stamp).TotalSeconds>10?"心跳延迟":Cost52.Local.warning!=""?"模型用量告警":"实回已授权";
            l.Add("窗口 "+(j+1)+"   "+flag+"   心跳 "+stamp.ToLocalTime().ToString("HH:mm:ss")+"   "+metrics54[j].Summary());
            l.Add("窗口 "+(j+1)+"   过程事件   "+metrics54[j].Events());
        }
        l.Add("未结单 "+inbox.Count+"   今日估算 "+(Cost52.Local.day==Cost52.Day(DateTime.Now)?Interlocked.Read(ref Cost52.Local.last)/1000000m:0).ToString("0.0000")+" / "+cfg.yuan+" 元");
        try{
            Store52.Save(System.IO.Path.Combine(dir,"运行状态.local"),String.Join(Environment.NewLine,l));
            writeError54=false;
        }catch{writeError54=true;}
    }
}


// Only the main executable, after taking the shared desktop mutex, may import state.
// Source snapshots stay intact. The directory name check keeps lab/test copies self-contained.
static class Handoff54 {
    internal static readonly string[] allow={
        "试运营.local","每日用量.local","跟进队列.local","画面额度.local","群聊记忆.local",
        "历史记忆.local","疑似同人.local","记忆选项.local"
    };
    internal static bool Transfer(string destination){
        var absolute=Path.GetFullPath(destination);
        if(absolute==Path.GetPathRoot(absolute))return false;
        var current=new DirectoryInfo(absolute.TrimEnd(Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar));
        if(!String.Equals(current.Name,LocalData.S_Recovery54_Transfer_1,StringComparison.OrdinalIgnoreCase)||current.Parent==null)return false;
        var folder=Path.Combine(current.Parent.FullName,LocalData.S_Recovery54_Transfer_2);
        var mark=Path.Combine(destination,"已承接54.local");
        if(File.Exists(mark)||!File.Exists(Path.Combine(folder,LocalData.S_Recovery54_Transfer_3)))return false;
        if((File.GetAttributes(folder)&FileAttributes.ReparsePoint)!=0||(current.Attributes&FileAttributes.ReparsePoint)!=0)
            throw new IOException("版本路径需要核对。");
        var batch=new Dictionary<string,byte[]>();
        foreach(string name in allow){
            string from=Path.Combine(folder,name),to=Path.Combine(destination,name);
            if(!File.Exists(from)){
                if(File.Exists(to))throw new IOException("存在独立的本机记录，保留两版数据。");
                continue;
            }
            if((File.GetAttributes(from)&FileAttributes.ReparsePoint)!=0)throw new IOException("本机记录路径需要核对。");
            var input=File.ReadAllBytes(from);
            if(File.Exists(to)){
                if(!File.ReadAllBytes(to).SequenceEqual(input))throw new IOException("本机记录与旧版不同，未覆盖。");
            }else batch.Add(to,input);
        }
        // The copying phase is idempotent after interruption. Never overwrite newer state.
        foreach(var entry in batch){
            string temp=entry.Key+"."+Guid.NewGuid().ToString("N")+".tmp";
            try{
                using(var stream=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
                    stream.Write(entry.Value,0,entry.Value.Length);stream.Flush(true);
                }
                if(!File.ReadAllBytes(temp).SequenceEqual(entry.Value))throw new IOException("复制结果核对失败。");
                File.Move(temp,entry.Key);
            }finally{if(File.Exists(temp))File.Delete(temp);}
        }
        Store52.Save(mark,DateTime.UtcNow.ToString("o"));
        return true;
    }
    public static bool Startup(){
        if(Transfer(Store52.Dir)){
            Pilot52.Broken=false;
            Pilot52.Current=Pilot52.Load();
            return true;
        }
        return false;
    }
}

// A maintenance handoff can only shorten the user's next explicit two-room text run.
// It must never start listening itself, import content, carry over pending sends,
// retry a click or reset either the time or submission quota.
sealed class Resume541 {
    public readonly DateTime end;
    public readonly int count;
    Resume541(DateTime until,int submitted){end=until;count=submitted;}
    public bool Valid(DateTime now){
        return now<end&&end-now<=TimeSpan.FromHours(1)&&count>=0&&count<Session35.Max;
    }
    public string Display {get{return end.ToLocalTime().ToString("HH:mm:ss");}}
    public static Resume541 Parse(string[] info,DateTime utc){
        if(info==null||info.Length!=6||utc.Kind!=DateTimeKind.Utc)return null;
        var a=System.Text.RegularExpressions.Regex.Match(info[0],LocalData.S_Recovery54_Parse_1);
        var c=System.Text.RegularExpressions.Regex.Match(info[2],LocalData.S_Recovery54_Parse_2);
        if(!a.Success||!c.Success||!info[1].EndsWith(" / 2 元")||
           !info[3].StartsWith("窗口 1   已停止")||!info[4].StartsWith("窗口 2   已停止")||!info[5].StartsWith("未结单 "))return null;
        int n=int.Parse(c.Groups[2].Value);
        if(n!=int.Parse(c.Groups[3].Value)||n>=Session35.Max)return null;
        DateTime stopped;
        var culture=System.Globalization.CultureInfo.InvariantCulture;
        if(!DateTime.TryParseExact(a.Groups[1].Value,"yyyy-MM-dd HH:mm:ss",culture,System.Globalization.DateTimeStyles.AssumeLocal,out stopped))return null;
        var at=stopped.ToUniversalTime();
        if(utc<at||utc-at>TimeSpan.FromMinutes(4))return null;
        TimeSpan time;
        if(!TimeSpan.TryParseExact(c.Groups[1].Value,@"hh\:mm\:ss",culture,out time))return null;
        var end=stopped.Date.Add(time);
        if(end<=stopped)end=end.AddDays(1);
        var until=end.ToUniversalTime();
        if(until-at>TimeSpan.FromHours(1)||until<=utc)return null;
        return new Resume541(until,n);
    }
    public static Resume541 Recent(){
        try{
            if(!Pilot52.Current.Quick54(4,false,false)||Pilot52.Broken)return null;
            var current=new DirectoryInfo(Path.GetFullPath(Store52.Dir).TrimEnd(Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar));
            if(!String.Equals(current.Name,LocalData.S_Recovery54_Transfer_1,StringComparison.OrdinalIgnoreCase)||current.Parent==null)return null;
            string path=Path.Combine(current.Parent.FullName,LocalData.S_Recovery54_Transfer_2,"运行状态.local");
            if(!File.Exists(path)||(File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0||new FileInfo(path).Length>8192)return null;
            return Parse(File.ReadAllLines(path),DateTime.UtcNow);
        }catch{return null;}
    }
}
sealed partial class Session35 {
    internal readonly int previous541;
    internal Session35(DateTime at,Resume541 prior){
        if(prior==null||!prior.Valid(at))throw new ArgumentException("上一轮实回已到期");
        started=at;until=prior.end;continuous=false;calls=prior.count;echoes=prior.count;previous541=prior.count;
    }
}
