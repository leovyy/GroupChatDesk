using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class Cases35 {
    class Fake:Port35{
        public int step,writes,sends,undos;
        public string text;
        public Action onWrite;
        public void Prepare(){if(step==1)throw new Exception();}
        public void Write(string a){writes++;text=a;if(onWrite!=null)onWrite();if(step==2)throw new Exception();}
        public void Submit(string a,Action check){if(step==3||step==6)throw new Exception();check();sends++;if(step==4)throw new Exception();}
        public bool Echo(string a){return step!=5;}
        public bool Undo(string a){undos++;return step!=6;}
        public void Dispose(){}
    }
    const string hash=LocalData.S_Cases35_hash_1,hash2=LocalData.S_Cases35_hash2_1;
    static int tests;
    static void Ok(bool ok,string msg){tests++;if(!ok)throw new Exception("3.5 "+msg);}
    static Session35 RunNow(){return new Session35(DateTime.UtcNow.AddSeconds(-3));}
    static WindowTurn Question(int n=0){
        var row=Cases34.R(n,"A",LocalData.S_Cases35_Question_1);row.receipt="01";
        return new WindowTurn{person=row.Binding("room"),row=row,first=DateTime.UtcNow.AddMilliseconds(-500)};
    }
    static Plan Answer(WindowTurn t){return new Plan(LocalData.S_Cases35_Answer_1,LocalData.S_Cases35_Answer_2){answer=LocalData.S_Cases35_Answer_3,id=1,person=t.person};}
    static Result35 Test(Session35 s,WindowTurn t,Plan p,Fake f){
        return s.Try(0,LocalData.S_Cases35_Test_1,hash,t,p,()=>false,()=>f);
    }
    static void Deny(Action<WindowTurn,Plan> mutate){
        var t=Question();var p=Answer(t);mutate(t,p);var f=new Fake();
        Ok(!Test(RunNow(),t,p,f).sent&&f.writes==0,"unexpected write "+tests);
    }
    public static void Run(){
        var book=new Book(LocalData.S_Cases35_Run_1);Ok(book.baseline,"current book");
        Ok(Session35.Allowed(0,LocalData.S_Cases35_Test_1,hash)&&Session35.Allowed(1,LocalData.S_Cases35_Run_2,hash2),"both allowed");
        Ok(!Session35.Allowed(0,LocalData.S_Cases35_Test_1,hash2)&&!Session35.Allowed(1,LocalData.S_Cases35_Run_3,hash2)&&!Session35.Allowed(2,LocalData.S_Cases35_Test_1,hash),"deny misroute");
        var t=Question();var p=Answer(t);var f=new Fake();var s=RunNow();
        Ok(Test(s,t,p,f).sent&&f.writes==1&&f.sends==1&&f.text==p.answer&&s.echoes==1,"echo");
        Ok(!Test(s,t,p,f).sent&&!Test(s,Question(2),p,f).sent&&f.writes==1,"dedupe");
        Ok(s.Try(1,LocalData.S_Cases35_Run_2,hash2,t,p,()=>false,()=>f).sent&&s.echoes==2,"room isolation");
        for(int step=1;step<=6;step++){
            s=RunNow();f=new Fake{step=step};
            Ok(!Test(s,t,p,f).sent&&s.echoes==0,"failure "+step);
            Ok(f.sends==(step==4||step==5?1:0)&&f.undos==(step==2||step==3||step==6?1:0),"transaction "+step);
            Ok(s.halted==""&&s.Ready54(0,DateTime.UtcNow)==(step<4)&&s.Ready54(1,DateTime.UtcNow),"room-only hold "+step);
            Ok(!Test(s,t,p,f).sent&&f.sends<=1,"never retry "+step);
        }
        s=RunNow();f=new Fake{onWrite=()=>s.Stop("stop")};
        Ok(!Test(s,t,p,f).sent&&f.undos==1&&f.sends==0,"stop in flight");
        f=new Fake();s=RunNow();s.calls=Session35.Max;
        Ok(!Test(s,t,p,f).sent&&f.writes==0,"limit");
        Ok(!Test(new Session35(DateTime.UtcNow.AddHours(-2)),t,p,f).sent&&f.writes==0,"expiry");
        Ok(!Test(new Session35(DateTime.UtcNow),t,p,f).sent&&f.writes==0,"before start");
        Ok(!RunNow().Try(0,LocalData.S_Cases35_Test_1,hash,t,p,()=>true,()=>f).sent&&f.writes==0,"interrupted");
        Deny((x,y)=>x.row.isolated=true);Deny((x,y)=>x.row.listed=false);Deny((x,y)=>x.row.role=LocalData.S_Cases35_Run_4);
        Deny((x,y)=>x.row.receipt="");Deny((x,y)=>x.closed=true);Deny((x,y)=>y.person="other");
        Deny((x,y)=>y.reviewOnly=true);Deny((x,y)=>y.unresolved=true);Deny((x,y)=>x.first=x.first.AddMinutes(-2));
        foreach(var a in new[]{LocalData.S_Cases35_Run_5,LocalData.S_Cases35_Run_6,LocalData.S_Cases35_Run_7,LocalData.S_Cases35_Run_8})Deny((x,y)=>y.kind=a);
        foreach(var a in new[]{LocalData.S_Cases35_Run_9,LocalData.S_Cases35_Run_10,LocalData.S_Cases35_Run_11,LocalData.S_Cases35_Run_12,LocalData.S_Cases35_Run_13,LocalData.S_Cases35_Run_14,LocalData.S_Cases35_Run_15,LocalData.S_Cases35_Run_16,LocalData.S_Cases35_Run_17,LocalData.S_Cases35_Run_18,LocalData.S_Cases35_Question_1})Deny((x,y)=>y.answer=a);
        foreach(var q in new[]{LocalData.S_Cases35_Run_19,LocalData.S_Cases35_Run_20,LocalData.S_Cases35_Run_21,LocalData.S_Cases35_Run_13,LocalData.S_Cases35_Run_22,LocalData.S_Cases35_Run_6,LocalData.S_Cases35_Run_23})Deny((x,y)=>x.row.text=q);
        s=RunNow();f=new Fake();Parallel.For(0,100,i=>Test(s,t,p,f));Ok(f.writes==1&&f.sends==1,"race");
        p=new Plan(LocalData.S_Cases35_Answer_1,LocalData.S_Cases35_Run_24){answer=LocalData.S_Cases35_Run_25,person=t.person,reviewOnly=true,social=true,exploratory=true};
        Ok(Test(RunNow(),t,p,new Fake()).sent,"social");
        var frame=new Frame{bottom=true,group="room"};frame.rows.Add(t.row);
        Ok(Session35.Match(frame,t),"last speaker");
        var pic=Cases34.R(33,"A","I");frame.rows.Add(pic);Ok(!Session35.Match(frame,t),"unrelated media");
        t.bundle=new Bundle33{owner=t.person};t.bundle.Put(pic.handle,Task.FromResult(LocalData.S_Cases35_Run_26),DateTime.UtcNow);
        Ok(Session35.Match(frame,t),"own attachment");
        p=new Plan(LocalData.S_Cases35_Answer_1,LocalData.S_Cases35_Run_27){answer=LocalData.S_Cases35_Run_28,person=t.person,reviewOnly=true,exploratory=true,noLearn=true};
        Ok(Test(RunNow(),t,p,new Fake()).sent,"image");
        frame.rows[1]=Cases34.R(33,"B","I");Ok(!Session35.Match(frame,t),"foreign attachment");
        frame.rows[1]=Cases34.R(34,"B",LocalData.S_Cases35_Run_29);Ok(!Session35.Match(frame,t),"interjection");
        frame.rows[1].text=p.answer;Ok(!Session35.Echoed(frame,1,p.answer),"player echo");
        frame.rows[1].role=LocalData.S_Cases35_Run_4;Ok(Session35.Echoed(frame,1,p.answer),"verified echo");
        var ai=new Brain(book,null,CancellationToken.None);var now=DateTime.UtcNow;
        Ok(!ai.Delivered35(t.person,now).Any(),"no draft");
        ai.Confirm35(t.person,LocalData.S_Cases35_Run_30,now);Ok(ai.Delivered35(t.person,now).Single()==LocalData.S_Cases35_Run_30&&!ai.Delivered35("B",now).Any(),"speaker memory");
        Ok(!ai.Delivered35(t.person,now.AddMinutes(6)).Any(),"expiry memory");
        foreach(string body in new[]{LocalData.S_Cases35_Run_31,LocalData.S_Cases35_Run_32}){
            var q=Question();q.row.text=body;
            Plan ask=Brain.Inquiry351(new Plan(LocalData.S_Cases35_Run_33,LocalData.S_Cases35_Run_34),body,new ContextLine[0]);
            ask.person=q.person;
            Ok(ask.inquiry35&&ask.answer.Contains(LocalData.S_Cases35_Run_35)&&Test(RunNow(),q,ask,new Fake()).sent,"non factual help");
            Ok(!Brain.Inquiry351(new Plan(LocalData.S_Cases35_Run_33,""),body,new[]{new ContextLine{when=LocalData.S_Cases35_Run_36,text=LocalData.S_Cases35_Run_37}}).inquiry35,"late answer");
        }
        Ok(!Brain.Inquiry351(new Plan(LocalData.S_Cases35_Run_33,""),LocalData.S_Cases35_Run_38,new ContextLine[0]).inquiry35,"not a game");
        Ok(!Brain.Inquiry351(new Plan(LocalData.S_Cases35_Run_6,""),LocalData.S_Cases35_Run_39,new ContextLine[0]).inquiry35,"no bypass");
        s=RunNow();t=Question();p=Answer(t);p.id=-1;p.operator35=true;
        Ok(Test(s,t,p,new Fake()).sent,"manual approved");
        Ok(!Test(s,t,p,new Fake()).sent,"one per event");
        var at=DateTime.UtcNow;var h=(IntPtr)10;
        var sampleRoster=new Roster{expected=2};
        sampleRoster.cards.Add(new Roster.Card{label=LocalData.S_Cases35_Run_40,box=new System.Drawing.Rectangle(1,1,24,24)});
        sampleRoster.cards.Add(new Roster.Card{label=LocalData.S_Cases35_Run_41});
        Roster.Snapshot("sampleRoster",h,at,2,sampleRoster);
        var copy=Roster.Snapshot("sampleRoster",h,at.AddSeconds(1),2,null);
        Ok(copy.cached&&copy.Complete&&copy.cards.All(x=>x.box.IsEmpty),LocalData.S_Cases35_Run_42);
        var actor=new Row{role=LocalData.S_Cases35_Run_43,nick=LocalData.S_Cases35_Run_40};copy.Match(actor,c=>0);
        Ok(actor.listed&&!actor.isolated,"unique");
        Ok(!Roster.Snapshot("b",h,at,2,null).Complete,"no cross group");
        Ok(!Roster.Snapshot("sampleRoster",h,at,3,null).Complete&&!Roster.Snapshot("sampleRoster",h,at,2,null).Complete,LocalData.S_Cases35_Run_44);
        Roster.Snapshot("sampleRoster",h,at,2,sampleRoster);
        Ok(!Roster.Snapshot("sampleRoster",(IntPtr)11,at,2,null).Complete,"new window");
        Roster.Snapshot("sampleRoster",h,at,2,sampleRoster);
        Ok(!Roster.Snapshot("sampleRoster",h,at.AddMinutes(66),2,null).Complete,"expired");
        sampleRoster.cards[1].label=LocalData.S_Cases35_Run_40;Roster.Snapshot("sampleRoster",h,at,2,sampleRoster);
        actor=new Row{role=LocalData.S_Cases35_Run_43,nick=LocalData.S_Cases35_Run_40};
        Roster.Snapshot("sampleRoster",h,at,2,null).Match(actor,c=>0);
        Ok(actor.isolated&&!actor.listed,"duplicates");
        var pix=new Picture{w=60,h=30,data=new byte[7200]};
        var box=new System.Drawing.Rectangle(0,0,60,30);
        Ok(!Route.Green(pix,box),"overlay blocks");
        for(int i=0;i<7200;i+=4){pix.data[i]=95;pix.data[i+1]=167;}
        Ok(!Route.Green(pix,box),"no label");
        for(int i=400;i<500;i++)pix.data[i]=255;
        Ok(Route.Green(pix,box),"exposed");
        box.Offset(1,0);Ok(!Route.Green(pix,box),"bounds");
        var held=new Draft353();held.Record(0,hash,h,"row","p",LocalData.S_Cases35_Run_45,at);
        Ok(held.Matches(0,hash,h,"row","p",LocalData.S_Cases35_Run_45,at,false),"exact retained draft");
        Ok(!held.Matches(1,hash,h,"row","p",LocalData.S_Cases35_Run_45,at,false),"index");
        Ok(!held.Matches(0,hash2,h,"row","p",LocalData.S_Cases35_Run_45,at,false),"group");
        Ok(!held.Matches(0,hash,(IntPtr)12,"row","p",LocalData.S_Cases35_Run_45,at,false),"window");
        Ok(!held.Matches(0,hash,h,"new","p",LocalData.S_Cases35_Run_45,at,false),"changed row");
        Ok(!held.Matches(0,hash,h,"row","other",LocalData.S_Cases35_Run_45,at,false),"other player");
        Ok(!held.Matches(0,hash,h,"row","p",LocalData.S_Cases35_Run_46,at,false),"edited");
        Ok(!held.Matches(0,hash,h,"row","p",LocalData.S_Cases35_Run_45,at.AddMinutes(11),false),"stale");
        Ok(held.Matches(0,hash,h,"row","p",LocalData.S_Cases35_Run_45,at,true)&&!held.Matches(0,hash,h,"row","p",LocalData.S_Cases35_Run_45,at,true),"consume once");
        Console.WriteLine("3.5.3: "+tests+LocalData.S_Cases35_Run_47);
    }
}
