using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
class TimingCases {
    int n;
    void Check(bool condition,string msg){if(!condition)throw new Exception("2.2 "+msg);n++;}
    Row R(string key,string text,string person="A"){
        return new Row{key=key,type="ChatTextItemView",text=text,role=LocalData.S_TimingCases_R_1,avatar="avatar"+person,nick="nick"+person};
    }
    class Fake:Model{
        public string decision;public List<string> sent=new List<string>();
        public string Ask(string system,object data,CancellationToken ct){
            ct.ThrowIfCancellationRequested();sent.Add(DeepSeek.Json(data));
            if(system==Brain.OpenCheck)return DeepSeek.Json(data).Contains(LocalData.S_TimingCases_Ask_1)?LocalData.S_TimingCases_Ask_2:LocalData.S_TimingCases_Ask_3;
            return system==Voice.Check?"{\"ok\":true}":decision;
        }
    }
    public void Test(Book b){
        DateTime t=new DateTime(2026,12,16);
        var flow=new Timeline("test");int i=0;
        foreach(string part in new[]{LocalData.S_TimingCases_Test_1,LocalData.S_TimingCases_Test_2,LocalData.S_TimingCases_Test_3,LocalData.S_TimingCases_Test_4}){
            flow.Add(R("k"+i,part),t.AddSeconds(i));
            Check(flow.Next(t.AddSeconds(i+1))==null,"wait "+i);i++;
        }
        var turn=flow.Next(t.AddSeconds(8));
        Check(turn.count==4&&turn.row.text==LocalData.S_TimingCases_Test_5&&flow.Pending==0,"group 4");
        Check(Rhythm.Delay(LocalData.S_TimingCases_Test_2)>Rhythm.Delay(LocalData.S_TimingCases_Test_6),"pace");
        flow=new Timeline("roomZ");
        flow.Add(R("1",LocalData.S_TimingCases_Test_7),t);flow.Add(R("2",LocalData.S_TimingCases_Test_8,"B"),t.AddSeconds(1));
        flow.Add(R("3",LocalData.S_TimingCases_Test_9),t.AddSeconds(2));
        turn=flow.Next(t.AddSeconds(5));
        var ctx=flow.Context(turn,t.AddSeconds(5),x=>false);
        Check(ctx.Length==2&&ctx[0].who==LocalData.S_TimingCases_Test_10&&ctx[1].who==LocalData.S_TimingCases_Test_11&&ctx[0].when==LocalData.S_TimingCases_Test_12,"speakers");
        Check(Timeline.Closed(ctx),"resolved");
        Check(!Timeline.Closed(ctx.Take(1).ToArray()),"not solved");
        var model=new Fake{decision=DeepSeek.Json(new {action="answered"})};
        var ai=new Brain(b,model,CancellationToken.None);
        var result=ai.Decide(new Policy(b),"roomZ",turn.row,t,ctx);
        Check(result.kind==LocalData.S_TimingCases_Test_13&&model.sent.Count==0,"closed before api");
        result=ai.Decide(new Policy(b),"roomZ",turn.row,t,ctx.Take(1).ToArray());
        Check(result.kind==LocalData.S_TimingCases_Test_13&&result.reason.Contains(LocalData.S_TimingCases_Test_14)&&model.sent.Count==1,"acknowledge peer");
        Check(!model.sent[0].Contains("roomZ")&&!model.sent[0].Contains("avatar")&&!model.sent[0].Contains("nick"),"no identity");
        Check(model.sent[0].Contains(LocalData.S_TimingCases_Test_15)&&model.sent[0].Contains(LocalData.S_TimingCases_Test_12),"context sent");
        Check(flow.Context(turn,t.AddSeconds(6),x=>x==R("","", "B").Binding("roomZ")).Length==1,"held excluded");
        Check(flow.Context(turn,t.AddSeconds(100),x=>false).Length==0,"expiry");
        Check(!Rhythm.Solved(LocalData.S_TimingCases_Test_16)&&!Rhythm.Solved(LocalData.S_TimingCases_Test_17)&&Rhythm.Solved(LocalData.S_TimingCases_Test_18),"resolution wording");
        flow=new Timeline("A");
        flow.Add(R("a",LocalData.S_TimingCases_Test_7),t);int v=flow.Revision;
        turn=flow.Next(t.AddSeconds(3));flow.Add(R("b",LocalData.S_TimingCases_Test_19,"B"),t.AddSeconds(4));
        Check(flow.Revision>v,"stale draft");
        ctx=flow.Context(turn,t.AddSeconds(6),x=>false);
        model.decision=DeepSeek.Json(new{action="correct",id=b.Find(LocalData.S_TimingCases_Test_20),quote=LocalData.S_TimingCases_Test_21,reply=LocalData.S_TimingCases_Test_22});
        result=ai.Decide(new Policy(b),"A",turn.row,t,ctx);
        Check(result.kind==LocalData.S_TimingCases_Test_23&&result.reason.Contains(LocalData.S_TimingCases_Test_24)&&model.sent.Last().Contains(LocalData.S_TimingCases_Test_25),"verify correction");
        Check(!new Timeline("B").Context(turn,t,x=>false).Any(),"other room");
        foreach(var s in new[]{LocalData.S_TimingCases_Test_26,LocalData.S_TimingCases_Test_27,LocalData.S_TimingCases_Test_28,LocalData.S_TimingCases_Test_29,LocalData.S_TimingCases_Test_30,LocalData.S_TimingCases_Test_31,LocalData.S_TimingCases_Test_32,LocalData.S_TimingCases_Test_33,LocalData.S_TimingCases_Test_34,LocalData.S_TimingCases_Test_35,LocalData.S_TimingCases_Test_36,LocalData.S_TimingCases_Test_37})
            Check(!Rhythm.SafeContext(R("s",s)),"exclude "+s);
        flow=new Timeline("test");
        for(i=0;i<10;i++)flow.Add(R("t"+i,LocalData.S_TimingCases_Test_38+i,i.ToString()),t.AddSeconds(i));
        turn=flow.Next(t.AddSeconds(10));
        Check(flow.Context(turn,t.AddSeconds(12),x=>false).Length<=6,"bound");
        flow=new Timeline("test");flow.Add(R("1",LocalData.S_TimingCases_Test_1),t);flow.Barrier();flow.Add(R("2",LocalData.S_TimingCases_Test_39),t.AddSeconds(1));
        Check(flow.Pending==2,"barrier");
        var link=new LinkState();Check(link.Accept("first"),"initial");
        for(i=0;i<100;i++)if(link.Retry()>6000)throw new Exception("retry");
        Check(link.failures==100&&link.Accept("first")&&!link.Accept("second"),LocalData.S_TimingCases_Test_40);
        link.Ready();Check(link.failures==0,"restored");
        model.decision=DeepSeek.Json(new{action="banter",reply=LocalData.S_TimingCases_Test_41});
        Check(ai.Decide(new Policy(b),"A",R("x",LocalData.S_TimingCases_Test_42),t).reviewOnly,"banter preview only");
        Check(ai.Decide(new Policy(b),"A",R("x",LocalData.S_TimingCases_Ask_1),t).kind!=LocalData.S_TimingCases_Test_23,LocalData.S_TimingCases_Test_43);
        Console.WriteLine(LocalData.S_TimingCases_Test_44+n+" passed.");
    }
}
