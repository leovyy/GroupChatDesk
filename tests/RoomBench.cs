using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;


partial class RoomBench {
    static Book book;
    static int assertions;
    static string Short(string s,int max=80){return s.Length<=max?s:s.Substring(0,max)+"…";}
    static void Expect(bool ok,string label){
        assertions++;if(!ok)throw new Exception(label);
    }
    class Stub:Model {
        public readonly List<Dictionary<string,object>> requests=new List<Dictionary<string,object>>();
        public readonly List<string> guides=new List<string>(),bodies=new List<string>();
        public readonly Queue<string> script=new Queue<string>();
        public bool verbose=true;
        public static string Plan(string text,string kind="help",string rid="",string evidence="",string move="solve"){
            return DeepSeek.Json(new{action=kind,target="me",timing="join",tone=LocalData.S_RoomBench_Plan_1,move=move,reply=text,@ref=rid,quote=evidence});
        }
        public string Ask(string system,object payload,CancellationToken token){
            string json=DeepSeek.Json(payload);
            var body=new JavaScriptSerializer().Deserialize<Dictionary<string,object>>(json);
            requests.Add(body);guides.Add(system);bodies.Add(json);
            string request=DeepSeek.Pack(system,payload);
            if(verbose){
                Console.WriteLine(LocalData.S_RoomBench_Ask_1,Short((string)body["question"],22),Encoding.UTF8.GetByteCount(request),
                   String.Join(" ",Regex.Matches(json,LocalData.S_RoomBench_Ask_2).Cast<Match>().Select(x=>x.Groups[1].Value)),
                   String.Join(" ",body.Select(x=>new{key=x.Key,count=DeepSeek.Json(x.Value).Length}).Where(x=>x.count>100).Select(x=>x.key+"="+x.count)));
            }
            if(script.Count==0)throw new InvalidOperationException("Unscripted call for "+Short((string)body["question"]));
            return script.Dequeue();
        }
    }
    static List<Playback.Seen> Replay(Stub model,string[] lines,params string[] replies){
        foreach(var x in replies)model.script.Enqueue(x);
        var seen=new List<Playback.Seen>();
        var exercise=new Practice54(book,model,()=>false,t=>seen.Add(t),CancellationToken.None);
        exercise.Run(lines);
        if(model.verbose)foreach(var t in seen)Console.WriteLine(t.prompt+" | "+t.action+" | "+t.why+" | "+Regex.Replace(t.line??"",LocalData.S_RoomBench_Replay_1,LocalData.S_RoomBench_Replay_2));
        Expect(seen.Count==lines.Length&&exercise.pause=="","practice completed");
        return seen;
    }
    static string Droid(string line=LocalData.S_RoomBench_Droid_1){return Stub.Plan(line,"fact",LocalData.S_RoomBench_Droid_2,LocalData.S_RoomBench_Droid_3);}
    static string PC(){return Stub.Plan(LocalData.S_RoomBench_PC_1,"fact",LocalData.S_RoomBench_Droid_2,LocalData.S_RoomBench_Droid_3);}
    static string Apple(){return Stub.Plan(LocalData.S_RoomBench_Apple_1,"fact",LocalData.S_RoomBench_Droid_2,LocalData.S_RoomBench_Apple_2);}
    static string Chat(string line){return Stub.Plan(line,"talk","","","joke");}
    static string Question(string line){return Stub.Plan(line,"help","","","ask");}
    static void FirstLook(){
        var model=new Stub();
        var trial=Replay(model,new[]{LocalData.S_RoomBench_FirstLook_1,LocalData.S_RoomBench_FirstLook_2,LocalData.S_RoomBench_FirstLook_3,LocalData.S_RoomBench_FirstLook_4,LocalData.S_RoomBench_FirstLook_5,LocalData.S_RoomBench_FirstLook_6,LocalData.S_RoomBench_FirstLook_7,LocalData.S_RoomBench_FirstLook_8,LocalData.S_RoomBench_FirstLook_9},
            Question(LocalData.S_RoomBench_FirstLook_10),Chat(LocalData.S_RoomBench_FirstLook_11),Droid(),
            Question(LocalData.S_RoomBench_FirstLook_12),Question(LocalData.S_RoomBench_FirstLook_13),Question(LocalData.S_RoomBench_FirstLook_14),Chat(LocalData.S_RoomBench_FirstLook_15),Chat(LocalData.S_RoomBench_FirstLook_16),Chat(LocalData.S_RoomBench_FirstLook_17));
        Expect(trial[0].action==LocalData.S_RoomBench_FirstLook_18&&trial[1].action==LocalData.S_RoomBench_FirstLook_18&&trial[2].line.EndsWith("/android"),LocalData.S_RoomBench_FirstLook_19);
        Expect(!trial.Where((x,i)=>i!=2).Any(x=>x.line.Contains(LocalData.S_RoomBench_FirstLook_20)),"no address to a peer");
        Expect(!model.bodies.Any(x=>x.Contains(LocalData.S_RoomBench_FirstLook_21)),LocalData.S_RoomBench_FirstLook_22);
        string[] qs={LocalData.S_RoomBench_FirstLook_23,LocalData.S_RoomBench_FirstLook_24,LocalData.S_RoomBench_FirstLook_25,LocalData.S_RoomBench_FirstLook_26,LocalData.S_RoomBench_FirstLook_27,LocalData.S_RoomBench_FirstLook_28,LocalData.S_RoomBench_FirstLook_29,LocalData.S_RoomBench_FirstLook_30,LocalData.S_RoomBench_FirstLook_31,LocalData.S_RoomBench_FirstLook_32,LocalData.S_RoomBench_FirstLook_33,LocalData.S_RoomBench_FirstLook_34,LocalData.S_RoomBench_FirstLook_35,LocalData.S_RoomBench_FirstLook_36,LocalData.S_RoomBench_FirstLook_37};
        foreach(string q in qs){
            var s=new Stub();s.script.Enqueue(DeepSeek.Json(new{action="listen",silence="peer",target="peer",timing="listen",move="aside",tone=LocalData.S_RoomBench_FirstLook_38,reply=""}));
            var d=new Demo53(book,new MemoryBank()){now=DateTime.UtcNow};
            var work=new Brain(book,s,CancellationToken.None,d.memory);
            work.Decide(new Policy(book),d.room,d.Say(LocalData.S_RoomBench_FirstLook_39,q),d.now,new ContextLine[0]);
        }
    }
    static int Main(string[] args){
        try{
            Console.OutputEncoding=new UTF8Encoding(false);Pilot52.Current=new Pilot52();
            book=new Book(LocalData.S_RoomBench_Main_1).Attach50();
            if(args.Length==0)FirstLook();else More(args);
            Console.WriteLine("PASS "+assertions+LocalData.S_RoomBench_Main_2);return 0;
        }catch(Exception ex){Console.WriteLine(ex.ToString());return 1;}
    }
    static void More(string[] args){
        if(args[0]=="--chapters"){ChapterAudit();return;}
        if(args[0]=="--flow"){FlowChecks();SourceChecks();return;}
        if(args[0]=="--levels"){LevelChecks();return;}
        if(args[0]=="--voice"){VoiceChecks();return;}
        if(args[0]=="--explain"){
            foreach(string line in System.IO.File.ReadAllLines(LocalData.S_RoomBench_More_1,Encoding.UTF8).Where(s=>s.StartsWith(LocalData.S_RoomBench_More_2))){
                var q=line.Split('\t')[2];
                Console.WriteLine(q+" | "+String.Join(" ",book.guide541.Find(q).Take(4).Select(t=>book.refs[t.part.id]+"/"+Short(t.part.title==""?t.part.raw.Split('\n')[0]:t.part.title,9)+"="+t.score.ToString("0"))));
            }
            return;
        }
        throw new ArgumentException("unknown suite");
    }
    static void ChapterAudit(){
        var all=new List<string[]>();
        var codec=new JavaScriptSerializer();
        var raw=System.IO.File.ReadAllLines(LocalData.S_RoomBench_More_1,Encoding.UTF8);
        foreach(var line in raw.Where(x=>x.Contains("\t"))){
            var parts=line.Split('\t');
            var model=new Stub{verbose=false};
            model.script.Enqueue(DeepSeek.Json(new{action="listen",silence="peer",target="peer",timing="listen",move="aside",tone=LocalData.S_RoomBench_FirstLook_38,reply=""}));
            var demo=new Demo53(book,new MemoryBank()){now=DateTime.UtcNow};
            var work=new Brain(book,model,CancellationToken.None,demo.memory);
            var decision=work.Decide(new Policy(book),demo.room,demo.Say(LocalData.S_RoomBench_FirstLook_39,parts[2]),demo.now,new ContextLine[0]);
            Expect(model.requests.Count==1,"missing prompt "+parts[2]+" "+decision.kind);
            var p=model.requests[0];
            var ids=Regex.Matches(DeepSeek.Json(p["knowledge"]),LocalData.S_RoomBench_Ask_2).Cast<Match>().Select(x=>x.Groups[1].Value).ToArray();
            int index=Array.IndexOf(ids,parts[1])+1;
            var bytes=Encoding.UTF8.GetByteCount(DeepSeek.Pack(model.guides[0],p));
            int refindex=book.refs.IndexOf(parts[1]);
            if(refindex>=0&&!book.answers[refindex].Contains(parts[3]))Console.WriteLine("FIXTURE "+parts[1]+" "+parts[3]+" "+parts[2]);
            var docs=codec.Deserialize<Dictionary<string,object>[]>(DeepSeek.Json(p["knowledge"]));
            bool has=index>0&&docs.Any(x=>x.ContainsKey("refId")&&String.Equals(x["refId"],parts[1])&&
                x.ContainsKey("facts")&&DeepSeek.Json(x["facts"]).Contains(parts[3]));
            var record=new[]{parts[0],parts[1],parts[2],index.ToString(),String.Join(" ",ids),bytes.ToString(),has?"1":"0"};
            all.Add(record);
            Console.WriteLine("Q\t"+String.Join("\t",record));
        }
        foreach(var batch in all.GroupBy(x=>x[0]))
            Console.WriteLine(batch.Key+" n="+batch.Count()+" top1="+batch.Count(x=>x[3]=="1")+" top3="+batch.Count(x=>x[3]!="0"&&int.Parse(x[3])<=3)+" any="+batch.Count(x=>x[3]!="0")+" empty="+batch.Count(x=>x[4]=="")+" B="+batch.Sum(x=>int.Parse(x[5])));
    }
    static void FlowChecks(){
        const string question=LocalData.S_RoomBench_FlowChecks_1;
        var sim=new Demo53(book,new MemoryBank());
        var d=sim.now;
        var held=new Owed53();
        foreach(var raw in new[]{question,LocalData.S_RoomBench_FlowChecks_2,LocalData.S_RoomBench_FlowChecks_3,LocalData.S_RoomBench_FlowChecks_4,LocalData.S_RoomBench_FlowChecks_5,LocalData.S_RoomBench_FlowChecks_6,LocalData.S_RoomBench_FlowChecks_7,LocalData.S_RoomBench_FlowChecks_8,LocalData.S_RoomBench_FlowChecks_9,LocalData.S_RoomBench_FlowChecks_10,LocalData.S_RoomBench_FlowChecks_11}){
            var ask=sim.Say(LocalData.S_RoomBench_FirstLook_39,raw);
            Expect(Inbox52.CheckSilent(ask,LocalData.S_RoomBench_FlowChecks_12,LocalData.S_RoomBench_FlowChecks_13),"visible request "+raw);
            held.Note(sim.room,ask,LocalData.S_RoomBench_FlowChecks_12,LocalData.S_RoomBench_FlowChecks_13,d);
            foreach(var n in new[]{LocalData.S_RoomBench_FlowChecks_14,LocalData.S_RoomBench_FlowChecks_15,LocalData.S_RoomBench_FlowChecks_16,LocalData.S_RoomBench_FlowChecks_17,LocalData.S_RoomBench_FlowChecks_18,LocalData.S_RoomBench_FlowChecks_19,LocalData.S_RoomBench_FlowChecks_20}){
                var nudge=sim.Say(LocalData.S_RoomBench_FirstLook_39,n);
                Expect(held.For(sim.room,nudge,d)==raw,LocalData.S_RoomBench_FlowChecks_21+n);
                Expect(held.For(sim.room,sim.Say(LocalData.S_RoomBench_FlowChecks_22,n),d)==""&&held.For(LocalData.S_RoomBench_FlowChecks_23,nudge,d)=="",LocalData.S_RoomBench_FlowChecks_24);
                nudge.isolated=true;Expect(held.For(sim.room,nudge,d)=="","uncertain actor");nudge.isolated=false;
            }
            foreach(string ordinary in new[]{LocalData.S_RoomBench_FlowChecks_25,LocalData.S_RoomBench_FlowChecks_26,LocalData.S_RoomBench_FlowChecks_27,LocalData.S_RoomBench_FlowChecks_28,LocalData.S_RoomBench_FlowChecks_29,LocalData.S_RoomBench_FlowChecks_30,LocalData.S_RoomBench_FlowChecks_31,LocalData.S_RoomBench_FlowChecks_32})
                Expect(held.For(sim.room,sim.Say(LocalData.S_RoomBench_FirstLook_39,ordinary),d)=="",LocalData.S_RoomBench_FlowChecks_33);
            held.Close(ask.Binding(sim.room));
            Expect(held.For(sim.room,sim.Say(LocalData.S_RoomBench_FirstLook_39,LocalData.S_RoomBench_FlowChecks_14),d)=="",LocalData.S_RoomBench_FlowChecks_34);
        }
        foreach(var s in new[]{LocalData.S_RoomBench_FlowChecks_35,LocalData.S_RoomBench_FlowChecks_36,LocalData.S_RoomBench_FlowChecks_37,LocalData.S_RoomBench_FlowChecks_38,LocalData.S_RoomBench_FlowChecks_39,LocalData.S_RoomBench_FlowChecks_40,LocalData.S_RoomBench_FlowChecks_41,LocalData.S_RoomBench_FlowChecks_42,LocalData.S_RoomBench_FlowChecks_43,LocalData.S_RoomBench_FlowChecks_44,LocalData.S_RoomBench_FlowChecks_45,LocalData.S_RoomBench_FlowChecks_46,LocalData.S_RoomBench_FlowChecks_47})
            Expect(!Rhythm.BriefRequest(s),"not a request "+s);
        foreach(var s in new[]{LocalData.S_RoomBench_FlowChecks_48,LocalData.S_RoomBench_FlowChecks_49,LocalData.S_RoomBench_FlowChecks_50,LocalData.S_RoomBench_FlowChecks_51,LocalData.S_RoomBench_FlowChecks_52}){
            held.Clear();held.Note(sim.room,sim.Say(LocalData.S_RoomBench_FirstLook_39,question),LocalData.S_RoomBench_FlowChecks_12,s,d);
            Expect(held.For(sim.room,sim.Say(LocalData.S_RoomBench_FirstLook_39,LocalData.S_RoomBench_FlowChecks_53),d)=="",LocalData.S_RoomBench_FlowChecks_54);
        }
        var barrier=new Timeline(sim.room);
        barrier.OnBarrier+=held.Clear;
        var first=sim.Say(LocalData.S_RoomBench_FirstLook_39,question);
        var ping=sim.Say(LocalData.S_RoomBench_FirstLook_39,LocalData.S_RoomBench_FlowChecks_14);
        held.Note(sim.room,first,LocalData.S_RoomBench_FlowChecks_12,LocalData.S_RoomBench_FlowChecks_13,d.AddSeconds(42),d);
        Expect(held.For(sim.room,ping,d.AddSeconds(65))==question,LocalData.S_RoomBench_FlowChecks_55);
        Expect(held.For(sim.room,ping,d.AddSeconds(76))=="",LocalData.S_RoomBench_FlowChecks_56);
        held.Note(sim.room,first,LocalData.S_RoomBench_FlowChecks_12,LocalData.S_RoomBench_FlowChecks_13,d.AddSeconds(82),d);
        Expect(held.For(sim.room,ping,d.AddSeconds(83))=="",LocalData.S_RoomBench_FlowChecks_57);
        held.Note(sim.room,first,LocalData.S_RoomBench_FlowChecks_12,LocalData.S_RoomBench_FlowChecks_13,d);
        barrier.Barrier();
        Expect(held.For(sim.room,ping,d)=="",LocalData.S_RoomBench_FlowChecks_58);
        held.Note(sim.room,first,LocalData.S_RoomBench_FlowChecks_12,LocalData.S_RoomBench_FlowChecks_13,d);
        barrier.Own51(new Row{role=LocalData.S_RoomBench_FlowChecks_59,text=LocalData.S_RoomBench_FlowChecks_60,type="ChatTextItemView",key="hand"});
        Expect(held.For(sim.room,ping,d)=="",LocalData.S_RoomBench_FlowChecks_61);
        foreach(var s in new[]{LocalData.S_RoomBench_FlowChecks_62,LocalData.S_RoomBench_FlowChecks_63,LocalData.S_RoomBench_FlowChecks_64,LocalData.S_RoomBench_FlowChecks_65,LocalData.S_RoomBench_FlowChecks_16,LocalData.S_RoomBench_FlowChecks_66}){
            held.Note(sim.room,sim.Say(LocalData.S_RoomBench_FirstLook_39,s),LocalData.S_RoomBench_FlowChecks_12,LocalData.S_RoomBench_FlowChecks_13,d);
            Expect(held.For(sim.room,ping,d)=="",LocalData.S_RoomBench_FlowChecks_67+s);
        }
        foreach(string variant in new[]{"normal","changing","barrier","retry","stopped","unclear","otherOwner","disabled","expired","locked","private","unsafe","closed","held","resolved"}){
            var f=new Timeline(sim.room){Prioritize54=true,Adaptive541=true,Brief541=variant!="disabled"};
            var a=sim.Say(LocalData.S_RoomBench_FirstLook_39,variant=="locked"?LocalData.S_RoomBench_FlowChecks_68:variant=="private"?LocalData.S_RoomBench_FlowChecks_69:variant=="unsafe"?LocalData.S_RoomBench_FlowChecks_65:question);
            a.arrived=d;f.Add(a,d);
            var t=f.Next(d.AddSeconds(6));Expect(t!=null,"queue");
            f.Add(sim.Say(LocalData.S_RoomBench_FlowChecks_70,LocalData.S_RoomBench_FlowChecks_71),d.AddSeconds(10));
            if(variant=="barrier")f.Barrier();
            if(variant=="changing")f.Add(sim.Say(LocalData.S_RoomBench_FirstLook_39,LocalData.S_RoomBench_FlowChecks_72),d.AddSeconds(12));
            if(variant=="retry")t.retry42.count=1;
            if(variant=="unclear")t.row.isolated=true;
            if(variant=="otherOwner")t.person="other";
            if(variant=="closed")t.closed=true;
            if(variant=="held")t.row.listed=false;
            held.Clear();
            held.Interrupted541(sim.room,f,t,d.AddSeconds(35));
            if(variant=="stopped")held.Clear();
            if(variant=="resolved")held.Close(a.Binding(sim.room));
            var n=sim.Say(LocalData.S_RoomBench_FirstLook_39,LocalData.S_RoomBench_FlowChecks_73);Expect(held.For(sim.room,n,d.AddSeconds(39))=="",LocalData.S_RoomBench_FlowChecks_74);
            n=sim.Say(LocalData.S_RoomBench_FirstLook_39,LocalData.S_RoomBench_FlowChecks_14);string prior=held.For(sim.room,n,d.AddSeconds(variant=="expired"?76:48));
            Expect(variant=="normal"?prior==question:prior=="","interrupted context "+variant);
            if(variant=="normal"){
                n.owed53=prior;n.arrived=d.AddSeconds(48);
                Stub m=new Stub{verbose=false};m.script.Enqueue(Question(LocalData.S_RoomBench_FirstLook_10));
                var agent=new Brain(book,m,CancellationToken.None,sim.memory);agent.Bind50(new Room50(sim.room));
                var answer=agent.Decide(new Policy(book),sim.room,n,n.arrived,new ContextLine[0]);
                Expect(m.bodies.Count==1&&m.bodies[0].Contains("\"unanswered\":\""+question+"\"")&&!m.bodies[0].Contains(LocalData.S_RoomBench_FirstLook_21)&&
                   answer.kind==LocalData.S_RoomBench_FirstLook_18&&answer.download541==null&&!answer.answer.Contains(LocalData.S_RoomBench_FirstLook_20),LocalData.S_RoomBench_FlowChecks_75);
                Expect(answer.askedDevice541!="",LocalData.S_RoomBench_FlowChecks_76);
                var initial=new ContextLine{when=LocalData.S_RoomBench_FlowChecks_77,who=LocalData.S_RoomBench_FlowChecks_78,text=question};
                var poke=new ContextLine{when=LocalData.S_RoomBench_FlowChecks_77,who=LocalData.S_RoomBench_FlowChecks_78,text=n.text};
                var other=new ContextLine{when=LocalData.S_RoomBench_FlowChecks_77,who=LocalData.S_RoomBench_FlowChecks_79,text=LocalData.S_RoomBench_FlowChecks_80};
                var same=new[]{initial,other,poke};
                string token=answer.askedDevice541;
                Expect(Download541.AfterReminder(book,LocalData.S_RoomBench_FlowChecks_81,token,n.text,same)!=null,LocalData.S_RoomBench_FlowChecks_82);
                foreach(string platform in new[]{LocalData.S_RoomBench_FlowChecks_83,LocalData.S_RoomBench_FlowChecks_84,LocalData.S_RoomBench_FlowChecks_85,LocalData.S_RoomBench_FlowChecks_86,LocalData.S_RoomBench_FlowChecks_87,LocalData.S_RoomBench_FlowChecks_88,LocalData.S_RoomBench_FlowChecks_14,LocalData.S_RoomBench_FlowChecks_89,LocalData.S_RoomBench_FlowChecks_90,LocalData.S_RoomBench_FlowChecks_91})
                    Expect(Download541.AfterReminder(book,platform,token,n.text,same)==null,LocalData.S_RoomBench_FlowChecks_92+platform);
                foreach(var drift in new[]{new[]{poke},new[]{initial},new[]{poke,initial},
                    new[]{initial,new ContextLine{when=LocalData.S_RoomBench_FlowChecks_77,who=LocalData.S_RoomBench_FlowChecks_78,text=LocalData.S_RoomBench_FlowChecks_93},poke},
                    new[]{new ContextLine{when=LocalData.S_RoomBench_FlowChecks_77,who=LocalData.S_RoomBench_FlowChecks_79,text=question},other,poke},
                    new[]{new ContextLine{when=LocalData.S_RoomBench_FlowChecks_77,who=LocalData.S_RoomBench_FlowChecks_78,text=LocalData.S_RoomBench_FlowChecks_94},poke},
                    new[]{initial,new ContextLine{when=LocalData.S_RoomBench_FlowChecks_95,who=LocalData.S_RoomBench_FlowChecks_78,text=n.text}}})
                    Expect(Download541.AfterReminder(book,LocalData.S_RoomBench_FlowChecks_96,token,n.text,drift)==null,LocalData.S_RoomBench_FlowChecks_97);
                Expect(Download541.DeviceQuestion(LocalData.S_RoomBench_FlowChecks_98,answer)==""&&
                    Download541.DeviceQuestion(LocalData.S_RoomBench_FlowChecks_99,answer)==""&&Download541.DeviceQuestion(LocalData.S_RoomBench_FlowChecks_100,answer)=="",LocalData.S_RoomBench_FlowChecks_101);
                var device=sim.Say(LocalData.S_RoomBench_FirstLook_39,LocalData.S_RoomBench_FlowChecks_81);
                var peer=sim.Say(LocalData.S_RoomBench_FlowChecks_22,LocalData.S_RoomBench_FlowChecks_81);
                m.script.Enqueue(Question(LocalData.S_RoomBench_FlowChecks_102));
                var notDelivered=agent.Decide(new Policy(book),sim.room,device,n.arrived.AddSeconds(2),same);
                Expect(notDelivered.download541==null,LocalData.S_RoomBench_FlowChecks_103);
                agent.Accept(answer,n.arrived.AddSeconds(3));agent.Echo43(answer,n.arrived.AddSeconds(3));
                m.script.Enqueue(Question(LocalData.S_RoomBench_FirstLook_13));
                var notMine=agent.Decide(new Policy(book),sim.room,peer,n.arrived.AddSeconds(4),same);
                Expect(notMine.download541==null,LocalData.S_RoomBench_FlowChecks_104);
                m.script.Enqueue(Droid());
                device=sim.Say(LocalData.S_RoomBench_FirstLook_39,LocalData.S_RoomBench_FlowChecks_105);
                var online=agent.Decide(new Policy(book),sim.room,device,n.arrived.AddSeconds(6),same);
                Expect(online.download541!=null&&online.answer.EndsWith("/android")&&!m.bodies.Any(x=>x.Contains(LocalData.S_RoomBench_FirstLook_21)),LocalData.S_RoomBench_FlowChecks_106);
                var send=new WindowTurn{first=n.arrived.AddSeconds(5),at=n.arrived.AddSeconds(5),person=device.Binding(sim.room),row=device,queue51=true};
                Expect(Session35.Block(send,online,n.arrived.AddSeconds(6))=="",LocalData.S_RoomBench_FlowChecks_107);
                send.person=peer.Binding(sim.room);
                Expect(Session35.Block(send,online,n.arrived.AddSeconds(6))!="",LocalData.S_RoomBench_FlowChecks_108);
                m.script.Enqueue(Question(LocalData.S_RoomBench_FlowChecks_109));
                var late=agent.Decide(new Policy(book),sim.room,sim.Say(LocalData.S_RoomBench_FirstLook_39,LocalData.S_RoomBench_FlowChecks_81),n.arrived.AddSeconds(79),same);
                Expect(late.download541==null,LocalData.S_RoomBench_FlowChecks_110);
            }
        }
        Console.WriteLine(LocalData.S_RoomBench_FlowChecks_111);
    }
    static void VoiceChecks(){
        var room=new Room50(LocalData.S_RoomBench_VoiceChecks_1);
        DateTime d=DateTime.UtcNow;
        Func<string,string,string,Plan> sent=(owner,line,move)=>new Plan(LocalData.S_RoomBench_FirstLook_18,LocalData.S_RoomBench_VoiceChecks_2){person=owner,move50=move,answer=line};
        bool mine;
        room.Sent(sent(LocalData.S_RoomBench_FirstLook_39,LocalData.S_RoomBench_VoiceChecks_3,"ask"),d);
        room.Sent(sent(LocalData.S_RoomBench_FlowChecks_22,LocalData.S_RoomBench_VoiceChecks_4,"ask"),d.AddSeconds(4));
        Expect(room.Open51(LocalData.S_RoomBench_FirstLook_39,d.AddSeconds(15),out mine).Contains(LocalData.S_RoomBench_FlowChecks_78)&&mine,LocalData.S_RoomBench_VoiceChecks_5);
        Expect(room.Open51(LocalData.S_RoomBench_FlowChecks_22,d.AddSeconds(15),out mine).Contains(LocalData.S_RoomBench_FlowChecks_78)&&mine,LocalData.S_RoomBench_VoiceChecks_6);
        Expect(room.Open51(LocalData.S_RoomBench_FlowChecks_70,d.AddSeconds(15),out mine).Contains(LocalData.S_RoomBench_VoiceChecks_7)&&!mine,LocalData.S_RoomBench_VoiceChecks_8);
        room.Sent(sent(LocalData.S_RoomBench_FlowChecks_22,LocalData.S_RoomBench_VoiceChecks_9,"joke"),d.AddSeconds(20));
        Expect(room.Open51(LocalData.S_RoomBench_FlowChecks_22,d.AddSeconds(21),out mine)==""&&!mine,"rhetorical joke");
        Expect(room.Open51(LocalData.S_RoomBench_FirstLook_39,d.AddSeconds(21),out mine)!=""&&mine,LocalData.S_RoomBench_VoiceChecks_10);
        Expect(room.Open51(LocalData.S_RoomBench_FirstLook_39,d.AddSeconds(97),out mine)==""&&!mine,"expired question");
        room.ClearPerson(LocalData.S_RoomBench_FirstLook_39);
        Expect(room.Open51(LocalData.S_RoomBench_FirstLook_39,d.AddSeconds(30),out mine)==""&&!mine,LocalData.S_RoomBench_VoiceChecks_11);
        var m=new Stub{verbose=false};
        string quote=LocalData.S_RoomBench_VoiceChecks_12;
        var trial=Replay(m,new[]{LocalData.S_RoomBench_VoiceChecks_13,LocalData.S_RoomBench_VoiceChecks_14,LocalData.S_RoomBench_VoiceChecks_15,LocalData.S_RoomBench_VoiceChecks_16,LocalData.S_RoomBench_VoiceChecks_17,LocalData.S_RoomBench_VoiceChecks_18},
            Stub.Plan(LocalData.S_RoomBench_VoiceChecks_19,"fact",LocalData.S_RoomBench_VoiceChecks_20,quote),
            Question(LocalData.S_RoomBench_VoiceChecks_21),
            Stub.Plan(LocalData.S_RoomBench_VoiceChecks_22,"fact",LocalData.S_RoomBench_VoiceChecks_20,quote),
            Question(LocalData.S_RoomBench_VoiceChecks_23),
            Chat(LocalData.S_RoomBench_VoiceChecks_24),Chat(LocalData.S_RoomBench_VoiceChecks_25));
        Func<int,string> evidence=i=>DeepSeek.Json(m.requests[i]["knowledge"]);
        Expect(m.requests.Count==6,LocalData.S_RoomBench_VoiceChecks_26);
        Expect(evidence(2).Contains(LocalData.S_RoomBench_VoiceChecks_20)&&!evidence(2).Contains(LocalData.S_RoomBench_VoiceChecks_27)&&m.bodies[2].Contains(LocalData.S_RoomBench_VoiceChecks_28),LocalData.S_RoomBench_VoiceChecks_29);
        Expect(trial[2].action==LocalData.S_RoomBench_FirstLook_18&&trial[2].line.Contains("+0"),LocalData.S_RoomBench_VoiceChecks_30);
        Expect(Enumerable.Range(3,3).All(x=>!evidence(x).Contains(LocalData.S_RoomBench_VoiceChecks_20)),"no crossed facts");
        foreach(var prompt in new[]{LocalData.S_RoomBench_VoiceChecks_31,LocalData.S_RoomBench_VoiceChecks_32,LocalData.S_RoomBench_VoiceChecks_33})
            Expect(Presence541.Cue(prompt,"",null,null,false,"").Contains(LocalData.S_RoomBench_VoiceChecks_34),LocalData.S_RoomBench_VoiceChecks_35+prompt);
        Expect(!Presence541.Cue(LocalData.S_RoomBench_VoiceChecks_36, "",null,null,false,"").Contains(LocalData.S_RoomBench_VoiceChecks_37),LocalData.S_RoomBench_VoiceChecks_38);
        Expect(Presence541.Cue(LocalData.S_RoomBench_VoiceChecks_39,"",null,null,false,"").Contains(LocalData.S_RoomBench_VoiceChecks_40),LocalData.S_RoomBench_VoiceChecks_41);
        Expect(!Presence541.OtherEchoes(LocalData.S_RoomBench_VoiceChecks_42)&&Presence541.OtherEchoes(LocalData.S_RoomBench_VoiceChecks_43),LocalData.S_RoomBench_VoiceChecks_44);
        var n=new Stub{verbose=false};
        Replay(n,new[]{LocalData.S_RoomBench_VoiceChecks_45,LocalData.S_RoomBench_VoiceChecks_46,LocalData.S_RoomBench_VoiceChecks_47},
            Question(LocalData.S_RoomBench_VoiceChecks_48),DeepSeek.Json(new{action="listen",target="peer",timing="listen",move="aside",reply="",silence="peer"}),Question(LocalData.S_RoomBench_VoiceChecks_49));
        Expect(n.bodies[1].Contains(LocalData.S_RoomBench_VoiceChecks_50)&&!n.guides[1].Contains(LocalData.S_RoomBench_VoiceChecks_51),LocalData.S_RoomBench_VoiceChecks_52);
        Expect(n.bodies[2].Contains(LocalData.S_RoomBench_VoiceChecks_53)&&n.guides[2].Contains(LocalData.S_RoomBench_VoiceChecks_51),LocalData.S_RoomBench_VoiceChecks_54);
        Console.WriteLine(LocalData.S_RoomBench_VoiceChecks_55);
    }
    static void LevelChecks(){
        var m=new Stub();
        var trial=Replay(m,new[]{LocalData.S_RoomBench_LevelChecks_1,LocalData.S_RoomBench_LevelChecks_2,LocalData.S_RoomBench_LevelChecks_3,LocalData.S_RoomBench_LevelChecks_4,LocalData.S_RoomBench_LevelChecks_5,LocalData.S_RoomBench_LevelChecks_6},
            Question(LocalData.S_RoomBench_LevelChecks_7),Question(LocalData.S_RoomBench_LevelChecks_8),
            Stub.Plan(LocalData.S_RoomBench_LevelChecks_9,"fact",LocalData.S_RoomBench_LevelChecks_10,LocalData.S_RoomBench_LevelChecks_11),
            Stub.Plan(LocalData.S_RoomBench_LevelChecks_12,"fact",LocalData.S_RoomBench_LevelChecks_13,LocalData.S_RoomBench_LevelChecks_14),
            Question(LocalData.S_RoomBench_LevelChecks_15),Question(LocalData.S_RoomBench_LevelChecks_16));
        Expect(m.requests.Count==6,LocalData.S_RoomBench_LevelChecks_17);
        Func<int,string> evidence=i=>DeepSeek.Json(m.requests[i]["knowledge"]);
        Expect(evidence(0).Contains(LocalData.S_RoomBench_VoiceChecks_27)&&evidence(0).Contains(LocalData.S_RoomBench_LevelChecks_10),"map variants");
        Expect(evidence(1).Contains(LocalData.S_RoomBench_LevelChecks_13)&&evidence(1).Contains(LocalData.S_RoomBench_LevelChecks_18),"loot variants");
        Expect(evidence(2).Contains(LocalData.S_RoomBench_LevelChecks_10)&&!evidence(2).Contains(LocalData.S_RoomBench_VoiceChecks_27)&&!evidence(2).Contains(LocalData.S_RoomBench_LevelChecks_13),LocalData.S_RoomBench_LevelChecks_19);
        Expect(evidence(3).Contains(LocalData.S_RoomBench_LevelChecks_13)&&!evidence(3).Contains(LocalData.S_RoomBench_LevelChecks_18)&&!evidence(3).Contains(LocalData.S_RoomBench_LevelChecks_10),"peer asks for drops");
        Expect(Enumerable.Range(4,2).All(i=>!Regex.IsMatch(evidence(i),LocalData.S_RoomBench_LevelChecks_20)),LocalData.S_RoomBench_LevelChecks_21);
        Expect(trial.All(x=>x.action==LocalData.S_RoomBench_FirstLook_18),"conversation blocked");
        var source=book.atlas;
        foreach(var s in new[]{LocalData.S_RoomBench_LevelChecks_22,LocalData.S_RoomBench_LevelChecks_23,LocalData.S_RoomBench_LevelChecks_24,"120",LocalData.S_RoomBench_LevelChecks_25,LocalData.S_RoomBench_LevelChecks_26}){
            var clue=source.ByLevel(s,LocalData.S_RoomBench_LevelChecks_27);
            Expect(clue!=null&&clue.ids.Length==1&&book.refs[clue.ids[0]]==LocalData.S_RoomBench_LevelChecks_10,"level clarification "+s);
        }
        foreach(string s in new[]{LocalData.S_RoomBench_LevelChecks_28,LocalData.S_RoomBench_LevelChecks_29,LocalData.S_RoomBench_LevelChecks_30,LocalData.S_RoomBench_LevelChecks_31,LocalData.S_RoomBench_LevelChecks_32,LocalData.S_RoomBench_LevelChecks_33,LocalData.S_RoomBench_LevelChecks_34,LocalData.S_RoomBench_LevelChecks_35})
            Expect(source.ByLevel(s,LocalData.S_RoomBench_LevelChecks_36)==null,LocalData.S_RoomBench_LevelChecks_37+s);
        var missing=source.ByLevel(LocalData.S_RoomBench_LevelChecks_38,LocalData.S_RoomBench_LevelChecks_36);
        Expect(missing!=null&&missing.ids.Length==0,"unknown variant");
        Expect(source.ByLevel(LocalData.S_RoomBench_LevelChecks_39,LocalData.S_RoomBench_LevelChecks_40)==null,LocalData.S_RoomBench_LevelChecks_41);
        var direct=source.ByLevel(LocalData.S_RoomBench_LevelChecks_42,"");
        Expect(direct!=null&&direct.ids.Length==1&&book.refs[direct.ids[0]]==LocalData.S_RoomBench_LevelChecks_18,LocalData.S_RoomBench_LevelChecks_43);
        string q=LocalData.S_RoomBench_LevelChecks_44;
        var brain=new Brain(book,new Stub(),CancellationToken.None,new MemoryBank());
        Expect(brain.Loot51(q,"")==-1&&book.refs[brain.Find50(q)[0]]==LocalData.S_RoomBench_LevelChecks_45,LocalData.S_RoomBench_LevelChecks_46);
    }
    static void SourceChecks(){
        int equipment=book.refs.IndexOf(LocalData.S_RoomBench_VoiceChecks_20);
        var v=book.guide541.Read(LocalData.S_RoomBench_SourceChecks_1,new List<int>{equipment});
        Expect(v.Has(equipment)&&v.Shown(equipment,LocalData.S_RoomBench_SourceChecks_2)&&!v.Shown(equipment,LocalData.S_RoomBench_SourceChecks_3),"verified excerpts");
        var model=new Stub{verbose=false};
        string ask=LocalData.S_RoomBench_SourceChecks_1;
        model.script.Enqueue(Stub.Plan(LocalData.S_RoomBench_VoiceChecks_20,"lookup"));
        model.script.Enqueue(Stub.Plan(LocalData.S_RoomBench_VoiceChecks_19,"fact",LocalData.S_RoomBench_VoiceChecks_20,LocalData.S_RoomBench_VoiceChecks_12));
        var d=new Demo53(book,new MemoryBank()){now=DateTime.UtcNow};
        var agent=new Brain(book,model,CancellationToken.None,d.memory);agent.Bind50(new Room50(d.room));
        var r=d.Say(LocalData.S_RoomBench_FirstLook_39,ask);
        var reply=agent.Decide(new Policy(book),d.room,r,d.now,new ContextLine[0]);
        Expect(model.bodies.Count==2&&model.bodies[0].Contains("\"excerpt\":true")&&!model.bodies[0].Contains(LocalData.S_RoomBench_SourceChecks_3)&&model.bodies[1].Contains(LocalData.S_RoomBench_SourceChecks_3)&&
            reply.kind==LocalData.S_RoomBench_FirstLook_18&&reply.id==equipment,LocalData.S_RoomBench_SourceChecks_4+reply.reason);
        foreach(var q in new[]{LocalData.S_RoomBench_SourceChecks_5,LocalData.S_RoomBench_SourceChecks_6,LocalData.S_RoomBench_SourceChecks_7}){
            var mock=new Stub{verbose=false};
            mock.script.Enqueue(Stub.Plan(LocalData.S_RoomBench_SourceChecks_8,"fact",LocalData.S_RoomBench_SourceChecks_9,LocalData.S_RoomBench_SourceChecks_10));
            var mind=new Brain(book,mock,CancellationToken.None,d.memory);mind.Bind50(new Room50(d.room));
            var m=d.Say(LocalData.S_RoomBench_FlowChecks_22,q);
            var p=mind.Decide(new Policy(book),d.room,m,d.now,new ContextLine[0]);
            var turn=new WindowTurn{first=d.now,at=d.now,person=m.Binding(d.room),row=m,queue51=true};
            Expect(p.id==book.refs.IndexOf(LocalData.S_RoomBench_SourceChecks_9)&&p.kind==LocalData.S_RoomBench_FirstLook_18&&Session35.Block(turn,p,d.now)==""&&!mock.guides[0].Contains(LocalData.S_RoomBench_SourceChecks_11)&&
                mock.bodies[0].Contains(LocalData.S_RoomBench_SourceChecks_12)&&mock.bodies[0].Contains(LocalData.S_RoomBench_SourceChecks_13),LocalData.S_RoomBench_SourceChecks_14+p.reason);
        }
        Expect(Talk42.Currency(LocalData.S_RoomBench_SourceChecks_15)&&!Talk42.Currency(LocalData.S_RoomBench_SourceChecks_16)&&Brain.Manual(LocalData.S_RoomBench_SourceChecks_17),LocalData.S_RoomBench_SourceChecks_18);
        Console.WriteLine(LocalData.S_RoomBench_SourceChecks_19);
    }
}
