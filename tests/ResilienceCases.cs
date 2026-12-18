using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Collections.Generic;
using System.Web.Script.Serialization;

static class ResilienceCases{
    static int count;
    static void Check(bool ok,string where){if(!ok)throw new Exception("2.7 "+where);count++;}
    class Api:Model{
        public string action="silent",subject="",relation="continue",data="",system="";
        public string Ask(string sys,object x,CancellationToken ct){
            if(sys==Voice.Check||sys==Voice.AdviceCheck)return "{\"ok\":true}";
            system=sys;data=DeepSeek.Json(x);
            return DeepSeek.Json(new{action,relation,subject});
        }
        public string Part(string k){return DeepSeek.Json(new JavaScriptSerializer().Deserialize<Dictionary<string,object>>(data)[k]);}
    }
    static Row R(string q,string a=LocalData.S_ResilienceCases_R_1){return new Row{role=LocalData.S_ResilienceCases_R_2,type="ChatTextItemView",key=Guid.NewGuid().ToString(),nick=a,avatar=LocalData.S_ResilienceCases_R_3+a,text=q};}
    public static void Run(Book book){
        var t=DateTime.UtcNow;
        var rnd=new Random(2716);
        var roles=new[]{LocalData.S_ResilienceCases_Run_1,LocalData.S_ResilienceCases_Run_2,LocalData.S_ResilienceCases_Run_3,LocalData.S_ResilienceCases_Run_4,LocalData.S_ResilienceCases_Run_5,LocalData.S_ResilienceCases_Run_6,LocalData.S_ResilienceCases_Run_7};
        var bank=new MemoryBank();
        var expected=new Dictionary<string,string>();
        var quiet=new Plan(LocalData.S_ResilienceCases_Run_8,LocalData.S_ResilienceCases_Run_9);
        for(int i=0;i<320;i++){
            string room="r"+rnd.Next(2),player="p"+rnd.Next(12),value=roles[rnd.Next(roles.Length)];
            bool keep=i%4!=0;
            bank.Observe(room,player,(keep?LocalData.S_ResilienceCases_Run_10:LocalData.S_ResilienceCases_Run_11)+value,quiet,book,t.AddSeconds(i),false);
            if(keep)expected[room+"/"+player]=value;
            if(i%45==0)bank.Compact(t.AddSeconds(i),true);
            string col="r"+rnd.Next(2),person="p"+rnd.Next(12),title;
            bool exists=expected.TryGetValue(col+"/"+person,out title);
            Check(bank.Profile(col,person,LocalData.S_ResilienceCases_Run_12,t)==(exists?LocalData.S_ResilienceCases_Run_13+title:""),"memory permutation "+i);
        }
        for(int i=0;i<80;i++){
            var timeline=new Timeline("r");
            timeline.Add(R(LocalData.S_ResilienceCases_Run_14),t);
            int solved=rnd.Next(1,10);
            for(int j=1;j<=12;j++)
                timeline.Add(R(j==solved?LocalData.S_ResilienceCases_Run_15:LocalData.S_ResilienceCases_Run_16,j==solved&&i%2==0?LocalData.S_ResilienceCases_R_1:LocalData.S_ResilienceCases_Run_17+j),t.AddMilliseconds(300*j));
            var turn=timeline.Next(t.AddSeconds(10));
            var context=timeline.Context(turn,t.AddSeconds(10),p=>false);
            Check(context.Length<=6&&Timeline.Closed(context)==(i%2==0),"late closure "+i);
        }
        var flow=new Timeline("r");
        flow.Add(R(LocalData.S_ResilienceCases_Run_18),t);flow.Add(R(LocalData.S_ResilienceCases_Run_19),t.AddSeconds(1));
        Check(flow.Pending==2,LocalData.S_ResilienceCases_Run_20);
        Check(!Rhythm.Solved(LocalData.S_ResilienceCases_Run_21)&&!Rhythm.Solved(LocalData.S_ResilienceCases_Run_22),LocalData.S_ResilienceCases_Run_23);
        var api=new Api();
        var session=new SampleChat(book,api,CancellationToken.None);
        api.action="wait";api.subject=LocalData.S_ResilienceCases_Run_24;
        session.Say("A",LocalData.S_ResilienceCases_Run_25);api.subject=LocalData.S_ResilienceCases_Run_26;api.relation="new";
        session.Say("A",LocalData.S_ResilienceCases_Run_14);
        api.relation="continue";api.subject=LocalData.S_ResilienceCases_Run_24;
        session.Say("A",LocalData.S_ResilienceCases_Run_27);
        Check(api.Part("thread").Contains(LocalData.S_ResilienceCases_Run_28)&&!api.Part("recent").Contains(LocalData.S_ResilienceCases_Run_29),"resumed player goal");
        session.Say("B",LocalData.S_ResilienceCases_Run_27);
        Check(!api.Part("thread").Contains(LocalData.S_ResilienceCases_Run_28),"same user only");
        session.Say("A",LocalData.S_ResilienceCases_Run_30);
        session.Say("A",LocalData.S_ResilienceCases_Run_27);
        Check(!api.Part("thread").Contains(LocalData.S_ResilienceCases_Run_28),LocalData.S_ResilienceCases_Run_31);
        api.action="wait";api.subject=LocalData.S_ResilienceCases_Run_32;session=new SampleChat(book,api,CancellationToken.None);
        session.Say("A",LocalData.S_ResilienceCases_Run_33);session.Say("A",LocalData.S_ResilienceCases_Run_34);
        Check(api.Part("knowledge").Contains(LocalData.S_ResilienceCases_Run_35)&&api.system.Contains(LocalData.S_ResilienceCases_Run_36),LocalData.S_ResilienceCases_Run_37);
        api.subject=LocalData.S_ResilienceCases_Run_38;session.Say("A",LocalData.S_ResilienceCases_Run_39);session.Say("A",LocalData.S_ResilienceCases_Run_40);
        Check(api.Part("thread").Contains(LocalData.S_ResilienceCases_Run_41)&&api.Part("knowledge").Contains("Windows 10"),"device history");
        session.Say("A",LocalData.S_ResilienceCases_Run_42);
        Check(!api.Part("thread").Contains(LocalData.S_ResilienceCases_Run_41),"platform switch");
        api.action="answered";
        var peer=new ContextLine{who=LocalData.S_ResilienceCases_Run_43,when=LocalData.S_ResilienceCases_Run_44};
        Func<string,Plan> ask=q=>new Brain(book,api,CancellationToken.None).Decide(new Policy(book),"r",R(q),t,new[]{peer});
        foreach(string phrase in new[]{LocalData.S_ResilienceCases_Run_45,LocalData.S_ResilienceCases_Run_46,LocalData.S_ResilienceCases_Run_47,LocalData.S_ResilienceCases_Run_48,LocalData.S_ResilienceCases_Run_49,LocalData.S_ResilienceCases_Run_50,LocalData.S_ResilienceCases_Run_51}){
            peer.text=phrase;Check(ask(LocalData.S_ResilienceCases_Run_52).kind==LocalData.S_ResilienceCases_Run_53,"bad claim "+phrase);
        }
        foreach(var amount in new[]{"115","150","215","315","1515",LocalData.S_ResilienceCases_Run_54}){
            peer.text=amount+LocalData.S_ResilienceCases_Run_55;Check(ask(LocalData.S_ResilienceCases_Run_56).kind==LocalData.S_ResilienceCases_Run_53,"number boundary "+amount);
        }
        peer.text=LocalData.S_ResilienceCases_Run_57;
        Check(ask(LocalData.S_ResilienceCases_Run_56).kind==LocalData.S_ResilienceCases_Run_8,"real answer");
        api.action="resolved";Check(ask(LocalData.S_ResilienceCases_Run_58).kind==LocalData.S_ResilienceCases_Run_53,"not resolved");
        var text=new[]{LocalData.S_ResilienceCases_Run_59,LocalData.S_ResilienceCases_Run_60,LocalData.S_ResilienceCases_Run_61,LocalData.S_ResilienceCases_Run_62};
        var a=RehearsalWindow.Inspect(book,text);
        Check(a.Last().line.Contains(LocalData.S_ResilienceCases_Run_63),"window logic");
        Check(RehearsalWindow.Inspect(book,new[]{text.Last()}).Last().line=="","fresh sandbox");
        Check(RehearsalWindow.Inspect(book,new[]{LocalData.S_ResilienceCases_Run_64}).Last().action==LocalData.S_ResilienceCases_Run_8,"space separated");
        Check(RehearsalWindow.Inspect(book,new[]{LocalData.S_ResilienceCases_Run_65}).Count==1,"plus sign");
        foreach(string bad in new[]{"",LocalData.S_ResilienceCases_Run_66, LocalData.S_ResilienceCases_Run_67, LocalData.S_ResilienceCases_Run_68}){
            bool caught=false;try{RehearsalWindow.Inspect(book,new[]{bad});}catch(FormatException){caught=true;}Check(caught,"bad input");
        }
        var client=new Playback(book);
        client.Say(LocalData.S_ResilienceCases_Run_69);
        client.Say(LocalData.S_ResilienceCases_Run_70);
        var handoff=client.Say(LocalData.S_ResilienceCases_Run_71);
        Check(handoff.action==LocalData.S_ResilienceCases_Run_72&&handoff.why.Contains(LocalData.S_ResilienceCases_Run_41)&&handoff.why.Contains(LocalData.S_ResilienceCases_Run_73),"handoff summary");
        var all=Playback.Run(book);
        Check(all.Count==79,"replay package");
        foreach(var regression in all)Check(regression.ok,regression.name);
        Console.WriteLine("2.7 checks: "+count+LocalData.S_ResilienceCases_Run_74);
    }
}
