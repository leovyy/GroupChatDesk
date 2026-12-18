using System;
using System.IO;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

partial class Desk {
    readonly Inbox52 inbox=new Inbox52(Path.Combine(Store52.Dir,"跟进队列.local"));
    readonly int[] epochs52=new int[2];
    readonly long[] beats52=new long[2];
    readonly bool[] warned52=new bool[2];
    int notice52;
    string run52="";
    Button config52,queue52;
    Label monitor52;
    bool checking52;
    DateTime lastAlert52=DateTime.MinValue,lastTick52;
    string Prefix52(int j){return run52+"-"+j+"-"+epochs52[j]+"-";}
    string Group52(int j){return Pilot52.Current.Single?Pilot52.Current.hash:j==0?LocalData.S_Console52_Group52_1:LocalData.S_Console52_Group52_2;}
    string[] Track52(int j,Row r,string kind,string person){
        if(run52==""||kind=="历史基线")return new string[0];
        string receipt=r==null?"":r.receipt;
        if(kind=="已采集"&&r!=null&&r.role=="玩家"&&r.Plain)kind="处理中";
        if(receipt==""&&Inbox52.Urgent(kind))receipt="0"+Interlocked.Increment(ref notice52).ToString("D9");
        return inbox.Event(Prefix52(j),Group52(j),person,receipt,kind,DateTime.UtcNow);
    }
    void Resolve52(IEnumerable<string> keys){
        var set=new HashSet<string>(keys);
        foreach(string key in set)inbox.Done(key);
        foreach(var row in records){
            var d=(Info)row.Tag;
            if(d.keys!=null&&d.keys.Length!=0&&d.keys.All(set.Contains))d.todo=false;
        }
        if(onlyTodo)RedrawList();else Badges();
    }
    void Alert52(){
        if(DateTime.UtcNow-lastAlert52<TimeSpan.FromMinutes(1))return;
        lastAlert52=DateTime.UtcNow;
        try{System.Media.SystemSounds.Exclamation.Play();}catch{}
    }
    void Pulse52(){
        var now=DateTime.UtcNow;
        if(now-lastTick52<TimeSpan.FromSeconds(1)&&now>=lastTick52)return;
        lastTick52=now;
        var opts=Pilot52.Current;
        if(busy&&!cancel.IsCancellationRequested){
            for(int j=0;j<opts.Count;j++){
                var last=new DateTime(Interlocked.Read(ref beats52[j]),DateTimeKind.Utc);
                bool stale=now-last>TimeSpan.FromSeconds(30)||last-now>TimeSpan.FromSeconds(10);
                if(stale&&!warned52[j]){
                    Entry(j,null,"心跳异常","监听线程长时间无响应，已暂停本群发送。请核对群窗口");
                    if(live35!=null)live35.PauseRoom(j,"监听超时");
                    health[j].Text=Short(rooms[j],11)+"  ·  监听超时";Alert52();
                }
                warned52[j]=stale;
            }
            if(inbox.Flag(now,run52+"-",false)>0)Alert52();
        }
        if(inbox.failed&&live35!=null)live35.Stop("跟进队列异常");
        Cost52.Local.Refresh54(now);
        string warning=inbox.failed?"跟进队列异常，实回停用":Pilot52.Broken?"配置读取失败，已回到双群离线":opts.yuan==0?"":Cost52.Local.warning;
        var cost=Cost52.Local;
        bool today=cost.day==Cost52.Day(DateTime.Now);
        var spent=today?Interlocked.Read(ref cost.last)/1000000m:0m;
        Status54(now,false);
        if(writeError54&&warning=="")warning="状态文件未更新";
        int n=inbox.Count;
        queue52.Text="未结单  "+n;
        queue52.BackColor=n>0?Color.SaddleBrown:teal;
        monitor52.ForeColor=warning!=""?Color.Firebrick:ink;
        monitor52.Text=(opts.yuan==0?"离线保护 · 禁止模型请求和实回":"今日估算 ¥"+spent.ToString("0.0000")+" / "+opts.yuan+"  ·  "+(opts.continuous?"持续实回模式":"限时实回模式"))+
            "    /    人工接管 "+inbox.Held().Length+" 人"+(warning!=""?"    /    "+warning:"    /    未结单含处理中，重启保留编号");
    }
    void Reset52(){
        var opts=Pilot52.Current;
        rooms[0]=opts.Single?opts.room:LocalData.S_Console52_Reset52_1;rooms[1]=opts.Single?"":LocalData.S_Console52_Reset52_2;
        health[0].Text=Short(rooms[0],24)+"    未连接";
        health[1].Text=opts.Single?"单群试运营    /    双群测试已隔离":LocalData.S_Console52_Reset52_3;
        real35.Text=opts.Single?"单群实回":"双群实回";
        cloud.Enabled=real35.Enabled=replay.Enabled=opts.yuan>0;
        if(opts.yuan==0||opts.Single)pictures.Checked=download.Checked=false;
        pictures.Enabled=download.Enabled=opts.yuan>0;
        Idle54(false);
        lastTick52=DateTime.MinValue;Pulse52();
    }
    void Init52(){
        inbox.Flag(DateTime.UtcNow,"",true);
        foreach(string id in inbox.Held())hands.Add(id);
        Cost52.Local.Load();
        config52=Btn("试运营设置",26,226,130,teal);
        queue52=Btn("未结单",166,226,128,teal);
        var take=Btn("人工接管",304,226,104,ink);
        monitor52=At("",425,237,723,33,15,ink);
        config52.Click+=(s,e)=>Configure52();
        take.Click+=(s,e)=>{
            var item=Selected();
            if(item==null||String.IsNullOrEmpty(item.person)){note.Text="请选一条有玩家编号的记录。";return;}
            Hold(item.person);note.Text="已暂停这位玩家的自动回复，其他玩家照常。已提交的消息无法撤回。可在未结单中恢复。";
        };
        queue52.Click+=(s,e)=>Show52();
        Reset52();
    }
    Form Dialog52(string title,int width,int height){
        return new Form{Text=title,ClientSize=new Size(width,height),StartPosition=FormStartPosition.CenterParent,BackColor=BackColor,ForeColor=ink,
            Font=new Font("Microsoft YaHei UI",15,GraphicsUnit.Pixel),FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false};
    }
    void Configure52(){
        if(busy||replaying||checking52||supplementBusy){note.Text="请先停止监听，等待当前任务结束。";return;}
        var opts=Pilot52.Current;
        using(var f=Dialog52(LocalData.S_Console52_Configure52_1,640,391)){
            var multi=new RadioButton{Text="原来的两个测试群",Left=24,Top=20,Width=215,Checked=!opts.Single};
            var single=new RadioButton{Text="只绑定一个独立群窗口",Left=250,Top=20,Width=260,Checked=opts.Single};
            var name=new TextBox{Left=24,Top=62,Width=586,Text=opts.room,Enabled=opts.Single,MaxLength=160};
            single.CheckedChanged+=(s,e)=>name.Enabled=single.Checked;
            var limit=new NumericUpDown{Left=24,Top=147,Width=104,Maximum=500,Value=opts.yuan};
            var longer=new CheckBox{Left=24,Top=198,Width=590,Checked=opts.continuous,Text="持续实回，取消 60 分钟和 100 次限制（仍需每次手动开启）"};
            var save=new Button{Text="核对并保存",Left=457,Top=325,Width=153,Height=44,BackColor=teal,ForeColor=Color.White,FlatStyle=FlatStyle.Flat};
            f.Controls.AddRange(new Control[]{multi,single,name,limit,longer,save,
                new Label{Left=24,Top=98,Width=595,Height=34,Text="单群需输入完整群名并打开对应窗口。保存仅核对标识，不启用监听。"},
                new Label{Left=146,Top=150,Width=462,Height=31,Text="元 / 天   ·   0 为离线，禁止模型请求与微信实回"},
                new Label{Left=24,Top=246,Width=595,Height=72,Text="预算按本机自然日估算，缓存按未命中、高峰价格计算，网络异常保留预扣。包含试聊。用量以 DeepSeek 账单为准。改群后请重新核对群名单。"}});
            save.Click+=async(s,e)=>{
                save.Enabled=false;f.ControlBox=false;
                try{
                    string title=single.Checked?name.Text.Trim():"",hash="";
                    bool one=single.Checked;int amount=(int)limit.Value;bool longerRun=longer.Checked;
                    if(one){
                        if(title=="")throw new Exception("请填写微信独立窗口的完整群名。");
                        hash=await Task.Run(()=>Row.Hash(new Group(new Session(),title).id));
                        if(MessageBox.Show(f,"绑定群「"+title+"」  /  标识 "+hash.Substring(0,8)+"？\r\n保存后仍需手动启动。","核实群窗口",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
                    }
                    new Pilot52(title,hash,amount,longerRun).Apply();
                    pictures.Checked=download.Checked=false;
                    Reset52();f.DialogResult=DialogResult.OK;
                }catch(Exception ex){MessageBox.Show(f,Err(ex),"未更改设置");}
                finally{save.Enabled=true;f.ControlBox=true;}
            };
            f.ShowDialog(this);
        }
    }
    void Show52(){
        using(var f=Dialog52(LocalData.S_Console52_Show52_1,825,508)){
            var list=new ListBox{Left=20,Top=60,Width=783,Height=358,HorizontalScrollbar=true,IntegralHeight=false};
            var label=new Label{Left=20,Top=19,Width=787,Height=36,Text="按时间核对微信。只保留编号和状态。结单不会发消息，也不会解除人工接管。"};
            var finish=new Button{Text="结单 / 恢复接管对象",Left=572,Top=440,Width=230,Height=45};
            var reload=new Button{Text="刷新",Left=20,Top=440,Width=115,Height=45};
            var stopNow=new Button{Text="立即停发",Left=152,Top=440,Width=130,Height=45,Enabled=busy,ForeColor=Color.Firebrick};
            f.Controls.AddRange(new Control[]{list,label,finish,reload,stopNow});
            var keys=new List<string>();var actors=new List<string>();
            Action refresh=()=>{
                list.BeginUpdate();list.Items.Clear();actors.Clear();keys.Clear();
                foreach(var p in inbox.Held()){
                    list.Items.Add("人工接管中      玩家 "+p.Substring(0,8)+"    ·    选中后可恢复");actors.Add(p);keys.Add("");
                }
                foreach(var t in inbox.All().OrderByDescending(x=>x.ticks)){
                    string room=t.room==Group52(0)?Short(rooms[0],12):t.room==Group52(1)&&!Pilot52.Current.Single?rooms[1]:"群 "+t.room.Substring(0,6);
                    list.Items.Add(new DateTime(t.ticks,DateTimeKind.Utc).ToLocalTime().ToString("MM-dd HH:mm:ss")+"    "+room+"    "+t.state+"    "+(t.person==""?"观察器":t.person.Substring(0,8))+"    #"+t.key);
                    keys.Add(t.state=="处理中"?"":t.key);actors.Add("");
                }
                list.EndUpdate();
            };
            reload.Click+=(s,e)=>refresh();
            stopNow.Click+=(s,e)=>{Halt();stopNow.Enabled=false;};
            finish.Click+=(s,e)=>{
                int i=list.SelectedIndex;if(i<0)return;
                if(actors[i]!=""){
                    lock(sync){hands.Remove(actors[i]);inbox.Hold(actors[i],false);}
                }else if(keys[i]!="")Resolve52(new[]{keys[i]});
                refresh();
            };
            refresh();f.ShowDialog(this);
        }
    }
}
