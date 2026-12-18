using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Linq;
using System.Threading.Tasks;

class Tests52 {
    static int assertions;
    static readonly DateTime start=new DateTime(2026,12,17,23,58,0,DateTimeKind.Utc);
    const string group=LocalData.S_Tests52_group_1;
    const string prefix=LocalData.S_Tests52_prefix_1;
    static void Check(bool ok,string tag){if(!ok)throw new Exception(tag);Interlocked.Increment(ref assertions);}
    static void Denied(Action fn,string tag){bool blocked=false;try{fn();}catch(ModelIssue){blocked=true;}Check(blocked,tag);}
    static Frame View(params Row[] rows){return new Frame{rows=rows.ToList(),bottom=true,scale=1,group="sim"};}
    static Row Q(int i){return Cases34.R(i,LocalData.S_Tests52_Q_1+(i%20),LocalData.S_Tests52_Q_2);}
    static void Soak(int room){
        var a=Q(0);var b=Q(1);var frame=View(a,b);
        var cursor=new Ledger34(frame,start);
        var seen=new HashSet<string>();int gaps=0,miss=0;
        var sample=new Roster{expected=2};
        sample.cards.Add(new Roster.Card{label=LocalData.S_Tests52_Soak_1});sample.cards.Add(new Roster.Card{label=LocalData.S_Tests52_Soak_2});
        var h=(IntPtr)17;
        string id="sim"+room;
        Roster.Snapshot(id,h,start,2,sample);
        for(int minute=1;minute<=72*60;minute++){
            var now=start.AddMinutes(minute);
            var members=Roster.Snapshot(id,h,now,2,null,true);
            Check(members.Complete&&members.cached,"roster exhausted");
            for(int i=0;i<4;i++){
                var row=Q(minute*4+i);
                var next=View(a,b,row);
                var view=new View34{frame=next,at=now.AddMilliseconds(30*i),resumed=i==0&&minute%50==0,picture=new Picture()};
                cursor.Step(view,rows=>{},r=>Check(seen.Add(r.key)&&r.nick==LocalData.S_Tests52_Q_1+((minute*4+i)%20),LocalData.S_Tests52_Soak_3),(x,y)=>miss++,x=>gaps++);
                cursor.Step(view,rows=>{},r=>Check(false,"replay"),(x,y)=>miss++,x=>gaps++);
                a=b;b=row;
            }
        }
        Check(seen.Count==17280&&cursor.Pending==0&&cursor.delivered==seen.Count&&miss==0&&gaps==0,"ledger totals");
        Check(!Roster.Snapshot(id,h,start.AddDays(3).AddMinutes(1),3,null,true).Complete,"new member");
        Console.WriteLine(LocalData.S_Tests52_Soak_4,room);
    }
    static void Recovery(){
        var prev=View(Q(0),Q(1),Q(2));var next=View(Q(1),Q(2),Q(3));var hwnd=(IntPtr)11;
        var b=new Bridge52{last=prev,handle=hwnd,at=start};
        Check(b.CanResume(next,hwnd,start.AddSeconds(18)),"unambiguous recovery");
        Check(!b.CanResume(next,hwnd,start.AddSeconds(21))&&!b.CanResume(next,(IntPtr)12,start),LocalData.S_Tests52_Recovery_1);
        Check(!b.CanResume(View(Q(2),Q(3)),hwnd,start)&&!b.CanResume(View(Q(1),Q(2),Q(0)),hwnd,start),LocalData.S_Tests52_Recovery_2);
        Check(!b.CanResume(View(Q(1),Q(2),Q(3),Q(3)),hwnd,start),"duplicate anchors");
        var ledger=new Ledger34(prev,start);
        int n=0,miss=0,gaps=0;
        Action<View34> step=v=>ledger.Step(v,rows=>{},r=>n++,(r,t)=>miss++,x=>gaps++,false);
        step(new View34{at=start.AddSeconds(15),resumed=true,frame=next,picture=new Picture()});
        Check(n==1&&miss==0,LocalData.S_Tests52_Recovery_3);
        var media=Cases34.R(4,"B","I");
        var frame=View(Q(2),Q(3),media,Q(5));
        step(new View34{at=start.AddSeconds(16),frame=frame});
        Check(ledger.NeedsPixels&&miss==1&&ledger.Pending==1,LocalData.S_Tests52_Recovery_4);
        step(new View34{at=start.AddSeconds(17),frame=frame,picture=new Picture()});
        Check(n==2&&!ledger.NeedsPixels,"repeat frame pixels");
        step(new View34{at=start.AddSeconds(48),frame=View(Q(7)),resumed=true,picture=new Picture()});
        Check(n==2&&miss==2&&gaps==1,LocalData.S_Tests52_Recovery_5);
        foreach(string reason in new[]{LocalData.S_Tests52_Recovery_6,LocalData.S_Tests52_Recovery_7,LocalData.S_Tests52_Recovery_8,LocalData.S_Tests52_Recovery_9,LocalData.S_Tests52_Recovery_10,LocalData.S_Tests52_Recovery_11,LocalData.S_Tests52_Recovery_12})Check(Inbox52.Urgent(Inbox52.Classify(LocalData.S_Tests52_Recovery_13,reason)),"recoverable status");
        Check(Inbox52.CheckSilent(Q(3),LocalData.S_Tests52_Recovery_14,LocalData.S_Tests52_Recovery_15),LocalData.S_Tests52_Recovery_16);
        Check(!Inbox52.CheckSilent(Q(3),LocalData.S_Tests52_Recovery_14,LocalData.S_Tests52_Recovery_17),"solved");
        Check(!Inbox52.CheckSilent(Cases34.R(3,"A",LocalData.S_Tests52_Recovery_18),LocalData.S_Tests52_Recovery_14,LocalData.S_Tests52_Recovery_15),"joke");
    }
    static void Ledger(string file){
        string person=Row.Hash(LocalData.S_Tests52_Ledger_1);
        var q=new Inbox52(file);
        q.Event(prefix,group,person,"0001",LocalData.S_Tests52_Ledger_2,start);
        q.Event(prefix,group,person,"0002",LocalData.S_Tests52_Ledger_2,start);
        q.Event(prefix,group,Row.Hash(LocalData.S_Tests52_Ledger_3),"0003",LocalData.S_Tests52_Ledger_2,start);
        q.Event(prefix,group,person,LocalData.S_Tests52_Ledger_4,LocalData.S_Tests52_Ledger_5,start);
        Check(q.Count==1&&q.All()[0].key.EndsWith("0003"),"merged receipts");
        q.Hold(person,true);
        q=new Inbox52(file);
        Check(!q.failed&&q.Held().Single()==person&&q.Flag(start,"",true)==1&&q.All()[0].state==LocalData.S_Tests52_Ledger_6,"restart");
        q.Event(LocalData.S_Tests52_Ledger_7,group,person,"0003",LocalData.S_Tests52_Ledger_2,start);
        Check(q.Count==2&&q.Flag(start.AddSeconds(71),"",false)==1,LocalData.S_Tests52_Ledger_8);
        q.Hold(person,false);
        q.Done(prefix+"0003");
        q=new Inbox52(file);
        Check(q.Count==1&&!q.Held().Any()&&!q.failed,"manual resolve");
        Parallel.For(10,1040,i=>{
            q.Event(prefix,group,person,i.ToString(),LocalData.S_Tests52_Ledger_2,start);
            q.Event(prefix,group,person,i.ToString(),LocalData.S_Tests52_Ledger_5,start);
        });
        q=new Inbox52(file);
        Check(q.Count==1&&!q.failed&&q.All()[0].state==LocalData.S_Tests52_Ledger_9,"compaction");
        string log=File.ReadAllText(file);
        Check(!log.Contains(LocalData.S_Tests52_Ledger_10)&&!log.Contains(LocalData.S_Tests52_Q_1)&&!log.Contains(LocalData.S_Tests52_Ledger_11),"redacted log");
        File.AppendAllText(file,"partial");
        Check(new Inbox52(file).failed,"corruption");
    }
    static void Budget(string file){
        var c=new Cost52(file);int accepted=0;
        const int d=LocalData.N_Tests52_Budget_1;
        Parallel.For(0,25,i=>{try{c.Debit(d,100000,1);Interlocked.Increment(ref accepted);}catch(ModelIssue){}});
        Check(accepted==10&&c.last==1000000,"atomic budget");
        var reboot=new Cost52(file);
        Denied(()=>reboot.Debit(d,1,1),"reboot bypass");
        string body=LocalData.S_Tests52_Budget_1;
        reboot.Finish(d,100000,body);
        Check(reboot.last==900342,"usage");
        reboot.Finish(d,100000,"{}");
        Check(reboot.last==900342,"unknown usage");
        reboot.Debit(d+1,90000,1);
        reboot.Finish(d,100000,body);
        Check(reboot.last==90000,LocalData.S_Tests52_Budget_2);
        Denied(()=>reboot.Debit(d,1,1),"clock rollback");
        File.WriteAllText(file,"partial");
        Denied(()=>reboot.Debit(d+1,1,1),"truncated file");
        Check(Cost52.ReserveFor(DeepSeek.Pack(LocalData.S_Tests52_Budget_3,new{question=LocalData.S_Tests52_Budget_4}))>4960,"reservation");
        Pilot52.Current=new Pilot52();
        Check(Pilot52.Current.yuan==0,"offline");
        Denied(()=>new DeepSeek("offline-test-no-key").Send("{}",CancellationToken.None),"preflight local");
    }
    class Sink:Port35{
        public int sent;
        public void Prepare(){}
        public void Write(string s){}
        public void Submit(string s,Action verify){verify();sent++;}
        public bool Echo(string s){return false;}
        public bool Undo(string s){return true;}
        public void Dispose(){}
    }
    static void Delivery(){
        var longRun=new Session35(start,true);longRun.calls=101;
        Check(longRun.Active(start.AddDays(3))&&!new Session35(start).Active(start.AddHours(2)),"mode isolation");
        longRun.Stop("stop");Check(!longRun.Active(start.AddDays(3)),"manual stop");
        var opt=new Pilot52(LocalData.S_Tests52_Delivery_1,Row.Hash("room"),10,true);
        Check(opt.Count==1&&opt.Allows(0,LocalData.S_Tests52_Delivery_1,opt.hash)&&!opt.Allows(1,LocalData.S_Tests52_Delivery_1,opt.hash)&&!opt.Allows(0,LocalData.S_Tests52_Delivery_1,group)&&!opt.Allows(0,LocalData.S_Tests52_Ledger_11,group),"explicit binding");
        var session=new Session35(DateTime.UtcNow.AddSeconds(-4),true);
        var r=Q(7);r.receipt="0001";
        var t=new WindowTurn{person=r.Binding("sim"),row=r,first=DateTime.UtcNow.AddSeconds(-1)};
        var plan=new Plan(LocalData.S_Tests52_Delivery_2,"") {person=t.person,id=1,answer=LocalData.S_Tests52_Delivery_3};
        var sink=new Sink();
        Func<Result35> send=()=>session.Try(0,LocalData.S_Tests52_Ledger_11,group,t,plan,()=>false,()=>sink);
        Check(!send().sent&&!send().sent&&sink.sent==1&&!session.Ready54(0,DateTime.UtcNow)&&session.Ready54(1,DateTime.UtcNow),LocalData.S_Tests52_Delivery_4);
    }
    static int Main(){
        var path=Path.Combine(Path.GetTempPath(),LocalData.S_Tests52_Main_1+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        try{
            Parallel.Invoke(()=>Soak(1),()=>Soak(2));Recovery();
            Ledger(Path.Combine(path,"tickets"));Budget(Path.Combine(path,"budget"));Delivery();
            Console.WriteLine("PASS: "+assertions+LocalData.S_Tests52_Main_2);
            return 0;
        }catch(Exception ex){Console.WriteLine("FAIL: "+ex);return 1;}
        finally{
            foreach(var f in new[]{"tickets","budget"})File.Delete(Path.Combine(path,f));
            Directory.Delete(path);
        }
    }
}
