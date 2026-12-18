using System;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading;
using System.Collections.Generic;
class MemoryCases {
    int n;void Test(bool pass,string why){if(!pass)throw new Exception("2.4: "+why);n++;}
    class Stub:Model {
        public string next,check="{\"ok\":true}";public List<string> calls=new List<string>();
        public string Ask(string sys,object input,CancellationToken ct){
            calls.Add(DeepSeek.Json(input));return sys==Voice.Check||sys==Voice.AdviceCheck?check:next;
        }
    }
    static Row Message(string text){return new Row{role=LocalData.S_MemoryCases_Message_1,avatar="mock-avatar",nick=LocalData.S_MemoryCases_Message_2,key="fake",text=text,type="ChatTextItemView"};}
    public void Verify(Book book){
        Test(Brain.Numbers(LocalData.S_MemoryCases_Verify_1,LocalData.S_MemoryCases_Verify_2),"spaced unit");
        Test(!Brain.Numbers(LocalData.S_MemoryCases_Verify_3,LocalData.S_MemoryCases_Verify_4),"unit dropped");
        Test(!Brain.Numbers(LocalData.S_MemoryCases_Verify_5,LocalData.S_MemoryCases_Verify_6),"unit hallucinated");
        int total=0;
        foreach(var s in Scenario.Set()){
            var p=s.Run(book,null,CancellationToken.None);
            Console.WriteLine("  "+s.name+" / "+s.Explain(p)+" "+p.answer);
            Test(s.Accept(p),s.name+" "+p.kind+" "+p.reason);total++;
        }
        var t=DateTime.UtcNow;string id=Message("").Binding("test");
        string tmp=Path.Combine(Path.GetTempPath(),LocalData.S_MemoryCases_Verify_7+Guid.NewGuid().ToString("N")+".tmp");
        try{
            var m=new MemoryBank(tmp);
            var quiet=new Plan(LocalData.S_MemoryCases_Verify_8,"mock");
            m.Observe("test",id,LocalData.S_MemoryCases_Verify_9,quiet,book,t,false);
            Test(m.Warning==""&&File.Exists(tmp),"encrypted save "+m.Warning);
            Test(!Encoding.UTF8.GetString(File.ReadAllBytes(tmp)).Contains(LocalData.S_MemoryCases_Verify_10),"cipher");
            m=new MemoryBank(tmp);
            string q=LocalData.S_MemoryCases_Verify_11;
            Test(m.Profile("test",id,q,t).Contains(LocalData.S_MemoryCases_Verify_10)&&m.Profile("test",id,q,t).Contains(LocalData.S_MemoryCases_Verify_12),LocalData.S_MemoryCases_Verify_13);
            Test(MemoryBank.Recall(LocalData.S_MemoryCases_Verify_14,m.Profile("test",id,q,t)).answer.Contains(LocalData.S_MemoryCases_Verify_10),"recall");
            Test(MemoryBank.Recall(LocalData.S_MemoryCases_Verify_15,"").kind==LocalData.S_MemoryCases_Verify_8,"no guessed info");
            Test(MemoryBank.Recall(LocalData.S_MemoryCases_Verify_16,m.Profile("test",id,q,t))==null,LocalData.S_MemoryCases_Verify_17);
            Test(m.Profile("other",id,q,t)=="","room isolation");
            Test(m.Profile("test","another",q,t)=="","player isolation");
            Test(m.Profile("test",id,LocalData.S_MemoryCases_Verify_18,t)=="","unrelated");
            m.Observe("test",id,LocalData.S_MemoryCases_Verify_9,quiet,book,t.AddSeconds(1),false);
            m.Observe("test",id,LocalData.S_MemoryCases_Verify_19,quiet,book,t.AddDays(8),false);
            m.Compact(t.AddDays(10),true);m=new MemoryBank(tmp);
            Test(m.Profile("test",id,q,t.AddDays(450)).Contains(LocalData.S_MemoryCases_Verify_20)&&!m.Profile("test",id,q,t).Contains(LocalData.S_MemoryCases_Verify_10),"latest");
            Test(m.Describe(book).Contains(LocalData.S_MemoryCases_Verify_21),LocalData.S_MemoryCases_Verify_22);
            foreach(var input in new[]{LocalData.S_MemoryCases_Verify_23,LocalData.S_MemoryCases_Verify_24,LocalData.S_MemoryCases_Verify_25,LocalData.S_MemoryCases_Verify_26,LocalData.S_MemoryCases_Verify_27,LocalData.S_MemoryCases_Verify_28}){
                m.Observe("test",id,input,quiet,book,t.AddDays(20),false);
                Test(!m.Profile("test",id,q,t).Contains(LocalData.S_MemoryCases_Verify_29),input);
            }
            m.Observe("test",id,LocalData.S_MemoryCases_Verify_30,new Plan(LocalData.S_MemoryCases_Verify_31,""),book,t.AddDays(21),false);
            Test(m.Profile("test",id,LocalData.S_MemoryCases_Verify_32,t).Contains(LocalData.S_MemoryCases_Verify_33),"open question");
            m.Observe("test",id,LocalData.S_MemoryCases_Verify_34,quiet,book,t.AddDays(22),false);
            Test(m.Profile("test",id,LocalData.S_MemoryCases_Verify_32,t)=="","closed question");
            m.Observe("test","A",LocalData.S_MemoryCases_Verify_35,quiet,book,t,false);
            m.Observe("test","A",LocalData.S_MemoryCases_Verify_35,quiet,book,t,false);
            Test(!m.Profile("test",id,q,t).Contains(LocalData.S_MemoryCases_Verify_36),"single claim");
            m.Observe("test","B",LocalData.S_MemoryCases_Verify_35,quiet,book,t,false);
            Test(m.Profile("test",id,q,t).Contains(LocalData.S_MemoryCases_Verify_36),"aggregate experience");
            Test(!m.Profile("test","B",q,t).Contains(LocalData.S_MemoryCases_Verify_36),"avoid own vote");
            int chips=book.Find(LocalData.S_MemoryCases_Verify_37);
            var verified=new Plan(LocalData.S_MemoryCases_Verify_38,""){id=chips,answer=LocalData.S_MemoryCases_Verify_39};
            string slang=LocalData.S_MemoryCases_Verify_40;
            m.Observe("test","A",slang,verified,book,t,true);
            m.Observe("test","A",slang,verified,book,t,true);
            m.Observe("test","B",slang,verified,book,t,false);
            Test(m.Suggest("test",slang,book)<0,LocalData.S_MemoryCases_Verify_41);
            m.Observe("test","B",slang,verified,book,t,true);
            Test(m.Suggest("test",slang,book)==chips,"learned association");
            Test(m.Suggest("else",slang,book)<0,"local only");
            var saved=book.answers[chips];try{book.answers[chips]=LocalData.S_MemoryCases_Verify_42;Test(m.Suggest("test",slang,book)<0,"revised source");}finally{book.answers[chips]=saved;}
            m.Observe("test","C",slang,new Plan(LocalData.S_MemoryCases_Verify_38,""){id=book.Find(LocalData.S_MemoryCases_Verify_18)},book,t,true);
            Test(m.Suggest("test",slang,book)<0,"conflict");
            var api=new Stub();
            Func<string,Plan> decide=question=>new Brain(book,api,CancellationToken.None,m).Decide(new Policy(book),"test",Message(question),t);
            api.next=DeepSeek.Json(new{action="advice",reply=LocalData.S_MemoryCases_Verify_43});
            Test(decide(q).advice&&api.calls.Count==2,"verified advice");
            Test(api.calls[0].Contains(LocalData.S_MemoryCases_Verify_20)&&!api.calls[0].Contains(id)&&!api.calls[0].Contains(LocalData.S_MemoryCases_Message_2),"profile stripped");
            api.check="{\"ok\":false}";Test(decide(q).kind==LocalData.S_MemoryCases_Verify_44,"bad advice");
            api.check="{\"ok\":true}";api.next=DeepSeek.Json(new{action="advice",reply=LocalData.S_MemoryCases_Verify_45});
            Test(decide(q).kind==LocalData.S_MemoryCases_Verify_44,"fake number");
            api.next=DeepSeek.Json(new{action="advice",reply=LocalData.S_MemoryCases_Verify_46});
            Test(decide(LocalData.S_MemoryCases_Verify_47).kind==LocalData.S_MemoryCases_Verify_44,"no payment advice");
            int sell=book.questions.FindIndex(x=>x.StartsWith(LocalData.S_MemoryCases_Verify_48));
            int venue=book.questions.FindIndex(x=>x.StartsWith(LocalData.S_MemoryCases_Verify_49));
            string sellQ=LocalData.S_MemoryCases_Verify_50;
            api.next=DeepSeek.Json(new{action="answer",id=sell,quote=LocalData.S_MemoryCases_Verify_51,id2=venue,quote2=LocalData.S_MemoryCases_Verify_52,reply=LocalData.S_MemoryCases_Verify_53});
            var outcome=decide(sellQ);
            Test(outcome.kind==LocalData.S_MemoryCases_Verify_38&&outcome.reviewOnly&&outcome.second==venue&&api.calls.Last().Contains("extraSource"),"dual sources");
            api.next=DeepSeek.Json(new{action="answer",id=sell,quote=LocalData.S_MemoryCases_Verify_51,id2=venue,quote2=LocalData.S_MemoryCases_Verify_54,reply=LocalData.S_MemoryCases_Verify_53});
            Test(decide(sellQ).kind==LocalData.S_MemoryCases_Verify_44,"bad secondary");
            int stone=book.questions.FindIndex(x=>x.StartsWith(LocalData.S_MemoryCases_Verify_55));
            api.next=DeepSeek.Json(new{action="supplement",id=stone,quote=LocalData.S_MemoryCases_Verify_4,reply=LocalData.S_MemoryCases_Verify_56});
            Test(Scenario.Set()[1].Run(book,api,CancellationToken.None).reason.Contains(LocalData.S_MemoryCases_Verify_57),"model supplement");
            Test(decide(LocalData.S_MemoryCases_Verify_58).kind==LocalData.S_MemoryCases_Verify_44,"no peer");
            var recipe=Scenario.Set()[1];
            api.next=DeepSeek.Json(new{action="answer",id=stone,quote=LocalData.S_MemoryCases_Verify_4,reply=LocalData.S_MemoryCases_Verify_59});
            var extra=recipe.Run(book,api,CancellationToken.None);
            Test(recipe.Accept(extra)&&!extra.answer.Contains("15")&&api.calls.Last().Contains("supplement"),LocalData.S_MemoryCases_Verify_60);
            recipe.peer=LocalData.S_MemoryCases_Verify_61;
            extra=recipe.Run(book,api,CancellationToken.None);
            Test(extra.reason.Contains(LocalData.S_MemoryCases_Verify_57)&&extra.answer.Contains("15")&&!extra.answer.Contains("100"),"omit known cost");
            recipe.peer=LocalData.S_MemoryCases_Verify_62;
            Test(!recipe.Run(book,api,CancellationToken.None).reason.Contains(LocalData.S_MemoryCases_Verify_57),LocalData.S_MemoryCases_Verify_63);
            recipe.peer=LocalData.S_MemoryCases_Verify_64;
            api.check="{\"ok\":false}";
            Test(recipe.Run(book,api,CancellationToken.None).kind==LocalData.S_MemoryCases_Verify_44,LocalData.S_MemoryCases_Verify_65);
            api.check="{\"ok\":true}";
            var gear=Scenario.Set()[2];
            api.next=DeepSeek.Json(new{action="advice",reply=LocalData.S_MemoryCases_Verify_66});
            var note=gear.Run(book,api,CancellationToken.None);
            Test(note.advice&&note.answer.StartsWith(LocalData.S_MemoryCases_Verify_67)&&api.calls.Last().Contains(LocalData.S_MemoryCases_Verify_68),LocalData.S_MemoryCases_Verify_69);
            api.next=DeepSeek.Json(new{action="advice",reply=LocalData.S_MemoryCases_Verify_70});
            Test(gear.Run(book,api,CancellationToken.None).kind==LocalData.S_MemoryCases_Verify_44,"rank rejected");
            api.next=DeepSeek.Json(new{action="advice",reply=LocalData.S_MemoryCases_Verify_71});
            Test(gear.Run(book,api,CancellationToken.None).kind==LocalData.S_MemoryCases_Verify_44,"promise rejected");
            var hint=Coach.Guide(book,new List<int>{sell,venue},sellQ,"",new ContextLine[0]);
            Test(hint.Contains(LocalData.S_MemoryCases_Verify_51)&&hint.Contains(LocalData.S_MemoryCases_Verify_72),LocalData.S_MemoryCases_Verify_73);
            Test(!Coach.Guide(book,new List<int>{sell},sellQ,"",new ContextLine[0]).Contains("quote2"),LocalData.S_MemoryCases_Verify_74);
            m.Enabled=m.Learning=false;Test(m.Profile("test",id,q,t)=="","disabled");
            File.WriteAllBytes(tmp,new byte[]{1,2,3});m=new MemoryBank(tmp);m.Observe("test",id,LocalData.S_MemoryCases_Verify_75,quiet,book,t,false);
            Test(m.Warning!=""&&File.ReadAllBytes(tmp).Length==3,"bad file preserved");
        }finally{if(File.Exists(tmp))File.Delete(tmp);}
        Console.WriteLine(LocalData.S_MemoryCases_Verify_76+n+" passed, including "+total+" offline scenes.");
    }
}
