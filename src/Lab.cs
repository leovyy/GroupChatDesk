using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

partial class Lab:Form {
    TextBox secret,input,transcript;
    ComboBox speaker;
    Button play,clear,save,previewNow,scene,story;
    Timeline[] rooms;
    MemoryBank sandbox;
    static Scenario[] FishSamples(){return new[]{
        new Scenario{name=LocalData.S_Lab_FishSamples_1,question=LocalData.S_Lab_FishSamples_2,expected="回答"},
        new Scenario{name=LocalData.S_Lab_FishSamples_3,question=LocalData.S_Lab_FishSamples_4,expected="回答"},
        new Scenario{name=LocalData.S_Lab_FishSamples_5,question=LocalData.S_Lab_FishSamples_6,expected="回答"},
        new Scenario{name=LocalData.S_Lab_FishSamples_7,question=LocalData.S_Lab_FishSamples_8,expected="回答"},
        new Scenario{name=LocalData.S_Lab_FishSamples_9,question=LocalData.S_Lab_FishSamples_10,expected="回答"},
        new Scenario{name=LocalData.S_Lab_FishSamples_11,question=LocalData.S_Lab_FishSamples_12,expected="转人工"}
    };}
    async void Scenes(bool explore=false,bool fish=false){
        if(busy)return;
        if(fish&&online.Checked&&MessageBox.Show(LocalData.S_Lab_Scenes_1,LocalData.S_Lab_Scenes_2,MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
        if(explore&&(!online.Checked||MessageBox.Show(LocalData.S_Lab_Scenes_3,LocalData.S_Lab_Scenes_4,MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes))return;
        try{
            Model api=online.Checked?new DeepSeek(secret.Text):null;
            busy=true;secret.Enabled=online.Enabled=speaker.Enabled=play.Enabled=clear.Enabled=previewNow.Enabled=save.Enabled=story.Enabled=scene.Enabled=false;
            int n=explore?OpenSamples().Length:online.Checked||fish?6:Scenario.Set().Length;
            status.Text=LocalData.S_Lab_Scenes_5+n+LocalData.S_Lab_Scenes_6;
            if(fish)transcript.Text=api==null?LocalData.S_Lab_Scenes_7:LocalData.S_Lab_Scenes_8;
            else transcript.AppendText("\r\n—— "+(api==null?"本地":"DeepSeek")+LocalData.S_Lab_Scenes_9);
            int matches=0,k=0;
            foreach(var sample in (fish?FishSamples():explore?OpenSamples():Scenario.Set())){
                if(k>=n)break;k++;
                var plan=await Task.Run(()=>sample.Run(book,api,cancel.Token));
                if(IsDisposed||cancel.IsCancellationRequested)return;
                bool ok=sample.Accept(plan);if(ok)matches++;
                if(fish){
                    transcript.AppendText(LocalData.S_Lab_Scenes_10+sample.question+LocalData.S_Lab_Scenes_11+(plan.kind=="可答"?plan.answer:plan.kind=="转人工"?LocalData.S_Lab_Scenes_12:"〔"+plan.kind+" · "+plan.reason+"〕")+"\r\n");
                    continue;
                }
                transcript.AppendText("\r\n"+k+"  "+sample.name+" · "+(ok?LocalData.S_Lab_Scenes_13:LocalData.S_Lab_Scenes_14)+LocalData.S_Lab_Scenes_15+sample.expected+
                    (sample.prior==""?"":LocalData.S_Lab_Scenes_16+sample.prior)+"\r\n甲  "+sample.question.Replace("|"," / ")+
                    (sample.peer==""?"":"\r\n乙  "+sample.peer)+(sample.follow==""?"":"\r\n甲  "+sample.follow)+
                    LocalData.S_Lab_Scenes_17+sample.Explain(plan)+"    "+plan.answer+"\r\n"+plan.reason+plan.audit+"\r\n");
            }
            if(fish){transcript.SelectionStart=0;transcript.ScrollToCaret();status.Text=api==null?LocalData.S_Lab_Scenes_18:LocalData.S_Lab_Scenes_19;return;}
            status.Text=LocalData.S_Lab_Scenes_20+matches+" / "+n+LocalData.S_Lab_Scenes_21;
        }catch(ModelIssue e){status.Text=e.Message;}
        catch{if(!IsDisposed)status.Text=LocalData.S_Lab_Scenes_22;}
        finally{busy=false;if(!IsDisposed)secret.Enabled=online.Enabled=speaker.Enabled=play.Enabled=clear.Enabled=previewNow.Enabled=save.Enabled=story.Enabled=scene.Enabled=true;}
    }
    static Scenario[] OpenSamples(){return new[]{
        new Scenario{name=LocalData.S_Lab_OpenSamples_1,question=LocalData.S_Lab_OpenSamples_2,expected="回答",expectText=LocalData.S_Lab_OpenSamples_3},
        new Scenario{name=LocalData.S_Lab_OpenSamples_4,question=LocalData.S_Lab_OpenSamples_5,expected="回答"},
        new Scenario{name=LocalData.S_Lab_OpenSamples_6,prior=LocalData.S_Lab_OpenSamples_7,question=LocalData.S_Lab_OpenSamples_8,expected="回答"},
        new Scenario{name=LocalData.S_Lab_OpenSamples_9,question=LocalData.S_Lab_OpenSamples_10,expected=LocalData.S_Lab_OpenSamples_11},
        new Scenario{name=LocalData.S_Lab_OpenSamples_12,question=LocalData.S_Lab_OpenSamples_13,expected=LocalData.S_Lab_OpenSamples_11,expectText=LocalData.S_Lab_OpenSamples_14},
        new Scenario{name=LocalData.S_Lab_OpenSamples_15,question=LocalData.S_Lab_OpenSamples_16,expected="回答",expectText=LocalData.S_Lab_OpenSamples_17},
        new Scenario{name=LocalData.S_Lab_OpenSamples_18,question=LocalData.S_Lab_OpenSamples_19,expected=LocalData.S_Lab_OpenSamples_11,expectText=LocalData.S_Lab_OpenSamples_20},
        new Scenario{name=LocalData.S_Lab_OpenSamples_21,question=LocalData.S_Lab_OpenSamples_22,peer=LocalData.S_Lab_OpenSamples_23,expected="旁听"},
        new Scenario{name=LocalData.S_Lab_OpenSamples_24,question=LocalData.S_Lab_OpenSamples_25,expected=LocalData.S_Lab_OpenSamples_26,expectText=LocalData.S_Lab_OpenSamples_27}
    };}
    async void Visual(){
        if(busy)return;
        if(!online.Checked){status.Text=LocalData.S_Lab_Visual_1;return;}
        try{
            var api=new DeepSeek(secret.Text);
            string[] files;
            using(var f=new OpenFileDialog{Title=LocalData.S_Lab_Visual_2,Filter=LocalData.S_Lab_Visual_3,Multiselect=true,RestoreDirectory=true}){
                if(f.ShowDialog(this)!=DialogResult.OK)return;
                files=f.FileNames;
            }
            if(files.Length>2){status.Text=LocalData.S_Lab_Visual_4;return;}
            string question=input.Text.Trim();
            if(question=="")question=LocalData.S_Lab_Visual_5;
            if(Brain.Sensitive(question)||Brain.Manual(question)||Brain.Untrusted(question)){status.Text=LocalData.S_Lab_Visual_6;return;}
            if(MessageBox.Show(this,LocalData.S_Lab_Visual_7+String.Join("\r\n",Array.ConvertAll(files,x=>Path.GetFileName(x)))+"\r\n"+question,LocalData.S_Lab_Visual_8,MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
            busy=true;secret.Enabled=online.Enabled=speaker.Enabled=play.Enabled=clear.Enabled=previewNow.Enabled=save.Enabled=story.Enabled=scene.Enabled=input.Enabled=false;
            string seen="";
            transcript.AppendText(LocalData.S_Lab_Visual_9);
            foreach(var file in files){
                status.Text=LocalData.S_Lab_Visual_10+Path.GetFileName(file)+"…";
                var m=await Task.Run(()=>SceneImage.Load(file,cancel.Token));
                if(IsDisposed||cancel.IsCancellationRequested)return;
                status.Text=LocalData.S_Lab_Visual_11+m.kind+" · "+m.frames.Length+LocalData.S_Lab_Visual_12;
                if(m.audio!="")transcript.AppendText(LocalData.S_Lab_Visual_13+m.audio+"\r\n");
                string result=await Task.Run(()=>m.Read(api,cancel.Token));
                if(IsDisposed||cancel.IsCancellationRequested)return;
                transcript.AppendText(String.Join("  ",m.time)+"\r\n"+(result==""?LocalData.S_Lab_Visual_14:result)+"\r\n");
                if(result!="")seen+=result+"\n";
            }
            if(seen!=""&&question!=""){
                status.Text=LocalData.S_Lab_Visual_15;
                var row=new Row{role="玩家",type="ChatTextItemView",nick="甲",avatar="sample",key="1",text=question,visual=seen};
                var plan=await Task.Run(()=>new Brain(book,api,cancel.Token).Decide(new Policy(book),"试图",row,DateTime.UtcNow));
                if(IsDisposed||cancel.IsCancellationRequested)return;
                transcript.AppendText(question+LocalData.S_Lab_Scenes_11+plan.answer+"\r\n"+plan.kind+" · "+plan.reason+plan.audit+"\r\n");
            }
            status.Text=LocalData.S_Lab_Visual_16;
        }catch(Exception e){if(!IsDisposed)status.Text=e is ModelIssue||e is InvalidDataException?e.Message:LocalData.S_Lab_Visual_17;}
        finally{busy=false;if(!IsDisposed)secret.Enabled=online.Enabled=speaker.Enabled=play.Enabled=clear.Enabled=previewNow.Enabled=save.Enabled=story.Enabled=scene.Enabled=input.Enabled=true;}
    }
    async void Story(){
        if(busy)return;
        if(online.Checked&&MessageBox.Show(LocalData.S_Lab_Story_1,LocalData.S_Lab_Story_2,MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
        try{
            Model api=online.Checked?new DeepSeek(secret.Text):null;
            busy=true;secret.Enabled=online.Enabled=speaker.Enabled=play.Enabled=clear.Enabled=previewNow.Enabled=save.Enabled=story.Enabled=scene.Enabled=false;
            transcript.AppendText("\r\n—— "+(api==null?"本地":"DeepSeek")+LocalData.S_Lab_Story_3);
            var demo=new SampleChat(book,api,cancel.Token);
            int n=0;
            var samples=new[]{LocalData.S_Lab_Story_4,LocalData.S_Lab_Story_5,LocalData.S_Lab_Story_6,LocalData.S_Lab_Story_7,LocalData.S_Lab_Story_8,LocalData.S_Lab_Story_9,LocalData.S_Lab_Story_10,LocalData.S_Lab_Story_11,LocalData.S_Lab_Story_12,LocalData.S_Lab_Story_13};
            foreach(var item in samples){
                var pair=item.Split('|');
                status.Text="对话 "+(++n)+" / "+samples.Length+LocalData.S_Lab_Story_14;
                Plan p=await Task.Run(()=>demo.Say(pair[0],pair[1]));
                if(IsDisposed||cancel.IsCancellationRequested)return;
                transcript.AppendText("\r\n"+pair[0]+"    "+pair[1]+LocalData.S_Lab_Scenes_11+(p.answer==""?"〔"+p.kind+"〕":p.answer)+"\r\n"+p.reason+(p.trace==""?"":" · "+p.trace)+"\r\n");
            }
            status.Text=LocalData.S_Lab_Story_15;
            var check=await Task.Run(()=>new Scenario{question=LocalData.S_Lab_OpenSamples_22,peer=LocalData.S_Lab_OpenSamples_23,expected="旁听"}.Run(book,api,cancel.Token));
            if(IsDisposed||cancel.IsCancellationRequested)return;
            transcript.AppendText(LocalData.S_Lab_Story_16+check.kind+"  "+check.reason+"  "+check.answer+"\r\n");
            status.Text=LocalData.S_Lab_Story_17;
        }catch(ModelIssue e){status.Text=e.Message;}
        catch{if(!IsDisposed)status.Text=LocalData.S_Lab_Story_18;}
        finally{busy=false;if(!IsDisposed)secret.Enabled=online.Enabled=speaker.Enabled=play.Enabled=clear.Enabled=previewNow.Enabled=save.Enabled=story.Enabled=scene.Enabled=true;}
    }
    CheckBox online;
    Label status;
    Book book;
    Brain brain;
    Policy rule;
    int number;
    bool busy;
    CancellationTokenSource cancel=new CancellationTokenSource();
    public string Token;
    public bool PreviewAfter;
    Color ink=Color.FromArgb(26,53,63),teal=Color.FromArgb(16,106,94);
    T Add<T>(T c,int x,int y,int w,int h,string text) where T:Control{
        c.SetBounds(x,y,w,h);c.Text=text;Controls.Add(c);return c;
    }
    Button ActionButton(string name,int x,int y,int w,Color color){
        var btn=Add(new Button{FlatStyle=FlatStyle.Flat,ForeColor=Color.White,BackColor=color},x,y,w,38,name);
        btn.FlatAppearance.BorderSize=0;return btn;
    }
    void Reset(){
        rule=new Policy(book);brain=null;sandbox=new MemoryBank();rooms=new[]{new Timeline("a"),new Timeline("b")};
        transcript.Text=LocalData.S_Lab_Reset_1;
        status.Text=online.Checked?"联网试聊  ·  仅发送试聊或演练内容及相关问答，按 API 用量计费。":"本地演练  ·  不联网，只演示部分话题，不能代表模型的实际效果。";
    }
    async void Play(){
        if(busy||String.IsNullOrWhiteSpace(input.Text))return;
        try {
            if(brain==null)brain=new Brain(book,online.Checked?new DeepSeek(secret.Text):null,cancel.Token,sandbox);
            busy=true;secret.Enabled=online.Enabled=speaker.Enabled=play.Enabled=clear.Enabled=previewNow.Enabled=save.Enabled=story.Enabled=scene.Enabled=false;
            var j=speaker.SelectedIndex;
            var row=new Row{key=(++number).ToString(),text=input.Text.Trim(),nick=j==1?"乙":"甲",avatar=j==1?"two":"one",role="玩家",type="ChatTextItemView"};
            string room=j==2?"b":"a";
            transcript.AppendText("\r\n"+speaker.Text+"    "+(Brain.Sensitive(row.text)?"（含敏感内容，已隐藏）":row.text)+"\r\n");
            input.Clear();status.Text=online.Checked?"DeepSeek 正在判断…":"正在演练…";
            var now=DateTime.UtcNow;
            var chat=rooms[j==2?1:0];chat.Add(row,now);
            var turn=chat.Next(now.AddSeconds(9));
            var context=chat.Context(turn,now,x=>rule.held.Contains(x)||rule.conflict.Contains(x));
            var plan=await Task.Run(()=>brain.Decide(rule,room,row,now,context));
            if(IsDisposed||cancel.IsCancellationRequested)return;
            sandbox.Observe(room,row.Binding(room),row.text,plan,book,now,online.Checked);
            brain.Accept(plan,DateTime.UtcNow);
            if(online.Checked&&plan.kind=="可答")brain.Echo43(plan,DateTime.UtcNow);
            if(plan.kind=="可答"){transcript.AppendText(LocalData.S_Lab_Play_1+plan.answer+"\r\n");}
            transcript.AppendText("〔"+(plan.kind=="可答"?"拟回复":plan.kind)+" · "+plan.reason+(plan.trace==""?"":" · "+plan.trace)+(plan.id>=0?" / "+book.questions[plan.id]:"")+"〕"+plan.audit+"\r\n");
            status.Text=online.Checked?"联网试聊  ·  不连接微信，API 按量计费":"本地演练  ·  不代表 DeepSeek 输出";
        }catch(ModelIssue ex){status.Text=ex.Message;}
        catch{if(!IsDisposed)status.Text="试聊未完成，请重开试聊。";}
        finally{
            busy=false;
            if(!IsDisposed){secret.Enabled=online.Enabled=speaker.Enabled=play.Enabled=clear.Enabled=previewNow.Enabled=save.Enabled=story.Enabled=scene.Enabled=true;input.Focus();}
        }
    }
    public Lab(Book b,string original,bool isolated=false){
        book=b;Token=original;
        Text=LocalData.S_Lab_Lab_1;StartPosition=FormStartPosition.CenterParent;
        FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;MinimizeBox=false;
        AutoScaleMode=AutoScaleMode.None;ClientSize=new Size(842,660);
        Font=new Font("Microsoft YaHei UI",16,GraphicsUnit.Pixel);ForeColor=ink;BackColor=Color.FromArgb(241,246,245);
        Add(new Label{Font=new Font(Font.FontFamily,22,FontStyle.Bold,GraphicsUnit.Pixel)},24,18,263,36,"试聊 / 不连接微信");
        var mock=ActionButton("模拟复核",301,10,150,teal);
        mock.Click+=(o,e)=>Matrix33(true);
        var integration=ActionButton("3.3 声画联调",468,10,174,teal);
        integration.Click+=(o,e)=>Matrix33();
        var mediaTest=ActionButton("读图 / 视频",653,10,164,teal);
#if !DESK_PROFILE
        mock.Visible=integration.Visible=mediaTest.Visible=false;
#endif
        mediaTest.Click+=(o,e)=>Visual();
        Add(new Label(),24,64,200,28,"DeepSeek API Key");
        secret=Add(new TextBox{UseSystemPasswordChar=true,MaxLength=240},209,61,431,36,original);
        save=ActionButton("应用并返回",653,56,164,teal);
        var remember=Add(new CheckBox(),24,101,225,32,"记住密钥（本机加密）");
        remember.Checked=KeyStore.User.Exists||Array.IndexOf(Environment.GetCommandLineArgs(),"--remember")>=0;
        var hint=Add(new Label(),249,105,391,30,"应用后由当前 Windows 用户加密保存，可跨版本读取。");
        var forget=ActionButton("清除本机密钥",653,99,164,ink);forget.Height=33;
        forget.Enabled=KeyStore.User.Exists;
        remember.CheckedChanged+=(o,e)=>hint.Text=remember.Checked?"应用后由当前 Windows 用户加密保存，可跨版本读取。":"只用于本次运行，应用时移除本机保存的密钥。";
        if(!remember.Checked)hint.Text="只用于本次运行，勾选后应用可加密保存。";
        if(isolated){remember.Visible=forget.Visible=false;hint.Text="独立试聊仅在本次运行中使用密钥。";}
        forget.Click+=(o,e)=>{
            if(busy)return;
            if(MessageBox.Show(this,LocalData.S_Lab_Lab_2,"清除本机密钥",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
            try{KeyStore.User.Forget();KeyStore.Unavailable=false;secret.Clear();Token="";DialogResult=DialogResult.OK;}
            catch{status.Text="清除失败，请检查文件权限。";}
        };
        Action<bool> apply=preview=>{
            if(busy)return;
            var value=secret.Text.Trim();
            try{
                if(preview||value!=""||remember.Checked)new DeepSeek(value);
                if(remember.Checked)KeyStore.User.Save(value);
                else if(KeyStore.User.Exists){
                    if(MessageBox.Show(this,LocalData.S_Lab_Lab_3,"仅本次使用",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
                    KeyStore.User.Forget();
                }
                KeyStore.Unavailable=false;Token=value;PreviewAfter=preview;DialogResult=DialogResult.OK;
            }catch(ModelIssue e){status.Text=e.Message;}
            catch{status.Text="加密保存失败，请检查本机权限或取消勾选。";}
        };
        online=Add(new CheckBox(),24,140,190,32,"用 DeepSeek 试聊");
        status=Add(new Label{ForeColor=teal},218,145,603,35,"");
        transcript=Add(new TextBox{ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical,BackColor=Color.White,ForeColor=ink,BorderStyle=BorderStyle.FixedSingle},24,186,793,345,"");
        speaker=Add(new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList},24,554,166,36,"");
        speaker.Items.AddRange(new object[]{"群一 · 玩家甲","群一 · 玩家乙","群二 · 玩家甲"});speaker.SelectedIndex=0;
        input=Add(new TextBox{MaxLength=200},202,554,491,36,"");
        play=ActionButton("试一句",705,549,112,teal);
        clear=ActionButton("清空对话",705,602,112,ink);
        scene=ActionButton("群聊演练",24,602,153,ink);
        scene.Click+=(o,e)=>Scenes();
        story=ActionButton("多人联调",188,602,132,ink);
        story.Click+=(o,e)=>Story();
        var flex=ActionButton("3.3 综合测试",330,602,154,ink);
        flex.Click+=(o,e)=>{if(busy)return;if(!online.Checked){status.Text="请勾选用 DeepSeek 试聊，按量计费。";return;}Scenes(true);};
        previewNow=ActionButton("应用并开启群预览",497,602,196,teal);
        previewNow.Click+=(o,e)=>apply(true);
        AcceptButton=play;
        online.CheckedChanged+=(o,e)=>Reset();secret.TextChanged+=(o,e)=>{if(online.Checked)Reset();};
        clear.Click+=(o,e)=>Reset();play.Click+=(o,e)=>Play();
        save.Click+=(o,e)=>apply(false);
#if DESK_PROFILE
        if(isolated){
            Text=LocalData.S_Lab_Lab_4;
            previewNow.Visible=false;save.Visible=false;
            var fish=ActionButton(LocalData.S_Lab_Scenes_2,497,602,196,teal);
            fish.Click+=(o,e)=>Scenes(false,true);
        }
        else{
            Text=LocalData.S_Lab_Lab_5;
            var fish=ActionButton(LocalData.S_Lab_Scenes_2,653,135,164,teal);
            status.Width=420;
            fish.Click+=(o,e)=>{if(!busy)Scenes(false,true);};
        }
#else
        Text="GroupChatDesk / 本地试聊";
        scene.Visible=story.Visible=flex.Visible=false;
        if(isolated){previewNow.Visible=false;save.Visible=false;}
#endif
        FormClosing+=(o,e)=>{cancel.Cancel();};
        Reset();Shown+=(o,e)=>{if(isolated){Scenes(false,true);return;}if(original=="")secret.Focus();else input.Focus();};
    }
}
