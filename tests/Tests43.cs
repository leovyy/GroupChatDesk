using System;
using System.Text;
using System.Threading;
using System.Linq;
using System.Collections.Generic;
class Tests43 {
    const string room=LocalData.S_Tests43_room_1,hash=LocalData.S_Tests43_hash_1;
    static int seq,n;
    static void Check(bool ok,string why){n++;if(!ok)throw new Exception(why);}
    static WindowTurn Turn(string q,int lag=1){
        var now=DateTime.UtcNow.AddSeconds(-lag);
        var r=new Row{key=(++seq).ToString(),receipt="42",arrived=now,nick=LocalData.S_Tests43_Turn_1,avatar=LocalData.S_Tests43_Turn_2,role=LocalData.S_Tests43_Turn_3,listed=true,type="ChatTextItemView",text=q};
        return new WindowTurn{row=r,person=r.Binding(room),first=now,at=now};
    }
    class Meter:Model{
        public int calls;public int limit;
        readonly DeepSeek ai=new DeepSeek(KeyStore.Startup());
        public string Ask(string sys,object data,CancellationToken token){
            if(calls>=limit)throw new ModelIssue(LocalData.S_Tests43_Ask_1);
            calls++;return ai.Ask(sys,data,token);
        }
    }

    class Probe:Model{
        public string data;public Queue<string> queue=new Queue<string>();
        public string Ask(string sys,object obj,CancellationToken token){
            if(sys==Voice.Check||sys==Voice.AdviceCheck)return "{\"ok\":true}";
            data=DeepSeek.Json(obj);
            return queue.Count>0?queue.Dequeue():LocalData.S_Tests43_Ask_2;
        }
    }
    static Plan Mistake(string p){
        return new Plan(LocalData.S_Tests43_Mistake_1,LocalData.S_Tests43_Mistake_2){content=LocalData.S_Tests43_Mistake_3,person=p,id=115,answer=LocalData.S_Tests43_Mistake_4};
    }
    static void Local(Book b){
        var search=new Search(b);
        Action<string,string> check=(q,expected)=>{
            var ids=search.Rank(q,-1,"");
            string rows=String.Join(" ",ids.Select(i=>b.refs[i]));
            Console.WriteLine(q+" "+rows);
            Check(ids.All(b.Usable43)&&ids.Take(3).Any(i=>b.Title(i).Contains(expected)||b.sections[i].StartsWith(expected)),"miss "+q);
        };
        Check(b.questions.Count==LocalData.N_Tests43_Local_1&&b.Core43==96,"index");
        for(int i=b.Core43;i<b.questions.Count;i++){
            Check(b.Usable43(i)&&b.Cites(i,b.facts[i][0])&&b.refs[i]=="K"+(i-95).ToString("D4"),"source "+i);
        }
        check(LocalData.S_Tests43_Mistake_3,LocalData.S_Tests43_Local_1);check(LocalData.S_Tests43_Local_2,LocalData.S_Tests43_Local_3);check(LocalData.S_Tests43_Local_4,LocalData.S_Tests43_Local_5);
        check(LocalData.S_Tests43_Local_6,"14");check(LocalData.S_Tests43_Local_7,"15");check(LocalData.S_Tests43_Local_8,"23");
        check(LocalData.S_Tests43_Local_9,"23");check(LocalData.S_Tests43_Local_10,LocalData.S_Tests43_Local_11);check(LocalData.S_Tests43_Local_12,"24");
        check(LocalData.S_Tests43_Local_13,"26");check(LocalData.S_Tests43_Local_14,"22");check(LocalData.S_Tests43_Local_15,"19");
        check(LocalData.S_Tests43_Local_16,"21");check(LocalData.S_Tests43_Local_17,"22");
        Check(Study43.Goal(LocalData.S_Tests43_Local_18,LocalData.S_Tests43_Mistake_3)==LocalData.S_Tests43_Local_19&&Study43.Goal(LocalData.S_Tests43_Local_20,LocalData.S_Tests43_Local_21)=="","relation");
        Check(Study43.Problem(LocalData.S_Tests43_Local_19,"10%")!=""&&Study43.Problem(LocalData.S_Tests43_Local_22,LocalData.S_Tests43_Local_23)!="","review");
        Check(!Study43.Catalog(b).Contains(LocalData.S_Tests43_Local_24)&&Study43.Locate(b,search,LocalData.S_Tests43_Local_25,new List<int>()).Count==0,"retired");
        Check(Study43.Locate(b,search,LocalData.S_Tests43_Local_26,new List<int>()).SequenceEqual(new[]{9,LocalData.N_Tests43_Local_2}),"multi");
        Check(Study43.Locate(b,search,LocalData.S_Tests43_Local_27,new List<int>()).Count==0,"instructions");
        Check(Study43.Unproved(LocalData.S_Tests43_Local_28,LocalData.S_Tests43_Local_29)!=""&&Study43.Unproved(LocalData.S_Tests43_Local_28,LocalData.S_Tests43_Local_30)=="","quantity");
        Check(Study43.Unproved(LocalData.S_Tests43_Local_31,LocalData.S_Tests43_Local_32)!="","promise");
        const string known=LocalData.S_Tests43_Local_33;
        Check(Talk42.Partial(LocalData.S_Tests43_Local_34,known)&&!Talk42.Partial(LocalData.S_Tests43_Local_35,known),"accepted");
        Check(!Talk42.Accepted43(LocalData.S_Tests43_Local_36)&&!Talk42.Accepted43(LocalData.S_Tests43_Local_37),"hypothetical");
        var map=Turn(LocalData.S_Tests43_Local_38);
        var dir=new Plan(LocalData.S_Tests43_Mistake_1,LocalData.S_Tests43_Local_39){person=map.person,id=b.Core43+77,answer=LocalData.S_Tests43_Local_40};
        Check(Session35.Block(map,dir,DateTime.UtcNow)=="","map");
        dir.answer=LocalData.S_Tests43_Local_41;Check(Session35.Block(map,dir,DateTime.UtcNow)!="","insult");
        dir.answer=LocalData.S_Tests43_Local_42;Check(Session35.Block(map,dir,DateTime.UtcNow)!="","mixed insult");
        var intro=new Plan(LocalData.S_Tests43_Mistake_1,""){social=true,intro43=true,audience=LocalData.S_Tests43_Local_43,timing41="wait"};
        var c=new Courtesy41();var time=DateTime.UtcNow;
        c.Echo("prior",intro,time);var next=Turn(LocalData.S_Tests43_Local_44);
        Check(c.Hold(next,intro,false,time)==""&&c.Hold(next,intro,true,time)!="","intro spacing");
        intro.intro43=false;Check(c.Hold(next,intro,false,time)!="",LocalData.S_Tests43_Local_45);
        var t=Turn(LocalData.S_Tests43_Local_18);var now=DateTime.UtcNow;var f=new Probe();
        var brain=new Brain(b,f,CancellationToken.None,new MemoryBank());
        var m=Mistake(t.person);
        brain.Accept(m,now);
        brain.Decide(new Policy(b),room,t.row,now,null);
        Check(f.data!=null&&!f.data.Contains(m.answer),"no draft recall");
        brain.Echo43(m,now);
        brain.Decide(new Policy(b),room,t.row,now,null);
        Check(f.data.Contains(m.answer)&&f.data.Contains(LocalData.S_Tests43_Local_46),"confirmed");
        brain.Decide(new Policy(b),LocalData.S_Tests43_Local_47,t.row,now,null);
        Check(!f.data.Contains(m.answer),"another room");
        var other=Turn(LocalData.S_Tests43_Local_18);other.row.nick=LocalData.S_Tests43_Local_48;other.row.avatar=LocalData.S_Tests43_Local_49;
        brain.Decide(new Policy(b),room,other.row,now,null);Check(!f.data.Contains(m.answer),"another player");
        brain.Decide(new Policy(b),room,t.row,now.AddMinutes(6),null);Check(!f.data.Contains(m.answer),"expired");
        f.queue.Enqueue(DeepSeek.Json(new{action="lookup",audience="bot",timing="join",reply=LocalData.S_Tests43_Local_50}));
        f.queue.Enqueue(DeepSeek.Json(new{action="lookup",audience="bot",timing="join",reply=LocalData.S_Tests43_Local_51}));
        brain.Decide(new Policy(b),room,Turn(LocalData.S_Tests43_Local_52).row,now,null);
        Check(f.queue.Count==0&&f.data.Contains(LocalData.S_Tests43_Local_51)&&f.data.Contains(LocalData.S_Tests43_Local_53)&&f.data.Contains("\"remainingReads\":0"),"two reads");
        Console.WriteLine("4.3 passed "+n);
    }
    static void Trial(Book b,string mode){
        var api=new Meter{limit=20};
        var brain=new Brain(b,api,CancellationToken.None,new MemoryBank());
        var courtesy=new Courtesy41();
        Action<string,string,string[]> ask=(player,q,lines)=>{
            var t=Turn(q);t.row.nick=player;t.row.avatar=LocalData.S_Tests43_Turn_1+player;t.person=t.row.Binding(room);
            bool busy=lines.Length>1;
            var ctx=lines.Select(val=>new ContextLine{when=val.StartsWith(LocalData.S_Tests43_Trial_1)?LocalData.S_Tests43_Trial_2:LocalData.S_Tests43_Trial_3,text=val.Substring(1),who=val.StartsWith(LocalData.S_Tests43_Trial_4)?LocalData.S_Tests43_Trial_5:LocalData.S_Tests43_Trial_6,subject=""}).ToArray();
            if(player==LocalData.S_Tests43_Trial_7)brain.Echo43(Mistake(t.person),DateTime.UtcNow);
            t.row.floor41=courtesy.Snapshot(t.person,DateTime.UtcNow,busy);
            var d=brain.Decide(new Policy(b),room,t.row,DateTime.UtcNow,ctx);
            var hold=courtesy.Hold(t,d,busy,DateTime.UtcNow);
            var gate=Session35.Block(t,d,DateTime.UtcNow);
            string status=hold!=""?LocalData.S_Tests43_Trial_8+hold:d.kind!=LocalData.S_Tests43_Mistake_1?d.kind:gate!=""?LocalData.S_Tests43_Trial_9+gate:LocalData.S_Tests43_Trial_10;
            Console.WriteLine(player+" "+q+" | "+status+" | "+d.reason+" | "+d.answer);
            Console.WriteLine(d.audit);
            if(status==LocalData.S_Tests43_Trial_10){
                var now=DateTime.UtcNow;brain.Accept(d,now);brain.Echo43(d,now);courtesy.Echo(t.person,d,now);
            }
            if(d.reason.Contains(LocalData.S_Tests43_Trial_11)||d.reason.Contains(LocalData.S_Tests43_Trial_12))throw new Exception(d.reason);
        };
        var nil=new string[0];
        if(mode=="ring"){
            ask(LocalData.S_Tests43_Trial_13,LocalData.S_Tests43_Trial_14,nil);
            ask(LocalData.S_Tests43_Trial_15,LocalData.S_Tests43_Trial_16,nil);
        }else if(mode=="knowledge"){
            ask(LocalData.S_Tests43_Trial_17,LocalData.S_Tests43_Mistake_3,nil);
            ask(LocalData.S_Tests43_Trial_17,LocalData.S_Tests43_Local_18,nil);
            ask(LocalData.S_Tests43_Trial_7,LocalData.S_Tests43_Trial_18,nil);
            ask(LocalData.S_Tests43_Trial_15,LocalData.S_Tests43_Trial_19,nil);
            ask(LocalData.S_Tests43_Trial_20,LocalData.S_Tests43_Trial_21,nil);
            ask(LocalData.S_Tests43_Trial_13,LocalData.S_Tests43_Trial_22,nil);
        }else if(mode=="social"){
            ask(LocalData.S_Tests43_Trial_17,LocalData.S_Tests43_Trial_23,nil);
            ask(LocalData.S_Tests43_Local_48,LocalData.S_Tests43_Local_44,new[]{LocalData.S_Tests43_Trial_24});
            ask(LocalData.S_Tests43_Trial_17,LocalData.S_Tests43_Trial_25,nil);
            ask(LocalData.S_Tests43_Trial_15,LocalData.S_Tests43_Trial_26,new[]{LocalData.S_Tests43_Trial_27,LocalData.S_Tests43_Trial_28});
            ask(LocalData.S_Tests43_Trial_20,LocalData.S_Tests43_Trial_29,new[]{LocalData.S_Tests43_Trial_30});
            ask(LocalData.S_Tests43_Trial_13,LocalData.S_Tests43_Trial_14,nil);
        }else if(mode=="route"){
            ask(LocalData.S_Tests43_Trial_17,LocalData.S_Tests43_Trial_31,nil);
            ask(LocalData.S_Tests43_Local_48,LocalData.S_Tests43_Trial_32,nil);
            ask(LocalData.S_Tests43_Trial_17,LocalData.S_Tests43_Trial_33,nil);
            ask(LocalData.S_Tests43_Local_48,LocalData.S_Tests43_Trial_34,nil);
            ask(LocalData.S_Tests43_Trial_7,LocalData.S_Tests43_Local_18,nil);
        }else throw new Exception("mode");
        Console.WriteLine("Requests "+api.calls);
    }
    static int Main(string[] args){
        Console.OutputEncoding=Encoding.UTF8;
        try{
            var book=new Book(Book.WorldFile){useCorpus=false}.Attach43();
            if(args.Length==0)Local(book);else Trial(book,args[0].TrimStart('-'));
            return 0;
        }catch(Exception ex){Console.WriteLine(ex.Message+" "+ex.StackTrace);return 1;}
    }
}
