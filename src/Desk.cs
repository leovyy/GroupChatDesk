using System;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Windows.Forms;

partial class Desk:Form{
    [DllImport("user32.dll")]static extern bool SetProcessDpiAwarenessContext(IntPtr p);
    readonly string dir=AppDomain.CurrentDomain.BaseDirectory;
    readonly string[] rooms={LocalData.S_Desk_rooms_1,LocalData.S_Desk_rooms_2};
    Label[] health=new Label[2];Label state,totals;
    Button real35,playback52;
    RehearsalWindow practice54;
    long priorityUntil54;
    bool Priority54(){return DateTime.UtcNow.Ticks<Interlocked.Read(ref priorityUntil54);}
    volatile Session35 live35;
    Button preview,stop,release,lab,cloud,replay,todos;
    ListView logs;TextBox note;
    string token=KeyStore.Startup();
    CancellationTokenSource cancel;
    readonly ScreenBudget budget=new ScreenBudget(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"画面额度.local"));
    CheckBox pictures,download;bool vision;int mode;bool busy,replaying,onlyTodo;
    Book book;
    readonly HashSet<string> hands=new HashSet<string>();
    readonly object sync=new object();
    readonly List<ListViewItem> records=new List<ListViewItem>();
    class Info{public string note,person,question;public bool todo;public string[] keys;}
    Book OpenBook(){return new Book(Path.Combine(dir,LocalData.S_Desk_OpenBook_1)){useCorpus=memory==null||memory.Learning}.Attach50();}
    void Setup(){
        if(busy||replaying)return;
        try{
            using(var dialog=new Lab(OpenBook(),token)){
                if(dialog.ShowDialog(this)==DialogResult.OK){
                    token=dialog.Token;
                    totals.Text=token==""?"DeepSeek   /   待设置密钥":KeyStore.User.Exists?"DeepSeek   /   已加密保存":"DeepSeek   /   已设置密钥";
                    state.Text=token==""?"已清空当前密钥。":KeyStore.User.Exists?"密钥已用当前 Windows 用户加密保存。尚未启动监听。":"密钥只在本次运行中有效。尚未启动群监听。";
                    if(dialog.PreviewAfter)BeginInvoke(new Action(()=>StartMode(3)));
                }
            }
        }catch(Exception ex){state.Text=Err(ex);}
    }
    string Short(string text,int n){return text.Length<=n?text:text.Substring(0,n)+"…";}
    void Dispatch(Action a){if(!IsDisposed&&IsHandleCreated)try{BeginInvoke(a);}catch(InvalidOperationException){}}
    static string Err(Exception e){return e is COMException?"微信控件暂时不可读":e.Message.Split('\n')[0];}
    void Health(int j,string value){Interlocked.Exchange(ref beats52[j],DateTime.UtcNow.Ticks);Dispatch(()=>{health[j].Text=Short(rooms[j],12)+"    "+value;if(memory.Warning!="")state.Text=memory.Warning;});}
    void Badges(){
        int n=records.Count(x=>((Info)x.Tag).todo);
        todos.Text=onlyTodo?"全部记录":"待跟进  "+n;
        todos.BackColor=n>0?Color.FromArgb(163,79,35):teal;
    }
    void RedrawList(){
        logs.BeginUpdate();logs.Items.Clear();
        logs.Items.AddRange(records.Where(x=>!onlyTodo||((Info)x.Tag).todo).ToArray());
        logs.EndUpdate();Badges();note.Clear();
    }
    bool auditWarning;
    void Journal(int j,string kind){
        // Local operating metrics only. No chat content, stable identity, player names or API response.
        if(kind=="历史基线"||auditWarning)return;
        try{
            var path=Path.Combine(dir,"运行摘要.local");
            string line=DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")+"\t"+(j+1)+"\t"+(mode==3?"DeepSeek":"本地")+"\t"+kind;
            if(File.Exists(path)&&new FileInfo(path).Length>256000){
                var tail=File.ReadAllLines(path).TakeLastCompat(2000).ToList();tail.Add(line);File.WriteAllLines(path,tail);
            }else File.AppendAllText(path,line+Environment.NewLine);
        }catch{auditWarning=true;state.Text="目录不可写，未保存运行摘要。";}
    }
    void Entry(int j,Row r,string kind,string why,string reply="",string p="",string audit=""){
        if(Inbox52.CheckSilent(r,kind,why)){why=kind+" · "+why;kind="疑似漏答";}
        if(kind=="已采集"||kind=="待答"||kind=="等待回显"||kind=="排队中")Interlocked.Exchange(ref priorityUntil54,DateTime.UtcNow.AddSeconds(22).Ticks);
        metrics54[j].Record(kind,why,r);
        string[] keys=Track52(j,r,Inbox52.Classify(kind,why),p);
        if(r!=null&&r.receipt!="")why= "#"+r.receipt+" · "+why;
        string who=r==null?"观察器":p==""?r.role:"玩家 · "+p.Substring(0,6);
        string raw=r==null?"":r.text;
        string split=r!=null&&r.bubbles!=null?String.Join("  /  ",r.bubbles):raw;
        string idLabel=p==""?"":Isolated(p)||r.isolated?" · 单句隔离 "+r.match:" · "+r.match+"，未核验微信号";
        bool priv=Brain.Sensitive(raw)||Brain.Manual(raw);
        if(priv)raw="（可能含敏感内容，已隐藏）";
        string q=r!=null&&r.Plain&&p!=""&&!priv&&!Brain.Untrusted(raw)&&kind!="待核对"&&kind!="已采集"&&kind!="缺口"&&kind!="人工中"&&kind!="转人工"?raw:"";
        Dispatch(()=>{
            bool urgent=Inbox52.Urgent(kind);
            if(urgent||kind=="等待恢复")Alert52();
            string title=DateTime.Now.ToString("HH:mm:ss");
            var li=new ListViewItem(new[]{title,rooms[j],who,kind,Short(raw.Replace("\r"," ").Replace("\n"," "),42),Short(why,46)});
            li.Tag=new Info{keys=keys,note=rooms[j]+"    "+who+idLabel+"    /    "+why+"\r\n"+(priv?raw:split)+(reply!=""?"\r\n"+reply:"")+(priv?"":audit),person=p,question=q,todo=urgent};
            li.ForeColor=urgent?Color.SaddleBrown:kind=="本人回显"||kind=="答复预览"||kind=="已恢复"?teal:ink;
            records.Insert(0,li);if(!onlyTodo||urgent)logs.Items.Insert(0,li);
            if(records.Count>1200){var old=records.Last();logs.Items.Remove(old);records.RemoveAt(1200);}
            if(!replaying&&logs.SelectedItems.Count==0&&(!onlyTodo||urgent))note.Text=((Info)li.Tag).note;
            Badges();Journal(j,kind);
        });
    }
    // Allow setup and testing while 2.8 is running. Only one preview may own the group reader.
    Mutex listener;
    Resume541 resume541;
    readonly ToolTip help54=new ToolTip{AutoPopDelay=25000,InitialDelay=200,ReshowDelay=100};
    void Idle54(bool stopped){
        if(busy||pictures==null||download==null||real35==null||state==null)return;
        var cfg=Pilot52.Current;
        bool quick=cfg.Quick54(4,pictures.Checked,download.Checked);
        real35.Text=quick?"双群实回 60分":cfg.Single?"单群实回":"双群实回";
        state.Text=(stopped?"已停。":"")+(quick?"点击实回即开启 · 两测试群新文字和相关记忆交给 DeepSeek · 60 分或 100 次":"展开群资料 → 核对名单 → 收起侧栏。预览不发送，实回需单独确认。");
        help54.SetToolTip(real35,quick?LocalData.S_Desk_Idle54_1:"点击查看实回范围和设置。");
        if(quick&&resume541!=null){
            real35.Text="续至 "+resume541.Display.Substring(0,5);
            state.Text="点击继续双群实回 · 截止 "+resume541.Display+" · 已回显 "+resume541.count+" / "+Session35.Max+" · 只回新文字";
            help54.SetToolTip(real35,LocalData.S_Desk_Idle54_2);
        }
    }
    void StartMode(int choice){
#if !DESK_PROFILE
        if(choice==4){state.Text="当前为资料预览版，实回未启用。";return;}
#endif
        if(busy||checking52||supplementBusy||replaying||(choice!=0&&choice!=3&&choice!=4))return;
        if(choice==3||choice==4){
            var config=Pilot52.Current;
            if(config.yuan==0||inbox.failed){state.Text="离线保护已启用或跟进队列不可写。";return;}
            try{new DeepSeek(token);}catch(ModelIssue){Setup();return;}
            var text=LocalData.S_Desk_StartMode_1+(pictures.Checked?"已选画面预览。新图片缩略图和视频封面会裁剪后交给 DeepSeek，画面内可能包含个人信息，按量计费。能可靠匹配已下载的 60 秒、100 MB 以内视频时，本地分析声音，再提交筛选后的声音摘要及最多 8 帧。"+(download.Checked?"仅在微信提供准确字节数和独立下载按钮时尝试下载合规视频，本次运行最多 6 次。":"不自动下载。")+"两群合计每小时最多 12 次，每 24 小时 40 次，含至多 6 条短视频。\r\n\r\n":"")+"开启 DeepSeek 只读预览？";
            if(choice==4){
                text=text.Replace(LocalData.S_Desk_StartMode_2,
                    LocalData.S_Desk_StartMode_3)
                    .Replace("开启 DeepSeek 只读预览？","已确认发送的同群本人回复会用于该玩家的短期对话。现在开启双群真实自动回复？");
            }
            text=text.Replace("两群",config.Single?"本群":"两群").Replace("双群",config.Single?"单群":"双群");
            if(config.continuous)text=text.Replace("合计 60 分钟或 100 次发送，以先到为准","持续运行，直到手动停止或出现安全异常");
            text=text.Replace(LocalData.S_Desk_StartMode_4,config.Title);
            text="本机每日估算预算 "+config.yuan+" 元，余额不足时暂停请求，跨日重置。\r\n\r\n"+text;
            if(!config.Quick54(choice,pictures.Checked,download.Checked)&&MessageBox.Show(this,text,choice==4?"确认开启实回":"确认使用 DeepSeek 预览",MessageBoxButtons.YesNo,MessageBoxIcon.Information,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
        }
        Start(choice==4?3:choice,choice==4);
    }
    async void Start(int choice,bool real=false){
        if(busy)return;
        try{book=OpenBook();}catch(Exception e){state.Text=Err(e);return;}
        if(real&&!book.baseline){state.Text="设定快照发生变化。请先预览核对，当前未开启实回。";return;}
        var now541=DateTime.UtcNow;
        if(real&&resume541!=null&&(!resume541.Valid(now541)||!Pilot52.Current.Quick54(4,pictures.Checked,download.Checked))){
            resume541=null;Idle54(false);
            state.Text="原时限已到或设置已变化，未开启实回。";return;
        }
        bool acquired;
        listener=new Mutex(false,LocalData.S_Desk_Start_1,out acquired);
        if(!acquired){listener.Dispose();listener=null;state.Text=LocalData.S_Desk_Start_2;return;}
        totals.Text=book.CountLabel()+"    /    "+(choice==3?DeepSeek.Name:"本地");
        cancel=new CancellationTokenSource();mode=choice;vision=mode==3&&pictures.Checked;autoClip=vision&&download.Checked;memo=new Memo33();downloads=0;download.Enabled=pictures.Enabled=false;busy=true;
        metrics54=new[]{new Counters54(),new Counters54()};saved54=DateTime.MinValue;
        run52=Guid.NewGuid().ToString("N").Substring(0,12);config52.Enabled=false;
        live35=real?(resume541==null?new Session35(now541,Pilot52.Current.continuous):new Session35(now541,resume541)):null;
        if(real)resume541=null;
        playback52.Enabled=true;
        stop.Enabled=true;lab.Enabled=cloud.Enabled=preview.Enabled=real35.Enabled=false;
        stop.Text=real?"立即停发":"停止";
        stop.BackColor=real?Color.Firebrick:ink;
        state.Text=(mode==3?"DeepSeek 预览    ·    群聊判断已开启":"本地预览    ·    上下文判断")+"    /    只读，不会发送    /    回到底部自动恢复，分段补采已启用";
        if(real)LiveState35();else state.ForeColor=ink;
        for(int j=0;j<Pilot52.Current.Count;j++){epochs52[j]=0;warned52[j]=false;Health(j,"正在校准");}
        try{await Task.WhenAll(Enumerable.Range(0,Pilot52.Current.Count).Select(slot=>Task.Run(()=>Worker(slot))));}
        catch(Exception e){note.Text=Err(e);}
        inbox.Flag(DateTime.UtcNow,run52+"-",true);config52.Enabled=true;
        Status54(DateTime.UtcNow,true);
        live35=null;playback52.Enabled=true;real35.Enabled=Pilot52.Current.yuan>0;stop.Text="停止";stop.BackColor=ink;state.ForeColor=ink;
        listener.Dispose();listener=null;
        cancel.Dispose();busy=false;memo=null;stop.Enabled=false;lab.Enabled=preview.Enabled=true;download.Enabled=pictures.Enabled=cloud.Enabled=Pilot52.Current.yuan>0;
        state.Text="已停止。记录暂存在本窗口，重开监听不会补答历史消息。";
        Idle54(true);
    }
    void LiveState35(){
        var run=live35;if(run==null||!busy||cancel.IsCancellationRequested)return;
        bool on=run.Active(DateTime.UtcNow);
        state.ForeColor=on?Color.Firebrick:ink;
        state.Text=(on?run.continuous?"持续自动实回中":"自动实回中 · 至 "+run.until.ToLocalTime().ToString("HH:mm:ss"):"仅预览 · "+(run.halted==""?"本次实回结束":run.halted))+
            "  /  "+(run.previous541>0?"续测新增 ":"玩家文字 ")+metrics54.Sum(x=>x.playerText)+" · 总提交 "+run.calls+" · 回显 "+run.echoes+" · 旁听 "+metrics54.Sum(x=>x.passive);
        if(on&&Cost52.Local.warning!=""){
            state.ForeColor=Color.Firebrick;state.Text=Cost52.Local.warning+" · 提交 "+run.calls+" · 回显 "+run.echoes;
        }
        var local54=run.Pauses54();
        if(on&&local54!=""){
            state.ForeColor=Color.SaddleBrown;
            state.Text=local54+"  /  "+(Enumerable.Range(0,Pilot52.Current.Count).Any(k=>run.Ready54(k,DateTime.UtcNow))?"其他群实回中":"等待核对")+" · 回显 "+run.echoes+"/"+run.calls;
        }
        stop.Text=on?"立即停发":"停止";
        if(!on&&run.halted!="")state.ForeColor=Color.Firebrick;
    }
    void Halt(){if(busy){
        if(live35!=null)live35.Stop("手动停止");
        if(practice54!=null&&!practice54.IsDisposed)practice54.CancelPractice54();
        cancel.Cancel();state.Text="正在停止，已提交的消息不会撤回。";
    }}
    Info Selected(){return logs.SelectedItems.Count==1?(Info)logs.SelectedItems[0].Tag:null;}
    async void Replay(){
        Info info=Selected();
        if(info==null||String.IsNullOrEmpty(info.question)||Held(info.person)){note.Text="请选择一条不含敏感信息、身份清晰、未接管的玩家发言。";return;}
        if(replaying)return;
        try{
            var api=new DeepSeek(token);var b=OpenBook();
            if(MessageBox.Show(this,"仅把所选文字与知识库候选发给 DeepSeek 单独试答，按量计费。不会带入原群上下文，也不会发到微信。\r\n\r\n"+info.question,"确认单条回放",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
            replaying=true;replay.Enabled=false;note.Text="单条回放中…";
            var r=new Row{nick="甲",avatar="sample",type="ChatTextItemView",role="玩家",key="one",text=info.question};
            var ct=busy?cancel.Token:CancellationToken.None;
            var plan=await Task.Run(()=>new Brain(b,api,ct).Decide(new Policy(b),"isolated",r,DateTime.UtcNow));
            info.note+="\r\n单条回放（独立） · "+plan.kind+" / "+plan.reason+"    "+plan.answer+plan.audit;
            if(Selected()==info){note.Text=info.note;note.SelectionStart=note.Text.Length;note.ScrollToCaret();}
        }catch(Exception e){if(!IsDisposed)note.Text=Err(e);}
        finally{replaying=false;if(!IsDisposed)replay.Enabled=true;}
    }
    Color ink=Color.FromArgb(26,53,63),teal=Color.FromArgb(16,106,94);
    Label At(string text,int x,int y,int w,int h,int size,Color color){
        var l=new Label{Left=x,Top=y,Width=w,Height=h,Text=text,UseMnemonic=false,ForeColor=color,Font=new Font("Microsoft YaHei UI",size,GraphicsUnit.Pixel)};
        Controls.Add(l);return l;
    }
    Button Btn(string txt,int x,int y,int w,Color bg){
        var b=new Button{Text=txt,Left=x,Top=y,Width=w,Height=42,FlatStyle=FlatStyle.Flat,BackColor=bg,ForeColor=Color.White,Font=new Font("Microsoft YaHei UI",16,GraphicsUnit.Pixel)};
        b.FlatAppearance.BorderSize=0;Controls.Add(b);return b;
    }
    Desk(){
        Text=LocalData.S_Desk_Desk_1;StartPosition=FormStartPosition.CenterScreen;
        Size=new Size(1200,780);MinimumSize=new Size(1140,630);BackColor=Color.FromArgb(241,246,245);
        At(LocalData.S_Desk_Desk_2,26,18,328,42,25,ink);
        var listCheck=Btn("核对名单",345,14,101,teal);
        listCheck.Click+=async(o,e)=>{
            if(checking52)return;
            checking52=true;listCheck.Enabled=false;
            try{
                for(int j=0;j<Pilot52.Current.Count;j++){
                    int slot=j;
                    var desc=await Task.Run(()=>{
                        try{
                            var g=new Group(new Session(),rooms[slot]);
                            if(!Session35.Allowed(slot,g.name,Row.Hash(g.id)))return "群标识不符";
                            var ro=Roster.Read(g);
                            if(!ro.Complete)return "请展开聊天信息再核对";
                            if(!ro.cached)return "已记住 "+ro.expected+" 人，请收起侧栏"+(g.Controls35()==""?"":Route.Visible(g)?" · 绿按钮可见":" · 未见绿按钮");
                            var draft=g.Controls35();
                            return ro.Status+" · "+(draft==""?"空输入框":Route.Visible(g)?"有草稿 · 绿按钮可见":"有草稿 · 未见绿按钮");
                        }catch(Exception err){return Err(err);}
                    });
                    if(!busy)health[slot].Text=rooms[slot]+"  "+desc;
                }
            }finally{checking52=false;listCheck.Enabled=true;}
        };
        SetupIsolation();
        totals=At("DeepSeek    /    "+(KeyStore.Unavailable?"密钥读取失败，请重设":token==""?"待设置密钥":KeyStore.User.Exists?"已读入本机密钥":"已读入环境密钥"),451,20,220,47,14,teal);
        InitializeMemory();lab=Btn("设置与试聊",982,14,130,teal);
        var playbook=playback52=Btn("并行演练",706,14,122,teal);
        playbook.Click+=(o,e)=>{
            try{
                if(practice54!=null&&!practice54.IsDisposed){practice54.WindowState=FormWindowState.Normal;practice54.Activate();return;}
                var data=new Book(Path.Combine(dir,LocalData.S_Desk_OpenBook_1)){useCorpus=false}.Attach50();
                practice54=new RehearsalWindow(data,()=>new DeepSeek(token,Cost52.Local,true),Priority54);
                practice54.Show(this);
            }
            catch(Exception ex){state.Text=Err(ex);}
        };
        for(int i=0;i<2;i++){health[i]=At(rooms[i]+"    未连接",26+i*534,74,449,46,14,ink);health[i].Padding=new Padding(9,10,0,0);health[i].BackColor=Color.White;}
        for(int i=0;i<2;i++){
            int slot=i;var button=Btn("核稿",478+i*534,76,72,ink);
            button.Click+=(o,e)=>Supplement351(slot);
        }
        preview=Btn("本地预览",26,136,108,teal);cloud=Btn("DeepSeek 预览",144,136,154,teal);
        stop=Btn("停止",438,136,112,ink);stop.Enabled=false;
        todos=Btn("待跟进  0",560,136,125,teal);
        replay=Btn("回放",695,136,76,ink);release=Btn("已处理 / 恢复",781,136,130,teal);
        real35=Btn("双群实回",308,136,120,Color.FromArgb(171,63,37));
        real35.Click+=(o,e)=>StartMode(4);
        var clock=new System.Windows.Forms.Timer{Interval=500};
        clock.Tick+=(o,e)=>{LiveState35();Pulse52();};clock.Start();
        FormClosed+=(o,e)=>clock.Dispose();
        state=At("展开群资料 → 核对名单 → 收起侧栏。只有「双群实回」会发送。",26,192,688,32,16,ink);
        pictures=new CheckBox{Text="图片和短视频预览",Left=726,Top=192,Width=195,Height=32,Checked=Environment.GetCommandLineArgs().Contains("--images"),ForeColor=teal};
        Controls.Add(pictures);
        download=new CheckBox{Text="限量下载短视频",Left=922,Top=192,Width=185,Height=32,ForeColor=teal,Checked=Environment.GetCommandLineArgs().Contains("--clips")};
        Controls.Add(download);
        pictures.CheckedChanged+=(o,e)=>Idle54(false);
        download.CheckedChanged+=(o,e)=>Idle54(false);
        FormClosed+=(o,e)=>help54.Dispose();
        logs=new ListView{Left=26,Top=282,Width=ClientSize.Width-52,Height=ClientSize.Height-448,Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Top|AnchorStyles.Bottom,View=View.Details,FullRowSelect=true,HideSelection=false,MultiSelect=false,Font=new Font("Microsoft YaHei UI",15,GraphicsUnit.Pixel),BorderStyle=BorderStyle.FixedSingle};
        string[] head={"时间","群聊","玩家","处理","消息","判断依据"};int[] widths={93,90,135,109,286,377};
        for(int i=0;i<head.Length;i++)logs.Columns.Add(head[i],widths[i]);Controls.Add(logs);
        note=new TextBox{ReadOnly=true,Multiline=true,Left=26,Top=ClientSize.Height-150,Height=128,Width=ClientSize.Width-52,Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Bottom,BackColor=Color.White,ForeColor=ink,ScrollBars=ScrollBars.Vertical,Font=new Font("Microsoft YaHei UI",16,GraphicsUnit.Pixel)};
        Controls.Add(note);Init52();
        logs.SelectedIndexChanged+=(o,e)=>{if(Selected()!=null)note.Text=Selected().note;};
        release.Click+=(o,e)=>{
            var picked=Selected();if(picked==null){note.Text="请先选一条记录。";return;}
            lock(sync){if(!String.IsNullOrEmpty(picked.person)){hands.Remove(picked.person);inbox.Hold(picked.person,false);}}
            if(picked.todo&&picked.keys!=null)Resolve52(picked.keys);
            picked.todo=false;if(onlyTodo)RedrawList();else Badges();
            note.Text="本条已处理。若玩家处于人工接管，已恢复对后续发言的判断。";
        };
        replay.Click+=(o,e)=>Replay();todos.Click+=(o,e)=>{onlyTodo=!onlyTodo;RedrawList();};
        lab.Click+=(o,e)=>Setup();cloud.Click+=(o,e)=>StartMode(3);preview.Click+=(o,e)=>StartMode(0);stop.Click+=(o,e)=>Halt();
#if !DESK_PROFILE
        real35.Enabled=false;real35.Text="仅预览";
        replay.Visible=false;
        state.Text="资料预览版 · 可用设置与试聊进行本地演练，未开启实回。";
#endif
        FormClosing+=(o,e)=>{if(busy||replaying){e.Cancel=true;Halt();}};
    }
    [STAThread]static void Main(){
        SetProcessDpiAwarenessContext((IntPtr)(-4));Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
        if(System.IO.Path.GetFileNameWithoutExtension(Application.ExecutablePath).Equals(LocalData.S_Desk_Main_1,StringComparison.OrdinalIgnoreCase)){
            using(var test=new Lab(new Book(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,LocalData.S_Desk_OpenBook_1)).Attach50(),"",true))test.ShowDialog();
            return;
        }
        bool ok;using(var guard=new Mutex(true,LocalData.S_Desk_Main_2,out ok)){
            if(ok){
                bool adopted;
                try{adopted=Handoff54.Startup();}
                catch(Exception){MessageBox.Show("5.4 记录承接未完成，已保留原文件。请核对两个版本的设置、账本和记忆。未启动监听。");return;}
                var desk=new Desk();
                if(adopted||File.Exists(Path.Combine(Store52.Dir,"已承接54.local"))&&!File.Exists(Path.Combine(Store52.Dir,"运行状态.local"))){
                    desk.resume541=Resume541.Recent();desk.Idle54(false);
                }
                if(Environment.GetCommandLineArgs().Contains("--setup"))desk.Shown+=(o,e)=>desk.BeginInvoke(new Action(desk.Setup));
                Application.Run(desk);
            }else MessageBox.Show(LocalData.S_Desk_Main_3);
        }
    }
}
static class Helper{
    public static IEnumerable<T> TakeLastCompat<T>(this IEnumerable<T> rows,int n){var items=rows.ToList();return items.Skip(Math.Max(0,items.Count-n));}
}
