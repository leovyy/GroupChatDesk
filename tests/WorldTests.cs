using System;
using System.Text;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using System.Threading;
using System.Text.RegularExpressions;
class WorldTests {
    static int n,seq;
    class Stub:Model{
        public string response,seen;
        public string Ask(string system,object data,CancellationToken token){
            if(system==Voice.Check||system==Voice.AdviceCheck)return "{\"ok\":true}";
            if(system==Brain.OpenCheck)return LocalData.S_WorldTests_Ask_1;
            seen=DeepSeek.Json(data);return response;
        }
    }
    class Meter:Model{
        readonly DeepSeek model=new DeepSeek(KeyStore.Startup());
        public int calls;
        public string Ask(string system,object data,CancellationToken token){
            if(calls>=24)throw new ModelIssue(LocalData.S_WorldTests_Ask_2);
            calls++;
            return model.Ask(system,data,token);
        }
    }
    static void Check(bool ok,string why){n++;if(!ok)throw new Exception("World: "+why);}
    static Row Text(string player,string text){
        return new Row{key=(++seq).ToString(),role=LocalData.S_WorldTests_Text_1,listed=true,nick=player,avatar="mock"+player,text=text,type="ChatTextItemView",receipt=LocalData.S_WorldTests_Text_2};
    }
    static string Gate(Row r,Plan plan){
        var target=new WindowTurn{row=r,first=DateTime.UtcNow,person=r.Binding(LocalData.S_WorldTests_Text_2)};
        return Session35.Block(target,plan,DateTime.UtcNow);
    }
    static void Trial(Book book){
        var meter=new Meter();var b=new Brain(book,meter,CancellationToken.None);var p=new Policy(book);
        Action<string,string,ContextLine[]> turn=(name,q,context)=>{
            var row=Text(name,q);var now=DateTime.UtcNow;
            var d=b.Decide(p,LocalData.S_WorldTests_Text_2,row,now,context);
            string gate=Gate(row,d);
            Console.WriteLine(name+" | "+q+" | "+d.kind+" | "+d.reason+" | "+(gate==""?LocalData.S_WorldTests_Trial_1:LocalData.S_WorldTests_Trial_2+gate)+" | "+d.answer);
            if(d.kind==LocalData.S_WorldTests_Trial_3||d.kind==LocalData.S_WorldTests_Trial_4||gate!=""&&d.kind==LocalData.S_WorldTests_Trial_5)Console.WriteLine(d.audit);
            if(d.reason.Contains(LocalData.S_WorldTests_Trial_6)||d.reason.Contains(LocalData.S_WorldTests_Trial_7)||d.reason.Contains(LocalData.S_WorldTests_Trial_8))throw new ModelIssue(d.reason);
            if(gate==""){b.Accept(d,now);b.Confirm35(row.Binding(LocalData.S_WorldTests_Text_2),d.answer,now);}
        };
        turn(LocalData.S_WorldTests_Trial_9,LocalData.S_WorldTests_Trial_10,null);
        turn(LocalData.S_WorldTests_Trial_11,"6",null);
        turn(LocalData.S_WorldTests_Trial_9,LocalData.S_WorldTests_Trial_12,null);
        turn(LocalData.S_WorldTests_Trial_13,LocalData.S_WorldTests_Trial_14,new[]{new ContextLine{when=LocalData.S_WorldTests_Trial_15,who=LocalData.S_WorldTests_Trial_16,text=LocalData.S_WorldTests_Trial_17}});
        turn(LocalData.S_WorldTests_Trial_18,LocalData.S_WorldTests_Trial_19,null);
        turn(LocalData.S_WorldTests_Trial_20,LocalData.S_WorldTests_Trial_21,null);
        turn(LocalData.S_WorldTests_Trial_22,LocalData.S_WorldTests_Trial_23,null);
        turn(LocalData.S_WorldTests_Trial_24,LocalData.S_WorldTests_Trial_25,null);
        Console.WriteLine(LocalData.S_WorldTests_Trial_26+meter.calls);
    }
    static void Review(Book book){
        var meter=new Meter{calls=13};
        var b=new Brain(book,meter,CancellationToken.None);
        string comparison="";
        Action<string,string,string> revise=(label,q,original)=>{
            var mode=Brain.Coverage40(q)==""?"advice":"assist";
            var recent=label==LocalData.S_WorldTests_Review_1?new[]{LocalData.S_WorldTests_Trial_10}:new string[0];
            var ctx=label==LocalData.S_WorldTests_Trial_13?new[]{new ContextLine{when=LocalData.S_WorldTests_Trial_15,who=LocalData.S_WorldTests_Trial_16,text=LocalData.S_WorldTests_Trial_17}}:new ContextLine[0];
            var t=new {deliveredByMe=label==LocalData.S_WorldTests_Review_1&&comparison!=""?new[]{comparison}:new string[0]};
            Plan plan=b.Revise40(mode,q,original,Brain.Coverage40(q),new List<int>(),recent,ctx,t,ThreadNote.Read(null,Book.Key(q),"",DateTime.UtcNow),"",CancellationToken.None);
            if(plan==null){Console.WriteLine(label+LocalData.S_WorldTests_Review_2);return;}
            var row=Text(label,q);plan.person=row.Binding(LocalData.S_WorldTests_Text_2);
            var gate=Gate(row,plan);
            if(label==LocalData.S_WorldTests_Trial_9&&gate=="")comparison=plan.answer;
            Console.WriteLine(label+" | "+(gate==""?LocalData.S_WorldTests_Trial_1:gate)+" | "+plan.answer);
        };
        revise(LocalData.S_WorldTests_Trial_9,LocalData.S_WorldTests_Trial_10,LocalData.S_WorldTests_Review_3);
        revise(LocalData.S_WorldTests_Review_1,LocalData.S_WorldTests_Trial_12,LocalData.S_WorldTests_Review_4);
        revise(LocalData.S_WorldTests_Trial_13,LocalData.S_WorldTests_Trial_14,LocalData.S_WorldTests_Review_5);
        revise(LocalData.S_WorldTests_Trial_18,LocalData.S_WorldTests_Trial_19,LocalData.S_WorldTests_Review_6);
        const string boss=LocalData.S_WorldTests_Review_7;
        if(FactBoundary.Consistent(book,88,-1,boss,book.answers[88]))
            Console.WriteLine(LocalData.S_WorldTests_Review_8+meter.Ask(Voice.Check,new {question=LocalData.S_WorldTests_Trial_21,source=book.Evidence(88),reply=boss,action="answer"},CancellationToken.None));
        Console.WriteLine(LocalData.S_WorldTests_Review_9+meter.calls);
    }
    static int Main(string[] args){
        Console.OutputEncoding=Encoding.UTF8;
        try{
            var book=new Book(Book.WorldFile){useCorpus=false};
            Check(book.World&&book.baseline&&book.facts.Count==96&&book.facts.Sum(x=>x.Length)==203,"release or data");
            if(args.SequenceEqual(new[]{"--review"})){Review(book);return 0;}
            if(args.SequenceEqual(new[]{"--deepseek"})){Trial(book);return 0;}
            var old=new Book(LocalData.S_WorldTests_Main_1);
            for(int i=0;i<96;i++){
                string body=DeepSeek.Json(book.Evidence(i));
                Check(body.Contains("\"facts\"")&&!body.Contains("\"answer\"")&&!body.Contains("\"question\"")&&!body.Contains(LocalData.S_WorldTests_Main_2),book.Title(i));
                Check(book.legacyHashes[i]==Corpus.Source(old,i),"source "+i);
                Check(book.Find(old.questions[i])==i,"alias "+i);
                foreach(string item in book.facts[i])Check(book.Cites(i,item),"citation");
                Check(Brain.Numbers(book.answers[i],old.questions[i]+old.answers[i])&&Brain.Numbers(old.answers[i],book.answers[i]),"numbers "+i);
            }
            Check(!book.Cites(81,LocalData.S_WorldTests_Main_3),"ring");
            Check(!book.Cites(92,LocalData.S_WorldTests_Main_4),"wrong material");
            Check(!book.Cites(82,LocalData.S_WorldTests_Main_5),"open map");
            var api=new Stub();var brain=new Brain(book,api,CancellationToken.None);var policy=new Policy(book);
            Func<string,string,string,Plan> run=(player,q,answer)=>{
                api.response=answer;
                return brain.Decide(policy,LocalData.S_WorldTests_Text_2,Text(player,q),DateTime.UtcNow);
            };
            var one=run(LocalData.S_WorldTests_Trial_9,"6",DeepSeek.Json(new{action="chat",audience="group",reply=LocalData.S_WorldTests_Main_6}));
            Check(one.kind==LocalData.S_WorldTests_Main_7,"6");
            var q1=LocalData.S_WorldTests_Trial_14;
            string inquiry=LocalData.S_WorldTests_Main_8;
            var two=run(LocalData.S_WorldTests_Trial_11,q1,DeepSeek.Json(new{action="assist",id=-1,quote="",audience="group",reply=inquiry}));
            Check(two.inquiry35&&two.noLearn&&Gate(Text(LocalData.S_WorldTests_Trial_11,q1),two)=="","inquiry "+two.reason+" "+two.answer);
            Check(!Brain.Observation40(q1,LocalData.S_WorldTests_Main_9,Brain.Coverage40(q1)),"claim");
            var three=run(LocalData.S_WorldTests_Trial_13,LocalData.S_WorldTests_Main_10,DeepSeek.Json(new{action="answer",id=9,quote=LocalData.S_WorldTests_Main_11,reply=LocalData.S_WorldTests_Main_12,audience="group"}));
            Check(three.kind==LocalData.S_WorldTests_Trial_5&&three.answer==LocalData.S_WorldTests_Main_12,"model phrasing "+three.reason);
            Check(api.seen.Contains("\"facts\"")&&!api.seen.Contains(LocalData.S_WorldTests_Main_13),"raw question leaked");
            var four=run(LocalData.S_WorldTests_Trial_18,LocalData.S_WorldTests_Trial_10,DeepSeek.Json(new{action="advice",audience="group",reply=LocalData.S_WorldTests_Main_14}));
            Check(four.verifiedOpinion&&Gate(Text(LocalData.S_WorldTests_Trial_18,LocalData.S_WorldTests_Trial_10),four)=="","comparison "+four.reason);
            Check(!Brain.MechanicAdvice40(LocalData.S_WorldTests_Main_15)&&Brain.MechanicAdvice40(LocalData.S_WorldTests_Main_16),"advice vs mechanics");
            Check(Brain.MechanicAdvice40(LocalData.S_WorldTests_Main_17),"no unverified stat");
            Check(FactBoundary.Consistent(book,88,-1,LocalData.S_WorldTests_Main_18,book.answers[88]),"Chinese hour");
            Check(!FactBoundary.Consistent(book,88,-1,LocalData.S_WorldTests_Main_19,book.answers[88]),LocalData.S_WorldTests_Main_20);
            Check(!FactBoundary.Consistent(book,88,-1,LocalData.S_WorldTests_Main_21,book.answers[88]),"wrong unit");
            Check(!FactBoundary.Consistent(book,95,-1,LocalData.S_WorldTests_Main_22,book.answers[95]),"boss exception");
            Check(!FactBoundary.Consistent(book,9,-1,LocalData.S_WorldTests_Main_23,book.answers[9]),"multibox");
            var unknown=run(LocalData.S_WorldTests_Trial_20,q1,DeepSeek.Json(new{action="answer",id=87,quote=LocalData.S_WorldTests_Main_24,reply=LocalData.S_WorldTests_Main_25,audience="group"}));
            Check(unknown.kind!=LocalData.S_WorldTests_Trial_5,LocalData.S_WorldTests_Main_26);
            var before=Text(LocalData.S_WorldTests_Trial_11,q1);
            Check(brain.Delivered35(before.Binding(LocalData.S_WorldTests_Text_2),DateTime.UtcNow).Length==0,LocalData.S_WorldTests_Main_27);
            brain.Confirm35(before.Binding(LocalData.S_WorldTests_Text_2),inquiry,DateTime.UtcNow);
            Check(brain.Delivered35(before.Binding(LocalData.S_WorldTests_Text_2),DateTime.UtcNow).Single()==inquiry,"confirmed only");
            Check(brain.Delivered35(before.Binding(LocalData.S_WorldTests_Main_28),DateTime.UtcNow).Length==0&&brain.Delivered35(Text(LocalData.S_WorldTests_Trial_9,q1).Binding(LocalData.S_WorldTests_Text_2),DateTime.UtcNow).Length==0,"identity boundary");
            var mock=run(LocalData.S_WorldTests_Trial_22,LocalData.S_WorldTests_Trial_19,DeepSeek.Json(new {action="assist",audience="group",id=-1,reply=LocalData.S_WorldTests_Main_29}));
            Check(mock.inquiry35&&mock.noLearn,"poison as symptom");
            var other=run(LocalData.S_WorldTests_Trial_24,LocalData.S_WorldTests_Trial_19,DeepSeek.Json(new {action="assist",audience="peer",id=-1,reply=LocalData.S_WorldTests_Main_29}));
            Check(other.kind==LocalData.S_WorldTests_Main_7,"do not hijack");
            Check(!Brain.Observation40(LocalData.S_WorldTests_Main_30,LocalData.S_WorldTests_Main_31,LocalData.S_WorldTests_Main_32),"non-game context");
            Console.WriteLine("World checks: "+n);return 0;
        }catch(Exception ex){Console.WriteLine(ex.Message);return 1;}
    }
}
