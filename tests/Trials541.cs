using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Script.Serialization;

partial class Tests54 {
    static void Maintenance541(){
        var basis=DateTime.UtcNow.AddSeconds(-35);
        foreach(bool adaptive in new[]{false,true}){
            var flow=new Timeline(LocalData.S_Trials541_Maintenance541_1){Prioritize54=true,Adaptive541=adaptive};
            var a=R(1,"a",LocalData.S_Trials541_Maintenance541_2);a.arrived=basis;flow.Add(a,basis);
            var turn=flow.Next(basis.AddSeconds(3));turn.attempts=1;
            var b=R(2,"b",LocalData.S_Trials541_Maintenance541_3);b.arrived=basis.AddSeconds(4);flow.Add(b,b.arrived);
            Assert(flow.Retain51(turn,basis.AddSeconds(6)),LocalData.S_Trials541_Maintenance541_4);
            var head=flow.Next(basis.AddSeconds(9));
            Assert((head==turn)==adaptive,LocalData.S_Trials541_Maintenance541_5);
            var context=flow.Context(turn,basis.AddSeconds(9),p=>false);
            var tail=flow.Tail51(turn,flow.Revision,context);
            Assert((tail!=null)==adaptive,LocalData.S_Trials541_Maintenance541_6);
            if(adaptive){
                turn.checked51=tail;
                var story=F(a,b);var draft=P(turn,LocalData.S_Trials541_Maintenance541_7);
                Assert(Session35.Block(turn,draft,DateTime.UtcNow)!="","missing peer review");
                draft.reviewed51=true;turn.queue51=true;
                Assert(Session35.Block(turn,draft,DateTime.UtcNow)==""&&Session35.Match(story,turn),LocalData.S_Trials541_Maintenance541_8);
                var b2=R(2,"b",LocalData.S_Trials541_Maintenance541_9);b2.key=b.key;
                Assert(!Session35.Match(F(a,b2),turn),"last-moment edit");
                Assert(flow.Tail51(turn,flow.Revision,new ContextLine[0])==null,"omitted peer context");
                Assert(flow.Tail51(turn,flow.Revision-1,context)==null,LocalData.S_Trials541_Maintenance541_10);
                turn.attempts=3;
                Assert(flow.Retain51(turn,basis.AddSeconds(30))&&turn.checked51==null,LocalData.S_Trials541_Maintenance541_11);
                Assert(flow.Next(basis.AddSeconds(31))==turn,LocalData.S_Trials541_Maintenance541_12);
                turn.attempts=4;
                Assert(!flow.Retain51(turn,basis.AddSeconds(32)),LocalData.S_Trials541_Maintenance541_13);
                turn.attempts=1;
                Assert(!flow.Retain51(turn,basis.AddSeconds(42)),"keep existing expiry");
                flow.Barrier();
                Assert(!flow.Retain51(turn,basis.AddSeconds(33)),LocalData.S_Trials541_Maintenance541_14);
            }
        }
        foreach(string raw in new[]{LocalData.S_Trials541_Maintenance541_3,LocalData.S_Trials541_Maintenance541_15,LocalData.S_Trials541_Maintenance541_16})
            Assert(PublicGame54.Context541(raw),LocalData.S_Trials541_Maintenance541_17);
        foreach(string raw in new[]{LocalData.S_Trials541_Maintenance541_18,LocalData.S_Trials541_Maintenance541_19,LocalData.S_Trials541_Maintenance541_20,LocalData.S_Trials541_Maintenance541_21,LocalData.S_Trials541_Maintenance541_22,LocalData.S_Trials541_Maintenance541_23,LocalData.S_Trials541_Maintenance541_24,LocalData.S_Trials541_Maintenance541_25,LocalData.S_Trials541_Maintenance541_26})
            Assert(!PublicGame54.Context541(raw),LocalData.S_Trials541_Maintenance541_27);
        var quiet=new Timeline(LocalData.S_Trials541_Maintenance541_1){Prioritize54=true,Adaptive541=true};
        quiet.Add(R(4,"a",LocalData.S_Trials541_Maintenance541_28),basis);
        var passive=quiet.Next(basis.AddSeconds(5));int rev=quiet.Revision;
        quiet.Add(R(5,"b",LocalData.S_Trials541_Maintenance541_29),basis.AddSeconds(6));
        quiet.Add(R(6,"a",LocalData.S_Trials541_Maintenance541_30),basis.AddSeconds(7));
        Assert(quiet.KeepPassive54(passive,new Plan(LocalData.S_Trials541_Maintenance541_31,LocalData.S_Trials541_Maintenance541_32),rev)&&quiet.Pending==2,LocalData.S_Trials541_Maintenance541_33);
        Assert(!quiet.KeepPassive54(passive,new Plan(LocalData.S_Trials541_Maintenance541_34,LocalData.S_Trials541_Maintenance541_32),rev),LocalData.S_Trials541_Maintenance541_35);
        quiet.Add(R(7,"a",LocalData.S_Trials541_Maintenance541_36),basis.AddSeconds(10));
        Assert(!quiet.KeepPassive54(passive,new Plan(LocalData.S_Trials541_Maintenance541_31,LocalData.S_Trials541_Maintenance541_32),rev),LocalData.S_Trials541_Maintenance541_37);
        var book=new Book(LocalData.S_Trials541_Maintenance541_38).Attach50();
        var follow=Interaction54.Match(book,LocalData.S_Trials541_Maintenance541_39,"");
        Assert(follow!=null&&follow.before541==LocalData.S_Trials541_Maintenance541_40&&follow.after541==LocalData.S_Trials541_Maintenance541_41,LocalData.S_Trials541_Maintenance541_42);
        Assert(follow.Check(LocalData.S_Trials541_Maintenance541_43,false)!="",LocalData.S_Trials541_Maintenance541_44);
        foreach(string wrong in new[]{LocalData.S_Trials541_Maintenance541_45,LocalData.S_Trials541_Maintenance541_46,LocalData.S_Trials541_Maintenance541_47})
            Assert(follow.Check(wrong,false)!="",LocalData.S_Trials541_Maintenance541_48);
        foreach(string fine in new[]{LocalData.S_Trials541_Maintenance541_49,LocalData.S_Trials541_Maintenance541_50,LocalData.S_Trials541_Maintenance541_51,LocalData.S_Trials541_Maintenance541_52,LocalData.S_Trials541_Maintenance541_53,LocalData.S_Trials541_Maintenance541_54})
            Assert(follow.Check(fine,false)=="",LocalData.S_Trials541_Maintenance541_55);
        var challenge=Interaction54.Match(book,LocalData.S_Trials541_Maintenance541_56,LocalData.S_Trials541_Maintenance541_57);
        Assert(challenge!=null&&challenge.objection541&&!challenge.cue.Contains(LocalData.S_Trials541_Maintenance541_58),LocalData.S_Trials541_Maintenance541_59);
        string challengePrompt=Presence541.SkillGuide(challenge,false,false);
        Assert(!challengePrompt.Contains(LocalData.S_Trials541_Maintenance541_60)&&challengePrompt.Contains(LocalData.S_Trials541_Maintenance541_61),LocalData.S_Trials541_Maintenance541_62);
        Assert(Presence541.SkillGuide(challenge,false,true).Contains(LocalData.S_Trials541_Maintenance541_60),LocalData.S_Trials541_Maintenance541_63);
        Assert(Presence541.Cue(LocalData.S_Trials541_Maintenance541_64,LocalData.S_Trials541_Maintenance541_43,new string[0],challenge,true,LocalData.S_Trials541_Maintenance541_65).Contains(LocalData.S_Trials541_Maintenance541_66),LocalData.S_Trials541_Maintenance541_67);
        foreach(string line in new[]{LocalData.S_Trials541_Maintenance541_68,LocalData.S_Trials541_Maintenance541_69,LocalData.S_Trials541_Maintenance541_70,LocalData.S_Trials541_Maintenance541_71}){
            var advice=Presence541.Cue(line,LocalData.S_Trials541_Maintenance541_72,new[]{LocalData.S_Trials541_Maintenance541_73,LocalData.S_Trials541_Maintenance541_74},challenge,true,LocalData.S_Trials541_Maintenance541_65);
            Assert(Presence541.Vent(line)&&advice.Contains(LocalData.S_Trials541_Maintenance541_75)&&!advice.Contains(LocalData.S_Trials541_Maintenance541_76)&&!advice.Contains(LocalData.S_Trials541_Maintenance541_60),LocalData.S_Trials541_Maintenance541_77);
        }
        foreach(string line in new[]{LocalData.S_Trials541_Maintenance541_78,LocalData.S_Trials541_Maintenance541_79,LocalData.S_Trials541_Maintenance541_80,LocalData.S_Trials541_Maintenance541_81,LocalData.S_Trials541_Maintenance541_82})
            Assert(!Presence541.Vent(line),LocalData.S_Trials541_Maintenance541_83);
        var doubleAgent=new Model54();
        doubleAgent.Say(LocalData.S_Trials541_Maintenance541_84);doubleAgent.Say(LocalData.S_Trials541_Maintenance541_85);
        var voices=new List<Playback.Seen>();
        var practice=new Practice54(book,doubleAgent,()=>false,x=>voices.Add(x),System.Threading.CancellationToken.None);
        practice.Run(new[]{LocalData.S_Trials541_Maintenance541_86,LocalData.S_Trials541_Maintenance541_87});
        Assert(doubleAgent.calls==2&&voices.Count==2&&voices.All(x=>x.action==LocalData.S_Trials541_Maintenance541_34)&&doubleAgent.lastPrompt.Contains(LocalData.S_Trials541_Maintenance541_61)&&
            !doubleAgent.lastPrompt.Contains(LocalData.S_Trials541_Maintenance541_88)&&doubleAgent.lastPacket.Contains(LocalData.S_Trials541_Maintenance541_89)&&
            !doubleAgent.lastPacket.Contains(LocalData.S_Trials541_Maintenance541_90),LocalData.S_Trials541_Maintenance541_91);
        var fake=new Model54();
        fake.Say(LocalData.S_Trials541_Maintenance541_92);
        string caption=LocalData.S_Trials541_Maintenance541_93;
        foreach(string line in new[]{LocalData.S_Trials541_Maintenance541_94,caption}){
            fake.q.Enqueue(DeepSeek.Json(new{action="fact",reply=line,target="me",timing="join",tone=LocalData.S_Trials541_Maintenance541_95,move="solve",@ref=LocalData.S_Trials541_Maintenance541_96,quote=LocalData.S_Trials541_Maintenance541_97}));
        }
        fake.Say(LocalData.S_Trials541_Maintenance541_98);
        var outcome=new List<Playback.Seen>();
        var lab=new Practice54(book,fake,()=>false,x=>outcome.Add(x),System.Threading.CancellationToken.None);
        lab.Run(new[]{LocalData.S_Trials541_Maintenance541_99,LocalData.S_Trials541_Maintenance541_100,LocalData.S_Trials541_Maintenance541_101});
        Assert(outcome.Count==3&&outcome[0].action==LocalData.S_Trials541_Maintenance541_34&&outcome[1].line.StartsWith(caption)&&outcome[1].line.EndsWith("/android")&&
            !outcome[2].line.Contains(LocalData.S_Trials541_Maintenance541_102)&&fake.calls==4,LocalData.S_Trials541_Maintenance541_103);
        Assert(!fake.lastPacket.Contains(LocalData.S_Trials541_Maintenance541_104)&&!fake.lastPacket.Contains(caption),LocalData.S_Trials541_Maintenance541_105);
        var ask=new[]{new ContextLine{who=LocalData.S_Trials541_Maintenance541_106,when=LocalData.S_Trials541_Maintenance541_107,text=LocalData.S_Trials541_Maintenance541_108}};
        foreach(string sample in new[]{LocalData.S_Trials541_Maintenance541_109,LocalData.S_Trials541_Maintenance541_110,LocalData.S_Trials541_Maintenance541_111,LocalData.S_Trials541_Maintenance541_112,LocalData.S_Trials541_Maintenance541_113,LocalData.S_Trials541_Maintenance541_114}){
            var intent=Download541.Read(book,sample,"",ask);
            Assert(intent!=null&&intent.platform=="android","Android phrasing "+sample);
        }
        foreach(string sample in new[]{LocalData.S_Trials541_Maintenance541_115,LocalData.S_Trials541_Maintenance541_116,LocalData.S_Trials541_Maintenance541_117,LocalData.S_Trials541_Maintenance541_118}){
            var intent=Download541.Read(book,sample,"",ask);
            Assert(intent!=null&&intent.platform=="pc","PC phrasing "+sample);
        }
        foreach(string sample in new[]{LocalData.S_Trials541_Maintenance541_119,LocalData.S_Trials541_Maintenance541_120,LocalData.S_Trials541_Maintenance541_121,LocalData.S_Trials541_Maintenance541_122,LocalData.S_Trials541_Maintenance541_123,LocalData.S_Trials541_Maintenance541_124,LocalData.S_Trials541_Maintenance541_125,LocalData.S_Trials541_Maintenance541_126,LocalData.S_Trials541_Maintenance541_127,LocalData.S_Trials541_Maintenance541_128}){
            Assert(Download541.Read(book,sample,"",ask)==null,LocalData.S_Trials541_Maintenance541_129);
        }
        var phone=Download541.Read(book,LocalData.S_Trials541_Maintenance541_130,"",ask);
        Assert(phone.Check(LocalData.S_Trials541_Maintenance541_131,true,1,-1)!=""&&phone.Check(LocalData.S_Trials541_Maintenance541_132,true,1,-1)=="",LocalData.S_Trials541_Maintenance541_133);
        Console.WriteLine(LocalData.S_Trials541_Maintenance541_134);
    }
    sealed class Trace541 {
        public int index,speaker;
        public bool candidate;
        public long ms;
        public string line;
        public Trace541(object[] row){
            index=Convert.ToInt32(row[0]);ms=Convert.ToInt64(row[1])*1000;
            speaker=Convert.ToInt32(row[2]);candidate=Convert.ToInt32(row[3])==1;line=(string)row[4];
        }
    }
    static long P95(List<long> a){
        a.Sort();return a.Count==0?0:a[(int)Math.Ceiling(.95*a.Count)-1];
    }
    sealed class Trial541 {
        const string GroupName=LocalData.S_Trials541_Maintenance541_1;
        readonly Trace541[] stream;
        readonly Dictionary<int,Trace541> byIndex;
        readonly Dictionary<int,string> owners=new Dictionary<int,string>();
        readonly HashSet<int> disposed=new HashSet<int>();
        readonly List<long> finished=new List<long>(),ready=new List<long>();
        readonly DateTime epoch=new DateTime(LocalData.N_Trials541_epoch_1,LocalData.N_Trials541_epoch_2,LocalData.N_Trials541_epoch_3,LocalData.N_Trials541_epoch_4,LocalData.N_Trials541_epoch_5,LocalData.N_Trials541_epoch_6,DateTimeKind.Utc);
        readonly List<Row> frame=new List<Row>();
        readonly int latency,mode;
        readonly Timeline tl=new Timeline(GroupName){Prioritize54=true};
        int head,peak,asked,eligible,kept,expired,expiredQ,interrupted,interruptedQ,calls,folded,combined,closed,review,blocked,offscreen,bursts,guarded;
        long time,release=-10000;
        DateTime Now {get{return epoch.AddMilliseconds(time);}}
        public Trial541(Trace541[] input,int latencyMs,int policy){
            latency=latencyMs;mode=policy;stream=input;tl.Adaptive541=policy>=1;tl.Brief541=policy>=2;
            byIndex=input.ToDictionary(x=>x.index);
        }
        void Ingest(long until){
            while(head<stream.Length&&stream[head].ms<=until){
                Trace541 item=stream[head++];
                var row=R(item.index,"P"+item.speaker,item.line);
                row.arrived=epoch.AddMilliseconds(item.ms);
                tl.Add(row,row.arrived);
                frame.Add(row);owners.Add(item.index,row.Binding(GroupName));
                peak=Math.Max(peak,tl.Pending);
            }
            time=until;
        }
        int[] Ids(WindowTurn t){return t.row.receipt.Split('+').Select(Int32.Parse).ToArray();}
        int Count(WindowTurn t){return Ids(t).Count(x=>byIndex[x].candidate);}
        void Done(WindowTurn t){
            var ids=Ids(t);
            Assert(t.count==ids.Length&&ids.All(id=>owners[id]==t.person&&disposed.Add(id)),LocalData.S_Trials541_Done_1);
            Assert((t.row.bubbles??new[]{t.row.text}).SequenceEqual(ids.Select(x=>byIndex[x].line)),"fold changed content");
            Assert(ids.SequenceEqual(ids.OrderBy(x=>x)),"inverted bubbles");
            int n=Count(t);
            asked+=n;if(n>1)combined++;
            foreach(int id in ids.Where(i=>byIndex[i].candidate))finished.Add(time-byIndex[id].ms);
            t.closed=true;
        }
        bool Hold(WindowTurn t){
            int gap=1100,limit=18;
            if(mode==3){gap=2000;limit=24;}
            if(mode==4){gap=2800;limit=26;}
            if(mode==5&&t.attempts>=2){gap=3500;limit=34;}
            if(mode==6){gap=300;limit=12;}
            if(mode==7){gap=t.attempts>=2?3600:1900;limit=29;}
            return t.attempts!=0&&(Now-tl.Latest).TotalMilliseconds<gap&&(Now-t.first).TotalSeconds<limit;
        }


        void Process(WindowTurn t){
            while(Hold(t))Ingest(time+250);
            int n=Count(t);
            if((Now-t.first).TotalSeconds>52){expired++;expiredQ+=n;Done(t);return;}
            var ctx=tl.Context(t,Now,p=>false);
            Assert(ctx.Length<=6,"context limit");
            if(Timeline.Closed(ctx)){closed+=n;Done(t);return;}
            int rev=tl.Revision;
            t.queue51=true;t.attempts++;
            var draft=n==0?new Plan(LocalData.S_Trials541_Maintenance541_31,LocalData.S_Trials541_Maintenance541_32):P(t,LocalData.S_Trials541_Process_1+t.row.receipt);
            draft.reviewed51=ctx.Any(c=>c.when==LocalData.S_Trials541_Process_2);
            calls++;

            int duration=latency==0?2500+(int)((Ids(t)[0]*1969L+t.attempts*313L)%5750):latency;
            Ingest(time+duration);
            if(n!=0&&time<release&&rev==tl.Revision)Ingest(release);
            if(tl.Fold51(t)){folded++;return;}
            if(rev!=tl.Revision){
                if(Timeline.Closed(tl.Context(t,Now,p=>false))){closed+=n;Done(t);return;}
                if(tl.KeepPassive54(t,draft,rev)){kept++;Done(t);return;}
                if(tl.Retain51(t,Now)){bursts++;return;}
                interrupted++;interruptedQ+=n;Done(t);return;
            }
            if(n==0){Done(t);return;}
            if((Now-t.first).TotalSeconds>55){expired++;expiredQ+=n;Done(t);return;}
            t.checked51=tl.Tail51(t,rev,ctx);
            int anchor=frame.FindLastIndex(r=>r.key==t.row.key);
            Assert(anchor>=0,"missing pivot");
            if(frame.Count-anchor>15){offscreen+=n;Done(t);return;}
            if(anchor<frame.Count-1&&t.checked51==null){review+=n;Done(t);return;}
            if(Session35.Block(t,draft,Now)!=""){blocked+=n;Done(t);return;}
            var current=F(frame.Skip(Math.Max(0,frame.Count-15)).ToArray());
            if(!Session35.Match(current,t)){guarded+=n;Done(t);return;}
            eligible+=n;release=time+3000;
            foreach(int id in Ids(t).Where(i=>byIndex[i].candidate))ready.Add(time-byIndex[id].ms);
            var echo=R(80000+eligible,"self",draft.answer);
            echo.arrived=Now;tl.Sent51(echo,t.person,draft.answer,Now);
            Assert(tl.Own51(echo),"own echo mismatch");
            frame.Add(echo);Done(t);
        }
        internal object Run(){
            while(head<stream.Length||tl.Pending>0){
                Ingest(time);var t=tl.Next(Now);
                if(t!=null)Process(t);
                else if(tl.Pending==0&&head<stream.Length)Ingest(Math.Max(time,stream[head].ms));
                else Ingest(time+250);
                if(time>stream.Last().ms+300000)throw new Exception("queue did not drain");
            }
            Assert(disposed.Count==stream.Length&&asked==stream.Count(x=>x.candidate),"missing input");
            Assert(asked==eligible+closed+interruptedQ+expiredQ+offscreen+review+blocked+guarded,"missing outcome");
            return new{latency,mode,rows=disposed.Count,asked,calls,peak,bursts,kept,folded,combined,eligible,closed,interrupted,interruptedQ,expired,expiredQ,
                offscreen,review,blocked,guarded,p95finished=P95(finished),p95ready=P95(ready),over20=finished.Count(x=>x>20000)};
        }
    }
    static int ArchiveInflight541(bool shortRequests=false,bool pacing=false){
        var codec=new JavaScriptSerializer{MaxJsonLength=2000000};
        var data=codec.Deserialize<object[][]>(Console.In.ReadToEnd()).Select(x=>new Trace541(x)).ToArray();
        Assert(data.Length==LocalData.N_Trials541_ArchiveInflight541_1&&data.Count(x=>x.candidate)==LocalData.N_Trials541_ArchiveInflight541_2&&data.Select(x=>x.ms).SequenceEqual(data.Select(x=>x.ms).OrderBy(x=>x)),"fixture mismatch");
        var runs=new List<object>();
        foreach(int latency in (pacing?new[]{3500,6000,9000,0}:new[]{3500,6000,9000}))
        foreach(int mode in (pacing?new[]{2,3,4,5,6,7}:shortRequests?new[]{1,2}:new[]{0,1}))
            runs.Add(new Trial541(data,latency,mode).Run());
        Console.WriteLine(codec.Serialize(runs));return 0;
    }
}
