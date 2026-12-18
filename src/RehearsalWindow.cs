using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;


class RehearsalWindow:Form {
    readonly Book book;
    readonly Color ink=Color.FromArgb(27,54,61),green=Color.FromArgb(14,106,94);
    readonly ComboBox examples=new ComboBox();
    readonly TextBox input=new TextBox();
    readonly RichTextBox output=new RichTextBox();
    readonly Label status=new Label();
    readonly List<string> samples=new List<string>();
    readonly Button start=new Button();
    void Place(Control c,int x,int y,int w,int h,string text){
        c.SetBounds(x,y,w,h);c.Text=text;Controls.Add(c);
    }
    void Line(string s,Color color){
        output.SelectionStart=output.TextLength;output.SelectionLength=0;
        output.SelectionColor=color;output.AppendText(s+Environment.NewLine);
    }
    readonly Button online54=new Button();
    CancellationTokenSource stop54;
    readonly Func<Model> factory54;
    readonly Func<bool> priority54;
    internal void CancelPractice54(){if(stop54!=null)stop54.Cancel();}
    public RehearsalWindow(Book b,Func<Model> backend=null,Func<bool> priority=null){
        factory54=backend;priority54=priority??(()=>false);
        book=b;
        AutoScaleMode=AutoScaleMode.None;Text=LocalData.S_RehearsalWindow_RehearsalWindow_1;
        ClientSize=new Size(980,630);MinimumSize=new Size(930,570);
        StartPosition=FormStartPosition.CenterParent;BackColor=Color.FromArgb(241,246,245);
        Font=new Font("Microsoft YaHei UI",15,GraphicsUnit.Pixel);ForeColor=ink;
        Place(new Label{Font=new Font(Font.FontFamily,24,FontStyle.Bold,GraphicsUnit.Pixel)},24,18,210,40,"并行演练");
        Place(new Label{ForeColor=green},252,29,664,30,"独立模拟记忆   /   无微信收发权限   /   左侧自编对话只在本地回放");
        Place(examples,24,75,379,36,"");examples.DropDownStyle=ComboBoxStyle.DropDownList;
        Place(new Label(),428,78,496,28,"每轮结果    ·    绿色为拟答，灰色为判断依据");
        input.Multiline=true;input.MaxLength=8500;input.ScrollBars=ScrollBars.Vertical;input.BorderStyle=BorderStyle.FixedSingle;
        Place(input,24,122,378,280,"");input.Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left;
        Place(new Label{Anchor=AnchorStyles.Left|AnchorStyles.Bottom},24,410,390,90,
            LocalData.S_RehearsalWindow_RehearsalWindow_2);
        Place(new Label{Anchor=AnchorStyles.Left|AnchorStyles.Bottom,ForeColor=green},24,486,390,61,
            "联网仅跑内置 8 轮，不提交左侧文字。按量计费，最多 12 次请求，实群有消息优先让出。");
        Place(start,24,549,119,48,"本机回放");
        start.Anchor=AnchorStyles.Left|AnchorStyles.Bottom;start.BackColor=green;start.ForeColor=Color.White;start.FlatStyle=FlatStyle.Flat;
        var exit=new Button{Anchor=start.Anchor,FlatStyle=FlatStyle.Flat,ForeColor=ink};Place(exit,325,549,77,48,"返回");
        online54.Anchor=start.Anchor;online54.FlatStyle=FlatStyle.Flat;online54.BackColor=ink;online54.ForeColor=Color.White;
        Place(online54,151,549,165,48,"DeepSeek 内置演练");
        online54.Enabled=factory54!=null;online54.Click+=(s,e)=>Run54();
        FormClosed+=(s,e)=>CancelPractice54();
        output.ReadOnly=true;output.DetectUrls=false;output.BorderStyle=BorderStyle.None;output.BackColor=Color.White;
        output.Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right;
        Place(output,428,122,528,422,"");
        Place(status,428,559,524,55,"");status.Anchor=AnchorStyles.Left|AnchorStyles.Bottom|AnchorStyles.Right;
        Add(LocalData.S_RehearsalWindow_RehearsalWindow_3,LocalData.S_RehearsalWindow_RehearsalWindow_4);
        Add(LocalData.S_RehearsalWindow_RehearsalWindow_5,LocalData.S_RehearsalWindow_RehearsalWindow_6);
        Add(LocalData.S_RehearsalWindow_RehearsalWindow_7,LocalData.S_RehearsalWindow_RehearsalWindow_8);
        Add(LocalData.S_RehearsalWindow_RehearsalWindow_9,LocalData.S_RehearsalWindow_RehearsalWindow_10);
        Add(LocalData.S_RehearsalWindow_RehearsalWindow_11,LocalData.S_RehearsalWindow_RehearsalWindow_12);
        Add(LocalData.S_RehearsalWindow_RehearsalWindow_13,LocalData.S_RehearsalWindow_RehearsalWindow_14);
        Add(LocalData.S_RehearsalWindow_RehearsalWindow_15,LocalData.S_RehearsalWindow_RehearsalWindow_16);
        Add(LocalData.S_RehearsalWindow_RehearsalWindow_17,LocalData.S_RehearsalWindow_RehearsalWindow_18);
        Add(LocalData.S_RehearsalWindow_RehearsalWindow_19,LocalData.S_RehearsalWindow_RehearsalWindow_20);
        string path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"回放场景.txt");
        if(File.Exists(path))foreach(var line in File.ReadAllLines(path,Encoding.UTF8)){
            var f=line.Split('|');if(f.Length==6)Add(f[0]+"   /   "+f[1],f[2].Replace("/","\r\n").Replace(":","："));
        }
        examples.SelectedIndexChanged+=(o,e)=>{if(examples.SelectedIndex>=0){input.Text=samples[examples.SelectedIndex];Run();}};
        start.Click+=(o,e)=>Run();exit.Click+=(o,e)=>Close();
        input.TextChanged+=(o,e)=>status.Text="已编辑，点「重新回放」查看新结果。";
        Shown+=(o,e)=>examples.SelectedIndex=0;
    }
    void Add(string name,string sample){examples.Items.Add(name);samples.Add(sample);}
    internal static List<Playback.Seen> Inspect(Book book,string[] lines){
        string details;return Inspect(book,lines,out details);
    }
    internal static List<Playback.Seen> Inspect(Book book,string[] lines,out string details){
        var clean=lines.Select(s=>s.Trim()).Where(s=>s!="").ToArray();
        if(clean.Length<1||clean.Length>40)throw new FormatException("每次可回放 1 到 40 轮。");
        var session=new Playback(book);
        var result=new List<Playback.Seen>();int day=1;
        foreach(string s in clean){
            if(s=="次日"){session.NextDay();day++;continue;}
            var reply=session.Say(s);
            if(clean.Contains("次日"))reply.prompt="第 "+day+" 天    "+reply.prompt;
            result.Add(reply);
        }
        if(result.Count==0)throw new FormatException("请至少输入一条玩家消息。");
        details=clean.Contains("次日")?session.Reflection():"";return result;
    }
    async void Run54(){
        if(stop54!=null){CancelPractice54();return;}
        if(!start.Enabled||factory54==null)return;
        if(Pilot52.Current.yuan==0){status.Text="本机处于离线模式。";return;}
        if(priority54()){status.Text="真实群正在处理消息，稍后再演练。";return;}
        output.Clear();status.Text="DeepSeek 只使用内置模拟对话。";
        var source=stop54=new CancellationTokenSource();
        start.Enabled=input.Enabled=examples.Enabled=false;
        online54.Text="结束本轮演练";
        try{
            int count=0;
            var session=new Practice54(book,factory54(),priority54,item=>{
                if(!IsDisposed&&IsHandleCreated)BeginInvoke(new Action(()=>{
                    if(IsDisposed||source.IsCancellationRequested)return;
                    Line((++count).ToString("00")+"   "+item.prompt,ink);
                    Line(item.action=="可答"?"拟答    "+item.line:"〔"+item.action+"〕",item.action=="可答"?green:Color.SaddleBrown);
                    Line(item.why,Color.DimGray);Line("",ink);
                    output.ScrollToCaret();
                }));
            },source.Token);
            await Task.Run(()=>session.Run());
            if(!IsDisposed)status.Text=session.turns+" 轮   "+session.replies+" 条拟答   "+session.calls+" 次模型请求  ·  未发送微信消息\r\n"+(session.pause==""?"模拟记忆已隔离。":session.pause);
        }catch(OperationCanceledException){if(!IsDisposed)status.Text="本轮已取消，已提交的模型请求仍可能计费。";}
        catch(ModelIssue ex){if(!IsDisposed)status.Text=ex.Message;}
        catch{if(!IsDisposed)status.Text="内置练习中断，未操作微信。";}
        finally{
            stop54=null;source.Dispose();
            if(!IsDisposed){online54.Text="DeepSeek 内置演练";start.Enabled=examples.Enabled=input.Enabled=true;}
        }
    }
    async void Run(){
        if(!start.Enabled)return;
        online54.Enabled=false;
        output.Clear();status.Text="本机回放中…";
        start.Enabled=input.Enabled=examples.Enabled=false;
        try{
            string[] lines=input.Lines;
            string details="";var list=await Task.Run(()=>Inspect(book,lines,out details));
            if(IsDisposed)return;
            int i=0;
            foreach(var t in list){
                Line((++i).ToString("00")+"    "+System.Text.RegularExpressions.Regex.Replace(t.prompt,@"[+＋](?=\s*[甲乙丙丁][:：])","\r\n         ↳ "),ink);
                Line(t.action=="可答"?LocalData.S_RehearsalWindow_Run_1+t.line:"〔"+t.action+"〕",t.action=="可答"?green:Color.FromArgb(148,88,44));
                Line(t.why+(t.trace==""?"":"  ·  "+t.trace),Color.DimGray);
                if(t.id>=0&&t.id<book.questions.Count)Line("出处    "+book.Title(t.id),Color.SlateGray);
                Line("",ink);
            }
            if(details!=""){Line("—— 模拟复盘 · 只在本窗口显示 ——",green);Line(details,ink);}
            output.SelectionStart=0;output.ScrollToCaret();
            status.Text=list.Count+" 轮     "+list.Count(t=>t.action=="可答")+" 条拟答     "+list.Count(t=>t.action=="转人工")+" 次转人工\r\n本地演练只覆盖部分问法，不能代表联网模型效果。";
        }catch(FormatException e){if(!IsDisposed)status.Text=e.Message;}
        catch{if(!IsDisposed)status.Text="回放中断，请检查输入格式。";}
        finally{if(!IsDisposed){online54.Enabled=factory54!=null;start.Enabled=true;input.Enabled=true;examples.Enabled=true;}}
    }
}
