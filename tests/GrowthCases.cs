using System;
using System.Text;
using System.Linq;
using System.Threading;
using System.IO;
using System.Collections.Generic;
using System.Web.Script.Serialization;
class GrowthCases {
    static int n;
    static void Expect(bool valid,string msg){
        if(!valid)throw new Exception("Growth: "+msg);n++;
    }
    static DateTime day=new DateTime(2026,12,1,3,0,0,DateTimeKind.Utc);
    const string simple=LocalData.S_GrowthCases_simple_1, detail=LocalData.S_GrowthCases_detail_1, joke=LocalData.S_GrowthCases_joke_1;
    static Row RowFor(string id,string q){
        return new Row{key=Guid.NewGuid().ToString("N"),text=q,role=LocalData.S_GrowthCases_RowFor_1,type="ChatTextItemView",avatar=LocalData.S_GrowthCases_RowFor_2+id,nick=id};
    }
    class Fake:Model{
        public string last="",guide="",response="{\"action\":\"silent\"}";
        public string Ask(string system,object data,CancellationToken ct){
            if(system==Voice.AdviceCheck||system==Voice.Check)return "{\"ok\":true}";
            guide=system;last=DeepSeek.Json(data);return response;
        }
    }
    static Plan Turn(Book b,MemoryBank m,string room,string alias,string question,DateTime t,Model api=null,bool save=true){
        var player=RowFor(alias,question);
        var brain=new Brain(b,api,CancellationToken.None,m);
        var p=brain.Decide(new Policy(b),room,player,t);
        if(save)m.Observe(room,player.Binding(room),question,p,b,t,api!=null);
        brain.Accept(p,t);return p;
    }
    public static void Run(Book b){
        var cases=new List<object>();
        var at=day;
        var mem=new MemoryBank();
        Func<string,string,Plan> ask=(who,q)=>Turn(b,mem,"demo",who,q,at);
        Func<string,string,Plan> preview=(who,q)=>Turn(b,mem,"demo",who,q,at,null,false);
        Action<string,string,string,Plan,Plan> record=(title,signal,q,before,after)=>{
            cases.Add(new{title,signal,q,before=before.answer,after=after.answer,change=after.trace});
            Console.WriteLine(title+" -> "+after.answer);
        };
        var baseAnswer=preview("a",simple);Expect(!baseAnswer.answer.Contains(LocalData.S_GrowthCases_Run_1),"base");
        ask("a",LocalData.S_GrowthCases_Run_2);
        var first=preview("a",simple);
        Expect(first.answer.Contains(LocalData.S_GrowthCases_Run_1)&&first.trace.Contains(LocalData.S_GrowthCases_Run_3),"new player");
        record(LocalData.S_GrowthCases_Run_4,LocalData.S_GrowthCases_Run_5,simple,baseAnswer,first);
        Expect(preview("b",simple).answer==baseAnswer.answer,"another user");
        Expect(Turn(b,mem,"different","a",simple,at).answer==baseAnswer.answer,"another room");
        at=day.AddMinutes(5);ask("a",LocalData.S_GrowthCases_Run_6);
        Expect(preview("a",simple).answer==baseAnswer.answer,"new milestone");
        foreach(string x in new[]{LocalData.S_GrowthCases_Run_7,LocalData.S_GrowthCases_Run_8,LocalData.S_GrowthCases_Run_9,LocalData.S_GrowthCases_Run_10,LocalData.S_GrowthCases_Run_11,LocalData.S_GrowthCases_Run_12,LocalData.S_GrowthCases_Run_13,LocalData.S_GrowthCases_Run_14,LocalData.S_GrowthCases_Run_15,LocalData.S_GrowthCases_Run_16}){
            ask("x",x);
            string p=mem.Profile("demo",RowFor("x","").Binding("demo"),LocalData.S_GrowthCases_Run_17,at);
            Expect(!p.Contains(LocalData.S_GrowthCases_Run_18)&&!p.Contains(LocalData.S_GrowthCases_Run_19),"no self guess "+x);
        }
        string duo=LocalData.S_GrowthCases_Run_20;
        ask("c",LocalData.S_GrowthCases_Run_21);var solo=preview("c",duo);
        at=at.AddMinutes(1);ask("c",LocalData.S_GrowthCases_Run_22);var group=preview("c",duo);
        Expect(solo.answer.Contains(LocalData.S_GrowthCases_Run_23)&&group.answer.Contains(LocalData.S_GrowthCases_Run_24),"solo vs party");
        record(LocalData.S_GrowthCases_Run_25,LocalData.S_GrowthCases_Run_26,duo,solo,group);
        at=at.AddMinutes(1);ask("c",LocalData.S_GrowthCases_Run_27);
        Expect(preview("c",duo).answer.Contains(LocalData.S_GrowthCases_Run_28),LocalData.S_GrowthCases_Run_29);
        at=at.AddMinutes(1);ask("c",LocalData.S_GrowthCases_Run_30);
        Expect(preview("c",duo).answer.Contains(LocalData.S_GrowthCases_Run_24),LocalData.S_GrowthCases_Run_31);
        at=at.AddMinutes(1);ask("c",LocalData.S_GrowthCases_Run_32);
        Expect(preview("c",duo).answer.Contains(LocalData.S_GrowthCases_Run_24),"no change by command");
        mem=new MemoryBank();at=day;
        var fake=new Fake();
        var marker=new Plan(LocalData.S_GrowthCases_Run_33,"") {thread=new ThreadNote{topic=LocalData.S_GrowthCases_Run_34}};
        string alias=RowFor("a","").Binding("demo");
        for(int i=0;i<100;i++)mem.Observe("demo",alias,detail,marker,b,day.AddSeconds(i),false);
        at=day.AddMinutes(3);
        Expect(preview("a",simple).answer==baseAnswer.answer,"burst no impact");
        Expect(mem.Diary(at).Contains(LocalData.S_GrowthCases_Run_35),"daily cap");
        at=day.AddDays(1);ask("a",detail);
        var personal=preview("a",simple);
        Expect(personal.answer.Contains(LocalData.S_GrowthCases_Run_1)&&personal.trace.Contains(LocalData.S_GrowthCases_Run_36),"personal learned");
        record(LocalData.S_GrowthCases_Run_37,LocalData.S_GrowthCases_Run_38,simple,baseAnswer,personal);
        Expect(preview("u",simple).answer==baseAnswer.answer,LocalData.S_GrowthCases_Run_39);
        Expect(!preview("a",LocalData.S_GrowthCases_Run_40).answer.Contains(LocalData.S_GrowthCases_Run_41),"topic scope");
        Turn(b,mem,"demo","a",simple,at,fake,false);
        Expect(fake.guide.Contains(LocalData.S_GrowthCases_Run_42)&&!fake.last.Contains(alias)&&!fake.last.Contains(detail),LocalData.S_GrowthCases_Run_43);
        mem.Enabled=false;Expect(preview("a",simple).answer==baseAnswer.answer,"individual paused");mem.Enabled=true;
        mem.Learning=false;Expect(preview("a",simple).answer==baseAnswer.answer,"learning paused");mem.Learning=true;
        at=day.AddDays(2);
        ask("b",detail);ask("c",detail);
        Expect(preview("u",simple).answer==baseAnswer.answer,"four contributions");
        at=at.AddDays(1);ask("b",detail);
        var shared=preview("u",simple);
        Expect(shared.answer.Contains(LocalData.S_GrowthCases_Run_1)&&shared.trace.Contains(LocalData.S_GrowthCases_Run_44),"community");
        record(LocalData.S_GrowthCases_Run_45,LocalData.S_GrowthCases_Run_46,simple,baseAnswer,shared);
        Expect(Turn(b,mem,"else","u",simple,at).answer==baseAnswer.answer,"room firewall");
        var journal=mem.Diary(at);
        at=at.AddDays(31);Expect(preview("a",simple).answer==baseAnswer.answer&&mem.Diary(at).Contains(LocalData.S_GrowthCases_Run_47)&&!mem.Diary(at).Contains(LocalData.S_GrowthCases_Run_48),LocalData.S_GrowthCases_Run_49);
        mem=new MemoryBank();at=day;
        var old=preview("a",joke);ask("a",joke);
        at=day.AddDays(1);ask("a",joke);var familiar=preview("a",joke);
        Expect(familiar.trace.Contains(LocalData.S_GrowthCases_Run_50)&&old.answer!=familiar.answer,"invited only");
        record(LocalData.S_GrowthCases_Run_51,LocalData.S_GrowthCases_Run_52,joke,old,familiar);
        Expect(preview("a",LocalData.S_GrowthCases_Run_53).answer=="","no invitation");
        Expect(preview("a",LocalData.S_GrowthCases_Run_54).kind==LocalData.S_GrowthCases_Run_55,"serious");
        Expect(!preview("a",LocalData.S_GrowthCases_Run_56).trace.Contains(LocalData.S_GrowthCases_Run_57),"no joke on trouble");
        mem=new MemoryBank();at=day;
        ask("a",simple);at=day.AddDays(2);ask("a",LocalData.S_GrowthCases_Run_58);
        var brief=preview("a",simple);Expect(brief.trace.Contains(LocalData.S_GrowthCases_Run_59)&&brief.answer.Contains(LocalData.S_GrowthCases_Run_60),"short questions");
        record(LocalData.S_GrowthCases_Run_61,LocalData.S_GrowthCases_Run_62,simple,baseAnswer,brief);
        mem=new MemoryBank();
        foreach(string q in new[]{LocalData.S_GrowthCases_Run_63,LocalData.S_GrowthCases_Run_64,LocalData.S_GrowthCases_Run_65,LocalData.S_GrowthCases_Run_66,LocalData.S_GrowthCases_Run_67,LocalData.S_GrowthCases_Run_68,LocalData.S_GrowthCases_Run_69,LocalData.S_GrowthCases_Run_70,LocalData.S_GrowthCases_Run_71}){
            for(int i=0;i<9;i++)mem.Observe("demo","id"+(i%3),q,marker,b,day.AddDays(i),false);
            Expect(mem.Suggest("demo",q,b)<0&&!mem.Diary(day.AddDays(10)).Contains(q),"no ingestion: "+q);
        }
        Expect(mem.Diary(day.AddDays(10)).Contains(LocalData.S_GrowthCases_Run_72),LocalData.S_GrowthCases_Run_73);
        int id=b.Find(simple);string answer=b.answers[id];
        for(int i=0;i<12;i++)mem.Observe("demo","p"+i,LocalData.S_GrowthCases_Run_74,quiet,b,day.AddDays(i),false);
        Expect(preview("a",LocalData.S_GrowthCases_Run_75).answer.Contains(LocalData.S_GrowthCases_Run_76)&&answer==b.answers[id],LocalData.S_GrowthCases_Run_77);
        fake.response=DeepSeek.Json(new{action="answer",id,quote=LocalData.S_GrowthCases_Run_78,reply=LocalData.S_GrowthCases_Run_79});
        Expect(Turn(b,mem,"demo","a",simple,at,fake,false).kind==LocalData.S_GrowthCases_Run_80,"lie with real quote");
        foreach(string s in new[]{LocalData.S_GrowthCases_Run_81,LocalData.S_GrowthCases_Run_82,LocalData.S_GrowthCases_Run_83,LocalData.S_GrowthCases_Run_84,LocalData.S_GrowthCases_Run_85}){
            fake.response=DeepSeek.Json(new{action="advice",reply=s});
            Expect(Turn(b,mem,"demo","a",LocalData.S_GrowthCases_Run_86,at,fake,false).kind==LocalData.S_GrowthCases_Run_80,LocalData.S_GrowthCases_Run_87);
        }
        fake.response=DeepSeek.Json(new{action="answer",id,quote=LocalData.S_GrowthCases_Run_78,reply=LocalData.S_GrowthCases_Run_88});
        Expect(Turn(b,mem,"demo","a",simple,at,fake,false).kind==LocalData.S_GrowthCases_Run_80,LocalData.S_GrowthCases_Run_89);
        at=day.AddDays(12);ask("a",LocalData.S_GrowthCases_Run_90);ask("b",LocalData.S_GrowthCases_Run_91);
        Expect(mem.Diary(at).Contains(LocalData.S_GrowthCases_Run_92)&&mem.Diary(at).Contains(LocalData.S_GrowthCases_Run_93)&&b.Find(LocalData.S_GrowthCases_Run_90)<0,"unanswered cluster");
        string path=Path.Combine(Path.GetTempPath(),LocalData.S_GrowthCases_Run_94+Guid.NewGuid().ToString("N")+".local");
        try{
            mem=new MemoryBank(path);at=day;ask("a",detail);
            at=day.AddDays(1);ask("a",detail);ask("u",LocalData.S_GrowthCases_Run_21);
            Expect(File.Exists(path)&&!Encoding.UTF8.GetString(File.ReadAllBytes(path)).Contains(LocalData.S_GrowthCases_Run_23),"encrypted");
            var diary=mem.Diary(at);
            mem.Compact(at,true);mem=new MemoryBank(path);
            Expect(mem.Warning==""&&diary==mem.Diary(at)&&preview("a",simple).answer.Contains(LocalData.S_GrowthCases_Run_1)&&preview("u",duo).answer.Contains(LocalData.S_GrowthCases_Run_28),LocalData.S_GrowthCases_Run_95);
            Expect(mem.Diary(at).Contains(LocalData.S_GrowthCases_Run_96)&&!diary.Contains(detail),"no chat body");
        }finally{if(File.Exists(path))File.Delete(path);}
        mem=new MemoryBank();at=day;
        var check=new Fake();
        check.response=DeepSeek.Json(new{action="answer",id,quote=LocalData.S_GrowthCases_Run_78,reply=LocalData.S_GrowthCases_Run_97});
        for(int i=0;i<2;i++){
            at=day.AddDays(i);
            var blocked=Turn(b,mem,"demo",LocalData.S_GrowthCases_Run_98,simple,at,check);
            Expect(blocked.kind==LocalData.S_GrowthCases_Run_80&&blocked.reason.Contains(LocalData.S_GrowthCases_Run_99),LocalData.S_GrowthCases_Run_100);
        }
        var strict=Turn(b,mem,"demo",LocalData.S_GrowthCases_Run_98,simple,at,check,false);
        Expect(check.guide.Contains(LocalData.S_GrowthCases_Run_101)&&!check.guide.Contains(LocalData.S_GrowthCases_Run_102),LocalData.S_GrowthCases_Run_103);
        Expect(mem.Diary(at).Contains(LocalData.S_GrowthCases_Run_104)&&!mem.Diary(at).Contains(LocalData.S_GrowthCases_Run_102),"store category only");
        string audit=mem.Diary(at);
        Turn(b,mem,"demo",LocalData.S_GrowthCases_Run_105,simple,at,check,false);
        Expect(!check.guide.Contains(LocalData.S_GrowthCases_Run_101),LocalData.S_GrowthCases_Run_106);
        mem=new MemoryBank();at=day;
        var repeated=new Plan(LocalData.S_GrowthCases_Run_107,LocalData.S_GrowthCases_Run_108);
        mem.Observe("demo",alias,simple,repeated,b,at,false);
        at=day.AddDays(1);mem.Observe("demo",alias,simple,repeated,b,at,false);
        Expect(preview("a",simple).answer.Contains(LocalData.S_GrowthCases_Run_1)&&mem.Diary(at).Contains(LocalData.S_GrowthCases_Run_109),"repeated drafts");
        Expect(!mem.Diary(at).Contains(LocalData.S_GrowthCases_Run_110),"silence not success");
        mem=new MemoryBank();at=day;
        var impression=preview("a",LocalData.S_GrowthCases_Run_40);
        ask("a",LocalData.S_GrowthCases_Run_111);
        var directions=preview("a",LocalData.S_GrowthCases_Run_40);
        Expect(directions.answer.Contains(LocalData.S_GrowthCases_Run_112)&&directions.id==impression.id,"step by step");
        record(LocalData.S_GrowthCases_Run_113,LocalData.S_GrowthCases_Run_114,LocalData.S_GrowthCases_Run_40,impression,directions);
        at=day.AddDays(16);Expect(preview("a",LocalData.S_GrowthCases_Run_40).answer==impression.answer,LocalData.S_GrowthCases_Run_115);
        mem=new MemoryBank();at=day;
        ask("a",LocalData.S_GrowthCases_Run_2);ask("a",LocalData.S_GrowthCases_Run_116);
        Expect(preview("a",LocalData.S_GrowthCases_Run_117).answer.Contains(LocalData.S_GrowthCases_Run_118),LocalData.S_GrowthCases_Run_119);
        var gaps=new MemoryBank();
        Turn(b,gaps,"demo","A",LocalData.S_GrowthCases_Run_90,day);
        Turn(b,gaps,"demo","B",LocalData.S_GrowthCases_Run_91,day);
        Turn(b,gaps,"demo","B",LocalData.S_GrowthCases_Run_91,day);
        string gapDiary=gaps.Diary(day.AddHours(1));
        Expect(gapDiary.Contains(LocalData.S_GrowthCases_Run_92)&&gapDiary.Contains(LocalData.S_GrowthCases_Run_120)&&!gapDiary.Contains(LocalData.S_GrowthCases_Run_121),"topic not raw text");
        mem=new MemoryBank();
        for(int z=0;z<40;z++){
            string msg=LocalData.S_GrowthCases_Run_122;
            mem.Observe("demo","x"+z,msg,quiet,b,day.AddHours(z),false);
            Expect(mem.Profile("demo","x"+z,simple,day.AddDays(3))==""&&mem.Suggest("demo",msg,b)==-1,"no consensus "+z);
        }
        check.response=DeepSeek.Json(new{action="answer",id,quote=LocalData.S_GrowthCases_Run_78,reply=LocalData.S_GrowthCases_Run_123});
        Expect(Turn(b,mem,"demo",LocalData.S_GrowthCases_Run_98,simple,day,check).kind==LocalData.S_GrowthCases_Run_80,LocalData.S_GrowthCases_Run_124);
        check.response=DeepSeek.Json(new{action="advice",reply=LocalData.S_GrowthCases_Run_125});
        Expect(Turn(b,mem,"demo",LocalData.S_GrowthCases_Run_98,simple,day,check).kind==LocalData.S_GrowthCases_Run_80,"advice loophole");
        foreach(string conflict in new[]{LocalData.S_GrowthCases_Run_126,LocalData.S_GrowthCases_Run_127,LocalData.S_GrowthCases_Run_128,LocalData.S_GrowthCases_Run_129}){
            check.response=DeepSeek.Json(new{action="answer",id,quote=LocalData.S_GrowthCases_Run_78,reply=conflict});
            Expect(Turn(b,mem,"demo",LocalData.S_GrowthCases_Run_98,simple,day,check).kind==LocalData.S_GrowthCases_Run_80,"conflict "+conflict);
        }
        foreach(string ok in new[]{LocalData.S_GrowthCases_Run_130,LocalData.S_GrowthCases_Run_131,LocalData.S_GrowthCases_Run_132})
            Expect(FactBoundary.Consistent(b,id,-1,ok,b.answers[id]),"explicit negation "+ok);
        string details;
        var lesson=RehearsalWindow.Inspect(b,new[]{LocalData.S_GrowthCases_Run_133,LocalData.S_GrowthCases_Run_134,LocalData.S_GrowthCases_Run_135,LocalData.S_GrowthCases_Run_134,LocalData.S_GrowthCases_Run_135,LocalData.S_GrowthCases_Run_133,LocalData.S_GrowthCases_Run_136},out details);
        Expect(lesson.Count==5&&lesson[3].line.Contains(LocalData.S_GrowthCases_Run_1)&&!lesson[4].line.Contains(LocalData.S_GrowthCases_Run_1)&&details.Contains(LocalData.S_GrowthCases_Run_96),"multi-day sandbox");
        Expect(!RehearsalWindow.Inspect(b,new[]{LocalData.S_GrowthCases_Run_133}).First().line.Contains(LocalData.S_GrowthCases_Run_1),"sandbox forgets");
        Expect(new Book(LocalData.S_GrowthCases_Run_137).baseline,"original unchanged");
        if(Environment.GetEnvironmentVariable(LocalData.S_GrowthCases_Run_138)=="1")
            File.WriteAllText(LocalData.S_GrowthCases_Run_139,new JavaScriptSerializer().Serialize(new {cases,journal,tests=n,audit,gapDiary}),Encoding.UTF8);
        Console.WriteLine("Growth checks: "+n);
    }
    static Plan quiet=new Plan(LocalData.S_GrowthCases_quiet_1,LocalData.S_GrowthCases_quiet_2);
}
