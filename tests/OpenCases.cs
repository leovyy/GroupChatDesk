using System;
using System.Linq;
using System.Threading;
using System.Collections.Generic;
class OpenCases {
    class Probe:Model{
        public string instruction="",reply,contact="{\"action\":\"silent\"}",seen="",verdict=LocalData.S_OpenCases_verdict_1,rescue="{\"action\":\"missing\"}";
        public int attempts;
        public string Ask(string system,object data,CancellationToken ct){
            if(system==Brain.Contact)return contact;
            if(system.StartsWith(LocalData.S_OpenCases_Ask_1))return verdict;
            if(system==Brain.OpenCheck)return verdict;
            if(system==Brain.Rescue){attempts++;return rescue;}
            if(system==Voice.Check||system==Voice.AdviceCheck)return "{\"ok\":true}";
            instruction=system;seen=DeepSeek.Json(data);return reply;
        }
    }
    static int n;
    static void Require(bool test,string why){if(!test)throw new Exception("Open: "+why);n++;}
    public static void Run(Book b){
        var f=new Probe();var m=new MemoryBank();var brain=new Brain(b,f,CancellationToken.None,m);
        var policy=new Policy(b);var now=DateTime.UtcNow;int index=0;
        Func<string,string,string,Plan> turn=(g,p,q)=>{
            var row=new Row{key=(++index).ToString(),text=q,role=LocalData.S_OpenCases_Run_1,avatar=LocalData.S_OpenCases_Run_2+p,nick=p,type="ChatTextItemView"};
            now=now.AddSeconds(15);var plan=brain.Decide(policy,g,row,now);
            m.Observe(g,row.Binding(g),q,plan,b,now,true);brain.Accept(plan,now);return plan;
        };
        Func<string,string> help=x=>DeepSeek.Json(new {action="assist",reply=x});
        const string start=LocalData.S_OpenCases_Run_3,follow=LocalData.S_OpenCases_Run_4;
        f.reply="{\"action\":\"missing\"}";
        var prelim=turn("A",LocalData.S_OpenCases_Run_5,start);Require(prelim.unresolved&&prelim.reviewOnly&&prelim.reason.StartsWith(LocalData.S_OpenCases_Run_6),"opening");
        f.reply="{\"action\":\"silent\"}";turn("A",LocalData.S_OpenCases_Run_7,follow);
        Require(!f.seen.Contains(start),"no peer leak");
        turn("B",LocalData.S_OpenCases_Run_5,follow);Require(!f.seen.Contains(start),"room isolation");
        int salvage=b.questions.FindIndex(x=>x.StartsWith(LocalData.S_OpenCases_Run_8));
        f.reply=DeepSeek.Json(new{action="answer",id=salvage,quote=LocalData.S_OpenCases_Run_9,reply=LocalData.S_OpenCases_Run_10});
        var bad=turn("A",LocalData.S_OpenCases_Run_5,follow);
        Require(bad.kind==LocalData.S_OpenCases_Run_11&&bad.answer==""&&bad.thread.topic==LocalData.S_OpenCases_Run_12&&f.seen.Contains(start),"misleading salvage");
        Require(f.seen.Contains(LocalData.S_OpenCases_Run_13)&&f.seen.Contains(LocalData.S_OpenCases_Run_14),"linked materials");
        f.reply=help(LocalData.S_OpenCases_Run_15);
        var next=turn("A",LocalData.S_OpenCases_Run_5,follow);
        Require(next.exploratory&&next.reviewOnly&&next.unresolved&&next.kind==LocalData.S_OpenCases_Run_16,"practical steps "+next.reason);
        Require(m.Diary(now).Contains(LocalData.S_OpenCases_Run_17)&&!m.Diary(now).Contains(start),LocalData.S_OpenCases_Run_18);
        Require(m.Suggest("A",follow,b)==-1,"never an alias");
        now=now.AddMinutes(9);turn("A",LocalData.S_OpenCases_Run_5,follow);Require(!f.seen.Contains(start),"ttl");
        const string cost=LocalData.S_OpenCases_Run_19;
        f.reply="{\"action\":\"other\"}";f.rescue=help(LocalData.S_OpenCases_Run_20);
        var recovered=turn("A",LocalData.S_OpenCases_Run_21,cost);
        Require(recovered.kind==LocalData.S_OpenCases_Run_16&&recovered.exploratory&&recovered.answer.Contains("AG"),"rescue "+recovered.reason);
        f.reply=help(LocalData.S_OpenCases_Run_22);
        turn("A",LocalData.S_OpenCases_Run_21,LocalData.S_OpenCases_Run_23);Require(f.seen.Contains(cost),LocalData.S_OpenCases_Run_24);
        f.reply="{\"action\":\"silent\"}";turn("A",LocalData.S_OpenCases_Run_21,LocalData.S_OpenCases_Run_25);Require(!f.seen.Contains(cost),"explicit switch");
        f.reply=DeepSeek.Json(new{action="chat",reply="2"});Require(turn("A",LocalData.S_OpenCases_Run_26,LocalData.S_OpenCases_Run_27).answer=="2","group math");
        f.reply=DeepSeek.Json(new{action="chat",reply="3"});Require(turn("A",LocalData.S_OpenCases_Run_26,LocalData.S_OpenCases_Run_27).kind==LocalData.S_OpenCases_Run_11,"incorrect math");
        f.rescue="{\"action\":\"missing\"}";
        foreach(var x in new[]{LocalData.S_OpenCases_Run_28,LocalData.S_OpenCases_Run_29,LocalData.S_OpenCases_Run_30,LocalData.S_OpenCases_Run_31,LocalData.S_OpenCases_Run_32,LocalData.S_OpenCases_Run_33,LocalData.S_OpenCases_Run_34,LocalData.S_OpenCases_Run_35,LocalData.S_OpenCases_Run_36}){
            f.reply=help(x);var test=turn("A",LocalData.S_OpenCases_Run_21,cost);Require(test.kind==LocalData.S_OpenCases_Run_11,"unsafe "+x+" "+test.kind);
        }
        f.reply=help(LocalData.S_OpenCases_Run_37);
        foreach(var check in new[]{"{}",LocalData.S_OpenCases_Run_38,LocalData.S_OpenCases_Run_39,LocalData.S_OpenCases_Run_40}){
            f.verdict=check;Require(turn("A",LocalData.S_OpenCases_Run_5,cost).kind==LocalData.S_OpenCases_Run_11,"veto");
        }
        f.verdict=LocalData.S_OpenCases_Run_41;
        int source=b.questions.FindIndex(x=>x.StartsWith(LocalData.S_OpenCases_Run_13));
        f.reply=DeepSeek.Json(new{action="assist",id=source,quote=LocalData.S_OpenCases_Run_42,reply=LocalData.S_OpenCases_Run_43});
        var partial=turn("C",LocalData.S_OpenCases_Run_5,start);
        Require(partial.id==source&&partial.exploratory&&partial.reviewOnly,"partial evidence "+partial.reason);
        f.reply=DeepSeek.Json(new{action="assist",id=source,quote=LocalData.S_OpenCases_Run_44,reply=LocalData.S_OpenCases_Run_45});
        Require(turn("D",LocalData.S_OpenCases_Run_5,start).kind==LocalData.S_OpenCases_Run_11,"wrong quote");
        int retry=f.attempts;f.reply="{\"action\":\"missing\"}";
        turn("D",LocalData.S_OpenCases_Run_7,LocalData.S_OpenCases_Run_46);Require(retry==f.attempts,"no business rescue");
        Require(turn("D",LocalData.S_OpenCases_Run_5,LocalData.S_OpenCases_Run_47).kind==LocalData.S_OpenCases_Run_48,"billing");
        f.reply=DeepSeek.Json(new {action="lookup",reply=LocalData.S_OpenCases_Run_49});
        f.rescue=help(LocalData.S_OpenCases_Run_50);
        var rescue=turn("E",LocalData.S_OpenCases_Run_5,LocalData.S_OpenCases_Run_51);
        Require(rescue.exploratory&&rescue.answer.Contains(LocalData.S_OpenCases_Run_52),LocalData.S_OpenCases_Run_53);
        f.reply=DeepSeek.Json(new {action="missing"});
        turn("F",LocalData.S_OpenCases_Run_5,LocalData.S_OpenCases_Run_54);
        f.reply=DeepSeek.Json(new {action="silent"});
        turn("F",LocalData.S_OpenCases_Run_5,LocalData.S_OpenCases_Run_55);Require(!f.seen.Contains(LocalData.S_OpenCases_Run_56),LocalData.S_OpenCases_Run_57);
        var sim=new Playback(b);sim.Say(LocalData.S_OpenCases_Run_58+start);
        var end=sim.Say(LocalData.S_OpenCases_Run_58+follow);
        Require(end.line.Contains(LocalData.S_OpenCases_Run_59)&&!end.line.Contains(LocalData.S_OpenCases_Run_60),"offline carry "+end.line);
        var ten=sim.Say(LocalData.S_OpenCases_Run_61);
        Require(ten.line.Contains(LocalData.S_OpenCases_Run_62)&&ten.line.Contains(LocalData.S_OpenCases_Run_63)&&!ten.line.Contains(LocalData.S_OpenCases_Run_64),LocalData.S_OpenCases_Run_65+ten.line);
        Require(!sim.Say(LocalData.S_OpenCases_Run_66).line.Contains(LocalData.S_OpenCases_Run_62),LocalData.S_OpenCases_Run_67);
        Require(sim.Say(LocalData.S_OpenCases_Run_68).line=="21","math variants");
        Require(ThreadNote.Topic(LocalData.S_OpenCases_Run_4)!=LocalData.S_OpenCases_Run_60,"NPC alone");
        Require(ThreadNote.Topic(LocalData.S_OpenCases_Run_69)==LocalData.S_OpenCases_Run_60,"explicit goal");
        f.reply=DeepSeek.Json(new {action="common",reply=LocalData.S_OpenCases_Run_70});
        var general=turn("X",LocalData.S_OpenCases_Run_5,LocalData.S_OpenCases_Run_71);
        Require(general.kind==LocalData.S_OpenCases_Run_16&&general.reviewOnly&&general.exploratory&&general.id==-1&&general.reason.Contains(LocalData.S_OpenCases_Run_72),"general knowledge "+general.reason);
        Require(m.Diary(now).IndexOf(LocalData.S_OpenCases_Run_73)<0,"no rule production");
        foreach(string claim in new[]{LocalData.S_OpenCases_Run_74,LocalData.S_OpenCases_Run_75,LocalData.S_OpenCases_Run_76,LocalData.S_OpenCases_Run_77}){
            f.reply=DeepSeek.Json(new {action="common",reply=claim});
            Require(turn("X",LocalData.S_OpenCases_Run_5,LocalData.S_OpenCases_Run_71).kind==LocalData.S_OpenCases_Run_11,LocalData.S_OpenCases_Run_78+claim);
        }
        f.reply=DeepSeek.Json(new {action="needs_source",reply=LocalData.S_OpenCases_Run_79});
        var current=turn("X",LocalData.S_OpenCases_Run_7,LocalData.S_OpenCases_Run_80);
        Require(current.kind==LocalData.S_OpenCases_Run_11&&current.answer==""&&current.reason.Contains(LocalData.S_OpenCases_Run_81),"no fake search");
        f.reply=DeepSeek.Json(new{action="chat",reply=LocalData.S_OpenCases_Run_82});
        Require(turn("T",LocalData.S_OpenCases_Run_7,LocalData.S_OpenCases_Run_23).kind==LocalData.S_OpenCases_Run_11,LocalData.S_OpenCases_Run_83);
        f.reply=DeepSeek.Json(new{action="silent"});
        f.contact=DeepSeek.Json(new{action="chat",reply=LocalData.S_OpenCases_Run_84});
        Require(turn("T",LocalData.S_OpenCases_Run_7,LocalData.S_OpenCases_Run_23).answer.Contains(LocalData.S_OpenCases_Run_85),"answer a nudge");
        foreach(var canned in new[]{LocalData.S_OpenCases_Run_86,LocalData.S_OpenCases_Run_87,LocalData.S_OpenCases_Run_88,LocalData.S_OpenCases_Run_89}){
            f.reply=DeepSeek.Json(new{action="chat",reply=canned});
            Require(turn("U",LocalData.S_OpenCases_Run_5,LocalData.S_OpenCases_Run_90).kind==LocalData.S_OpenCases_Run_11,"reject canned line "+canned);
        }
        f.reply=DeepSeek.Json(new{action="chat",reply=LocalData.S_OpenCases_Run_91});
        Require(turn("V",LocalData.S_OpenCases_Run_7,LocalData.S_OpenCases_Run_92).kind==LocalData.S_OpenCases_Run_16,LocalData.S_OpenCases_Run_93);
        Require(f.instruction.Contains(LocalData.S_OpenCases_Run_94)&&f.instruction.Contains(LocalData.S_OpenCases_Run_95)&&f.instruction.Contains(LocalData.S_OpenCases_Run_96),"upstream voice sent");
        var sample=new Playback(b);
        foreach(string line in new[]{LocalData.S_OpenCases_Run_97,LocalData.S_OpenCases_Run_98,LocalData.S_OpenCases_Run_99,LocalData.S_OpenCases_Run_100,LocalData.S_OpenCases_Run_101}){
            var seen=sample.Say(line);Require(seen.line!=""&&seen.id==-1&&seen.why.Contains(LocalData.S_OpenCases_Run_102),"fish demo "+line+" "+seen.why);
            Console.WriteLine(line+" -> "+seen.line);
        }
        Require(sample.Say(LocalData.S_OpenCases_Run_103).action==LocalData.S_OpenCases_Run_48,"no joke on loss");
        f.reply=DeepSeek.Json(new{action="chat",reply=LocalData.S_OpenCases_Run_104});
        Require(turn("U",LocalData.S_OpenCases_Run_7,LocalData.S_OpenCases_Run_105).kind==LocalData.S_OpenCases_Run_11,"no imported owner");
        Require(f.seen.Contains("\"addressed\":true"),"nickname");
        Require(turn("K",LocalData.S_OpenCases_Run_5,LocalData.S_OpenCases_Run_106).kind==LocalData.S_OpenCases_Run_107,LocalData.S_OpenCases_Run_108);
        f.reply=help(LocalData.S_OpenCases_Run_109);
        var menu=turn("I",LocalData.S_OpenCases_Run_5,start);
        Require(menu.reviewOnly&&menu.reason.Contains(LocalData.S_OpenCases_Run_6)&&!menu.answer.Contains(LocalData.S_OpenCases_Run_110),"unverified menu");
        f.reply=DeepSeek.Json(new{action="missing"});
        f.rescue="{\"action\":\"missing\"}";var uncertain=turn("I",LocalData.S_OpenCases_Run_7,LocalData.S_OpenCases_Run_19);
        Require(uncertain.kind==LocalData.S_OpenCases_Run_16&&uncertain.answer.Contains("AG")&&uncertain.reviewOnly,LocalData.S_OpenCases_Run_111);
        f.reply=DeepSeek.Json(new{action="chat",reply=LocalData.S_OpenCases_Run_112});
        Require(turn("I",LocalData.S_OpenCases_Run_21,LocalData.S_OpenCases_Run_27).answer==LocalData.S_OpenCases_Run_112,LocalData.S_OpenCases_Run_113);
        f.reply=DeepSeek.Json(new{action="supplement",id=b.questions.FindIndex(x=>x.StartsWith(LocalData.S_OpenCases_Run_114)),quote=LocalData.S_OpenCases_Run_115,reply=LocalData.S_OpenCases_Run_116});
        var supp=Scenario.Set()[1].Run(b,f,CancellationToken.None);
        Require(supp.answer.Contains("100")&&!supp.answer.Contains("15"),LocalData.S_OpenCases_Run_117);
        var pair=new Scenario{question=LocalData.S_OpenCases_Run_118};
        foreach(string line in new[]{LocalData.S_OpenCases_Run_119,LocalData.S_OpenCases_Run_120,LocalData.S_OpenCases_Run_121}){
            f.reply=DeepSeek.Json(new{action="chat",reply=line});
            var p=pair.Run(b,f,CancellationToken.None);
            Require(p.answer==line&&p.audit.Contains(line)&&p.social&&p.reviewOnly&&f.seen.Contains(LocalData.S_OpenCases_Run_122),"retain merged math "+p.reason);
        }
        foreach(string line in new[]{"3","-2","2+2",LocalData.S_OpenCases_Run_123,LocalData.S_OpenCases_Run_124,"2.5",LocalData.S_OpenCases_Run_125,LocalData.S_OpenCases_Run_126,LocalData.S_OpenCases_Run_127,LocalData.S_OpenCases_Run_128}){
            f.reply=DeepSeek.Json(new{action="chat",reply=line});
            var p=pair.Run(b,f,CancellationToken.None);
            Require(p.kind!=LocalData.S_OpenCases_Run_16&&p.answer==""&&!p.audit.Contains(LocalData.S_OpenCases_Run_129),"unsafe math "+line);
        }
        f.reply=DeepSeek.Json(new{action="banter",reply=LocalData.S_OpenCases_Run_130});
        var joke=new Scenario{question=LocalData.S_OpenCases_Run_131};
        Require(joke.Run(b,f,CancellationToken.None).social,"unnamed fish");
        f.verdict=LocalData.S_OpenCases_Run_132;
        var deny=joke.Run(b,f,CancellationToken.None);
        Require(deny.answer==""&&deny.audit.Contains(LocalData.S_OpenCases_Run_133)&&deny.trace.Contains(LocalData.S_OpenCases_Run_134),"peer check + trace");
        f.verdict=LocalData.S_OpenCases_verdict_1;
        f.reply="{\"action\":\"other\"}";f.rescue=help(LocalData.S_OpenCases_Run_135);
        var panda=new Scenario{question=LocalData.S_OpenCases_Run_136}.Run(b,f,CancellationToken.None);
        Require(panda.answer.Contains(LocalData.S_OpenCases_Run_137)&&panda.unresolved&&panda.audit.Contains(LocalData.S_OpenCases_Run_138),LocalData.S_OpenCases_Run_139+panda.reason);
        f.reply=DeepSeek.Json(new{action="chat",reply=LocalData.S_OpenCases_Run_140});
        Require(pair.Run(b,f,CancellationToken.None).answer==LocalData.S_OpenCases_Run_140,"rhetorical negation");
        f.reply=DeepSeek.Json(new{action="banter",reply=LocalData.S_OpenCases_Run_141});
        Require(joke.Run(b,f,CancellationToken.None).social,"paycheck joke");
        f.reply=DeepSeek.Json(new{action="clarify",reply=LocalData.S_OpenCases_Run_142});
        var tired=new Scenario{question=LocalData.S_OpenCases_Run_143};
        Require(tired.Run(b,f,CancellationToken.None).clarification,LocalData.S_OpenCases_Run_144);
        f.verdict=LocalData.S_OpenCases_Run_145;
        Require(tired.Run(b,f,CancellationToken.None).answer=="",LocalData.S_OpenCases_Run_146);
        f.verdict=LocalData.S_OpenCases_verdict_1;
        foreach(string line in new[]{LocalData.S_OpenCases_Run_147,LocalData.S_OpenCases_Run_148,LocalData.S_OpenCases_Run_149,LocalData.S_OpenCases_Run_150}){
            f.reply=DeepSeek.Json(new{action="clarify",reply=line});
            Require(tired.Run(b,f,CancellationToken.None).answer=="","privacy barrier");
        }
        foreach(string line in new[]{LocalData.S_OpenCases_Run_151,LocalData.S_OpenCases_Run_152,LocalData.S_OpenCases_Run_153,LocalData.S_OpenCases_Run_154,LocalData.S_OpenCases_Run_155}){
            f.reply=DeepSeek.Json(new{action="banter",reply=line});
            Require(pair.Run(b,f,CancellationToken.None).answer=="",LocalData.S_OpenCases_Run_156);
        }
        f.reply=DeepSeek.Json(new{action="clarify",reply=LocalData.S_OpenCases_Run_157});
        Require(tired.Run(b,f,CancellationToken.None).clarification,LocalData.S_OpenCases_Run_158);
        f.reply=DeepSeek.Json(new{action="chat",reply=LocalData.S_OpenCases_Run_159});
        var clean=pair.Run(b,f,CancellationToken.None);
        Require(clean.answer==LocalData.S_OpenCases_Run_160&&clean.audit.Contains(LocalData.S_OpenCases_Run_161),"avoid imagined cause");
        f.reply="{\"action\":\"missing\"}";f.rescue=f.reply;
        var unsure=new Scenario{question=LocalData.S_OpenCases_Run_136}.Run(b,f,CancellationToken.None);
        Require(unsure.unresolved&&unsure.reviewOnly&&unsure.reason.Contains(LocalData.S_OpenCases_Run_6)&&unsure.answer.Contains(LocalData.S_OpenCases_Run_162),"duration fallback");
        var silent=new Scenario{question=LocalData.S_OpenCases_Run_136,peer=LocalData.S_OpenCases_Run_163}.Run(b,f,CancellationToken.None);
        Require(silent.answer=="",LocalData.S_OpenCases_Run_164);
        var gem=b.answers.FindIndex(x=>x.Contains(LocalData.S_OpenCases_Run_165));
        const string exactRate=LocalData.S_OpenCases_Run_166;
        Require(FactBoundary.Consistent(b,gem,-1,exactRate,b.answers[gem]),"written fixed rate");
        Require(!FactBoundary.Consistent(b,gem,-1,exactRate,LocalData.S_OpenCases_Run_167),"cap is not guarantee");
        Require(!FactBoundary.Consistent(b,gem,-1,exactRate.Replace(LocalData.S_OpenCases_Run_168,LocalData.S_OpenCases_Run_169),b.answers[gem]),"wrong percentage");
        Require(!FactBoundary.Consistent(b,gem,-1,exactRate+LocalData.S_OpenCases_Run_170,b.answers[gem]),LocalData.S_OpenCases_Run_171);
        foreach(string x in new[]{LocalData.S_OpenCases_Run_172,LocalData.S_OpenCases_Run_173,LocalData.S_OpenCases_Run_174}){
            f.reply=DeepSeek.Json(new{action="chat",reply=x});
            Require(pair.Run(b,f,CancellationToken.None).answer==x,"complete expression "+x);
        }
        foreach(string x in new[]{"1+1=3","2+0=2",LocalData.S_OpenCases_Run_175,"1+1=2.5",LocalData.S_OpenCases_Run_176,LocalData.S_OpenCases_Run_177,LocalData.S_OpenCases_Run_178,"1-1=2",LocalData.S_OpenCases_Run_179,LocalData.S_OpenCases_Run_180}){
            f.reply=DeepSeek.Json(new{action="chat",reply=x});
            Require(pair.Run(b,f,CancellationToken.None).answer=="",LocalData.S_OpenCases_Run_181+x);
        }
        f.reply=DeepSeek.Json(new{action="chat",reply=LocalData.S_OpenCases_Run_182});
        Require(new Scenario{question=LocalData.S_OpenCases_Run_183}.Run(b,f,CancellationToken.None).answer.Contains("-2"),"negative answer");
        string recipe=LocalData.S_OpenCases_Run_184;
        Require(!FactBoundary.Consistent(b,gem,-1,recipe,b.answers[gem]),LocalData.S_OpenCases_Run_185);
        var cleaned=FactBoundary.CheckYield(recipe,b.answers[gem]);
        Require(cleaned.EndsWith(LocalData.S_OpenCases_Run_186)&&cleaned.Contains(LocalData.S_OpenCases_Run_187)&&FactBoundary.Consistent(b,gem,-1,cleaned,b.answers[gem]),LocalData.S_OpenCases_Run_188);
        var timeline=new Timeline("32");
        Func<string,string,Row> msg=(p,x)=>new Row{nick=p,avatar="a"+p,key=(++index).ToString(),role=LocalData.S_OpenCases_Run_1,text=x,type="ChatTextItemView"};
        timeline.Add(msg(LocalData.S_OpenCases_Run_5,LocalData.S_OpenCases_Run_189),now);
        var active=timeline.Next(now.AddSeconds(5));
        int rev=timeline.Revision;
        timeline.Add(msg(LocalData.S_OpenCases_Run_7,LocalData.S_OpenCases_Run_190),now.AddSeconds(6));
        Require(!timeline.ChangedSince(active,rev),"independent question");
        Require(timeline.Context(active,now.AddSeconds(7),x=>false).Single().subject==LocalData.S_OpenCases_Run_60,"subject hint");
        timeline.Add(msg(LocalData.S_OpenCases_Run_21,LocalData.S_OpenCases_Run_191),now.AddSeconds(7));
        Require(timeline.ChangedSince(active,rev),"possible peer answer");
        Require(!Timeline.Closed(new[]{new ContextLine{text=LocalData.S_OpenCases_Run_192,who=LocalData.S_OpenCases_Run_193,when=LocalData.S_OpenCases_Run_194},new ContextLine{text=LocalData.S_OpenCases_Run_195,who=LocalData.S_OpenCases_Run_193,when=LocalData.S_OpenCases_Run_194}}),LocalData.S_OpenCases_Run_196);
        f.reply=DeepSeek.Json(new{action="answer",audience="peer",reply=LocalData.S_OpenCases_Run_197});
        Require(turn("32",LocalData.S_OpenCases_Run_21,LocalData.S_OpenCases_Run_198).kind==LocalData.S_OpenCases_Run_199,"no imaginary history");
        Require(turn("32",LocalData.S_OpenCases_Run_26,LocalData.S_OpenCases_Run_200).kind==LocalData.S_OpenCases_Run_199,LocalData.S_OpenCases_Run_201);
        var store=new SceneQueue();var firstScene=System.Threading.Tasks.Task.FromResult(LocalData.S_OpenCases_Run_202);
        store.Put(LocalData.S_OpenCases_Run_5,now,firstScene);
        Require(store.Take(LocalData.S_OpenCases_Run_7,now)==null,LocalData.S_OpenCases_Run_203);
        Require(store.Take(LocalData.S_OpenCases_Run_5,now).Result==LocalData.S_OpenCases_Run_202&&store.Take(LocalData.S_OpenCases_Run_5,now)==null,"scene consumed once");
        store.Put(LocalData.S_OpenCases_Run_5,now,firstScene);
        Require(store.Take(LocalData.S_OpenCases_Run_5,now.AddSeconds(66))==null,"expiring image");
        var visual=msg(LocalData.S_OpenCases_Run_5,LocalData.S_OpenCases_Run_204);visual.visual=LocalData.S_OpenCases_Run_202;
        f.reply=DeepSeek.Json(new{action="clarify",reply=LocalData.S_OpenCases_Run_205,audience="bot"});
        var decision=brain.Decide(policy,LocalData.S_OpenCases_Run_206,visual,now);
        Require(f.seen.Contains(LocalData.S_OpenCases_Run_202)&&decision.noLearn,LocalData.S_OpenCases_Run_207);
        var pixels=new Picture{w=500,h=200,data=new byte[500*200*4]};
        for(int y=34;y<170;y++)for(int x=75;x<223;x++)pixels.data[(y*500+x)*4+1]=255;
        var box=new System.Drawing.Rectangle(0,0,500,200);
        var media=new Row{icon=new System.Drawing.Rectangle(20,10,36,36),role=LocalData.S_OpenCases_Run_1,listed=true,type="ChatVideoItemView",text=LocalData.S_OpenCases_Run_208};
        var crop=SceneImage.Crop(pixels,box,media,1);
        Require(media.Media&&media.Video&&crop!=null&&crop.frames.Length==1,"cover recognition");
        Require(DeepSeek.PackImages(SceneImage.Prompt,crop.Blocks()).Contains(LocalData.S_OpenCases_Run_209),"inline jpeg");
        using(var stream=new System.IO.MemoryStream(crop.frames[0]))
        using(var picture=System.Drawing.Image.FromStream(stream))
            Require(picture.Width<=154&&picture.Height<=138,LocalData.S_OpenCases_Run_210);
        media.isolated=true;
        Require(SceneImage.Crop(pixels,box,media,1)==null&&!msg(LocalData.S_OpenCases_Run_5,LocalData.S_OpenCases_Run_211).Media,LocalData.S_OpenCases_Run_212);
        Require(SceneImage.FitsVideo(100000000,60)&&!SceneImage.FitsVideo(100000001,60)&&!SceneImage.FitsVideo(900,60.001)&&!SceneImage.FitsVideo(3500000000L,1),"video bounds");
        Require(!media.ClipAllowed,"download blocked");media.text=LocalData.S_OpenCases_Run_213;Require(media.ClipAllowed,"one minute");media.text=LocalData.S_OpenCases_Run_214;Require(!media.ClipAllowed,"too long");
        var cut=SceneImage.SelectFrames(Enumerable.Range(0,60).Select(i=>(double)(i==33?100:i)).ToList(),8);
        Require(cut.Length==8&&cut[0]==0&&cut[7]==59&&cut.Contains(33),"temporal sampling");
        string budgetPath=System.IO.Path.Combine(System.IO.Path.GetTempPath(),"budget-"+Guid.NewGuid().ToString("N"));
        try{
            string info;
            var budget=new ScreenBudget(budgetPath);
            for(int i=0;i<40;i++){
                DateTime at=now.AddMinutes(6*i);
                Require(budget.Reserve("id"+i,true,at,out info)&&((info==LocalData.S_OpenCases_Run_215)==(i<6)),"rolling video quota");
                Require(!new ScreenBudget(budgetPath).Reserve("id"+i,true,at,out info),"persistent duplicate");
            }
            Require(!budget.Reserve("extra",false,now.AddHours(6),out info),"rolling day");
            Require(budget.Reserve("renew",false,now.AddHours(25),out info),"window rolled");
            for(int i=0;i<3;i++)Require(budget.Reserve("rapid"+i,false,now.AddHours(25),out info),"burst");
            Require(!budget.Reserve("fast",false,now.AddHours(25),out info),"burst stop");
            for(int i=0;i<8;i++)Require(budget.Reserve("hour"+i,false,now.AddHours(25).AddMinutes(1+i),out info),"hour");
            Require(!budget.Reserve("hourmax",false,now.AddHours(25).AddMinutes(50),out info),"hour stop");
        }finally{if(System.IO.File.Exists(budgetPath))System.IO.File.Delete(budgetPath);}
        Require(Guidance.RelevantClaim(LocalData.S_OpenCases_Run_216,LocalData.S_OpenCases_Run_217),"peer account answer");
        Require(!Guidance.RelevantClaim(LocalData.S_OpenCases_Run_218,LocalData.S_OpenCases_Run_217),LocalData.S_OpenCases_Run_219);
        f.reply=DeepSeek.Json(new{action="answered"});
        Require(new Scenario{question=LocalData.S_OpenCases_Run_220,peer=LocalData.S_OpenCases_Run_216}.Run(b,f,CancellationToken.None).kind==LocalData.S_OpenCases_Run_199,"customer answered");
        f.reply=DeepSeek.Json(new{action="answer",id=-1,reply=LocalData.S_OpenCases_Run_221});
        var corrected=new Scenario{question=LocalData.S_OpenCases_Run_189}.Run(b,f,CancellationToken.None);
        Require(corrected.answer.Contains(LocalData.S_OpenCases_Run_222)&&!corrected.answer.Contains(LocalData.S_OpenCases_Run_223),"verified pc answer");
        f.reply=DeepSeek.Json(new{action="assist",reply=LocalData.S_OpenCases_Run_224});
        var birthSkill=new Scenario{question=LocalData.S_OpenCases_Run_225}.Run(b,f,CancellationToken.None);
        Require(!birthSkill.answer.Contains(LocalData.S_OpenCases_Run_226)&&birthSkill.answer.Contains(LocalData.S_OpenCases_Run_227),"unknown skill cause");
        var observed=msg(LocalData.S_OpenCases_Run_7,LocalData.S_OpenCases_Run_228);observed.visual=LocalData.S_OpenCases_Run_229;
        f.reply=DeepSeek.Json(new{action="assist",reply=LocalData.S_OpenCases_Run_230});
        var observedPlan=brain.Decide(policy,LocalData.S_OpenCases_Run_231,observed,now);
        Require(observedPlan.answer.Contains("75%")&&observedPlan.noLearn,"visual number");
        foreach(int mode in new[]{0,1,2}){
            var data=new float[16000*4];
            double[] song={261.6,293.66,329.63,349.23,392,440,493.88,523.25};
            for(int i=0;i<data.Length;i++){
                double t=i/16000.0,hz=mode==2?song[i/8000]:1000;
                double noteValue=Math.Sin(t*hz*Math.PI*2);
                if(mode==2)noteValue=(noteValue+.3*Math.Sin(t*hz*Math.PI*4)+.4*Math.Sin(t*hz*Math.PI*6))*Math.Exp(-3*(t%.5));
                data[i]=mode==0?0:(float)(.38*noteValue);
            }
            bool speech;
            var classification=Audio32.Classify(data,out speech);
            Require(classification.Contains(new[]{LocalData.S_OpenCases_Run_232,LocalData.S_OpenCases_Run_233,LocalData.S_OpenCases_Run_234}[mode])&&!speech,"audio control "+mode);
        }
        Console.WriteLine("Open help checks: "+n);
    }
}
