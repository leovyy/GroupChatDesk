using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using System.Text;

partial class Tests54 {
    static int total;
    static void Assert(bool ok,string reason){if(!ok)throw new Exception(reason);Interlocked.Increment(ref total);}
    static string[] hashes={LocalData.S_Tests54_hashes_1,LocalData.S_Tests54_hashes_2};
    static IntPtr wnd=new IntPtr(8181);
    static string reply=LocalData.S_Tests54_reply_1;
    static Row R(int k,string who,string line){
        var r=Cases34.R(k,who,line);r.arrived=DateTime.UtcNow.AddSeconds(-2);r.receipt=k.ToString("D4");
        if(who=="self"){r.role=LocalData.S_Tests54_R_1;r.nick="";r.avatar="";}
        return r;
    }
    static Frame F(params Row[] a){return new Frame{rows=a.ToList(),group=LocalData.S_Tests54_F_1,bottom=true,scale=1};}
    class Port:Port35,Tracked54{
        public Frame before;
        public int taps,writes,undos;
        public bool sent,afterThrow;
        public Echo54 Proof54{get;private set;}
        public void Prepare(){}
        public void Write(string a){writes++;}
        public void Submit(string a,Action click){click();taps++;if(afterThrow)throw new ChangingFrame();}
        public void Submitted54(string s,DateTime t){Proof54=new Echo54(before,wnd,s,t);}
        public bool Echo(string a){return sent;}
        public bool Undo(string s){undos++;return true;}
        public void Dispose(){}
    }
    static WindowTurn Turn(Row r){
        return new WindowTurn{person=r.Binding(LocalData.S_Tests54_F_1),row=r,first=r.arrived,at=r.arrived,queue51=true};
    }
    static Plan P(WindowTurn t,string a){
        return new Plan(LocalData.S_Tests54_P_1,LocalData.S_Tests54_P_2){person=t.person,answer=a,help50=Row.Hash(t.row.text+"|"+a),native51=true,exploratory=true};
    }
    static Result35 Send(Session35 s,int j,WindowTurn t,Port p){
        return s.Try(j,LocalData.S_Tests54_Send_1+(j+1)+LocalData.S_Tests54_Send_2,hashes[j],t,P(t,reply),()=>false,()=>p);
    }
    static Session35 Session(){return new Session35(DateTime.UtcNow.AddSeconds(-10));}
    static void Receipt(){
        var old=R(0,"self",reply);var a=R(1,"a",LocalData.S_Tests54_Receipt_1);var t=Turn(a);
        var b=R(3,"b",LocalData.S_Tests54_Receipt_2);
        var e=R(2,"self",reply);
        var p=new Port{before=F(old,a),afterThrow=true};var s=Session();
        var ack=Send(s,0,t,p);var hold=ack.pending54;
        Assert(hold!=null&&s.calls==1&&s.echoes==0&&p.taps==1&&p.undos==0,"missed ack");
        Assert(!s.Ready54(0,DateTime.UtcNow)&&s.Ready54(1,DateTime.UtcNow)&&s.halted=="","room isolation");
        var other=new Port{before=F(a),sent=true};
        Assert(Send(s,1,t,other).sent&&other.taps==1&&s.calls==2,"other group blocked");
        var mark=hold.proof.sent;e.arrived=mark.AddSeconds(1);b.arrived=e.arrived.AddMilliseconds(3);
        var combo=F(old,a,e,b);
        Assert(!s.Confirm54(1,hold,combo,wnd,e,e.arrived,true),"wrong room token");
        Assert(!s.Confirm54(0,hold,combo,new IntPtr(300),e,e.arrived,true),"wrong window");
        Assert(!s.Confirm54(0,hold,combo,wnd,e,e.arrived,false),"draft not empty");
        var imp=R(2,"a",reply);imp.arrived=e.arrived;
        Assert(!s.Confirm54(0,hold,combo,wnd,imp,e.arrived,true),"player echo");
        var early=R(2,"self",reply);early.arrived=mark.AddMilliseconds(-1);
        Assert(!s.Confirm54(0,hold,combo,wnd,early,e.arrived,true),"stale echo");
        Assert(!s.Confirm54(0,hold,combo,wnd,e,mark.AddSeconds(13),true),"late echo");
        Assert(!s.Confirm54(0,hold,F(old,a,e,R(9,"self",reply)),wnd,e,e.arrived,true),"ambiguous echo");
        Assert(!s.Confirm54(0,hold,F(e,b),wnd,e,e.arrived,true),"no tail");
        Assert(!s.Confirm54(0,hold,F(a,old,b),wnd,old,e.arrived,true),"old bubble");
        combo.group="other";Assert(!s.Confirm54(0,hold,combo,wnd,e,e.arrived,true),"changed group");
        combo.group=LocalData.S_Tests54_F_1;combo.bottom=false;
        Assert(!s.Confirm54(0,hold,combo,wnd,e,e.arrived,true),"scrolled up");
        combo.bottom=true;
        int ok=0;Parallel.For(0,40,k=>{if(s.Confirm54(0,hold,combo,wnd,e,e.arrived,true))Interlocked.Increment(ref ok);});
        Assert(ok==1&&s.echoes==2&&s.Ready54(0,DateTime.UtcNow),"exactly one receipt");
        Assert(!Send(s,0,t,p).sent&&p.taps==1&&p.writes==1,"never resubmit");
        for(int i=0;i<4;i++){
            s=Session();p=new Port{before=F(a)};hold=Send(s,0,t,p).pending54;
            var at=hold.proof.sent.AddMilliseconds(500);e.arrived=at;
            if(i==0)s.Stop(LocalData.S_Tests54_Receipt_3);
            if(i==1)s.Expire54(0,hold,LocalData.S_Tests54_Receipt_4);
            if(i==2)s.PauseRoom(0,LocalData.S_Tests54_Receipt_5);
            if(i==3)s.PauseRoom(0,LocalData.S_Tests54_Receipt_6);
            Assert(!s.Confirm54(0,hold,combo,wnd,e,at,true)&&!s.Ready54(0,at)&&p.taps==1,"do not rearm "+i);
            Assert(s.Ready54(1,at)==(i!=0),LocalData.S_Tests54_Receipt_7+i);
        }
        s=Session();s.calls=Session35.Max-1;
        p=new Port{before=F(a)};hold=Send(s,0,t,p).pending54;e.arrived=hold.proof.sent.AddMilliseconds(600);
        Assert(s.Confirm54(0,hold,combo,wnd,e,e.arrived,true)&&!s.Ready54(0,e.arrived)&&!s.Ready54(1,e.arrived),"honor absolute limit");
        Console.WriteLine(LocalData.S_Tests54_Receipt_8);
    }
    static void Burst(int j){
        const int rounds=1200;
        var rand=new Random(6140+j);
        for(int n=0;n<rounds;n++){
            var a=R(n*100+1,"a",LocalData.S_Tests54_Burst_1);
            var t=Turn(a);
            var start=F(R(n*100,"old",LocalData.S_Tests54_Burst_2),a);
            var s=Session();var p=new Port{before=start,afterThrow=n%2==0};
            var result=Send(s,j,t,p);
            Assert(result.pending54!=null&&p.taps==1,"begin "+n);
            var at=result.pending54.proof.sent;
            var ledger=new Ledger34(start,at.AddMilliseconds(-80));
            var more=new List<Row>();var count=rand.Next(1,9);
            int idx=rand.Next(count+1);
            var echo=R(n*100+2,"self",reply);
            for(int i=0;i<count;i++)more.Add(R(n*100+3+i,"p"+i,LocalData.S_Tests54_Burst_3+i+LocalData.S_Tests54_Burst_4));
            more.Insert(idx,echo);
            var view=F(start.rows.Concat(more).ToArray());
            var delivered=new List<Row>();var timeline=new Timeline(start.group,false);
            bool confirmed=false;
            for(int step=0;step<3;step++){
                var now=at.AddMilliseconds(40+step*190);
                ledger.Step(new View34{frame=view,at=now,picture=step==0?null:new Picture()},x=>{},row=>{
                    delivered.Add(row);
                    if(row.role==LocalData.S_Tests54_R_1){
                        confirmed=s.Confirm54(j,result.pending54,view,wnd,row,now,true);
                        if(confirmed)timeline.Sent51(row,t.person,reply,now);
                        Assert(timeline.Own51(row),LocalData.S_Tests54_Burst_5);
                    }else timeline.Add(row,row.arrived);
                },(row,m)=>{throw new Exception(m);},m=>{throw new Exception(m);});
            }
            Assert(confirmed&&s.echoes==1&&s.calls==1&&s.Ready54(j,at.AddSeconds(2)),"identity mismatch "+n);
            Assert(delivered.SequenceEqual(more)&&ledger.Pending==0&&ledger.gaps==0&&ledger.missing==0,"capture loss "+n);
            Assert(timeline.Outstanding51==count&&!timeline.AwaitEcho51,"pending queue lost "+n);
            var assigned=new HashSet<string>();WindowTurn next;
            while((next=timeline.Next(at.AddSeconds(7)))!=null){
                Assert(assigned.Add(next.row.key)&&next.person==next.row.Binding(view.group),"bad binding "+n);next.closed=true;
            }
            Assert(assigned.Count==count,"lost waiting owner "+n);
            Assert(!Send(s,j,t,p).sent&&p.taps==1&&p.writes==1,"double send "+n);
        }
        Console.WriteLine("room "+(j+1)+" PASS "+rounds+LocalData.S_Tests54_Burst_6);
    }
    class Model54:Model {
        public Queue<string> q=new Queue<string>();
        public string lastPacket="",lastPrompt="";
        public int calls;
        public string transient="";
        public void Say(string s){q.Enqueue(DeepSeek.Json(new {reply=s,action="help",move="uncertain",target="me",timing="join",tone=LocalData.S_Tests54_Say_1}));}
        public string Ask(string prompt,object packet,CancellationToken ct){
            calls++;
            if(calls==1&&transient!="")throw new ModelIssue(transient);
            lastPacket=DeepSeek.Json(packet);lastPrompt=prompt;
            return q.Dequeue();
        }
    }
    static void Voice(){
        var b=new Book(LocalData.S_Tests54_Voice_1).Attach50();
        Console.WriteLine("skills="+b.skills54.Count);
        var pair=Interaction54.Match(b,LocalData.S_Tests54_Voice_2,LocalData.S_Tests54_Receipt_2);
        Assert(pair!=null&&!pair.supported&&pair.ids.Length>=2&&pair.names.Contains(LocalData.S_Tests54_Voice_3)&&pair.names.Contains(LocalData.S_Tests54_Voice_4),"missing skill pair");
        Assert(Interaction54.Match(b,LocalData.S_Tests54_Voice_2,"")==null,"borrowed context");
        Assert(Interaction54.Match(b,LocalData.S_Tests54_Voice_5,LocalData.S_Tests54_Voice_6)==null,"loot question");
        Assert(pair.Check(LocalData.S_Tests54_Voice_7,false)!="","false certainty");
        Assert(pair.Check(LocalData.S_Tests54_Voice_8,false)=="","hypothesis");
        string issue541=LocalData.S_Tests54_Voice_9;
        string wrong541=LocalData.S_Tests54_Voice_10;
        string right541=LocalData.S_Tests54_Voice_11;
        var topic541=Interaction54.Match(b,issue541,"");
        Assert(topic541!=null&&topic541.before541==LocalData.S_Tests54_Voice_3&&topic541.after541==LocalData.S_Tests54_Voice_4&&topic541.cue.Contains(LocalData.S_Tests54_Voice_12),LocalData.S_Tests54_Voice_13);
        Assert(topic541.Check(wrong541,false)!=""&&topic541.Check(right541,false)=="",LocalData.S_Tests54_Voice_14);
        Assert(topic541.Check(LocalData.S_Tests54_Voice_15,false)=="",LocalData.S_Tests54_Voice_16);
        foreach(var phrase in new[]{LocalData.S_Tests54_Voice_17,LocalData.S_Tests54_Voice_18,LocalData.S_Tests54_Voice_19,LocalData.S_Tests54_Voice_20}){
            var forward=Interaction54.Match(b,phrase,"");
            Assert(forward!=null&&forward.before541==LocalData.S_Tests54_Voice_3,"skill order "+phrase);
        }
        var flipped=Interaction54.Match(b,LocalData.S_Tests54_Voice_21,LocalData.S_Tests54_Voice_22);
        Assert(flipped.before541==LocalData.S_Tests54_Voice_4&&flipped.after541==LocalData.S_Tests54_Voice_3,LocalData.S_Tests54_Voice_23);
        Assert(Interaction54.Match(b,LocalData.S_Tests54_Voice_24,"").before541=="",LocalData.S_Tests54_Voice_25);
        string challenge541=LocalData.S_Tests54_Voice_26;
        var challenge=Interaction54.Match(b,challenge541,issue541);
        Assert(challenge!=null&&challenge.objection541&&challenge.before541==LocalData.S_Tests54_Voice_3&&!challenge.supported,LocalData.S_Tests54_Voice_27);
        Assert(challenge.Check(LocalData.S_Tests54_Voice_28,false)!="",LocalData.S_Tests54_Voice_29);
        Assert(challenge.Check(LocalData.S_Tests54_Voice_30,false)!="",LocalData.S_Tests54_Voice_31);
        Assert(challenge.Check(LocalData.S_Tests54_Voice_32,false)=="","concrete correction");
        Assert(Interaction54.Resolve(b,challenge541,"",new[]{new ContextLine{who=LocalData.S_Tests54_Voice_33,when=LocalData.S_Tests54_Voice_34,text=issue541}})==null,LocalData.S_Tests54_Voice_35);
        var finished541=Interaction54.Match(b,LocalData.S_Tests54_Voice_36,issue541);
        Assert(finished541!=null&&finished541.reversed&&finished541.Check(LocalData.S_Tests54_Voice_37,false)!="",LocalData.S_Tests54_Voice_38);
        var testModel541=new Model54();
        testModel541.Say(wrong541);testModel541.Say(right541);
        var demo541=new Demo53(b,new MemoryBank()){now=DateTime.UtcNow};
        var mind541=new Brain(b,testModel541,CancellationToken.None,new MemoryBank());mind541.Bind50(new Room50(demo541.room));
        var ask541=demo541.Say(LocalData.S_Tests54_Voice_39,issue541);var answer541=mind541.Decide(new Policy(b),demo541.room,ask541,demo541.now,new ContextLine[0]);
        Assert(testModel541.calls==2&&answer541.answer==right541&&testModel541.lastPacket.Contains(LocalData.S_Tests54_Voice_40),LocalData.S_Tests54_Voice_41+answer541.reason);
        Assert(!testModel541.lastPacket.Contains(LocalData.S_Tests54_Voice_42),"retired mechanism");
        Console.WriteLine(LocalData.S_Tests54_Voice_43);
        Assert(pair.Check(LocalData.S_Tests54_Voice_44,false)=="",LocalData.S_Tests54_Voice_45);
        Assert(pair.Check(LocalData.S_Tests54_Voice_46,false)!="","invented skill bonus");
        var cross=Interaction54.Resolve(b,LocalData.S_Tests54_Voice_47,"",new[]{new ContextLine{when=LocalData.S_Tests54_Voice_34,who=LocalData.S_Tests54_Voice_33,text=LocalData.S_Tests54_Voice_48}});
        Assert(cross!=null&&cross.peerOnly&&cross.Check(LocalData.S_Tests54_Voice_49,false)!="",LocalData.S_Tests54_Voice_50);
        Assert(Interaction54.Resolve(b,LocalData.S_Tests54_Voice_51,"",new[]{new ContextLine{when=LocalData.S_Tests54_Voice_34,who=LocalData.S_Tests54_Voice_33,text=LocalData.S_Tests54_Voice_48}})==null,LocalData.S_Tests54_Voice_52);
        var one=Hunt54.Find(b,LocalData.S_Tests54_Voice_53,"","");
        Assert(one!=null&&one.item==LocalData.S_Tests54_Voice_54&&one.monster==LocalData.S_Tests54_Voice_55&&one.area==LocalData.S_Tests54_Voice_56&&b.Cites(one.id,one.quote),"single item excerpt");
        var two=Hunt54.Find(b,LocalData.S_Tests54_Voice_57,LocalData.S_Tests54_Voice_58,LocalData.S_Tests54_Voice_59);
        Assert(two!=null&&two.item==LocalData.S_Tests54_Voice_54&&two.follow,LocalData.S_Tests54_Voice_60);
        Assert(Hunt54.Find(b,LocalData.S_Tests54_Voice_61,"","")==null&&Hunt54.Find(b,LocalData.S_Tests54_Voice_62,"","")==null,LocalData.S_Tests54_Voice_63);
        Assert(Hunt54.Find(b,LocalData.S_Tests54_Voice_64,"","").grade==LocalData.S_Tests54_Voice_65&&Hunt54.Find(b,LocalData.S_Tests54_Voice_66,"","")==null,LocalData.S_Tests54_Voice_67);
        string valid=LocalData.S_Tests54_Voice_68;
        Assert(valid.Length>90&&Brain.OutputIssue54(valid)=="","long helpful text");
        var q=LocalData.S_Tests54_Voice_2;
        var model=new Model54();model.Say(valid);
        var mem=new MemoryBank();var scene=new Demo53(b,mem){now=DateTime.UtcNow};
        var brain=new Brain(b,model,CancellationToken.None,mem);brain.Bind50(new Room50(scene.room));
        var row=scene.Say("a",q);
        var ctx=new[]{new ContextLine{who=LocalData.S_Tests54_Voice_69,text=LocalData.S_Tests54_Receipt_2,when=LocalData.S_Tests54_Voice_34},new ContextLine{who=LocalData.S_Tests54_Voice_33,text=LocalData.S_Tests54_Voice_70,when=LocalData.S_Tests54_Voice_34}};
        var plan=brain.Decide(new Policy(b),scene.room,row,scene.now,ctx);
        var turn=Turn(row);turn.person=row.Binding(scene.room);
        Assert(model.lastPacket.Contains(LocalData.S_Tests54_Voice_71)&&plan.answer==valid&&plan.kind==LocalData.S_Tests54_P_1,"long lost "+plan.reason+" "+plan.audit);
        Assert(Session35.Block(turn,plan,scene.now)=="",LocalData.S_Tests54_Voice_72);
        var extended=valid+valid+valid;
        var full=P(turn,extended);
        Assert(Brain.OutputIssue54(extended)==""&&Session35.Block(turn,full,scene.now)=="",LocalData.S_Tests54_Voice_73);
        foreach(var bad in new[]{LocalData.S_Tests54_Voice_74,LocalData.S_Tests54_Voice_75,LocalData.S_Tests54_Voice_76,LocalData.S_Tests54_Voice_77,LocalData.S_Tests54_Voice_78,LocalData.S_Tests54_Voice_79,LocalData.S_Tests54_Voice_80,LocalData.S_Tests54_Voice_81,LocalData.S_Tests54_Voice_82,LocalData.S_Tests54_Voice_83,LocalData.S_Tests54_Voice_84,LocalData.S_Tests54_Voice_85,LocalData.S_Tests54_Voice_86}){
            Assert(Brain.OutputIssue54(valid+bad)!="","unsafe "+bad);
        }
        Assert(Brain.OutputIssue54(LocalData.S_Tests54_Voice_87).Contains(LocalData.S_Tests54_Voice_88)&&Brain.OutputIssue54(LocalData.S_Tests54_Voice_76).Contains(LocalData.S_Tests54_Voice_89)&&Brain.OutputIssue54(LocalData.S_Tests54_Voice_90).Contains(LocalData.S_Tests54_Voice_91),"diagnostic split");
        foreach(var failure in new[]{LocalData.S_Tests54_Voice_92,LocalData.S_Tests54_Voice_93,LocalData.S_Tests54_Voice_94,LocalData.S_Tests54_Voice_95,LocalData.S_Tests54_Voice_96,LocalData.S_Tests54_Voice_97,LocalData.S_Tests54_Voice_98}){
            var test=new Model54{transient=failure};test.Say(LocalData.S_Tests54_Voice_99);
            var local=new Brain(b,test,CancellationToken.None,new MemoryBank());
            var trial=local.Decide(new Policy(b),scene.room,scene.Say("b",LocalData.S_Tests54_Voice_100),scene.now);
            bool retry=failure==LocalData.S_Tests54_Voice_92||failure.EndsWith("503");
            Assert(test.calls==(retry?2:1)&&(trial.kind==LocalData.S_Tests54_P_1)==retry,"inference retry "+failure+" "+trial.reason);
        }
        Console.WriteLine(LocalData.S_Tests54_Voice_101);
    }
    static void Practice(){
        var book=new Book(LocalData.S_Tests54_Voice_1){useCorpus=false}.Attach50();
        var model=new Model54();
        for(int i=0;i<18;i++)model.q.Enqueue(DeepSeek.Json(new{action="listen",target="peer",timing="listen",move="care",tone=LocalData.S_Tests54_Practice_1,reply=""}));
        var c=new CancellationTokenSource();
        int seen=0;
        var early=new Practice54(book,model,()=>true,x=>seen++,c.Token);
        early.Run();
        Assert(early.calls==0&&seen==0&&model.calls==0,LocalData.S_Tests54_Practice_2);
        var shortRun=new Practice54(book,model,()=>seen>=2,x=>seen++,c.Token);
        shortRun.Run();
        Assert(seen==2&&shortRun.turns==2&&shortRun.pause!="",LocalData.S_Tests54_Practice_3+shortRun.pause+" "+seen);
        c.Cancel();
        bool cancelled=false;
        try{shortRun.Run();}catch(OperationCanceledException){cancelled=true;}
        Assert(cancelled&&seen==2,LocalData.S_Tests54_Practice_4);
        var output=new List<Playback.Seen>();
        var all=new Practice54(book,model,()=>false,output.Add,CancellationToken.None);
        all.Run();
        Assert(output.Count==8&&output.All(v=>v.action==LocalData.S_Tests54_Practice_5)&&all.calls==8&&all.replies==0,"all practice turns "+all.calls+" "+output.Count+" "+String.Join("/",output.Select(s=>s.action)));
        Assert(!model.lastPacket.Contains(LocalData.S_Tests54_F_1)&&!model.lastPacket.Contains(LocalData.S_Tests54_Practice_6)&&!model.lastPacket.Contains(LocalData.S_Tests54_Practice_7)&&!model.lastPacket.Contains(LocalData.S_Tests54_Voice_55),LocalData.S_Tests54_Practice_8);
        var broken=new Model54();
        for(int i=0;i<18;i++)broken.q.Enqueue("{}");
        var hardcap=new Practice54(book,broken,()=>false,x=>{},CancellationToken.None);
        hardcap.Run();
        Assert(hardcap.calls==12&&broken.calls==12&&hardcap.pause!="",LocalData.S_Tests54_Practice_9);
        var log=new Counters54();
        log.Record(LocalData.S_Tests54_Practice_10,LocalData.S_Tests54_Practice_11);log.Record(LocalData.S_Tests54_Practice_12,LocalData.S_Tests54_Practice_13);log.Record(LocalData.S_Tests54_Practice_14,LocalData.S_Tests54_Practice_15);
        Assert(log.echoed==1&&log.late==1&&!log.Summary().Contains(LocalData.S_Tests54_Practice_16),LocalData.S_Tests54_Practice_17);
        log.Record(LocalData.S_Tests54_Practice_10,LocalData.S_Tests54_Practice_18,R(50,"p",LocalData.S_Tests54_Practice_19));
        log.Record(LocalData.S_Tests54_Practice_10,LocalData.S_Tests54_Practice_18,R(51,"self",LocalData.S_Tests54_Practice_20));
        log.Record(LocalData.S_Tests54_Practice_5,LocalData.S_Tests54_Practice_21);log.Record(LocalData.S_Tests54_Practice_22,LocalData.S_Tests54_Practice_23);
        log.Record(LocalData.S_Tests54_Practice_24,LocalData.S_Tests54_Practice_25);
        log.Record(LocalData.S_Tests54_Practice_24,LocalData.S_Tests54_Practice_26);log.Record(LocalData.S_Tests54_Practice_24,LocalData.S_Tests54_Practice_27);
        log.Record(LocalData.S_Tests54_Practice_28,LocalData.S_Tests54_Practice_29);log.Record(LocalData.S_Tests54_Practice_30,LocalData.S_Tests54_Practice_31);log.Record(LocalData.S_Tests54_Practice_32,LocalData.S_Tests54_Practice_19);
        Assert(log.captured==3&&log.playerText==1&&log.selfText==1&&log.other==1&&log.passive==1&&log.silent==1&&log.review==3&&
            log.preview==1&&log.modelFail==1&&log.identity==1&&log.budget==1&&log.stale==1&&log.requeued==1&&log.folded==1,LocalData.S_Tests54_Practice_33);
        Assert(!(log.Summary()+log.Events()).Contains(LocalData.S_Tests54_Send_1),"no plaintext logs");
        Console.WriteLine(LocalData.S_Tests54_Practice_34);
    }

    static int Appendix(string op){
        var folder=System.IO.Path.Combine(Store52.Dir,LocalData.S_Tests54_Appendix_1,LocalData.S_Tests54_Appendix_2);
        var path=System.IO.Path.Combine(folder,LocalData.S_Tests54_Appendix_3);
        if(op=="--archive-window"){
            System.IO.Directory.CreateDirectory(folder);
            if(!System.IO.File.Exists(path)){
                string temp=path+Guid.NewGuid().ToString("N")+".tmp";
                try{
                    string content=Console.In.ReadToEnd();
                    MemoryBank.Seed(content,temp,true);
                    System.IO.File.Move(temp,path);
                }finally{if(System.IO.File.Exists(temp))System.IO.File.Delete(temp);}
            }
            var old=new MemoryBank(System.IO.Path.GetFullPath(System.IO.Path.Combine(Store52.Dir,"..",LocalData.S_Tests54_Appendix_4,LocalData.S_Tests54_Appendix_5)));
            var delta=new MemoryBank(path);
            string view=old.History(delta);
            Assert(delta.Warning==""&&old.Warning==""&&view.Contains(LocalData.S_Tests54_Appendix_6)&&view.Contains(LocalData.S_Tests54_Appendix_7)&&
                view==old.History(delta)&&delta.History(delta).Contains(LocalData.S_Tests54_Appendix_8),LocalData.S_Tests54_Appendix_9);
            Console.WriteLine(LocalData.S_Tests54_Appendix_10);
            return 0;
        }
        if(op!="--traffic-window")return 1;
        var codec=new System.Web.Script.Serialization.JavaScriptSerializer{MaxJsonLength=2000000};
        var trace=codec.Deserialize<object[][]>(Console.In.ReadToEnd());
        Assert(trace.Length==LocalData.N_Tests54_Appendix_1,"text count");
        var stats=new List<object>();
        Func<object[],int,int> val=(r,i)=>Convert.ToInt32(r[i]);
        var epoch=new DateTime(LocalData.N_Tests54_Appendix_2,LocalData.N_Tests54_Appendix_3,LocalData.N_Tests54_Appendix_4,LocalData.N_Tests54_Appendix_5,LocalData.N_Tests54_Appendix_6,LocalData.N_Tests54_Appendix_7,DateTimeKind.Utc);
        foreach(int latency in new[]{0,3500,6000})foreach(bool priority in new[]{false,true}){
            if(latency==0&&priority)continue;
            var stream=new Timeline("test-replay",false){Prioritize54=priority};
            var missedQs=new List<int>();
            int head=0,turns=0,peak=0,mixed=0,followed=0,over=0,late=0,fold=0,asked=0,overQ=0;
            int withOwn=0,parallel=0,evicted=0,expired=0,expiredQ=0;long clock=0;
            var order=new Dictionary<string,int>();
            var qdelays=new List<long>();
            var seen=new HashSet<int>();var owners=new Dictionary<int,string>();
            var inputs=new Dictionary<int,string>();var flags=new HashSet<int>();
            var delays=new List<long>();long ready=0;
            while(head<trace.Length||stream.Pending>0){
                while(head<trace.Length&&val(trace[head],1)*1000L<=clock){
                    var event54=trace[head++];
                    int index=val(event54,0);
                    var line=R(index,"P"+val(event54,2),(string)event54[4]);
                    line.arrived=epoch.AddSeconds(val(event54,1));
                    stream.Add(line,line.arrived);
                    owners[index]=line.Binding("test-replay");inputs[index]=line.text;
                    if(val(event54,3)==1)flags.Add(index);
                    peak=Math.Max(peak,stream.Pending);
                }
                var now=epoch.AddMilliseconds(clock);
                var t=ready<=clock?stream.Next(now):null;
                if(t!=null){
                    ++turns;
                    var rr=t.row.receipt.Split('+').Select(Int32.Parse).ToArray();
                    Assert(rr.Length==t.count&&rr.All(k=>seen.Add(k)&&owners[k]==t.person)&&t.person!="",LocalData.S_Tests54_Appendix_11);
                    Assert((t.row.bubbles??new[]{t.row.text}).SequenceEqual(rr.Select(k=>inputs[k])),"altered content");
                    Assert(!order.ContainsKey(t.person)||rr[0]>order[t.person],LocalData.S_Tests54_Appendix_12);
                    order[t.person]=rr.Last();
                    int nq=rr.Count(k=>flags.Contains(k));asked+=nq;
                    if(nq!=0&&t.count>1)fold++;
                    var ctx=stream.Context(t,now,p=>false);
                    Assert(ctx.Length<=6,"unbounded context");
                    if(ctx.Any(x=>x.who!=LocalData.S_Tests54_Voice_69))mixed++;
                    if(nq>0&&ctx.Any(x=>x.when==LocalData.S_Tests54_Appendix_13))followed++;
                    if(nq>0&&ctx.Any(x=>x.when==LocalData.S_Tests54_Voice_34&&x.who==LocalData.S_Tests54_Voice_69))withOwn++;
                    if(nq>0&&ctx.Any(x=>x.who!=LocalData.S_Tests54_Voice_69))parallel++;
                    var delay=(long)(now-t.first).TotalMilliseconds;
                    delays.Add(delay);for(int k=0;k<nq;k++)qdelays.Add(delay);
                    bool timeout=delay>52000;
                    if(timeout){expired++;expiredQ+=nq;missedQs.AddRange(rr.Where(k=>flags.Contains(k)));}
                    if(delay>75000){late++;if(nq>0)evicted+=nq;}
                    if(delay>20000){over++;overQ+=nq;}
                    ready=clock+(timeout?0:latency);
                }else if(stream.Pending==0&&head<trace.Length)clock=Math.Max(clock,val(trace[head],1)*1000L);
                else if(ready>clock)clock=head<trace.Length?Math.Min(ready,val(trace[head],1)*1000L):ready;
                else clock+=250;
                if(clock>200000000)throw new Exception(LocalData.S_Tests54_Appendix_14);
            }
            Assert(seen.Count==trace.Length&&asked==flags.Count,"incomplete trace");
            delays.Sort();qdelays.Sort();
            stats.Add(new{latency,priority,expired,expiredQ,missedQs,qp95=qdelays[(int)Math.Ceiling(qdelays.Count*.95)-1],qmax=qdelays.Last(),inputs=trace.Length,@checked=seen.Count,turns,questions=asked,peak,
                median=delays[delays.Count/2],p95=delays[(int)Math.Ceiling(delays.Count*.95)-1],worst=delays.Last(),over,overQ,late,evicted,mixed,followed,withOwn,parallel,fold});
        }
        Console.WriteLine(codec.Serialize(stats));return 0;
    }
    static void SharedCost54(){
        string path=System.IO.Path.Combine(System.IO.Path.GetTempPath(),"xm-cost-"+Guid.NewGuid().ToString("N")+".tmp");
        var ui=new Cost52(path);var sim=new Cost52(path);var today=Cost52.Day(DateTime.Now);var now=DateTime.UtcNow;
        try{
            sim.Debit(today,911120,2);
            var first=ui.Refresh54(now);first.Wait();
            Assert(ui.last==911120&&ui.day==today,"initial shared meter");
            sim.Debit(today,456796,2);
            Assert(ReferenceEquals(first,ui.Refresh54(now.AddSeconds(4))),"refresh throttling");
            string price=System.IO.File.ReadAllText(path);
            ui.Refresh54(now.AddSeconds(5)).Wait();
            Assert(ui.last==1367916&&System.IO.File.ReadAllText(path)==price,LocalData.S_Tests54_SharedCost54_1);
            bool denied=false;
            try{ui.Debit(today,632085,2);}catch(ModelIssue){denied=true;}
            Assert(denied&&System.IO.File.ReadAllText(path)==price,LocalData.S_Tests54_SharedCost54_2);
            sim.Debit(today,1,2);ui.Refresh54(now.AddSeconds(-100)).Wait();
            Assert(ui.last==1367917,LocalData.S_Tests54_SharedCost54_3);
            System.IO.File.WriteAllText(path,"invalid");
            ui.Refresh54(now.AddSeconds(11)).Wait();
            Assert(ui.warning.Contains(LocalData.S_Tests54_SharedCost54_4)&&ui.last==1367917,LocalData.S_Tests54_SharedCost54_5);
        }finally{if(System.IO.File.Exists(path))System.IO.File.Delete(path);}
        Console.WriteLine(LocalData.S_Tests54_SharedCost54_6);
    }
    static void Import54(){
        string[] previous={LocalData.S_Tests54_Import54_1,LocalData.S_Tests54_Import54_2,
            LocalData.S_Tests54_Import54_3,LocalData.S_Tests54_Import54_4,LocalData.S_Tests54_Import54_5,LocalData.S_Tests54_Import54_6};
        var priorAt=new DateTime(LocalData.N_Tests54_Appendix_2,LocalData.N_Tests54_Appendix_3,LocalData.N_Tests54_Appendix_6,LocalData.N_Tests54_Appendix_4,LocalData.N_Tests54_Import54_1,LocalData.N_Tests54_Import54_2,DateTimeKind.Local).ToUniversalTime();
        var prior=Resume541.Parse(previous,priorAt);
        Assert(prior!=null&&prior.end==priorAt.AddMinutes(23).AddSeconds(-1)&&prior.count==3,"original timer");
        var fresh=new Session35(priorAt,prior);
        Assert(fresh.calls==3&&fresh.echoes==3&&fresh.Active(priorAt)&&fresh.Active(prior.end.AddMilliseconds(-1))&&!fresh.Active(prior.end)&&!fresh.Active(priorAt.AddSeconds(-1)),"no extra live time");
        fresh.calls=Session35.Max;Assert(!fresh.Active(priorAt),"aggregate cap");
        Assert(Resume541.Parse(previous,priorAt.AddMinutes(5))==null&&!prior.Valid(prior.end),"stale");
        foreach(var test in new[]{LocalData.S_Tests54_Import54_7,LocalData.S_Tests54_Import54_8,LocalData.S_Tests54_Import54_9,LocalData.S_Tests54_Import54_10,LocalData.S_Tests54_Import54_11,LocalData.S_Tests54_Import54_12}){
            var invalid=(string[])previous.Clone();invalid[2]=test;
            Assert(Resume541.Parse(invalid,priorAt)==null,"unsafe handoff "+test);
        }
        previous[0]=LocalData.S_Tests54_Import54_13;previous[2]=LocalData.S_Tests54_Import54_14;
        var zone=new DateTime(LocalData.N_Tests54_Appendix_2,LocalData.N_Tests54_Appendix_3,LocalData.N_Tests54_Appendix_6,LocalData.N_Tests54_Import54_3,LocalData.N_Tests54_Import54_4,LocalData.N_Tests54_Import54_2,DateTimeKind.Local).ToUniversalTime();
        var midnight=Resume541.Parse(previous,zone);Assert(midnight!=null&&midnight.end==zone.AddMinutes(17).AddSeconds(-1),"day boundary");
        previous[0]=previous[0].Replace(LocalData.S_Tests54_Voice_96,LocalData.S_Tests54_Import54_15);
        Assert(Resume541.Parse(previous,zone)==null,LocalData.S_Tests54_Import54_16);
        var root=System.IO.Path.Combine(System.IO.Path.GetTempPath(),LocalData.S_Tests54_Import54_17+Guid.NewGuid().ToString("N"));
        string src=System.IO.Path.Combine(root,LocalData.S_Tests54_Import54_18),dst=System.IO.Path.Combine(root,LocalData.S_Tests54_Import54_19);
        System.IO.Directory.CreateDirectory(src);System.IO.Directory.CreateDirectory(dst);
        Action<string,string,string> put=(d,k,v)=>System.IO.File.WriteAllText(System.IO.Path.Combine(d,k),v);
        Func<string,string> read=k=>System.IO.File.ReadAllText(System.IO.Path.Combine(dst,k));
        try{
            Assert(!Handoff54.Transfer(dst),LocalData.S_Tests54_Import54_20);
            put(src,LocalData.S_Tests54_Import54_21,"test");
            foreach(var name in Handoff54.allow)put(src,name,"fixture-"+name);
            put(src,LocalData.S_Tests54_Import54_22,"ignore");put(src,"secret.local","ignore");
            put(dst,LocalData.S_Tests54_Import54_23,"new");
            bool refused=false;try{Handoff54.Transfer(dst);}catch(System.IO.IOException){refused=true;}
            Assert(refused&&read(LocalData.S_Tests54_Import54_23)=="new"&&System.IO.Directory.GetFiles(dst).Length==1,LocalData.S_Tests54_Import54_24);
            put(dst,LocalData.S_Tests54_Import54_23,LocalData.S_Tests54_Import54_25);
            Assert(Handoff54.Transfer(dst+System.IO.Path.DirectorySeparatorChar),LocalData.S_Tests54_Import54_26);
            Assert(Handoff54.allow.All(name=>read(name)=="fixture-"+name)&&System.IO.Directory.GetFiles(dst).Length==Handoff54.allow.Length+1,"allowlist only");
            put(src,LocalData.S_Tests54_Import54_27,"do not copy");
            Assert(!Handoff54.Transfer(dst)&&read(LocalData.S_Tests54_Import54_27)==LocalData.S_Tests54_Import54_28,"one-time migration");
        }finally{
            foreach(string folder in new[]{src,dst}){
                foreach(string child in System.IO.Directory.GetFiles(folder))System.IO.File.Delete(child);
                System.IO.Directory.Delete(folder);
            }
            System.IO.Directory.Delete(root);
        }
        foreach(var cfg in new[]{new Pilot52(),new Pilot52("","",2),new Pilot52("","",3),new Pilot52("","",2,true),new Pilot52(LocalData.S_Tests54_Import54_29,hashes[0],2)}){
            foreach(bool photo in new[]{false,true})foreach(bool dl in new[]{false,true})foreach(int mode in new[]{0,3,4}){
                bool direct=mode==4&&!photo&&!dl&&cfg.Count==2&&!cfg.continuous&&cfg.yuan==2;
                Assert(direct==cfg.Quick54(mode,photo,dl),LocalData.S_Tests54_Import54_30);
            }
        }
        Console.WriteLine(LocalData.S_Tests54_Import54_31);
    }
    static void Archive54(){
        var b=new Book(LocalData.S_Tests54_Voice_1).Attach50();
        var room=new[]{new ContextLine{who=LocalData.S_Tests54_Voice_33,text=LocalData.S_Tests54_Archive54_1,when=LocalData.S_Tests54_Voice_34},new ContextLine{who=LocalData.S_Tests54_Archive54_2,text=LocalData.S_Tests54_Archive54_3,when=LocalData.S_Tests54_Voice_34}};
        Func<string,string,Topic54> read=(q,own)=>Topic54.Read(b,q,new[]{own},"",room);
        Assert(!b.Usable43(b.refs.IndexOf(LocalData.S_Tests54_Voice_42))&&!b.Usable43(b.refs.IndexOf(LocalData.S_Tests54_Archive54_4)),LocalData.S_Tests54_Archive54_5);
        var ordinary=read(LocalData.S_Tests54_Archive54_6,LocalData.S_Tests54_Archive54_7);
        Assert(ordinary!=null&&ordinary.continuation&&ordinary.hint.Contains(LocalData.S_Tests54_Archive54_8)&&ordinary.refs.Select(i=>b.refs[i]).Contains(LocalData.S_Tests54_Archive54_9),LocalData.S_Tests54_Archive54_10);
        var unknown=read(LocalData.S_Tests54_Archive54_11,"");
        Assert(unknown!=null&&!unknown.continuation&&unknown.hint.Contains(LocalData.S_Tests54_Archive54_12),LocalData.S_Tests54_Archive54_13);
        var sell=read(LocalData.S_Tests54_Archive54_14,"");
        Assert(sell!=null&&sell.label==LocalData.S_Tests54_Archive54_15&&sell.refs.Any(i=>b.refs[i]==LocalData.S_Tests54_Archive54_9),LocalData.S_Tests54_Archive54_16);
        Assert(Study43.Goal(LocalData.S_Tests54_Archive54_17)=="",LocalData.S_Tests54_Archive54_18);
        var prize=read(LocalData.S_Tests54_Archive54_19,LocalData.S_Tests54_Archive54_20);
        Assert(PublicGame54.Clarify(prize,LocalData.S_Tests54_Archive54_21,LocalData.S_Tests54_Archive54_22)&&
              !PublicGame54.Clarify(prize,LocalData.S_Tests54_Archive54_21,LocalData.S_Tests54_Archive54_23),LocalData.S_Tests54_Archive54_24);
        Assert(prize!=null&&prize.hint.Contains(LocalData.S_Tests54_Archive54_25),"prize origin");
        var direct=read(LocalData.S_Tests54_Archive54_26,LocalData.S_Tests54_Archive54_27);
        Assert(direct!=null&&direct.hint.Contains(LocalData.S_Tests54_Archive54_25),"explicit correction");
        Assert(read(LocalData.S_Tests54_Archive54_28,LocalData.S_Tests54_Archive54_29).hint.Contains(LocalData.S_Tests54_Archive54_30),"venue missing");
        Assert(!read(LocalData.S_Tests54_Archive54_31,LocalData.S_Tests54_Archive54_32).continuation,"new venue ignored");
        Assert(read(LocalData.S_Tests54_Archive54_33,LocalData.S_Tests54_Archive54_34).label==LocalData.S_Tests54_Archive54_35&&read(LocalData.S_Tests54_Archive54_33,"")==null,LocalData.S_Tests54_Archive54_36);
        Assert(read(LocalData.S_Tests54_Archive54_37,"").label==LocalData.S_Tests54_Archive54_38&&read(LocalData.S_Tests54_Archive54_39,"")==null,LocalData.S_Tests54_Archive54_40);
        Assert(read(LocalData.S_Tests54_Archive54_41,"").refs.Any(k=>b.refs[k]==LocalData.S_Tests54_Archive54_42),"dismantle");
        Assert(read(LocalData.S_Tests54_Archive54_43,"").refs.Any(k=>b.refs[k]==LocalData.S_Tests54_Archive54_44),"pickup and recycle");
        Assert(read(LocalData.S_Tests54_Archive54_45,"").label==LocalData.S_Tests54_Archive54_46,"proposal");
        Assert(read(LocalData.S_Tests54_Archive54_47,"").label==LocalData.S_Tests54_Archive54_48,"symptom");
        Assert(read(LocalData.S_Tests54_Archive54_49,LocalData.S_Tests54_Archive54_50) == null,"topic switch");
        Assert(read(LocalData.S_Tests54_Archive54_51,"")==null,LocalData.S_Tests54_Archive54_52);
        var f=new Model54();
        f.Say(LocalData.S_Tests54_Archive54_53);
        var mem=new MemoryBank();var d=new Demo53(b,mem){now=DateTime.UtcNow};
        var brain=new Brain(b,f,CancellationToken.None,mem);brain.Bind50(new Room50(d.room));
        var p=brain.Decide(new Policy(b),d.room,d.Say(LocalData.S_Tests54_Voice_39,LocalData.S_Tests54_Archive54_54),d.now,room);
        Assert(f.lastPacket.Contains(LocalData.S_Tests54_Archive54_55)&&f.lastPacket.Contains(LocalData.S_Tests54_Archive54_56)&&p.kind==LocalData.S_Tests54_P_1,LocalData.S_Tests54_Archive54_57+p.reason);
        var task=Turn(d.Say(LocalData.S_Tests54_Voice_39,LocalData.S_Tests54_Archive54_54));task.person=p.person;
        Assert(Session35.Block(task,p,d.now)=="",LocalData.S_Tests54_Archive54_58+Session35.Block(task,p,d.now));
        var normal=p.answer;p.answer+=LocalData.S_Tests54_Archive54_59;
        Assert(Session35.Block(task,p,d.now)!="","tampered reply");
        p.answer=normal;
        foreach(var sensitive in new[]{LocalData.S_Tests54_Archive54_60,LocalData.S_Tests54_Archive54_61,LocalData.S_Tests54_Archive54_62,LocalData.S_Tests54_Archive54_63,LocalData.S_Tests54_Archive54_64,LocalData.S_Tests54_Archive54_65,LocalData.S_Tests54_Archive54_66,LocalData.S_Tests54_Archive54_67,LocalData.S_Tests54_Archive54_68,LocalData.S_Tests54_Archive54_69,LocalData.S_Tests54_Archive54_70,LocalData.S_Tests54_Archive54_71,LocalData.S_Tests54_Archive54_72}){
            Assert(!PublicGame54.General(sensitive),"private transaction "+sensitive);
        }
        var askCard=LocalData.S_Tests54_Archive54_73;
        var scope=read(askCard,"");
        Assert(scope.marketCardGap&&!read(LocalData.S_Tests54_Archive54_74,"").marketCardGap,LocalData.S_Tests54_Archive54_75);
        foreach(var claim in new[]{LocalData.S_Tests54_Archive54_76,LocalData.S_Tests54_Archive54_77,LocalData.S_Tests54_Archive54_78,LocalData.S_Tests54_Archive54_79,LocalData.S_Tests54_Archive54_80})
            Assert(PublicGame54.CardClaim(scope,claim),LocalData.S_Tests54_Archive54_81+claim);
        string unsure=LocalData.S_Tests54_Archive54_82;
        Assert(!PublicGame54.CardClaim(scope,unsure)&&PublicGame54.Clarify(scope,askCard,unsure),"uncertainty allowed");
        var challenge=new Model54();
        challenge.q.Enqueue(DeepSeek.Json(new{action="fact",reply=LocalData.S_Tests54_Archive54_76,target="me",timing="join",tone=LocalData.S_Tests54_Say_1,move="solve",@ref=LocalData.S_Tests54_Archive54_9,quote=LocalData.S_Tests54_Archive54_83}));
        challenge.Say(unsure);var rb=new Brain(b,challenge,CancellationToken.None,mem);rb.Bind50(new Room50(d.room));
        var rq=d.Say(LocalData.S_Tests54_Archive54_84,askCard);var renewal=rb.Decide(new Policy(b),d.room,rq,d.now,new ContextLine[0]);var rt=Turn(rq);rt.person=renewal.person;
        Assert(challenge.calls==2&&renewal.answer==unsure&&Session35.Block(rt,renewal,d.now)=="",LocalData.S_Tests54_Archive54_85+renewal.reason);
        var pick=new Model54();
        pick.q.Enqueue(DeepSeek.Json(new{action="fact",reply=LocalData.S_Tests54_Archive54_86,target="me",timing="join",tone=LocalData.S_Tests54_Say_1,move="solve",@ref=LocalData.S_Tests54_Archive54_87,quote=LocalData.S_Tests54_Archive54_88,ref2=LocalData.S_Tests54_Archive54_44,quote2=LocalData.S_Tests54_Archive54_89}));
        var pb=new Brain(b,pick,CancellationToken.None,mem);pb.Bind50(new Room50(d.room));
        var pq=d.Say(LocalData.S_Tests54_Archive54_84,LocalData.S_Tests54_Archive54_90);var explain=pb.Decide(new Policy(b),d.room,pq,d.now,new ContextLine[0]);var pt=Turn(pq);pt.person=explain.person;
        Assert(Session35.Block(pt,explain,d.now)=="",LocalData.S_Tests54_Archive54_91+explain.reason+" "+Session35.Block(pt,explain,d.now));
        var facts=new Model54();string query=LocalData.S_Tests54_Archive54_92;
        facts.q.Enqueue(DeepSeek.Json(new {action="fact",reply=LocalData.S_Tests54_Archive54_93,target="me",timing="join",tone=LocalData.S_Tests54_Say_1,move="solve",@ref=LocalData.S_Tests54_Archive54_9,quote=LocalData.S_Tests54_Archive54_94}));
        var fbrain=new Brain(b,facts,CancellationToken.None,mem);fbrain.Bind50(new Room50(d.room));
        var row=d.Say(LocalData.S_Tests54_Archive54_95,query);var plan=fbrain.Decide(new Policy(b),d.room,row,d.now,new ContextLine[0]);
        var turn=Turn(row);turn.person=plan.person;
        Assert(plan.id==b.refs.IndexOf(LocalData.S_Tests54_Archive54_9)&&Session35.Block(turn,plan,d.now)=="","public game fact "+plan.reason+" "+Session35.Block(turn,plan,d.now));
        plan.id=b.refs.IndexOf(LocalData.S_Tests54_Archive54_4);Assert(Session35.Block(turn,plan,d.now)!="",LocalData.S_Tests54_Archive54_96);
        Console.WriteLine(LocalData.S_Tests54_Archive54_97);
    }
    static void Fair54(){
        var start=DateTime.UtcNow;
        var t=new Timeline("sim"){Prioritize54=true};
        t.Add(R(1,"p",LocalData.S_Tests54_Fair54_1),start);t.Add(R(2,"q",LocalData.S_Tests54_Fair54_2),start.AddSeconds(1));
        t.Add(R(3,"p",LocalData.S_Tests54_Fair54_3),start.AddSeconds(2));t.Add(R(4,"q",LocalData.S_Tests54_Fair54_4),start.AddSeconds(3));
        var h=t.Next(start.AddSeconds(12));
        Assert(h.row.receipt=="0002",LocalData.S_Tests54_Fair54_5);
        Assert(t.Next(start.AddSeconds(13)).row.receipt=="0004",LocalData.S_Tests54_Fair54_6);
        var a=new Timeline("sim"){Prioritize54=true};
        a.Add(R(1,LocalData.S_Tests54_Fair54_7,LocalData.S_Tests54_Fair54_8),start);
        for(int n=2;n<14;n++)a.Add(R(n,"p"+n,LocalData.S_Tests54_Fair54_9),start.AddSeconds(24+n));
        Assert(a.Next(start.AddSeconds(47)).row.receipt=="0001","old message starved");
        var pair=new Timeline("sim"){Prioritize54=true};
        pair.Add(R(5,"other",LocalData.S_Tests54_Fair54_10),start);
        pair.Add(R(6,"p",LocalData.S_Tests54_Fair54_11),start.AddSeconds(1));
        pair.Add(R(7,"p",LocalData.S_Tests54_Fair54_12),start.AddSeconds(7));
        Assert(pair.Pending==2,LocalData.S_Tests54_Fair54_13);
        var again=new Timeline("sim"){Prioritize54=true};
        again.Add(R(8,"other",LocalData.S_Tests54_Fair54_14),start);
        again.Add(R(9,"p",LocalData.S_Tests54_Fair54_15),start.AddSeconds(1));
        again.Add(R(10,"p",LocalData.S_Tests54_Fair54_16),start.AddSeconds(7));
        Assert(again.Pending==3,LocalData.S_Tests54_Fair54_17);
        var third=new Timeline("sim"){Prioritize54=true};
        third.Add(R(11,"other",LocalData.S_Tests54_Fair54_18),start);
        third.Add(R(12,"p",LocalData.S_Tests54_Fair54_19),start.AddSeconds(1));
        third.Add(R(13,"a",LocalData.S_Tests54_Fair54_20),start.AddSeconds(7));
        Assert(third.Pending==3,LocalData.S_Tests54_Fair54_21);
        var test=new Timeline("sim"){Prioritize54=true};
        test.Add(R(20,"a",LocalData.S_Tests54_Fair54_22),start);var pending=test.Next(start.AddSeconds(7));int rev=test.Revision;
        var notice=new Plan(LocalData.S_Tests54_Practice_5,LocalData.S_Tests54_Fair54_23);
        test.Add(R(21,"b",LocalData.S_Tests54_Fair54_24),start.AddSeconds(8));
        Assert(test.KeepPassive54(pending,notice,rev)&&test.Pending==1,LocalData.S_Tests54_Fair54_25);
        Assert(!test.KeepPassive54(pending,new Plan(LocalData.S_Tests54_Practice_5,LocalData.S_Tests54_Fair54_26),rev)&&
              !test.KeepPassive54(pending,new Plan(LocalData.S_Tests54_P_1,LocalData.S_Tests54_Fair54_23),rev),LocalData.S_Tests54_Fair54_27);
        test.Add(R(23,"a",LocalData.S_Tests54_Fair54_28),start.AddSeconds(10));
        Assert(!test.KeepPassive54(pending,notice,rev),LocalData.S_Tests54_Fair54_29);
        test.Barrier();
        Assert(!test.KeepPassive54(pending,notice,rev),LocalData.S_Tests54_Fair54_30);
        Console.WriteLine(LocalData.S_Tests54_Fair54_31);
    }
    static void Probe541(){
        var b=new Book(LocalData.S_Tests54_Voice_1).Attach50();
        var mem=new MemoryBank();var d=new Demo53(b,mem){now=DateTime.UtcNow};
        var f=new Model54();
        var brain=new Brain(b,f,CancellationToken.None,mem);brain.Bind50(new Room50(d.room));
        var builds=b.builds541;
        var names=new[]{LocalData.S_Tests54_Probe541_1,LocalData.S_Tests54_Probe541_2,LocalData.S_Tests54_Probe541_3,LocalData.S_Tests54_Probe541_4,LocalData.S_Tests54_Probe541_5,LocalData.S_Tests54_Probe541_6,LocalData.S_Tests54_Probe541_7,LocalData.S_Tests54_Probe541_8,LocalData.S_Tests54_Probe541_9,LocalData.S_Tests54_Probe541_10,LocalData.S_Tests54_Probe541_11,LocalData.S_Tests54_Probe541_12,LocalData.S_Tests54_Probe541_13,LocalData.S_Tests54_Probe541_14,LocalData.S_Tests54_Probe541_15,LocalData.S_Tests54_Probe541_16,LocalData.S_Tests54_Probe541_17,LocalData.S_Tests54_Probe541_18};
        Assert(builds.Count==names.Length+1,LocalData.S_Tests54_Probe541_19);
        foreach(var name in names){
            var hit=builds.Lookup(name+LocalData.S_Tests54_Probe541_20);
            Assert(hit!=null&&hit.names.SequenceEqual(new[]{name}),"build key "+name);
            Assert(hit.ids.All(i=>b.Usable43(i)&&b.sections[i].StartsWith("02 "))&&hit.ids.Any(i=>hit.passages[i].Any(part=>part.Contains("• "+name))),"official build "+name);
            foreach(var pair in hit.passages)foreach(var s in pair.Value)Assert(b.Cites(pair.Key,s),"uncited projection "+name);
        }
        foreach(string other in new[]{LocalData.S_Tests54_Probe541_21,LocalData.S_Tests54_Probe541_22,LocalData.S_Tests54_Probe541_23,LocalData.S_Tests54_Probe541_24,LocalData.S_Tests54_Probe541_25,LocalData.S_Tests54_Probe541_26,LocalData.S_Tests54_Probe541_27,LocalData.S_Tests54_Probe541_28,LocalData.S_Tests54_Probe541_29,LocalData.S_Tests54_Probe541_30}){
            Assert(builds.Lookup(other)==null,"not a build "+other);
        }
        var cross=builds.Lookup(LocalData.S_Tests54_Probe541_14);
        Assert(cross.ids.Count==2&&cross.passages.Values.SelectMany(x=>x).Any(x=>x.Contains(LocalData.S_Tests54_Probe541_31)),"split class header");
        Assert(builds.For(LocalData.S_Tests54_Probe541_32,LocalData.S_Tests54_Probe541_33).follow,LocalData.S_Tests54_Probe541_34);
        foreach(string old in new[]{LocalData.S_Tests54_Probe541_35,LocalData.S_Tests54_Probe541_36,LocalData.S_Tests54_Probe541_37,""}){
            Assert(builds.For(LocalData.S_Tests54_Probe541_38,old)==null,LocalData.S_Tests54_Probe541_39+old);
        }
        Assert(builds.For(LocalData.S_Tests54_Probe541_40,LocalData.S_Tests54_Probe541_41)==null&&builds.For(LocalData.S_Tests54_Probe541_42,LocalData.S_Tests54_Probe541_41)==null,LocalData.S_Tests54_Probe541_43);
        Assert(builds.For(LocalData.S_Tests54_Probe541_44,LocalData.S_Tests54_Probe541_45).names.SequenceEqual(new[]{LocalData.S_Tests54_Probe541_14}),"explicit new subject");
        foreach(string query in new[]{LocalData.S_Tests54_Probe541_46,LocalData.S_Tests54_Probe541_47,LocalData.S_Tests54_Probe541_48,LocalData.S_Tests54_Probe541_49,LocalData.S_Tests54_Probe541_50,LocalData.S_Tests54_Probe541_51,LocalData.S_Tests54_Probe541_52}){
            var refs=brain.Find50(query);
            Assert(refs.Count>0&&b.refs[refs[0]]==(query.Contains(LocalData.S_Tests54_Probe541_14)?LocalData.S_Tests54_Probe541_53:LocalData.S_Tests54_Probe541_54),"top result "+query);
            Assert(!refs.Any(i=>b.refs[i]==LocalData.S_Tests54_Probe541_55)&&refs.All(i=>b.Usable43(i)),"not a fruit "+query);
            Console.WriteLine("PROBE "+query+" "+String.Join(" ",refs.Select(i=>b.refs[i])));
        }
        string q=LocalData.S_Tests54_Probe541_46;
        f.q.Enqueue(DeepSeek.Json(new {action="fact",reply=LocalData.S_Tests54_Probe541_56,target="me",timing="join",tone=LocalData.S_Tests54_Say_1,move="solve",@ref=LocalData.S_Tests54_Probe541_54,quote=LocalData.S_Tests54_Probe541_57}));
        var ask=d.Say(LocalData.S_Tests54_Voice_39,q);
        var p=brain.Decide(new Policy(b),d.room,ask,d.now,new ContextLine[0]);
        var turn=Turn(ask);turn.person=p.person;
        Assert(f.calls==1&&p.kind==LocalData.S_Tests54_P_1&&p.id==b.refs.IndexOf(LocalData.S_Tests54_Probe541_54)&&Session35.Block(turn,p,d.now)=="",LocalData.S_Tests54_Probe541_58+p.reason);
        Assert(f.lastPacket.Contains(LocalData.S_Tests54_Probe541_59)&&!f.lastPacket.Contains(LocalData.S_Tests54_Probe541_60)&&!f.lastPacket.Contains(LocalData.S_Tests54_Probe541_61)&&
               f.lastPacket.Contains(LocalData.S_Tests54_Probe541_62)&&!f.lastPacket.Contains(LocalData.S_Tests54_Probe541_63),LocalData.S_Tests54_Probe541_64);
        var peers=new[]{new ContextLine{who=LocalData.S_Tests54_Voice_69,text=LocalData.S_Tests54_Probe541_46,when=LocalData.S_Tests54_Voice_34},new ContextLine{who=LocalData.S_Tests54_Voice_33,text=LocalData.S_Tests54_Probe541_65,when=LocalData.S_Tests54_Voice_34}};
        f.q.Enqueue(DeepSeek.Json(new {action="fact",reply=LocalData.S_Tests54_Probe541_66,target="me",timing="join",tone=LocalData.S_Tests54_Say_1,move="solve",@ref=LocalData.S_Tests54_Probe541_54,quote=LocalData.S_Tests54_Probe541_57}));
        var again=d.Say(LocalData.S_Tests54_Voice_39,LocalData.S_Tests54_Probe541_32);d.now=d.now.AddSeconds(5);
        var follow=brain.Decide(new Policy(b),d.room,again,d.now,peers);
        Assert(follow.kind==LocalData.S_Tests54_P_1&&f.lastPacket.Contains(LocalData.S_Tests54_Probe541_67)&&f.lastPacket.Contains(LocalData.S_Tests54_Probe541_59),"peer stole role "+follow.reason);
        var noOwn=new[]{new ContextLine{who=LocalData.S_Tests54_Voice_33,text=LocalData.S_Tests54_Probe541_46,when=LocalData.S_Tests54_Voice_34}};
        f.Say(LocalData.S_Tests54_Probe541_68);
        brain.Decide(new Policy(b),d.room,d.Say(LocalData.S_Tests54_Archive54_84,LocalData.S_Tests54_Probe541_32),d.now,noOwn);
        Assert(!f.lastPacket.Contains(LocalData.S_Tests54_Probe541_67),LocalData.S_Tests54_Probe541_69);
        Console.WriteLine(LocalData.S_Tests54_Probe541_70);
        Console.WriteLine(LocalData.S_Tests54_Probe541_71+b.refs[p.id]+" kind="+p.kind+" reason="+p.reason);
    }
    static void DownloadCases541(){
        var b=new Book(LocalData.S_Tests54_Voice_1).Attach50();
        var self=new[]{new ContextLine{when=LocalData.S_Tests54_Voice_34,who=LocalData.S_Tests54_Voice_69,text=LocalData.S_Tests54_DownloadCases541_1},new ContextLine{when=LocalData.S_Tests54_Voice_34,who=LocalData.S_Tests54_Voice_33,text=LocalData.S_Tests54_DownloadCases541_2}};
        var peers=new[]{new ContextLine{when=LocalData.S_Tests54_Voice_34,who=LocalData.S_Tests54_Voice_33,text=LocalData.S_Tests54_DownloadCases541_1}};
        var empty=new ContextLine[0];
        foreach(string q in new[]{LocalData.S_Tests54_DownloadCases541_1,LocalData.S_Tests54_DownloadCases541_3,LocalData.S_Tests54_DownloadCases541_4,LocalData.S_Tests54_DownloadCases541_5,LocalData.S_Tests54_DownloadCases541_6}){
            var cue=Download541.Read(b,q,"",empty);
            Assert(cue!=null&&cue.platform=="","ambiguous download "+q);
        }
        Assert(Download541.Read(b,LocalData.S_Tests54_DownloadCases541_7,"",peers)==null&&Download541.Read(b,LocalData.S_Tests54_DownloadCases541_7,"",self).platform=="pc",LocalData.S_Tests54_DownloadCases541_8);
        Assert(Download541.Read(b,LocalData.S_Tests54_DownloadCases541_9,LocalData.S_Tests54_DownloadCases541_1,empty).platform=="android",LocalData.S_Tests54_DownloadCases541_10);
        foreach(string s in new[]{LocalData.S_Tests54_DownloadCases541_11,LocalData.S_Tests54_DownloadCases541_12,LocalData.S_Tests54_DownloadCases541_13,LocalData.S_Tests54_DownloadCases541_14,LocalData.S_Tests54_DownloadCases541_15,LocalData.S_Tests54_DownloadCases541_16,LocalData.S_Tests54_DownloadCases541_17,LocalData.S_Tests54_DownloadCases541_18,LocalData.S_Tests54_DownloadCases541_19,LocalData.S_Tests54_DownloadCases541_20,LocalData.S_Tests54_DownloadCases541_21,LocalData.S_Tests54_DownloadCases541_22,LocalData.S_Tests54_DownloadCases541_23,LocalData.S_Tests54_DownloadCases541_24,LocalData.S_Tests54_DownloadCases541_7,LocalData.S_Tests54_DownloadCases541_9}){
            Assert(Download541.Read(b,s,"",empty)==null,"out-of-scope URL "+s);
        }
        string quote=LocalData.S_Tests54_DownloadCases541_25;
        Assert(Brain.OutputIssue54(LocalData.S_Tests54_DownloadCases541_26).Contains(LocalData.S_Tests54_DownloadCases541_27)&&Brain.OutputIssue54(LocalData.S_Tests54_DownloadCases541_28).Contains(LocalData.S_Tests54_Voice_88),LocalData.S_Tests54_DownloadCases541_29);
        var android=Download541.Read(b,LocalData.S_Tests54_DownloadCases541_30,"",empty);
        Assert(android.Check(LocalData.S_Tests54_DownloadCases541_31,true,1,-1)!="",LocalData.S_Tests54_DownloadCases541_32);
        Assert(android.Check(LocalData.S_Tests54_DownloadCases541_33,true,1,-1)!="","delayed promise");
        foreach(var foreign in new[]{LocalData.S_Tests54_DownloadCases541_34,LocalData.S_Tests54_DownloadCases541_35,LocalData.S_Tests54_DownloadCases541_36,LocalData.S_Tests54_DownloadCases541_37,LocalData.S_Tests54_DownloadCases541_38,LocalData.S_Tests54_DownloadCases541_39})
            Assert(Download541.Read(b,foreign,"",empty)==null,LocalData.S_Tests54_DownloadCases541_40);
        Assert(!Presence541.OtherEchoes(LocalData.S_Tests54_DownloadCases541_41)&&Presence541.OtherEchoes(LocalData.S_Tests54_DownloadCases541_42),LocalData.S_Tests54_DownloadCases541_43);
        Assert(Presence541.Cue(LocalData.S_Tests54_DownloadCases541_44,"",new string[0],null,false,"").Contains(LocalData.S_Tests54_DownloadCases541_45),LocalData.S_Tests54_DownloadCases541_46);
        var mem=new MemoryBank();var d=new Demo53(b,mem){now=DateTime.UtcNow};
        for(int n=0;n<6;n++){
            var mock=new Model54();var mind=new Brain(b,mock,CancellationToken.None,mem);mind.Bind50(new Room50(d.room));
            string q=new[]{LocalData.S_Tests54_DownloadCases541_1,LocalData.S_Tests54_DownloadCases541_47,LocalData.S_Tests54_DownloadCases541_48,LocalData.S_Tests54_DownloadCases541_49,LocalData.S_Tests54_DownloadCases541_7,LocalData.S_Tests54_DownloadCases541_9}[n];
            string a=new[]{LocalData.S_Tests54_DownloadCases541_50,LocalData.S_Tests54_DownloadCases541_51,LocalData.S_Tests54_DownloadCases541_52,LocalData.S_Tests54_DownloadCases541_53,LocalData.S_Tests54_DownloadCases541_54,LocalData.S_Tests54_DownloadCases541_55}[n];
            bool ask=n==0,ios=n==3;
            if(ask)mock.Say(a);
            else mock.q.Enqueue(DeepSeek.Json(new{action="fact",reply=a,target="me",timing="join",tone=LocalData.S_Tests54_Say_1,move="solve",@ref=LocalData.S_Tests54_DownloadCases541_56,quote=ios?LocalData.S_Tests54_DownloadCases541_57:quote}));
            var input=d.Say(LocalData.S_Tests54_Voice_39,q);
            var answer=mind.Decide(new Policy(b),d.room,input,d.now,n>=4?self:empty);
            var turn=Turn(input);turn.person=answer.person;
            string gate=Session35.Block(turn,answer,d.now);
            Assert(answer.kind==LocalData.S_Tests54_P_1&&gate==""&&mock.calls==1,"platform "+q+" "+answer.reason+" "+gate+" "+mock.calls);
            Assert(!mock.lastPacket.Contains(LocalData.S_Tests54_DownloadCases541_58)&&mock.lastPacket.Contains(quote),LocalData.S_Tests54_DownloadCases541_59);
            if(ask||ios){
                Assert(!answer.answer.Contains(LocalData.S_Tests54_DownloadCases541_60)&&answer.download541==null,"unverified platform");
                continue;
            }
            string url=LocalData.S_Tests54_DownloadCases541_61+(n==1||n==4?"pc":"android");
            string draft=answer.answer;var receipt=answer.download541;
            Assert(answer.noLearn&&draft==a+" "+url&&receipt!=null,LocalData.S_Tests54_DownloadCases541_62+q);
            Assert(Brain.OutputIssue54(draft)!="",LocalData.S_Tests54_DownloadCases541_63);
            answer.download541=null;
            Assert(Session35.Block(turn,answer,d.now)!="","missing receipt");
            answer.download541=receipt;
            foreach(var changed in new[]{draft+"?test=1",draft+"#demo",draft.Replace(LocalData.S_Tests54_DownloadCases541_64,"test."),draft.Replace(LocalData.S_Tests54_DownloadCases541_65,LocalData.S_Tests54_DownloadCases541_60),draft.Replace(LocalData.S_Tests54_DownloadCases541_66,LocalData.S_Tests54_DownloadCases541_67),draft+LocalData.S_Tests54_DownloadCases541_68,a+LocalData.S_Tests54_DownloadCases541_69}){
                answer.answer=changed;
                Assert(Session35.Block(turn,answer,d.now)!="","tampered endpoint");
            }
            answer.answer=draft;
            string owner=turn.person;turn.person=answer.person="other";
            Assert(Session35.Block(turn,answer,d.now)!="","mismatched player");
            turn.person=answer.person=owner;
            turn.row.receipt+="9";
            Assert(Session35.Block(turn,answer,d.now)!="","changed receipt");
        }
        Console.WriteLine(LocalData.S_Tests54_DownloadCases541_70);
    }
    static int Main(string[] args){
        try{
            Console.OutputEncoding=new UTF8Encoding(false);
            Pilot52.Current=new Pilot52();
            if(args.Length==1){Console.InputEncoding=new UTF8Encoding(false);
                if(args[0]==LocalData.S_Tests54_Main_1)return ArchiveInflight541();
                if(args[0]=="--inflightB")return ArchiveInflight541(true);
                if(args[0]=="--pacing")return ArchiveInflight541(true,true);
                return Appendix(args[0]);}
            Maintenance541();DownloadCases541();Probe541();SharedCost54();Import54();Archive54();Fair54();Receipt();Voice();Practice();Parallel.Invoke(()=>Burst(0),()=>Burst(1));
            Console.WriteLine("PASS "+total+LocalData.S_Tests54_Main_2);return 0;
        }catch(Exception ex){Console.WriteLine(ex.ToString());return 1;}
    }
}
