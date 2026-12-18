using System;
using System.Threading;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Linq;
using System.IO;
using System.Text;

class Tests53 {
    static int count;
    static Book b;
    static void Check(bool ok,string why){if(!ok)throw new Exception(why);count++;}
    const string A=LocalData.S_Tests53_A_1,B=LocalData.S_Tests53_B_1,rice=LocalData.S_Tests53_rice_1,q=LocalData.S_Tests53_q_1,later=LocalData.S_Tests53_later_1;
    sealed class Script:Model {
        public Queue<string> queue=new Queue<string>();
        public List<string> packets=new List<string>();
        public void Choose(string action,string line,string move,string gap="",string cite="",string evidence=""){
            queue.Enqueue(DeepSeek.Json(new {action,reply=line,move,tone=LocalData.S_Tests53_Choose_1,target="me",timing="join",gap,@ref=cite,quote=evidence}));
        }
        public string Ask(string guide,object packet,CancellationToken ct){
            Check(guide.Contains("experience")&&!guide.Contains("verdict"),LocalData.S_Tests53_Ask_1);
            packets.Add(DeepSeek.Json(packet));return queue.Dequeue();
        }
    }
    static void Multi(string path){
        var m=new MemoryBank(path);
        var x=new Demo53(b,m);
        Check(x.Sent(A,q,LocalData.S_Tests53_Multi_1,"uncertain",LocalData.S_Tests53_Multi_2),"first");
        Check(x.Sent(B,LocalData.S_Tests53_Multi_3,LocalData.S_Tests53_Multi_4,"uncertain",LocalData.S_Tests53_Multi_2),"second");
        Check(m.Study53(x.room,b,x.now)&&m.Study53(x.room,b,x.now),"read book");
        Check(!m.Study53(x.room,b,x.now),"do not spin");
        m.Compact(x.now,true);
        Check(m.Warning==""&&File.Exists(path),"persist");
        string bytes=Encoding.UTF8.GetString(File.ReadAllBytes(path));
        Check(!bytes.Contains(LocalData.S_Tests53_Multi_5)&&!bytes.Contains(LocalData.S_Tests53_Multi_6),"protected");
        m=new MemoryBank(path);
        Check(m.Warning=="","reload "+m.Warning);
        x=new Demo53(b,m);x.now=x.now.AddDays(1);
        var a=x.Read(A,later);var z=x.Read(B,later);
        foreach(string ask in new[]{LocalData.S_Tests53_Multi_7,LocalData.S_Tests53_Multi_8,LocalData.S_Tests53_Multi_9,LocalData.S_Tests53_Multi_10}){
            var h=x.Read(B,ask);Check(h.usedOld&&h.subject==LocalData.S_Tests53_Multi_11&&h.candidates.Length>0,"new owner "+ask);
        }
        foreach(string ask in new[]{LocalData.S_Tests53_Multi_12,LocalData.S_Tests53_Multi_13,LocalData.S_Tests53_Multi_14,LocalData.S_Tests53_Multi_15,LocalData.S_Tests53_Multi_16})
            Check(!x.Read(A,ask).usedOld,"new topic "+ask);
        string support=b.answers[b.refs.IndexOf(LocalData.S_Tests53_Multi_17)];
        Check(FactBoundary.Consistent(b,9,-1,LocalData.S_Tests53_Multi_18,support),"different account");
        Check(!FactBoundary.Consistent(b,9,-1,LocalData.S_Tests53_Multi_19,support),LocalData.S_Tests53_Multi_20);
        Check(a.usedOld&&a.subject==LocalData.S_Tests53_Multi_5&&a.candidates.Length>0,"actor A "+a.Hints());
        Check(z.usedOld&&z.subject==LocalData.S_Tests53_Multi_11&&z.candidates.Length>0,"actor B "+z.Hints());
        Check(a.candidates.Any(i=>b.refs[i]==LocalData.S_Tests53_Multi_21)&&z.candidates.Any(i=>b.refs[i]==LocalData.S_Tests53_Multi_22)&&a.candidates.Any(i=>b.sections[i].StartsWith("15 ")),"item plus monster");
        Check(a.candidates.All(i=>b.Usable43(i)&&b.answers[i].Contains(LocalData.S_Tests53_Multi_5)),"evidence");
        Check(x.Read(LocalData.S_Tests53_Multi_23,later).Hints()=="","other actor");
        var y=new Demo53(b,m,LocalData.S_Tests53_Multi_24);y.now=x.now;
        Check(y.Read(A,later).Hints()=="","cross group");
        var probe=x.Say(A,later);probe.isolated=true;
        Check(m.RecallGrowth53(b,x.room,probe,x.now).Hints()=="","isolated");
        probe.isolated=false;probe.listed=false;
        Check(m.RecallGrowth53(b,x.room,probe,x.now).Hints()=="","unlisted");
        Check(!x.Read(A,LocalData.S_Tests53_Multi_25).usedOld,"proxy");
        Check(!x.Read(A,LocalData.S_Tests53_Multi_3).usedOld,LocalData.S_Tests53_Multi_26);
        Check(!x.Read(A,LocalData.S_Tests53_Multi_27).usedOld,"changed intent");
        Check(!m.RecallGrowth53(b,x.room,x.Say(A,later),x.now,false).usedOld,"interleaving");
        int i0=a.candidates[0];string body=b.answers[i0];
        try{b.answers[i0]+=LocalData.S_Tests53_Multi_28;Check(x.Read(A,later).candidates.Length==0,LocalData.S_Tests53_Multi_29);}
        finally{b.answers[i0]=body;}
        m.Learning=false;Check(x.Read(A,later).Hints()==""&&!m.Study53(x.room,b,x.now),"disable learning");m.Learning=true;
        m.Enabled=false;Check(x.Read(A,later).Hints()==""&&!x.Sent(A,q,LocalData.S_Tests53_Multi_30,"uncertain",LocalData.S_Tests53_Multi_2),"disable memory");m.Enabled=true;
        Check(x.Sent(A,LocalData.S_Tests53_Multi_3,LocalData.S_Tests53_Multi_30,"uncertain",LocalData.S_Tests53_Multi_2),"ambiguous setup");
        var uncertain=x.Read(A,later);Check(!uncertain.usedOld&&uncertain.candidates.Length==0&&uncertain.question.Contains(LocalData.S_Tests53_Multi_31),"ambiguous past");
        x.now=x.now.AddDays(365);
        Check(!x.Read(B,later).usedOld,LocalData.S_Tests53_Multi_32);
        Check(x.Read(B,LocalData.S_Tests53_Multi_3).candidates.Length>0,"explicit long term");
    }
    static void Relations(){
        var d=new Demo53(b);
        Check(d.Sent(A,rice,LocalData.S_Tests53_Relations_1,"joke","",LocalData.S_Tests53_Relations_2),"joke first");
        Check(d.Read(A,rice).mood.Contains(LocalData.S_Tests53_Relations_3),"afterglow");
        for(int i=0;i<8;i++)Check(d.Sent(A,rice,LocalData.S_Tests53_Relations_4,"joke","",LocalData.S_Tests53_Relations_2),"same night");
        Check(!d.Read(A,rice).relation.Contains(LocalData.S_Tests53_Relations_5),LocalData.S_Tests53_Relations_6);
        d.now=d.now.AddDays(1);
        Check(d.Sent(A,rice,LocalData.S_Tests53_Relations_4,"joke","",LocalData.S_Tests53_Relations_7),"day two");
        Check(d.Read(A,rice).relation.Contains(LocalData.S_Tests53_Relations_5),"bond");
        Check(d.Read(B,rice).Hints()=="","separate");
        Check(!d.Read(A,LocalData.S_Tests53_Relations_8).relation.Contains(LocalData.S_Tests53_Relations_5),"mood wins");
        Check(d.Sent(A,rice,LocalData.S_Tests53_Relations_9,"joke","",LocalData.S_Tests53_Relations_10),"negative");
        Check(d.Read(A,rice).mood.Contains(LocalData.S_Tests53_Relations_11),"cool");
        d.now=d.now.AddMinutes(55);
        Check(d.Read(A,rice).mood=="","decay");
        Check(!d.memory.React53(d.room,d.Say(A,LocalData.S_Tests53_Relations_2),d.now),"late");
        var x=new Demo53(b);
        Check(x.Sent(A,q,LocalData.S_Tests53_Relations_12,"uncertain",LocalData.S_Tests53_Multi_2,LocalData.S_Tests53_Relations_13),"confused");
        Check(x.Read(A,q).strategy.Contains(LocalData.S_Tests53_Relations_14),"switch method");
        Check(x.Sent(A,q,LocalData.S_Tests53_Relations_15,"solve","",LocalData.S_Tests53_Relations_16),"stuck");
        Check(x.Read(A,q).strategy.Contains(LocalData.S_Tests53_Relations_17),"diagnostic");
        Check(x.Sent(A,q,LocalData.S_Tests53_Relations_18,"ask","",LocalData.S_Tests53_Relations_19),"correction");
        Check(x.Read(A,q).strategy.Contains(LocalData.S_Tests53_Relations_20),"correct");
        Check(x.Sent(A,q,LocalData.S_Tests53_Relations_21,"ask","",LocalData.S_Tests53_Relations_22),"resolution");
        Check(x.Read(A,q).question==""&&!x.memory.Study53(x.room,b,x.now),"resolved");
        Check(!x.memory.React53(x.room,x.Say(A,LocalData.S_Tests53_Relations_13),x.now.AddSeconds(5)),"double charge");
        foreach(var s in new[]{LocalData.S_Tests53_Relations_23,LocalData.S_Tests53_Relations_24,LocalData.S_Tests53_Relations_25,LocalData.S_Tests53_Relations_26,LocalData.S_Tests53_Relations_27,LocalData.S_Tests53_Relations_28,LocalData.S_Tests53_Relations_29})
            Check(Life53.Reaction(s,"joke")=="","ambiguous reaction "+s);
        Check(!x.Sent(A,LocalData.S_Tests53_Relations_30,LocalData.S_Tests53_Relations_31,"solve"),"injection");
        Check(Life53.Gap(LocalData.S_Tests53_Relations_32)=="","no freeform tag");
    }
    static void Order(){
        var d=new Demo53(b);var link=new ReplyLink53();
        var r=d.Say(A,q);var p=r.Binding(d.room);var self=new Row{role=LocalData.S_Tests53_Order_1,key="abc"};
        link.Sent(p,self,d.now);
        Check(!link.Next(r,p,d.now),"unobserved");
        link.Sent(p,self,d.now);Check(!link.Next(self,"",d.now),"own");Check(link.Next(r,p,d.now),"adjacent");Check(!link.Next(r,p,d.now),"single");
        link.Sent(p,self,d.now);link.Next(self,"",d.now);var z=d.Say(B,LocalData.S_Tests53_Relations_2);
        Check(!link.Next(z,z.Binding(d.room),d.now)&&!link.Next(r,p,d.now),"interrupted");
        link.Sent(p,self,d.now);link.Next(self,"",d.now);Check(!link.Next(r,p,d.now.AddMinutes(3)),"expiry");
        var owed=new Owed53();owed.Note(d.room,r,LocalData.S_Tests53_Order_2,LocalData.S_Tests53_Order_3,d.now);
        var n=d.Say(A,LocalData.S_Tests53_Order_4);
        Check(owed.For(d.room,n,d.now)==q,"nudge");
        Check(owed.For(d.room,d.Say(B,n.text),d.now)==""&&owed.For("x",n,d.now)=="","nudge isolation");
        Check(owed.For(d.room,d.Say(A,LocalData.S_Tests53_Order_5),d.now)=="","no proactive send");
        Check(owed.For(d.room,n,d.now.AddSeconds(76))=="","nudge expiry");
        owed.Note(d.room,r,LocalData.S_Tests53_Order_2,LocalData.S_Tests53_Order_6,d.now);
        Check(owed.For(d.room,n,d.now)=="","peer answered");
    }
    static void Integration(){
        var x=new Demo53(b);var m=x.memory;var model=new Script();
        var brain=new Brain(b,model,CancellationToken.None,m);var policy=new Policy(b);
        var r=x.Say(A,q);
        model.Choose("lookup",LocalData.S_Tests53_Integration_1,"ask");
        model.Choose("help",LocalData.S_Tests53_Integration_2,"uncertain",LocalData.S_Tests53_Multi_2);
        var plan=brain.Decide(policy,x.room,r,x.now);
        Check(plan.kind==LocalData.S_Tests53_Integration_3&&plan.focus53==LocalData.S_Tests53_Multi_5&&plan.gap53==LocalData.S_Tests53_Multi_2&&model.packets.Count==2,"agent loop "+plan.reason+" "+plan.focus53);
        Check(!m.Commit41(x.room,r,plan,new Result35(LocalData.S_Tests53_Integration_4,""),x.now)&&x.Read(A,later).Hints()=="","preview");
        Check(m.Commit41(x.room,r,plan,new Result35(LocalData.S_Tests53_Integration_5,""),x.now),"confirmed");
        Check(!m.Commit41(x.room,r,plan,new Result35(LocalData.S_Tests53_Integration_5,""),x.now.AddSeconds(1)),"double echo");
        Check(m.Study53(x.room,b,x.now.AddSeconds(2)),"study");
        x.now=x.now.AddDays(2);
        brain=new Brain(b,model,CancellationToken.None,m);policy=new Policy(b);
        model.Choose("help",LocalData.S_Tests53_Integration_6,"ask");
        var z=brain.Decide(policy,x.room,x.Say(A,later),x.now);
        Check(z.kind==LocalData.S_Tests53_Integration_3&&model.packets.Count==3,"handoff");
        var json=model.packets.Last();
        var parsed=new JavaScriptSerializer().Deserialize<Dictionary<string,object>>(json);
        Check(parsed["experience"].ToString().Contains(LocalData.S_Tests53_Multi_5)&&DeepSeek.Json(parsed["knowledge"]).Contains(LocalData.S_Tests53_Multi_5),"actual next packet");
        Check(!json.Contains(LocalData.S_Tests53_Multi_6)&&!json.Contains(x.room)&&!json.Contains(r.Binding(x.room)),"redacted");
        model.Choose("listen","","care");
        brain.Decide(policy,x.room,x.Say(B,later),x.now);
        parsed=new JavaScriptSerializer().Deserialize<Dictionary<string,object>>(model.packets.Last());
        Check(parsed["experience"].ToString()=="","other speaker packet");
        Check(model.packets.Count==4,"no extra model calls");
        model.Choose("fact",LocalData.S_Tests53_Integration_7,"solve","",LocalData.S_Tests53_Multi_21,LocalData.S_Tests53_Integration_8);
        var current=x.Say(A,LocalData.S_Tests53_Integration_9);
        var answer=brain.Decide(policy,x.room,current,x.now.AddSeconds(12));
        Check(answer.kind==LocalData.S_Tests53_Integration_3&&answer.id==b.refs.IndexOf(LocalData.S_Tests53_Multi_21)&&answer.axis53==LocalData.S_Tests53_Multi_2,LocalData.S_Tests53_Integration_10+answer.reason+" "+answer.axis53);
        Check(m.Commit41(x.room,current,answer,new Result35(LocalData.S_Tests53_Integration_5,LocalData.S_Tests53_Integration_11),x.now.AddSeconds(13)),"commit fact");
        x.now=x.now.AddDays(1);Check(!x.Read(A,later).usedOld,LocalData.S_Tests53_Integration_12);
    }
    static void Habit(){
        var d=new Demo53(b);
        for(int k=0;k<6;k++){
            if(k%2==0)d.now=d.now.AddDays(1);
            Check(d.Sent(LocalData.S_Tests53_Habit_1+(k%3),rice,LocalData.S_Tests53_Habit_2,"joke","",LocalData.S_Tests53_Relations_2),"echo");
        }
        var n=d.Read(LocalData.S_Tests53_Habit_3,rice);
        Check(n.relation==""&&n.habit.Contains(LocalData.S_Tests53_Habit_4),LocalData.S_Tests53_Habit_5);
        var other=new Demo53(b,d.memory,LocalData.S_Tests53_Habit_6);other.now=d.now;
        Check(other.Read(A,rice).Hints()=="","no style leakage");
        d.now=d.now.AddDays(29);
        Check(d.Read(LocalData.S_Tests53_Habit_3,rice).habit=="","habit fades");
        var one=new Demo53(b);
        for(int k=0;k<6;k++){
            one.now=one.now.AddDays(1);one.Sent(A,rice,LocalData.S_Tests53_Habit_7,"joke","",LocalData.S_Tests53_Relations_2);
        }
        Check(one.Read(B,rice).Hints()=="",LocalData.S_Tests53_Habit_8);
        var recent=one.Read(A,rice);
        Check(recent.relation.Contains(LocalData.S_Tests53_Relations_5),"multiple days");
        one.Sent(A,rice,LocalData.S_Tests53_Habit_9,"joke","",LocalData.S_Tests53_Habit_10);
        var guide=one.Read(A,rice);
        var accent=new Accent{life=one.memory.SenseFor41(one.room,one.Say(A,rice),one.now),playful=true};
        MemoryBank.Align53(guide,accent);
        Check(!accent.playful&&accent.life!=null&&!accent.life.Guide().Contains(LocalData.S_Tests53_Habit_11)&&guide.calm,LocalData.S_Tests53_Habit_12);
        one.now=one.now.AddDays(90);
        one.Sent(A,rice,LocalData.S_Tests53_Habit_13,"joke","",LocalData.S_Tests53_Relations_2);
        Check(!one.Read(A,rice).relation.Contains(LocalData.S_Tests53_Relations_5),LocalData.S_Tests53_Habit_14);
        var m=new Script();
        var brain=new Brain(b,m,CancellationToken.None,one.memory);
        var rule=new Policy(b);
        m.Choose("talk",LocalData.S_Tests53_Habit_15,"care");
        one.Sent(A,rice,LocalData.S_Tests53_Habit_16,"joke","",LocalData.S_Tests53_Habit_10);
        var t=brain.Decide(rule,one.room,one.Say(A,rice),one.now);
        Check(t.kind==LocalData.S_Tests53_Integration_3&&m.packets.Last().Contains(LocalData.S_Tests53_Relations_11)&&!m.packets.Last().Contains(LocalData.S_Tests53_Habit_11),LocalData.S_Tests53_Habit_17);
        var retry=new Script();
        retry.queue.Enqueue("{");
        retry.queue.Enqueue(LocalData.S_Tests53_Habit_18);
        retry.Choose("help",LocalData.S_Tests53_Habit_19,"ask");
        var recovered=new Brain(b,retry,CancellationToken.None,one.memory).Decide(rule,one.room,one.Say(B,LocalData.S_Tests53_Habit_20),one.now);
        Check(retry.packets.Count==3&&recovered.kind==LocalData.S_Tests53_Integration_3&&recovered.answer==LocalData.S_Tests53_Habit_19,"format recovery "+recovered.reason);
        var warm=new Script();
        warm.Choose("talk",LocalData.S_Tests53_Habit_21,"joke");
        warm.Choose("talk",LocalData.S_Tests53_Habit_22,"joke");
        var joke=new Brain(b,warm,CancellationToken.None,one.memory).Decide(rule,one.room,one.Say(B,rice),one.now);
        Check(warm.packets.Count==2&&joke.kind==LocalData.S_Tests53_Integration_3&&joke.answer.Contains(LocalData.S_Tests53_Habit_23),"kind joke retry "+joke.reason);
        var miss=new Owed53();
        var z=one.Say(A,q);
        miss.Note(one.room,z,LocalData.S_Tests53_Order_2,LocalData.S_Tests53_Order_3,one.now);
        var poke=one.Say(A,LocalData.S_Tests53_Order_4);
        poke.owed53=miss.For(one.room,poke,one.now);
        m.Choose("help",LocalData.S_Tests53_Habit_24,"uncertain",LocalData.S_Tests53_Multi_2);
        var nudge=brain.Decide(rule,one.room,poke,one.now);
        Check(nudge.kind==LocalData.S_Tests53_Integration_3&&m.packets.Last().Contains(LocalData.S_Tests53_Habit_25),"reconsider miss");
    }
    static void Months(){
        var store=new MemoryBank();
        var x=new Demo53(b,store,LocalData.S_Tests53_Months_1);var y=new Demo53(b,store,LocalData.S_Tests53_Months_2);
        int n=0;
        for(int day=0;day<90;day++){
            for(int p=0;p<10;p++){
                string person="P"+p;
                Check(x.Sent(person,q,LocalData.S_Tests53_Months_3,"uncertain",LocalData.S_Tests53_Multi_2),"soak room A");
                Check(y.Sent(person,LocalData.S_Tests53_Multi_3,LocalData.S_Tests53_Months_4,"uncertain",LocalData.S_Tests53_Multi_2),"soak room B");
                n+=2;
            }
            if(day%7==0)store.Compact(x.now,true);
            x.now=x.now.AddDays(1);y.now=y.now.AddDays(1);
            for(int p=0;p<10;p++){
                string person="P"+p;
                Check(x.Read(person,later).subject==LocalData.S_Tests53_Multi_5&&y.Read(person,later).subject==LocalData.S_Tests53_Multi_11,"cross day mix");
            }
        }
        Check(store.Report53(x.now).Contains(LocalData.S_Tests53_Months_5)&&store.Report53(x.now).Contains(LocalData.S_Tests53_Months_6),"lossless counters");
        Console.WriteLine(LocalData.S_Tests53_Months_7+n+LocalData.S_Tests53_Months_8);
    }
    static int Main(){
        var path=Path.Combine(Path.GetTempPath(),LocalData.S_Tests53_Main_1+Guid.NewGuid().ToString("N")+".local");
        try{
            b=new Book(LocalData.S_Tests53_Main_2).Attach50();Check(b.baseline&&b.terms53.Count>200,"world vocabulary");
            Console.WriteLine("Subjects indexed "+b.terms53.Count);
            Check(b.answers[b.refs.IndexOf(LocalData.S_Tests53_Multi_21)].Contains(LocalData.S_Tests53_Main_3)&&b.answers[b.refs.IndexOf(LocalData.S_Tests53_Multi_22)].Contains(LocalData.S_Tests53_Main_4),LocalData.S_Tests53_Main_5);
            Console.WriteLine(Demo53.Run(b));
            Multi(path);Relations();Order();Integration();Habit();Months();
            Console.WriteLine("PASS "+count+LocalData.S_Tests53_Main_6);
            return 0;
        }catch(Exception ex){Console.WriteLine("FAIL "+ex);return 1;}
        finally{if(File.Exists(path))File.Delete(path);}
    }
}
