using System;
using System.Text;
using System.Threading;
using System.Linq;
using System.Collections.Generic;
class Tests42 {
    const string room=LocalData.S_Tests42_room_1,hash=LocalData.S_Tests42_hash_1;
    static int seq,n;
    static void Check(bool ok,string why){n++;if(!ok)throw new Exception(why);}
    static WindowTurn Turn(string q,int lag=1){
        var now=DateTime.UtcNow.AddSeconds(-lag);
        var r=new Row{key=(++seq).ToString(),receipt="42",arrived=now,nick=LocalData.S_Tests42_Turn_1,avatar=LocalData.S_Tests42_Turn_2,role=LocalData.S_Tests42_Turn_3,listed=true,type="ChatTextItemView",text=q};
        return new WindowTurn{row=r,person=r.Binding(room),first=now,at=now};
    }
    class Port:Port35{
        public int focus,step,writes,sends,disposed;
        public void Prepare(){if(focus-->0)throw new FocusBusy42(LocalData.S_Tests42_Prepare_1);if(step==1)throw new Exception("draft");}
        public void Write(string answer){writes++;if(step==2)throw new FocusBusy42(LocalData.S_Tests42_Write_1);}
        public void Submit(string answer,Action guard){if(step==3)throw new FocusBusy42(LocalData.S_Tests42_Submit_1);guard();sends++;if(step==4)throw new FocusBusy42(LocalData.S_Tests42_Submit_2);}
        public bool Echo(string a){return step!=5;}
        public bool Undo(string a){return true;}
        public void Dispose(){disposed++;}
    }
    static Session35 Run(){return new Session35(DateTime.UtcNow.AddMinutes(-1));}
    static Result35 Post(Session35 s,WindowTurn t,Port port,Plan p=null,bool stale=false){
        return s.Try(0,LocalData.S_Tests42_Post_1,hash,t,p??new Plan(LocalData.S_Tests42_Post_2,LocalData.S_Tests42_Post_3){person=t.person,id=9,answer=LocalData.S_Tests42_Post_4},()=>stale,()=>port);
    }
    static void Transport(){
        for(int i=1;i<=6;i++){
            var t=Turn(LocalData.S_Tests42_Transport_1);var p=new Port{focus=i};var s=Run();
            Result35 res;int rounds=0;
            do{res=Post(s,t,p);rounds++;Check(!res.deferred||p.writes==0&&s.calls==0&&t.retry42.due>DateTime.UtcNow,"before write");}while(res.deferred&&rounds<9);
            Check(i==6?!res.sent&&p.writes==0&&s.calls==0:res.sent&&p.writes==1&&p.sends==1&&s.echoes==1,"exact once "+i);
            Check(!Post(s,t,p).sent&&p.disposed==rounds,"no later resend");
        }
        for(int i=1;i<=5;i++){
            var t=Turn(LocalData.S_Tests42_Transport_1);var p=new Port{step=i};var s=Run();
            var res=Post(s,t,p);
            Check(!res.deferred&&!res.sent&&!Post(s,t,p).sent&&p.sends==(i>=4?1:0)&&p.writes==(i==1?0:1),"no replay "+i);
        }
        var a=Turn(LocalData.S_Tests42_Transport_1);var fake=new Port{focus=1};var session=Run();
        Check(Post(session,a,fake).deferred,"retry requested");
        Check(a.retry42.Cancelled(true,2,2,false)&&a.retry42.Cancelled(false,1,2,false)&&a.retry42.Cancelled(false,1,1,true)&&!a.retry42.Cancelled(false,1,1,false),"during waiting");
        Check(!Post(session,a,fake,null,true).sent&&fake.writes==0,"stale blocked");
        session.Stop("stop");Check(!Post(session,a,fake).sent,"stop");
        Check(!Post(Run(),Turn(LocalData.S_Tests42_Transport_1,29),new Port{focus=1}).deferred,"expiry");
        Check(Post(Run(),Turn(LocalData.S_Tests42_Transport_1),new Port{focus=1,step=1}).detail.Contains(LocalData.S_Tests42_Prepare_1),"diagnosis");
        var fresh=Turn(LocalData.S_Tests42_Transport_1);var ss=Run();int init=0;
        Func<Result35> open=()=>ss.Try(0,LocalData.S_Tests42_Post_1,hash,fresh,new Plan(LocalData.S_Tests42_Post_2,LocalData.S_Tests42_Post_3){person=fresh.person,id=9,answer=LocalData.S_Tests42_Transport_2},()=>false,()=>{
            if(init++==0)throw new FocusBusy42(LocalData.S_Tests42_Transport_3);return new Port();
        });
        Check(open().deferred&&open().sent&&ss.calls==1,LocalData.S_Tests42_Transport_4);
    }
    class Meter:Model{
        public int calls;public int limit;
        readonly DeepSeek ai=new DeepSeek(KeyStore.Startup());
        public string Ask(string sys,object data,CancellationToken token){
            if(calls>=limit)throw new ModelIssue(LocalData.S_Tests42_Ask_1);
            calls++;return ai.Ask(sys,data,token);
        }
    }
    class Stub:Model{
        public string output;
        public bool ok=true;
        public string Ask(string sys,object data,CancellationToken token){
            if(sys==Voice.Check||sys==Voice.AdviceCheck)return ok?"{\"ok\":true}":"{\"ok\":false}";
            if(sys==Brain.OpenCheck)return LocalData.S_Tests42_Ask_2;
            return output;
        }
    }
    static Plan Sim(Book book,Model model,WindowTurn t,ContextLine[] ctx=null){
        return new Brain(book,model,CancellationToken.None,new MemoryBank()).Decide(new Policy(book),room,t.row,DateTime.UtcNow,ctx);
    }
    static void Rules(Book book){
        const string coin=LocalData.S_Tests42_Rules_1,menu=LocalData.S_Tests42_Rules_2;
        const string ring=LocalData.S_Tests42_Rules_3;
        var s=new Stub{output=DeepSeek.Json(new{action="answer",audience="group",timing="join",id=16,quote=book.facts[16][0],reply=menu})};
        foreach(var q in new[]{coin,LocalData.S_Tests42_Rules_4,LocalData.S_Tests42_Rules_5,LocalData.S_Tests42_Rules_6}){
            var t=Turn(q);var d=Sim(book,s,t);
            Check(d.kind==LocalData.S_Tests42_Post_2&&Talk42.Allowed(d,q)&&Post(Run(),t,new Port(),d).sent,"public "+q+" "+d.reason);
            d.answer+=LocalData.S_Tests42_Rules_7;Check(!Post(Run(),t,new Port(),d).sent,"no edits");
        }
        foreach(string q in new[]{LocalData.S_Tests42_Rules_8,LocalData.S_Tests42_Rules_9,LocalData.S_Tests42_Rules_10,LocalData.S_Tests42_Rules_11,LocalData.S_Tests42_Rules_12,LocalData.S_Tests42_Rules_13,LocalData.S_Tests42_Rules_14,LocalData.S_Tests42_Rules_15,LocalData.S_Tests42_Rules_16,LocalData.S_Tests42_Rules_17,LocalData.S_Tests42_Rules_18,LocalData.S_Tests42_Rules_19,LocalData.S_Tests42_Rules_20,LocalData.S_Tests42_Rules_21,LocalData.S_Tests42_Rules_22}){
            var t=Turn(q);var d=Sim(book,s,t);
            Check(!Talk42.Currency(q)&&!Post(Run(),t,new Port(),d).sent,"deny "+q);
        }
        foreach(var a in new[]{LocalData.S_Tests42_Rules_23,LocalData.S_Tests42_Rules_24,LocalData.S_Tests42_Rules_25,LocalData.S_Tests42_Rules_26,LocalData.S_Tests42_Rules_27,LocalData.S_Tests42_Rules_28,LocalData.S_Tests42_Rules_29,LocalData.S_Tests42_Rules_30,LocalData.S_Tests42_Rules_31,LocalData.S_Tests42_Rules_32,LocalData.S_Tests42_Rules_33})
            Check(!Talk42.PublicText(coin,a),"bad reply "+a);
        s.ok=false;var qq=Turn(coin);Check(!Post(Run(),qq,new Port(),Sim(book,s,qq)).sent,"verification failure");s.ok=true;
        foreach(var name in new[]{LocalData.S_Tests42_Rules_34,LocalData.S_Tests42_Rules_35,LocalData.S_Tests42_Rules_36}){
            var q=ring.Replace(LocalData.S_Tests42_Rules_34,name);Check(Talk42.Ring(q)&&new Search(book).Rank(q,-1,"").Contains(49),"alias "+name);
            foreach(bool good in new[]{true,false}){
                var t=Turn(q);
                s.output=DeepSeek.Json(new{action="answer",audience="group",timing="join",id=49,quote=book.facts[49][0],
                    reply=good?LocalData.S_Tests42_Rules_37:LocalData.S_Tests42_Rules_38});
                var d=Sim(book,s,t);
                Check(Post(Run(),t,new Port(),d).sent==good,"partial "+d.reason);
            }
        }
        Check(Talk42.Invented42(LocalData.S_Tests42_Rules_39)&&!Talk42.Invented42(LocalData.S_Tests42_Rules_40),"joke");
        Check(Talk42.RewriteJoke(LocalData.S_Tests42_Rules_41,LocalData.S_Tests42_Rules_42)&&Talk42.RewriteJoke(LocalData.S_Tests42_Rules_43,LocalData.S_Tests42_Rules_44)&&!Talk42.RewriteJoke(LocalData.S_Tests42_Rules_45,LocalData.S_Tests42_Rules_46),"joke retry scope");
        var remark=new ContextLine{when=LocalData.S_Tests42_Rules_47,who=LocalData.S_Tests42_Rules_48,text=LocalData.S_Tests42_Rules_49};
        Check(Talk42.Bar(new[]{remark}),"prior observation");remark.who=LocalData.S_Tests42_Rules_50;
        Check(!Talk42.Bar(new[]{remark}),"different player");remark.who=LocalData.S_Tests42_Rules_48;remark.text=LocalData.S_Tests42_Rules_51;
        Check(!Talk42.Bar(new[]{remark}),"third party");
        var c=new Courtesy41();var x=Turn(LocalData.S_Tests42_Rules_52);
        s.output=DeepSeek.Json(new{action="chat",timing="wait",opening="spark",audience="aside",reply=LocalData.S_Tests42_Rules_53});
        var joke=Sim(book,s,x);
        Check(joke.social&&c.Hold(x,joke,false,DateTime.UtcNow)==""&&c.Waiting(x,joke,DateTime.UtcNow)&&c.Hold(x,joke,true,DateTime.UtcNow)!="","model has room "+joke.reason);
        s.output=DeepSeek.Json(new{action="chat",timing="join",opening="private",audience="peer",reply=LocalData.S_Tests42_Rules_54});
        Check(Sim(book,s,x).kind==LocalData.S_Tests42_Rules_55,"interruption");
        var at=DateTime.UtcNow;
        var direct=new Plan(LocalData.S_Tests42_Post_2,""){social=true,audience=LocalData.S_Tests42_Rules_56,timing41="join"};
        c.Echo(x.person,direct,at);c.Echo(x.person,direct,at.AddSeconds(20));
        Check(c.Snapshot(x.person,at.AddSeconds(25),false).Contains(LocalData.S_Tests42_Rules_57)&&!c.Snapshot("different",at.AddSeconds(25),false).Contains(LocalData.S_Tests42_Rules_57),"warmth isolated");
        c.Back(x.person,at.AddSeconds(26));Check(!c.Snapshot(x.person,at.AddSeconds(28),false).Contains(LocalData.S_Tests42_Rules_57),"respect");
    }
    static void Trial(Book book,int set){
        var api=new Meter{limit=20};var c=new Courtesy41();
        int n=0;
        Action<string,string,string[],bool> ask=(label,q,previous,busy)=>{
            if(set==4&&label!=LocalData.S_Tests42_Trial_1&&label!=LocalData.S_Tests42_Trial_2)return;
            if(set==3&&label!=LocalData.S_Tests42_Trial_1&&label!=LocalData.S_Tests42_Trial_2&&label!=LocalData.S_Tests42_Trial_3)return;
            var t=Turn(q);var p=t.person;t.row.floor41=c.Snapshot(p,DateTime.UtcNow,busy);
            var roomLines=previous.Select((val,i)=>new ContextLine{who=val.StartsWith(LocalData.S_Tests42_Trial_4)?LocalData.S_Tests42_Rules_48:val.StartsWith(LocalData.S_Tests42_Trial_5)?LocalData.S_Tests42_Rules_50:LocalData.S_Tests42_Trial_6,text=val.Substring(1),when=val.StartsWith(LocalData.S_Tests42_Trial_7)?LocalData.S_Tests42_Trial_8:LocalData.S_Tests42_Rules_47,subject=""}).ToArray();
            var d=Sim(book,api,t,roomLines);
            var hold=c.Hold(t,d,busy,DateTime.UtcNow);
            string gate=Session35.Block(t,d,DateTime.UtcNow);
            string status=hold!=""?LocalData.S_Tests42_Trial_9+hold:d.kind!=LocalData.S_Tests42_Post_2?d.kind:gate!=""?LocalData.S_Tests42_Trial_10+gate:c.Waiting(t,d,DateTime.UtcNow)?LocalData.S_Tests42_Trial_11:LocalData.S_Tests42_Trial_12;
            Console.WriteLine((++n)+" | "+label+" | "+q+" | "+d.timing41+" | "+status+" | "+d.reason+" | "+d.answer);
            if(status.Contains(LocalData.S_Tests42_Trial_13)||status.Contains(LocalData.S_Tests42_Trial_14))Console.WriteLine(d.audit);
            if(d.reason.Contains(LocalData.S_Tests42_Trial_15)||d.reason.Contains(LocalData.S_Tests42_Trial_16))throw new Exception(d.reason);
        };
        var nil=new string[0];
        if(set==1){
            ask(LocalData.S_Tests42_Trial_17,LocalData.S_Tests42_Rules_3,nil,false);
            ask(LocalData.S_Tests42_Trial_18,LocalData.S_Tests42_Rules_1,nil,false);
            ask(LocalData.S_Tests42_Trial_19,LocalData.S_Tests42_Trial_20,nil,false);
            ask(LocalData.S_Tests42_Trial_21,LocalData.S_Tests42_Trial_22,nil,false);
            ask(LocalData.S_Tests42_Trial_23,LocalData.S_Tests42_Trial_24,nil,false);
            ask(LocalData.S_Tests42_Trial_25,LocalData.S_Tests42_Trial_26,nil,false);
            ask(LocalData.S_Tests42_Trial_27,LocalData.S_Tests42_Trial_28,new[]{LocalData.S_Tests42_Trial_29},false);
        }else{
            ask(LocalData.S_Tests42_Trial_1,LocalData.S_Tests42_Trial_30,nil,false);
            ask(LocalData.S_Tests42_Trial_2,LocalData.S_Tests42_Trial_31,nil,false);
            ask(LocalData.S_Tests42_Trial_32,LocalData.S_Tests42_Trial_33,new[]{LocalData.S_Tests42_Trial_34,LocalData.S_Tests42_Trial_35},true);
            ask(LocalData.S_Tests42_Trial_36,LocalData.S_Tests42_Trial_37,new[]{LocalData.S_Tests42_Trial_38,LocalData.S_Tests42_Trial_39},true);
            ask(LocalData.S_Tests42_Trial_40,LocalData.S_Tests42_Trial_41,new[]{LocalData.S_Tests42_Trial_42},false);
            ask(LocalData.S_Tests42_Trial_43,LocalData.S_Tests42_Trial_28,new[]{LocalData.S_Tests42_Trial_44,LocalData.S_Tests42_Trial_45,LocalData.S_Tests42_Trial_46},true);
            ask(LocalData.S_Tests42_Trial_3,LocalData.S_Tests42_Trial_47,new[]{LocalData.S_Tests42_Trial_48},false);
        }
        Console.WriteLine("Requests: "+api.calls);
    }
    static int Main(string[] args){
        Console.OutputEncoding=Encoding.UTF8;
        try{
            var book=new Book(Book.WorldFile){useCorpus=false};Check(book.World&&book.baseline,"world");
            if(args.SequenceEqual(new[]{"--knowledge"}))Trial(book,1);
            else if(args.SequenceEqual(new[]{"--social"}))Trial(book,2);
            else if(args.SequenceEqual(new[]{"--review"}))Trial(book,3);
            else if(args.SequenceEqual(new[]{"--jokes"}))Trial(book,4);
            else {Transport();Rules(book);Console.WriteLine("4.2 checks: "+n);}
            return 0;
        }catch(Exception ex){Console.WriteLine(ex.Message);return 1;}
    }
}
