using System;
using System.Text;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using System.Drawing;


sealed class Demo53 {
    public readonly MemoryBank memory;
    public readonly Book book;
    public readonly string room;
    public DateTime now;
    int serial;
    public Demo53(Book source,MemoryBank store=null,string group=LocalData.S_Demo53_Demo53_1){
        book=source;memory=store??new MemoryBank();room=group;
        now=new DateTime(2026,12,10,4,0,0,DateTimeKind.Utc);
    }
    public Row Say(string actor,string text){
        string id=(++serial).ToString();
        return new Row{role="玩家",listed=true,nick=LocalData.S_Demo53_Say_1,avatar=actor,text=text,key=id,receipt=id,type="ChatTextItemView",arrived=now};
    }
    public Recall53 Read(string actor,string text){return memory.RecallGrowth53(book,room,Say(actor,text),now);}
    public bool Sent(string actor,string text,string line,string move,string gap="",string response=""){
        var r=Say(actor,text);
        var intent=memory.RecallGrowth53(book,room,r,now);
        var a=new Plan("可答",LocalData.S_Demo53_Sent_1){answer=line,person=r.Binding(room),native51=true,move50=move,
            focus53=intent.usedOld?"":intent.subject,axis53=intent.usedOld?"":intent.aspect,gap53=Life53.Gap(gap),
            tone50=move=="joke"?LocalData.S_Demo53_Sent_2:LocalData.S_Demo53_Sent_3,social=move=="joke",exploratory=true};
        now=now.AddSeconds(1);
        if(!memory.Commit41(room,r,a,new Result35(LocalData.S_Demo53_Sent_4,LocalData.S_Demo53_Sent_5),now))return false;
        if(response=="")return true;
        now=now.AddSeconds(4);
        return memory.React53(room,Say(actor,response),now);
    }
    public static string Run(Book book){
        var x=new Demo53(book);
        var lines=new StringBuilder();
        const string rice=LocalData.S_Demo53_Run_1;
        lines.AppendLine(LocalData.S_Demo53_Run_2);
        lines.AppendLine(LocalData.S_Demo53_Run_3+rice+"」");
        lines.AppendLine(LocalData.S_Demo53_Run_4);
        x.Sent(LocalData.S_Demo53_Run_5,rice,LocalData.S_Demo53_Run_6,"joke","",LocalData.S_Demo53_Run_7);
        x.now=x.now.AddMinutes(3);
        lines.AppendLine(LocalData.S_Demo53_Run_8+x.Read(LocalData.S_Demo53_Run_5,rice).Hints());
        x.now=x.now.AddDays(1);
        lines.AppendLine(LocalData.S_Demo53_Run_9);
        x.Sent(LocalData.S_Demo53_Run_5,rice,LocalData.S_Demo53_Run_10,"joke","",LocalData.S_Demo53_Run_11);
        x.now=x.now.AddDays(1);
        lines.AppendLine(LocalData.S_Demo53_Run_12);
        lines.AppendLine(LocalData.S_Demo53_Run_13+x.Read(LocalData.S_Demo53_Run_5,rice).Hints());
        var fresh=x.Read(LocalData.S_Demo53_Run_14,rice).Hints();
        lines.AppendLine(LocalData.S_Demo53_Run_15+(fresh==""?LocalData.S_Demo53_Run_16:fresh));
        x.Sent(LocalData.S_Demo53_Run_5,rice,LocalData.S_Demo53_Run_17,"joke","",LocalData.S_Demo53_Run_18);
        lines.AppendLine(LocalData.S_Demo53_Run_19+x.Read(LocalData.S_Demo53_Run_5,rice).Hints());
        x.now=x.now.AddDays(1);
        lines.AppendLine(LocalData.S_Demo53_Run_20);
        x.Sent(LocalData.S_Demo53_Run_5,LocalData.S_Demo53_Run_21,LocalData.S_Demo53_Run_22,"uncertain",LocalData.S_Demo53_Run_23);
        x.Sent(LocalData.S_Demo53_Run_14,LocalData.S_Demo53_Run_24,LocalData.S_Demo53_Run_25,"uncertain",LocalData.S_Demo53_Run_23);
        x.memory.Study53(x.room,book,x.now);
        x.memory.Study53(x.room,book,x.now);
        x.now=x.now.AddDays(1);
        lines.AppendLine(LocalData.S_Demo53_Run_26);
        foreach(var actor in new[]{LocalData.S_Demo53_Run_5,LocalData.S_Demo53_Run_14}){
            var hint=x.Read(actor,LocalData.S_Demo53_Run_27);
            lines.AppendLine(actor+"    "+hint.question+LocalData.S_Demo53_Run_28+String.Join("、",hint.candidates.Select(i=>book.refs[i])));
        }
        lines.AppendLine(LocalData.S_Demo53_Run_29);
        lines.AppendLine(LocalData.S_Demo53_Run_30);
        lines.AppendLine(LocalData.S_Demo53_Run_31);
        lines.AppendLine(LocalData.S_Demo53_Run_32);
        lines.AppendLine("\r\n"+x.memory.Report53(x.now));
        return lines.ToString();
    }
}
partial class Desk {
    void ShowDemo53(Form parent,Book source){
        using(var f=Dialog52(LocalData.S_Demo53_ShowDemo53_1,782,540)){
            var pane=new TextBox{Location=new Point(18,15),Size=new Size(746,457),Multiline=true,ReadOnly=true,
                BackColor=Color.White,ForeColor=ink,ScrollBars=ScrollBars.Vertical,Text=Demo53.Run(source)};
            var done=new Button{Left=630,Top=482,Width=134,Height=42,Text=LocalData.S_Demo53_ShowDemo53_2,DialogResult=DialogResult.OK};
            var label=new Label{Left=18,Top=490,Width=580,Height=34,Text=LocalData.S_Demo53_ShowDemo53_3};
            f.Controls.AddRange(new Control[]{pane,label,done});f.CancelButton=done;f.ShowDialog(parent);
        }
    }
}
