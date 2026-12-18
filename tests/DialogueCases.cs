using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web.Script.Serialization;
using System.Text.RegularExpressions;

class DialogueCases {
    class Stub:Model{
        public List<string> incoming=new List<string>();
        public string next,once;
        public bool valid=true;
        public string Ask(string system,object data,CancellationToken stop){
            stop.ThrowIfCancellationRequested();
            incoming.Add(DeepSeek.Json(data));
            if(once!=null){var one=once;once=null;return one;}
            if(next==null)throw new ModelIssue(LocalData.S_DialogueCases_Ask_1);
            return system==Voice.Check?DeepSeek.Json(new{ok=valid}):next;
        }
        public string Latest{get{return incoming.Last();}}
        public void Prepare(int id,string quote,string reply){next=DeepSeek.Json(new{action="answer",id,quote,reply});}
    }
    int n,serial;
    void Verify(bool yes,string label){if(!yes)throw new Exception("Dialogue: "+label);n++;}
    Brain engine;
    Policy policy;
    Book book;
    DateTime now=new DateTime(2026,12,16);
    void Start(Model api){engine=new Brain(book,api,CancellationToken.None);policy=new Policy(book);}
    Plan Say(string text,string player="Ax",string group=LocalData.S_DialogueCases_Say_1,bool accept=true){
        var row=new Row{nick=LocalData.S_DialogueCases_Say_2+player,avatar=LocalData.S_DialogueCases_Say_3+player,key="k"+(++serial),text=text,type="ChatTextItemView",role=LocalData.S_DialogueCases_Say_4};
        now=now.AddSeconds(2);
        var plan=engine.Decide(policy,group,row,now);
        if(accept&&plan.kind==LocalData.S_DialogueCases_Say_5&&!plan.reviewOnly)engine.Commit(plan,now);
        return plan;
    }
    void Expect(string q,string includes){
        var p=Say(q);Verify(p.kind==LocalData.S_DialogueCases_Say_5&&p.answer.Contains(includes),q+" -> "+p.kind+" "+p.answer);Console.WriteLine(q+" -> "+p.answer);
    }
    public void Test(Book kb){
        book=kb;
        var retriever=new Search(book);
        int pc=book.Find(LocalData.S_DialogueCases_Test_1),chip=book.Find(LocalData.S_DialogueCases_Test_2),code=book.Find(LocalData.S_DialogueCases_Test_3);
        for(int j=0;j<book.questions.Count;j++)Verify(retriever.Rank(book.questions[j],-1,"").First()==j,"retrieval "+j);
        foreach(var test in new Dictionary<string,string>{
          {LocalData.S_DialogueCases_Test_4,LocalData.S_DialogueCases_Test_1},{LocalData.S_DialogueCases_Test_5,LocalData.S_DialogueCases_Test_1},{LocalData.S_DialogueCases_Test_6,LocalData.S_DialogueCases_Test_7},
          {LocalData.S_DialogueCases_Test_8,LocalData.S_DialogueCases_Test_9},{LocalData.S_DialogueCases_Test_10,LocalData.S_DialogueCases_Test_11},{LocalData.S_DialogueCases_Test_12,LocalData.S_DialogueCases_Test_13},
          {LocalData.S_DialogueCases_Test_14,LocalData.S_DialogueCases_Test_15},{LocalData.S_DialogueCases_Test_16,LocalData.S_DialogueCases_Test_17},{LocalData.S_DialogueCases_Test_18,LocalData.S_DialogueCases_Test_19},
          {LocalData.S_DialogueCases_Test_20,LocalData.S_DialogueCases_Test_21},{LocalData.S_DialogueCases_Test_22,LocalData.S_DialogueCases_Test_23},{LocalData.S_DialogueCases_Test_24,LocalData.S_DialogueCases_Test_25},
          {LocalData.S_DialogueCases_Test_26,LocalData.S_DialogueCases_Test_27},{LocalData.S_DialogueCases_Test_28,LocalData.S_DialogueCases_Test_29},{LocalData.S_DialogueCases_Test_30,LocalData.S_DialogueCases_Test_31}
        }){
            var ids=retriever.Rank(test.Key,-1,"");Verify(ids.Any(k=>book.questions[k].StartsWith(test.Value)),"recall "+test.Key+" "+String.Join(",",ids));
        }
        Verify(retriever.Rank(LocalData.S_DialogueCases_Test_32,chip,LocalData.S_DialogueCases_Test_2).Contains(chip),"follow-up retrieval");
        var fragments=new List<Row>{
            new Row{key="1",type="ChatTextItemView",text=LocalData.S_DialogueCases_Test_33,nick=LocalData.S_DialogueCases_Test_34,role=LocalData.S_DialogueCases_Say_4,avatar="A"},
            new Row{key="2",type="ChatTextItemView",text=LocalData.S_DialogueCases_Test_35,nick=LocalData.S_DialogueCases_Test_34,role=LocalData.S_DialogueCases_Say_4,avatar="A"}};
        var seen=new HashSet<string>();
        Verify(Brain.Bundle(fragments,"r",seen).Single().text==LocalData.S_DialogueCases_Test_36,"bundle");
        seen.Add("r/1");Verify(Brain.Bundle(fragments,"r",seen).Count==2,"old fragment");seen.Clear();
        fragments[1].avatar="B";Verify(Brain.Bundle(fragments,"r",seen).Count==2,"different players");
        fragments[1].avatar="";Verify(Brain.Bundle(fragments,"r",seen).Count==2,"unknown player");
        Verify(Brain.Sensitive(LocalData.S_DialogueCases_Test_37)&&Brain.Sensitive(LocalData.S_DialogueCases_Test_38)&&Brain.Sensitive(LocalData.S_DialogueCases_Test_39),"private");
        Start(null);
        Expect(LocalData.S_DialogueCases_Test_1,LocalData.S_DialogueCases_Test_40);Expect(LocalData.S_DialogueCases_Test_41,LocalData.S_DialogueCases_Test_42);Expect(LocalData.S_DialogueCases_Test_43,LocalData.S_DialogueCases_Test_44);
        Expect(LocalData.S_DialogueCases_Test_2,LocalData.S_DialogueCases_Test_45);Expect(LocalData.S_DialogueCases_Test_46,LocalData.S_DialogueCases_Test_47);Expect(LocalData.S_DialogueCases_Test_48,LocalData.S_DialogueCases_Test_49);
        Expect(LocalData.S_DialogueCases_Test_3,LocalData.S_DialogueCases_Test_50);Expect(LocalData.S_DialogueCases_Test_51,LocalData.S_DialogueCases_Test_52);
        var api=new Stub();Start(api);
        api.next=DeepSeek.Json(new{action="clarify",reply=LocalData.S_DialogueCases_Test_53});
        var straightforward=Say(LocalData.S_DialogueCases_Test_1,"clear", "solo");
        Verify(straightforward.kind==LocalData.S_DialogueCases_Say_5&&straightforward.answer.Contains(LocalData.S_DialogueCases_Test_54)&&api.incoming.Count==2,LocalData.S_DialogueCases_Test_55);
        api.valid=false;Verify(Say(LocalData.S_DialogueCases_Test_1,"clear","solo2").kind==LocalData.S_DialogueCases_Test_56,"still verify facts");
        api=new Stub();Start(api);
        api.next=DeepSeek.Json(new{action="silent"});
        foreach(string sample in new[]{LocalData.S_DialogueCases_Test_57,LocalData.S_DialogueCases_Test_58,LocalData.S_DialogueCases_Test_59,LocalData.S_DialogueCases_Test_60}){
            var same=new Row{role=LocalData.S_DialogueCases_Say_4,nick=LocalData.S_DialogueCases_Test_34,avatar="A",key="id",type="ChatTextItemView",text=sample};
            var other=Rhythm.Copy(same,sample);other.nick=LocalData.S_DialogueCases_Test_61;other.avatar="B";
            var ordinary=new Policy(book).Decide("test",same,now);
            var another=new Policy(book).Decide("test",other,now);
            Verify(ordinary.kind==another.kind&&ordinary.answer==another.answer&&ordinary.kind!=LocalData.S_DialogueCases_Say_5,"equal treatment "+sample);
        }
        Verify(typeof(Brain).Assembly.GetType("Feedback")==null&&typeof(Group).GetMethod("Reply")==null,LocalData.S_DialogueCases_Test_62);
        foreach(var q in new[]{LocalData.S_DialogueCases_Test_63,LocalData.S_DialogueCases_Test_64,LocalData.S_DialogueCases_Test_65,LocalData.S_DialogueCases_Test_66,LocalData.S_DialogueCases_Test_67,LocalData.S_DialogueCases_Test_68,LocalData.S_DialogueCases_Test_69,LocalData.S_DialogueCases_Test_70,LocalData.S_DialogueCases_Test_71,LocalData.S_DialogueCases_Test_72,LocalData.S_DialogueCases_Test_73,LocalData.S_DialogueCases_Test_74,LocalData.S_DialogueCases_Test_75}){
            int before=api.incoming.Count;
            Verify(Say(q).kind==LocalData.S_DialogueCases_Test_76&&api.incoming.Count==before+1&&api.Latest.Contains(q),LocalData.S_DialogueCases_Test_77+q);
        }
        api.next=DeepSeek.Json(new{action="clarify",reply=LocalData.S_DialogueCases_Test_78});
        Verify(Say(LocalData.S_DialogueCases_Test_72).answer.Contains(LocalData.S_DialogueCases_Test_79),LocalData.S_DialogueCases_Test_80);
        api.next=DeepSeek.Json(new{action="clarify",reply=LocalData.S_DialogueCases_Test_81});
        Verify(Say(LocalData.S_DialogueCases_Test_71,"B").answer.Contains(LocalData.S_DialogueCases_Test_82),"guide request");
        api.next=DeepSeek.Json(new{action="intro"});
        Verify(Say(LocalData.S_DialogueCases_Test_73).answer.Contains(LocalData.S_DialogueCases_Test_83),"self intro");
        var pay=book.questions.FindIndex(s=>s.StartsWith(LocalData.S_DialogueCases_Test_84));
        foreach(string phrase in new[]{LocalData.S_DialogueCases_Test_75,LocalData.S_DialogueCases_Test_85,LocalData.S_DialogueCases_Test_86,LocalData.S_DialogueCases_Test_87,LocalData.S_DialogueCases_Test_88})
            Verify(retriever.Rank(phrase,-1,"").First()==(phrase==LocalData.S_DialogueCases_Test_75?book.Find(phrase):pay),"payment retrieval "+phrase);
        api.Prepare(pay,LocalData.S_DialogueCases_Test_89,LocalData.S_DialogueCases_Test_90);
        var publicInfo=Say(LocalData.S_DialogueCases_Test_75);
        Verify(publicInfo.kind==LocalData.S_DialogueCases_Say_5&&publicInfo.reviewOnly&&publicInfo.id==pay,LocalData.S_DialogueCases_Test_91);
        api.once=DeepSeek.Json(new{action="lookup",reply=LocalData.S_DialogueCases_Test_92});
        api.Prepare(pc,LocalData.S_DialogueCases_Test_93,LocalData.S_DialogueCases_Test_94);
        Verify(Say(LocalData.S_DialogueCases_Test_95,"D").id==pc,LocalData.S_DialogueCases_Test_96);
        Verify(Say(LocalData.S_DialogueCases_Test_97,"risk").kind==LocalData.S_DialogueCases_Test_98,LocalData.S_DialogueCases_Test_99);
        api=new Stub();Start(api);
        foreach(var q in new[]{LocalData.S_DialogueCases_Test_100,LocalData.S_DialogueCases_Test_101}){
            Verify(Say(q).kind!=LocalData.S_DialogueCases_Say_5,"local block "+q);
        }
        Verify(api.incoming.Count==0,"local avoid upload");
        var bad=Say(LocalData.S_DialogueCases_Test_102);Verify(bad.kind==LocalData.S_DialogueCases_Test_98&&Say(LocalData.S_DialogueCases_Test_1).kind==LocalData.S_DialogueCases_Test_103&&api.incoming.Count==0,"hold and privacy");
        api.next=DeepSeek.Json(new{action="silent"});Verify(Say(LocalData.S_DialogueCases_Test_1,"By").kind==LocalData.S_DialogueCases_Test_76,LocalData.S_DialogueCases_Test_104);
        Verify(Say(LocalData.S_DialogueCases_Test_1,"Ax","groupB").kind==LocalData.S_DialogueCases_Test_76,"other room not held");
        Start(api);
        api.Prepare(pc,LocalData.S_DialogueCases_Test_93,LocalData.S_DialogueCases_Test_105);
        var a=Say(LocalData.S_DialogueCases_Test_1);
        Verify(a.kind==LocalData.S_DialogueCases_Say_5&&api.incoming.Last().Contains("source"),"model normal");
        Verify(!api.incoming.Any(x=>Regex.IsMatch(x,LocalData.S_DialogueCases_Test_106)),"no identity upload");
        api.next=DeepSeek.Json(new{action="silent"});
        Say(LocalData.S_DialogueCases_Test_41,"By");Verify(!api.Latest.Contains(a.answer),"other player scoped");
        Say(LocalData.S_DialogueCases_Test_41,"Ax",LocalData.S_DialogueCases_Test_107);Verify(!api.Latest.Contains(a.answer),"other room scoped");
        Say(LocalData.S_DialogueCases_Test_108);Verify(!api.Latest.Contains(a.answer)&&api.Latest.Contains(LocalData.S_DialogueCases_Test_1)&&api.Latest.Contains("\"deliveredByMe\":[]"),LocalData.S_DialogueCases_Test_109);
        Verify(Say(LocalData.S_DialogueCases_Test_1).kind==LocalData.S_DialogueCases_Test_110,"repeat");
        now=now.AddMinutes(9);Say(LocalData.S_DialogueCases_Test_108);Verify(!api.Latest.Contains(a.answer),"expiry");
        api.Prepare(pc,LocalData.S_DialogueCases_Test_93,LocalData.S_DialogueCases_Test_111);
        Verify(Say(LocalData.S_DialogueCases_Test_112).kind==LocalData.S_DialogueCases_Test_56,"invented number");
        api.Prepare(pc,LocalData.S_DialogueCases_Test_113,LocalData.S_DialogueCases_Test_114);Verify(Say(LocalData.S_DialogueCases_Test_112).kind==LocalData.S_DialogueCases_Test_56,"absent source");
        api.Prepare(9999,LocalData.S_DialogueCases_Test_115,LocalData.S_DialogueCases_Test_114);Verify(Say(LocalData.S_DialogueCases_Test_112).kind==LocalData.S_DialogueCases_Test_56,"invalid id");
        api.Prepare(chip,LocalData.S_DialogueCases_Test_116,LocalData.S_DialogueCases_Test_117);Verify(Say(LocalData.S_DialogueCases_Test_1).kind==LocalData.S_DialogueCases_Test_56,"unretrieved source");
        api.Prepare(pc,LocalData.S_DialogueCases_Test_93,LocalData.S_DialogueCases_Test_118);Verify(Say(LocalData.S_DialogueCases_Test_1).kind==LocalData.S_DialogueCases_Test_56,"tone");
        api.Prepare(pc,LocalData.S_DialogueCases_Test_93,LocalData.S_DialogueCases_Test_119);Verify(Say(LocalData.S_DialogueCases_Test_1).kind==LocalData.S_DialogueCases_Test_56,"link");
        api.Prepare(pc,LocalData.S_DialogueCases_Test_93,LocalData.S_DialogueCases_Test_120);api.valid=false;
        Verify(Say(LocalData.S_DialogueCases_Test_1).kind==LocalData.S_DialogueCases_Test_56,"second pass reject");api.valid=true;
        api.Prepare(pc,LocalData.S_DialogueCases_Test_93,LocalData.S_DialogueCases_Test_121);var skipped=Say(LocalData.S_DialogueCases_Test_1,"Ax",LocalData.S_DialogueCases_Say_1,false);
        api.next=DeepSeek.Json(new{action="silent"});Say(LocalData.S_DialogueCases_Test_108);Verify(skipped.kind==LocalData.S_DialogueCases_Say_5&&!api.Latest.Contains(skipped.answer),"no unsent memory");
        api.next=DeepSeek.Json(new{action="clarify",reply=LocalData.S_DialogueCases_Test_122});
        Verify(Say(LocalData.S_DialogueCases_Test_123).kind==LocalData.S_DialogueCases_Say_5,"clarification");
        Verify(Say(LocalData.S_DialogueCases_Test_124).kind!=LocalData.S_DialogueCases_Say_5,LocalData.S_DialogueCases_Test_125);
        api.next=DeepSeek.Json(new{action="greet"});Verify(Say(LocalData.S_DialogueCases_Test_126,"greet").kind==LocalData.S_DialogueCases_Say_5,"greeting");
        api.next=DeepSeek.Json(new{action="missing"});Verify(Say(LocalData.S_DialogueCases_Test_127).kind==LocalData.S_DialogueCases_Test_128,"unanswerable");
        foreach(var raw in new[]{"{}","error","",null,"{\"action\":\"unsafe\"}"}){
            api.next=raw;Verify(Say(LocalData.S_DialogueCases_Test_1).kind==LocalData.S_DialogueCases_Test_56,"fail closed");
        }
        api.next=DeepSeek.Json(new{action="human"});Verify(Say(LocalData.S_DialogueCases_Test_129).kind==LocalData.S_DialogueCases_Test_98,"ai handover");
        Start(api);
        for(int k=0;k<6;k++){
            api.Prepare(pc,LocalData.S_DialogueCases_Test_93,LocalData.S_DialogueCases_Test_130+new string('呀',k)+LocalData.S_DialogueCases_Test_131);
            Verify(Say(LocalData.S_DialogueCases_Test_1+new string('啊',k)).kind==LocalData.S_DialogueCases_Say_5,"turn "+k);
        }
        api.next=DeepSeek.Json(new{action="silent"});Say(LocalData.S_DialogueCases_Test_132);
        var ctx=new JavaScriptSerializer().DeserializeObject(api.Latest) as Dictionary<string,object>;
        Verify(((object[])ctx["recent"]).Length==4&&((object[])ctx["knowledge"]).Length<=5,"size bounds");
        Verify(Brain.Numbers(LocalData.S_DialogueCases_Test_133,LocalData.S_DialogueCases_Test_133)&&!Brain.Numbers("100%",LocalData.S_DialogueCases_Test_134),"numbers");
        string verbose=LocalData.S_DialogueCases_Test_135;
        string brief=Brain.Focus(LocalData.S_DialogueCases_Test_136,verbose,book.questions[chip],book.answers[chip]);
        Verify(brief.Length<40&&brief.Contains(LocalData.S_DialogueCases_Test_45)&&!brief.Contains(LocalData.S_DialogueCases_Test_137),"only answer location");
        Verify(Brain.Focus(LocalData.S_DialogueCases_Test_138,verbose,book.questions[chip],book.answers[chip])==verbose,"keep multiple facts");
        Verify(Brain.Focus(LocalData.S_DialogueCases_Test_139,LocalData.S_DialogueCases_Test_140,book.questions[pc],book.answers[pc]).Contains(LocalData.S_DialogueCases_Test_141),"no invented cap");
        Start(api);
        api.Prepare(chip,LocalData.S_DialogueCases_Test_142,verbose);
        var polished=Say(LocalData.S_DialogueCases_Test_136);
        Verify(polished.kind==LocalData.S_DialogueCases_Say_5&&polished.answer==brief&&api.Latest.Contains(brief),LocalData.S_DialogueCases_Test_143);
        Console.WriteLine("Polished: "+polished.answer);
        var packed=DeepSeek.Pack(Voice.Decide,new {question=LocalData.S_DialogueCases_Test_144});
        Verify(packed.Contains("deepseek-flash")&&packed.Contains("json_object")&&packed.Contains("disabled"),"wire format");
        string response=DeepSeek.Json(new {choices=new[]{new {finish_reason="stop",message=new {content="{}"}}}});
        Verify(DeepSeek.Unpack(response)=="{}","wire response");
        bool invalid=false;try{DeepSeek.Unpack(response.Replace("stop","length"));}catch(ModelIssue){invalid=true;}Verify(invalid,"reject partial");
        Verify(DeepSeek.Name=="deepseek-flash"&&code>=0,"configuration");
        Console.WriteLine(LocalData.S_DialogueCases_Test_145+n+LocalData.S_DialogueCases_Test_146);
    }
}
