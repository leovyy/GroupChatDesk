using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
partial class Desk{
    MemoryBank memory,archive,increment18;
    readonly System.Collections.Generic.HashSet<string> isolated=new System.Collections.Generic.HashSet<string>();
    bool isolateAll;
    bool Isolated(string p){lock(sync)return isolateAll||isolated.Contains(p);}
    void SetupIsolation(){
        string path=Path.Combine(dir,"疑似同人.local");
        try{
            if(File.Exists(path))foreach(string id in File.ReadAllLines(path)){
                if(!System.Text.RegularExpressions.Regex.IsMatch(id,"^[A-F0-9]{20}$"))throw new FormatException();
                isolated.Add(id);
            }
        }catch{isolateAll=true;}
        var block=Btn("标记身份冲突",921,136,151,ink);
        block.Click+=(o,e)=>{
            var x=Selected();
            if(x==null||x.person==""){note.Text="请先选一条能识别出玩家编号的消息。";return;}
            if(Isolated(x.person)){note.Text="此编号已隔离。请在微信里用不同的可见名称区分账号，新显示组合会重新建档。";return;}
            if(MessageBox.Show(this,"该群里这个昵称和头像可能属于多人。标记后新发言只逐句判断，不读写个人记忆，不合并消息。原档案保留。不修改微信资料。确定标记？","隔离疑似重名账号",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
            lock(sync){
                isolated.Add(x.person);
                try{File.WriteAllLines(path,isolated);}
                catch{note.Text="隔离仅本次生效，配置未能保存。";return;}
            }
            note.Text="已隔离。新的发言只逐句判断，不会带入同名档案。";
        };
    }
    void InitializeMemory(){
        archive=new MemoryBank(Path.Combine(dir,"历史记忆.local"));
        increment18=new MemoryBank(Path.Combine(dir,LocalData.S_MemoryPanel_InitializeMemory_1,LocalData.S_MemoryPanel_InitializeMemory_2,"历史增量.local"));
        memory=new MemoryBank(Path.Combine(dir,"群聊记忆.local"));
        string options=Path.Combine(dir,"记忆选项.local");
        if(File.Exists(options)&&memory.Warning==""){
            try{var flags=File.ReadAllText(options);memory.Enabled=flags.Length==2&&flags[0]=='1';memory.Learning=flags.Length==2&&flags[1]=='1';}
            catch{memory.Enabled=memory.Learning=false;}
        }
        var timer=new Timer{Interval=3600000};timer.Tick+=(o,e)=>memory.Compact(DateTime.UtcNow,false);timer.Start();
        FormClosed+=(o,e)=>timer.Dispose();
        var mem=Btn("记忆与学习",840,14,130,ink);mem.Click+=(o,e)=>OpenMemory();
    }
    void OpenMemory(){
        using(var panel=new Form{Text=LocalData.S_MemoryPanel_OpenMemory_1,ClientSize=new Size(800,580),StartPosition=FormStartPosition.CenterParent,BackColor=BackColor,Font=new Font("Microsoft YaHei UI",15,GraphicsUnit.Pixel),ForeColor=ink,MaximizeBox=false,FormBorderStyle=FormBorderStyle.FixedDialog}){
            bool diary=true;
            var header=new Label{Text="成长与复盘",Font=new Font("Microsoft YaHei UI",22,FontStyle.Bold,GraphicsUnit.Pixel),Left=22,Top=18,Width=273,Height=38};
            var demo=new Button{Text="五天的相处",Left=315,Top=18,Width=138,Height=38,FlatStyle=FlatStyle.Flat,BackColor=teal,ForeColor=Color.White};
            demo.Click+=(o,e)=>{try{ShowDemo53(panel,OpenBook());}catch(Exception ex){MessageBox.Show(panel,Err(ex),"演练未完成");}};
            panel.Controls.Add(demo);
            var switcher=new Button{Text="查看个人记忆",Left=465,Top=18,Width=150,Height=38,FlatStyle=FlatStyle.Flat,BackColor=ink,ForeColor=Color.White};
            panel.Controls.Add(switcher);
            var summary=new Button{Text="查看五类提炼",Left=630,Top=18,Width=145,Height=38,FlatStyle=FlatStyle.Flat,BackColor=teal,ForeColor=Color.White};
            summary.Click+=(o,e)=>{try{System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(File.Exists(Path.Combine(dir,LocalData.S_MemoryPanel_InitializeMemory_1,LocalData.S_MemoryPanel_InitializeMemory_2,"五类提炼.html"))?Path.Combine(dir,LocalData.S_MemoryPanel_InitializeMemory_1,LocalData.S_MemoryPanel_InitializeMemory_2,"五类提炼.html"):Path.Combine(dir,LocalData.S_MemoryPanel_InitializeMemory_1,"五类提炼.html")){UseShellExecute=true});}catch{MessageBox.Show(LocalData.S_MemoryPanel_OpenMemory_2);}};
            panel.Controls.Add(summary);
            var remember=new CheckBox{Left=24,Top=60,Width=268,Height=32,Text="记住职业、进度和玩法偏好",Checked=memory.Enabled};
            var learn=new CheckBox{Left=316,Top=60,Width=300,Height=32,Text="学习游戏叫法、问法和表达",Checked=memory.Learning};
            var intro=new Label{Left=24,Top=103,Width=748,Height=72,Text=LocalData.S_MemoryPanel_OpenMemory_3};
            var list=new TextBox{Left=24,Top=178,Width=750,Height=309,ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical,BackColor=Color.White,ForeColor=ink,BorderStyle=BorderStyle.FixedSingle};
            var hint=new Label{Left=24,Top=508,Width=468,Height=55,Text=busy?"监听中可查看，停止后可调整开关。":"开关立即生效，保存在本机。"};
            var pack=new Button{Left=514,Top=509,Height=40,Width=120,Text="整理记忆",FlatStyle=FlatStyle.Flat,BackColor=teal,ForeColor=Color.White};
            var finish=new Button{Left=650,Top=509,Height=40,Width=124,Text="返回",FlatStyle=FlatStyle.Flat,BackColor=ink,ForeColor=Color.White};
            remember.Enabled=learn.Enabled=!busy&&memory.Warning=="";
            pack.Enabled=memory.Warning=="";
            Action redraw=()=>{try{var b=OpenBook();list.Text=(diary?memory.Report53(DateTime.UtcNow)+"\r\n\r\n":"")+memory.TermStatus51()+"\r\n"+(diary?memory.LifeDiary41(DateTime.UtcNow)+"\r\n\r\n"+memory.Diary(DateTime.UtcNow):Corpus.Describe(b)+memory.Describe(b)+"\r\n"+archive.History(increment18));}catch{list.Text="暂时无法读入世界设定。";}};
            switcher.Click+=(o,e)=>{diary=!diary;switcher.Text=diary?"查看个人记忆":"查看复盘";header.Text=diary?"成长与复盘":"个人记忆与历史档案";redraw();};
            EventHandler apply=(o,e)=>{
                try{File.WriteAllText(Path.Combine(dir,"记忆选项.local"),(remember.Checked?"1":"0")+(learn.Checked?"1":"0"));
                    memory.Enabled=remember.Checked;memory.Learning=learn.Checked;hint.Text="已更新本机选项。";redraw();}
                catch{hint.Text="未能保存选项，请检查目录是否可写。";}
            };
            remember.CheckedChanged+=apply;learn.CheckedChanged+=apply;
            pack.Click+=(o,e)=>{memory.Compact(DateTime.UtcNow,true);redraw();};
            finish.Click+=(o,e)=>panel.Close();
            panel.Controls.AddRange(new Control[]{header,remember,learn,intro,list,hint,pack,finish});redraw();panel.ShowDialog(this);
        }
    }
}
