using System;
using System.Text;
using System.Threading;
using System.Linq;
using System.Collections.Generic;
class Tests50 {
    const string room=LocalData.S_Tests50_room_1,hash=LocalData.S_Tests50_hash_1;
    static int seq,n;
    static void Check(bool ok,string why){n++;if(!ok)throw new Exception(why);}
    static WindowTurn Turn(string q,int lag=1){
        var now=DateTime.UtcNow.AddSeconds(-lag);
        var r=new Row{key=(++seq).ToString(),receipt="42",arrived=now,nick=LocalData.S_Tests50_Turn_1,avatar=LocalData.S_Tests50_Turn_2,role=LocalData.S_Tests50_Turn_3,listed=true,type="ChatTextItemView",text=q};
        return new WindowTurn{row=r,person=r.Binding(room),first=now,at=now};
    }
    class Meter:Model{
        public int calls;public int limit;
        readonly DeepSeek ai=new DeepSeek(KeyStore.Startup());
        public string Ask(string sys,object data,CancellationToken token){
            if(calls>=limit)throw new ModelIssue(LocalData.S_Tests50_Ask_1);
            calls++;return ai.Ask(sys,data,token);
        }
    }

    class Fake:Model {
        public List<string> seen=new List<string>();
        public Queue<string> feed=new Queue<string>();
        public void Say(string act,string line,string code="",string quote=""){
            feed.Enqueue(DeepSeek.Json(new{action=act,target="me",timing="join",move="solve",reply=line,@ref=code,quote}));
        }

        public string Ask(string system,object data,CancellationToken token){
            if(system.Contains("verdict"))throw new Exception(LocalData.S_Tests50_Ask_2);
            seen.Add(DeepSeek.Json(data));
            if(feed.Count==0)throw new Exception("fake exhausted");
            return feed.Dequeue();
        }
    }
    class Trial{
        public Brain brain;public Room50 state;
        public Policy rules;
        public Courtesy41 courtesy=new Courtesy41();
        public string status="";
        public List<Tuple<string,string>> past=new List<Tuple<string,string>>();
        readonly string room;
        public Trial(Book b,Model m,MemoryBank store=null,string group=Tests50.room){
            room=group;
            brain=new Brain(b,m,CancellationToken.None,store??new MemoryBank());rules=new Policy(b);
            state=new Room50(room);brain.Bind50(state);
        }
        public void Seed(string s){
            var r=Turn(s).row;state.Seed(new[]{r},DateTime.UtcNow);
        }
        public Plan Ask(string name,string q,string after="",bool busy=false,bool show=true){
            var t=Turn(q);t.row.nick=name;t.row.avatar=LocalData.S_Tests50_Ask_3+name;t.person=t.row.Binding(room);
            var p=t.person;var now=DateTime.UtcNow;
            t.row.floor41=courtesy.Snapshot(p,now,busy);
            var peers=past.Reverse<Tuple<string,string>>().Take(6).Reverse().ToArray();
            var aliases=peers.Select(x=>x.Item1).Distinct().Where(x=>x!=name).ToList();
            var ctx=peers.Select(x=>new ContextLine{who=name==x.Item1?LocalData.S_Tests50_Ask_4:LocalData.S_Tests50_Ask_5+(aliases.IndexOf(x.Item1)+1),when=LocalData.S_Tests50_Ask_6,subject="",text=x.Item2}).ToList();
            if(after!="")ctx.Add(new ContextLine{who=LocalData.S_Tests50_Ask_7,when=LocalData.S_Tests50_Ask_8,text=after,subject=""});
            if(courtesy.Stop(t.row,p,now)||courtesy.Quiet(p,now)&&!Courtesy41.Called(q)){status=LocalData.S_Tests50_Ask_9;return new Plan(LocalData.S_Tests50_Ask_10,LocalData.S_Tests50_Ask_11);}
            var d=brain.Decide(rules,room,t.row,now,ctx.ToArray());
            var hold=courtesy.Hold(t,d,busy,DateTime.UtcNow);
            string gate=Session35.Block(t,d,DateTime.UtcNow);
            status=hold!=""?LocalData.S_Tests50_Ask_12+hold:d.kind!=LocalData.S_Tests50_Ask_13?d.kind:gate!=""?LocalData.S_Tests50_Ask_14+gate:LocalData.S_Tests50_Ask_15;
            if(show){
                Console.WriteLine(name+" "+q+" | "+status+" | "+d.reason+" | "+d.answer);
                Console.WriteLine(d.audit);
            }
            if(Rhythm.SafeContext(t.row))past.Add(Tuple.Create(name,q));
            if(status==LocalData.S_Tests50_Ask_15){
                now=DateTime.UtcNow;brain.Accept(d,now);brain.Echo43(d,now);courtesy.Echo(p,d,now);
            }
            if(d.reason.Contains(LocalData.S_Tests50_Ask_16)||d.reason.Contains(LocalData.S_Tests50_Ask_17))throw new Exception(d.reason);
            return d;
        }
    }
    static void Online(Book b,string mode){
        var m=new Meter{limit=23};
        var t=new Trial(b,m);
        if(mode=="banter"){
            t.Ask(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Online_2);
            t.Ask(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Online_4);
            t.Ask(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Online_5);
            t.Ask(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Online_6);
            t.Ask(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Online_7);
            t.Ask(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Online_8);
            t.Ask(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Online_9);
        }else if(mode=="facts"){
            t.Seed(LocalData.S_Tests50_Online_10);
            t.Ask(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Online_11);
            t.Ask(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Online_12);
            t.Ask(LocalData.S_Tests50_Online_13,LocalData.S_Tests50_Online_14);
            t.Ask(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Online_15);
            t.Ask(LocalData.S_Tests50_Online_13,LocalData.S_Tests50_Online_16);
            t.Ask(LocalData.S_Tests50_Online_17,LocalData.S_Tests50_Online_18,LocalData.S_Tests50_Online_19);
        }else if(mode=="reason"){
            t.Ask(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Online_11);
            t.Ask(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Online_20);
            t.Ask(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Online_21);
            t.Ask(LocalData.S_Tests50_Online_13,LocalData.S_Tests50_Online_22);
            t.Ask(LocalData.S_Tests50_Online_17,LocalData.S_Tests50_Online_23,LocalData.S_Tests50_Online_24,true);
            t.Ask(LocalData.S_Tests50_Online_25,LocalData.S_Tests50_Online_26);
        }else if(mode=="repair"){
            string who=Turn("").person;
            var r=Turn(LocalData.S_Tests50_Online_27).row;r.nick=LocalData.S_Tests50_Online_1;r.avatar=LocalData.S_Tests50_Online_28;who=r.Binding(room);
            t.brain.Echo43(new Plan(LocalData.S_Tests50_Ask_13,LocalData.S_Tests50_Online_29){person=who,content=LocalData.S_Tests50_Online_30,answer=LocalData.S_Tests50_Online_31,move50="solve",id=115},DateTime.UtcNow);
            t.Ask(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Online_32);
            t.Ask(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Online_33);
            t.Ask(LocalData.S_Tests50_Online_13,LocalData.S_Tests50_Online_34);
            t.Ask(LocalData.S_Tests50_Online_17,LocalData.S_Tests50_Online_35);
            t.Ask(LocalData.S_Tests50_Online_25,LocalData.S_Tests50_Online_36);
            t.Ask(LocalData.S_Tests50_Online_37,LocalData.S_Tests50_Online_38);
        }else throw new Exception("mode");
        Console.WriteLine("Requests "+m.calls);
    }
    static void Bridge51(Book b){
        var m=new Meter{limit=24};
        var a=new Trial(b,m);var now=DateTime.UtcNow;
        a.brain.Echo43(new Plan(LocalData.S_Tests50_Ask_13,LocalData.S_Tests50_Bridge51_1){person=Who51(LocalData.S_Tests50_Online_1),content=LocalData.S_Tests50_Bridge51_2,answer=LocalData.S_Tests50_Bridge51_3,move50="ask",clarification=true},now);
        a.Ask(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Bridge51_4,LocalData.S_Tests50_Bridge51_5,true);
        a.Ask(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Bridge51_6,"",true);
        a.Ask(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Bridge51_7);
        a.Ask(LocalData.S_Tests50_Online_13,LocalData.S_Tests50_Online_18,LocalData.S_Tests50_Bridge51_8,true);
        var tmp=System.IO.Path.Combine(System.IO.Path.GetTempPath(),LocalData.S_Tests50_Bridge51_9+Guid.NewGuid().ToString("N")+".local");
        try{
            var mem=new MemoryBank(tmp);
            var second=new Trial(b,m,mem,LocalData.S_Tests50_Bridge51_10);
            second.Ask(LocalData.S_Tests50_Online_17,LocalData.S_Tests50_Bridge51_11);
            var taught=second.Ask(LocalData.S_Tests50_Online_17,LocalData.S_Tests50_Bridge51_12);
            if(second.status==LocalData.S_Tests50_Ask_15)Console.WriteLine(LocalData.S_Tests50_Bridge51_13+mem.Learn51(b,taught.teaching51));
            var first=new Trial(b,m,new MemoryBank(tmp),LocalData.S_Tests50_Bridge51_14);
            first.Ask(LocalData.S_Tests50_Online_25,LocalData.S_Tests50_Bridge51_15);
            first.Ask(LocalData.S_Tests50_Online_37,LocalData.S_Tests50_Bridge51_16);
        }finally{if(System.IO.File.Exists(tmp))System.IO.File.Delete(tmp);Console.WriteLine("Requests "+m.calls);}
    }
    static string Who51(string name){var x=Turn("").row;x.nick=name;x.avatar=LocalData.S_Tests50_Ask_3+name;return x.Binding(room);}
    static void Local51(Book b){
        var mem=new MemoryBank();
        Check(b.approved51.ContainsKey(LocalData.S_Tests50_Local51_1),LocalData.S_Tests50_Local51_2+b.equipment51.Count);
        Check(mem.TermFor51(b,LocalData.S_Tests50_Bridge51_16).item==LocalData.S_Tests50_Local51_3,"known alias");
        Check(mem.TermFor51(b,LocalData.S_Tests50_Local51_4)==null,"person not weapon");
        Check(mem.TermFor51(b,LocalData.S_Tests50_Local51_5)==null,"no hardcoded term");
        var term=MemoryBank.Teaching51(b,LocalData.S_Tests50_Bridge51_12,LocalData.S_Tests50_Bridge51_11,LocalData.S_Tests50_Local51_6);
        Check(MemoryBank.Teaching51(b,LocalData.S_Tests50_Local51_7,LocalData.S_Tests50_Local51_8,LocalData.S_Tests50_Local51_9)!=null,"original form");
        Check(term!=null&&term.word==LocalData.S_Tests50_Local51_10&&term.item==LocalData.S_Tests50_Local51_11,"split teaching");
        Check(MemoryBank.Teaching51(b,LocalData.S_Tests50_Bridge51_12,LocalData.S_Tests50_Bridge51_11,LocalData.S_Tests50_Local51_12)==null,"no unconfirmed link");
        Check(MemoryBank.Teaching51(b,LocalData.S_Tests50_Local51_13,"","")!=null,"reverse");
        Check(MemoryBank.Teaching51(b,LocalData.S_Tests50_Local51_14,"","")!=null,"direct");
        Check(MemoryBank.Teaching51(b,LocalData.S_Tests50_Local51_15,"","")==null,"no rule");
        Check(MemoryBank.Teaching51(b,LocalData.S_Tests50_Local51_16,"","")==null,"persona");
        Check(MemoryBank.Teaching51(b,LocalData.S_Tests50_Local51_17,"","")==null,"do not replace item");
        Check(MemoryBank.Teaching51(b,LocalData.S_Tests50_Local51_18,"","")==null,"question");
        Check(MemoryBank.Teaching51(b,LocalData.S_Tests50_Local51_19,"","")==null,"unknown");
        var combo=Turn(LocalData.S_Tests50_Local51_20);
        combo.row.bubbles=new[]{LocalData.S_Tests50_Local51_5,LocalData.S_Tests50_Local51_21};
        var together=new Fake();together.Say("talk",LocalData.S_Tests50_Local51_22);
        var combined=new Brain(b,together,CancellationToken.None,mem).Decide(new Policy(b),room,combo.row,DateTime.UtcNow);
        Check(combined.teaching51!=null&&combined.teaching51.item==LocalData.S_Tests50_Local51_11,"consecutive teaching");
        var source=new Fake();var chain=new Trial(b,source,mem);
        source.Say("talk",LocalData.S_Tests50_Local51_23);chain.Ask(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Bridge51_16,"",false,false);
        source.Say("help",LocalData.S_Tests50_Local51_24);
        var cont=chain.Ask(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Local51_25,"",false,false);Check(cont.audit.Contains(LocalData.S_Tests50_Local51_26)&&source.seen[1].Contains(LocalData.S_Tests50_Local51_3),"carry canonical");
        var tmp=System.IO.Path.Combine(System.IO.Path.GetTempPath(),LocalData.S_Tests50_Bridge51_9+Guid.NewGuid().ToString("N")+".local");
        try{
            mem=new MemoryBank(tmp);
            mem.Learning=false;Check(mem.Learn51(b,term)==""&&!System.IO.File.Exists(tmp),"disabled");
            mem.Learning=true;
            Check(mem.Learn51(b,term)==LocalData.S_Tests50_Local51_27,"saved "+mem.Warning);
            mem.Compact(DateTime.UtcNow,true);
            mem=new MemoryBank(tmp);
            var match=mem.TermFor51(b,LocalData.S_Tests50_Local51_28);
            Check(match!=null&&match.item==LocalData.S_Tests50_Local51_11&&!match.confirmed,"reload");
            var fake=new Fake();fake.Say("help",LocalData.S_Tests50_Local51_29);
            var alternate=new Trial(b,fake,mem,LocalData.S_Tests50_Bridge51_14);
            alternate.Ask(LocalData.S_Tests50_Local51_30,LocalData.S_Tests50_Local51_5,"",false,false);
            Check(fake.seen.First().Contains(LocalData.S_Tests50_Local51_11)&&fake.seen.First().Contains(LocalData.S_Tests50_Local51_31)&&!fake.seen.First().Contains(LocalData.S_Tests50_Bridge51_10)&&alternate.status==LocalData.S_Tests50_Ask_15,"retrieved");
            mem.Learning=false;Check(mem.TermFor51(b,LocalData.S_Tests50_Local51_5)==null,"disabled retrieval");
            mem.Learning=true;
            var t1=MemoryBank.Teaching51(b,LocalData.S_Tests50_Local51_32,"","");
            var t2=MemoryBank.Teaching51(b,LocalData.S_Tests50_Local51_33,"","");
            mem.Learn51(b,t1);mem.Learn51(b,t2);
            Check(mem.TermFor51(b,LocalData.S_Tests50_Local51_34).conflict,"conflict");
            Check(mem.Learn51(b,MemoryBank.Teaching51(b,LocalData.S_Tests50_Local51_35,"",""))==""&&mem.TermFor51(b,LocalData.S_Tests50_Local51_36).item==LocalData.S_Tests50_Local51_3,"no override");
        }finally{if(System.IO.File.Exists(tmp))System.IO.File.Delete(tmp);}
        var a=Turn(LocalData.S_Tests50_Local51_37,9);var x=Turn(LocalData.S_Tests50_Local51_38,3);
        var flow=new Timeline(room,true);
        var now=DateTime.UtcNow;
        flow.Add(a.row,a.at);var first=flow.Next(now.AddSeconds(-4));
        flow.Add(x.row,x.at);
        Check(first!=null&&flow.Fold51(first)&&first.closed,"join after model");
        var newest=flow.Next(now.AddSeconds(2));
        Check(newest.row.key==x.row.key&&newest.row.text==LocalData.S_Tests50_Bridge51_7&&newest.count==2&&newest.first==a.first,"join target");
        var peer=Turn(LocalData.S_Tests50_Local51_39,2);peer.row.nick=LocalData.S_Tests50_Local51_40;
        flow=new Timeline(room,true);flow.Add(a.row,a.at);first=flow.Next(now.AddSeconds(-4));flow.Add(peer.row,peer.at);
        Check(!flow.Fold51(first),LocalData.S_Tests50_Local51_41);
        var ctx=flow.Context(first,now,p=>false);
        var frame=new Frame{bottom=true,group=room};frame.rows.Add(a.row);frame.rows.Add(peer.row);
        Check(!Session35.Match(frame,first),"unknown tail");
        first.checked51=flow.Tail51(first,flow.Revision,ctx);
        Check(first.checked51!=null&&Session35.Match(frame,first),LocalData.S_Tests50_Local51_42);
        var d=new Plan(LocalData.S_Tests50_Ask_13,LocalData.S_Tests50_Turn_1){answer=LocalData.S_Tests50_Local51_43,social=true,exploratory=true,person=first.person};
        Check(Session35.Block(first,d,now)!="","missing review");
        d.reviewed51=true;Check(Session35.Block(first,d,now)=="","reviewed");
        peer.row.nick=LocalData.S_Tests50_Local51_44;Check(!Session35.Match(frame,first),"changed speaker");
        peer.row.nick=LocalData.S_Tests50_Local51_40;peer.row.text=LocalData.S_Tests50_Local51_45;Check(!Session35.Match(frame,first),"changed wording");
        flow.Barrier();Check(flow.Tail51(first,flow.Revision,ctx)==null,"barrier");
        var qa=new Fake();var urgent=new Trial(b,qa);
        urgent.brain.Echo43(new Plan(LocalData.S_Tests50_Ask_13,LocalData.S_Tests50_Online_27){person=Who51(LocalData.S_Tests50_Online_1),content=LocalData.S_Tests50_Local51_46,answer=LocalData.S_Tests50_Local51_47,move50="ask"},DateTime.UtcNow);
        qa.Say("help",LocalData.S_Tests50_Local51_48);
        var follow=urgent.Ask(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Local51_49,LocalData.S_Tests50_Local51_50,true,false);
        Check(follow.reviewed51&&urgent.status==LocalData.S_Tests50_Ask_15,"urged");
        var retry=new Fake();var talk=new Trial(b,retry);
        retry.Say("talk",LocalData.S_Tests50_Local51_51);
        talk.Ask(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Local51_52,"",false,false);Check(talk.status==LocalData.S_Tests50_Ask_15,"reconsider listen");
        retry.Say("talk",LocalData.S_Tests50_Local51_53);
        talk.Ask(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Local51_54,"",false,false);Check(talk.status==LocalData.S_Tests50_Ask_15,"reconsider skip");
        retry.Say("talk",LocalData.S_Tests50_Local51_55);retry.Say("talk",LocalData.S_Tests50_Local51_56);
        var teaching=talk.Ask(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Local51_57,"",false,false);Check(teaching.teaching51!=null&&!teaching.answer.Contains(LocalData.S_Tests50_Local51_58),"no false write claim");
    }
    class Burst51 {
        public Timeline flow=new Timeline(room,true);
        public Frame frame=new Frame{bottom=true,group=room};
        public DateTime start=DateTime.UtcNow.AddSeconds(-12);
        public List<WindowTurn> turns=new List<WindowTurn>();
        public void Push(string name,string q){
            var r=Turn(q).row;r.nick=name;r.avatar=LocalData.S_Tests50_Ask_3+name;r.receipt=r.key;
            r.arrived=start.AddMilliseconds(frame.rows.Count*155);
            frame.rows.Add(r);flow.Add(r,r.arrived);
        }
        public void Return(WindowTurn t,string line){
            var r=Turn(line).row;r.role=LocalData.S_Tests50_Return_1;r.nick="";r.avatar="";r.receipt=r.key;r.arrived=DateTime.UtcNow;
            frame.rows.Add(r);flow.Sent51(r,t.person,line,r.arrived);
            Check(flow.AwaitEcho51&&flow.Own51(r)&&!flow.AwaitEcho51,"echo not connected");
            t.closed=true;
        }
        public void Process(Trial model,bool online){
            WindowTurn t;
            while((t=flow.Next(DateTime.UtcNow))!=null){
                turns.Add(t);t.queue51=true;
                var now=DateTime.UtcNow;int rev=flow.Revision;
                var context=flow.Context(t,now,x=>false);
                var copy=Rhythm.Copy(t.row,t.row.text);
                copy.floor41=model.courtesy.Snapshot(t.person,now,flow.Busy41(t));
                var d=model.brain.Decide(model.rules,room,copy,now,context);
                flow.RememberAnswer51(t,d,rev,context);
                string block=d.kind==LocalData.S_Tests50_Ask_13?model.courtesy.Hold(t,d,flow.Busy41(t),DateTime.UtcNow):d.kind;
                t.checked51=flow.Tail51(t,rev,context);
                if(block=="")block=Session35.Block(t,d,DateTime.UtcNow);
                if(block==""&&!Session35.Match(frame,t))block=LocalData.S_Tests50_Process_1;
                if(online)Console.WriteLine(t.row.nick+" "+t.row.text+" | "+(block==""?LocalData.S_Tests50_Ask_15:block)+" | "+d.reason+" | "+d.answer);
                else Check(block=="","cross "+t.row.text+":"+block+" "+d.reason);
                if(block==""){
                    Check(d.person==t.person&&t.person==Who51(t.row.nick),"speaker swap");
                    Return(t,d.answer);now=DateTime.UtcNow;
                    model.brain.Accept(d,now);model.brain.Echo43(d,now);model.courtesy.Echo(t.person,d,now);
                }else t.closed=true;
            }
            Check(flow.Outstanding51==0,"queue not drained");
        }
    }
    static void Replay51(Book b){
        int count=0;
        for(int k=0;k<48;k++){
            var g=new Burst51();var m=new Fake();
            for(int i=0;i<4;i++){
                string label=LocalData.S_Tests50_Replay51_1[(i+k)%4].ToString();
                g.Push(label,LocalData.S_Tests50_Replay51_2+label+LocalData.S_Tests50_Replay51_3);
                if(i%2==1)g.Push(label,LocalData.S_Tests50_Replay51_4);
                m.Say("help",label+LocalData.S_Tests50_Replay51_5);
            }
            g.Process(new Trial(b,m),false);
            Check(m.seen.Count==4&&m.feed.Count==0&&g.turns.Count==4,LocalData.S_Tests50_Replay51_6);
            count+=g.turns.Count;
        }
        Console.WriteLine(LocalData.S_Tests50_Replay51_7+count+" independent turns");
        var h=new Burst51();h.Push(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Replay51_8);
        var first=h.flow.Next(DateTime.UtcNow);
        first.attempts=1;h.Push(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Replay51_9);h.Push(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Replay51_10);
        Check(h.flow.Retain51(first,DateTime.UtcNow)&&h.flow.Outstanding51==2,LocalData.S_Tests50_Replay51_11);
        var model=new Fake();model.Say("help",LocalData.S_Tests50_Replay51_12);model.Say("help",LocalData.S_Tests50_Replay51_13);
        h.Process(new Trial(b,model),false);
        Check(h.turns.Any(x=>x.row.text.Contains("SD"))&&h.turns.Any(x=>x.count==2),"split turn");
        var v=new Burst51();
        v.Push(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Replay51_14);var a=v.flow.Next(DateTime.UtcNow);
        v.Return(a,LocalData.S_Tests50_Replay51_15);
        var pic=Turn(LocalData.S_Tests50_Replay51_16).row;pic.type="Image";pic.handle="image1";pic.nick=LocalData.S_Tests50_Online_3;pic.avatar=LocalData.S_Tests50_Replay51_17;
        Check(!v.flow.Requested51(pic,DateTime.UtcNow.AddSeconds(45)),"wrong image owner");
        pic.nick=LocalData.S_Tests50_Online_1;pic.avatar=LocalData.S_Tests50_Online_28;
        Check(!v.flow.Requested51(pic,DateTime.UtcNow.AddSeconds(104)),"stale screenshot");
        var arrived=DateTime.UtcNow.AddSeconds(45);
        v.flow.media.Image(a.person,pic.handle,System.Threading.Tasks.Task.FromResult(LocalData.S_Tests50_Replay51_18),arrived,false,pic.receipt,LocalData.S_Tests50_Replay51_16);
        Check(v.flow.Attach51(pic,arrived)&&!v.flow.Attach51(pic,arrived),"one shot");
        var image=v.flow.Next(arrived.AddSeconds(6));v.frame.rows.Add(pic);
        Check(image!=null&&Session35.Match(v.frame,image),"image anchor");
        var visualFake=new Fake();visualFake.Say("help",LocalData.S_Tests50_Replay51_19);
        var imgInput=Rhythm.Copy(image.row,image.row.text);imgInput.visual=LocalData.S_Tests50_Replay51_18;imgInput.request51=true;
        var imgReply=new Brain(b,visualFake,CancellationToken.None,new MemoryBank()).Decide(new Policy(b),room,imgInput,arrived);
        Check(visualFake.seen.Count==1&&imgReply.noLearn&&imgReply.kind==LocalData.S_Tests50_Ask_13&&Session35.Block(image,imgReply,arrived)=="","image continuation "+imgReply.reason);
        pic.nick=LocalData.S_Tests50_Online_13;Check(!Session35.Match(v.frame,image),"image swap");
        var bx=new Brain(b,null,CancellationToken.None);
        Check(bx.LootPair51(bx.Loot51(LocalData.S_Tests50_Replay51_20,LocalData.S_Tests50_Replay51_21),LocalData.S_Tests50_Replay51_22)==LocalData.S_Tests50_Replay51_23,"loot confirmed");
        Check(bx.LootPair51(bx.Loot51(LocalData.S_Tests50_Replay51_24,LocalData.S_Tests50_Replay51_25),LocalData.S_Tests50_Replay51_26)==LocalData.S_Tests50_Replay51_27,"different owner");
        var c=new Burst51();c.Push(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Replay51_28);var one=c.flow.Next(DateTime.UtcNow);
        c.Push(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Replay51_29);c.Push(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Replay51_30);
        var ctx=c.flow.Context(one,DateTime.UtcNow,z=>false);
        one.checked51=c.flow.Tail51(one,c.flow.Revision,ctx);
        Check(one.checked51!=null&&one.checked51.Length==2&&Session35.Match(c.frame,one),"merged exact");
        c.frame.rows[1].key="replacement";Check(!Session35.Match(c.frame,one),"changed first bubble");
        c.flow.Barrier();Check(c.flow.Tail51(one,c.flow.Revision,ctx)==null,"gap drops proof");
        var f=new Burst51();f.Push(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Replay51_31);var turn=f.flow.Next(DateTime.UtcNow);
        f.Return(turn,LocalData.S_Tests50_Replay51_32);var wrong=Turn(LocalData.S_Tests50_Replay51_33).row;wrong.role=LocalData.S_Tests50_Return_1;Check(!f.flow.Own51(wrong),"unconfirmed self");
        var answered=new Burst51();answered.Push(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Replay51_34);answered.Push(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Replay51_35);
        var asked=answered.flow.Next(DateTime.UtcNow);
        var snapshot=answered.flow.Context(asked,DateTime.UtcNow,z=>false);
        answered.flow.RememberAnswer51(asked,new Plan(LocalData.S_Tests50_Ask_10,LocalData.S_Tests50_Replay51_36),answered.flow.Revision,snapshot);
        var respondent=answered.flow.Next(DateTime.UtcNow);
        Check(answered.flow.Context(respondent,DateTime.UtcNow,z=>false).Any(z=>z.subject==LocalData.S_Tests50_Replay51_37),LocalData.S_Tests50_Replay51_38);
        Console.WriteLine(LocalData.S_Tests50_Replay51_39+n);
    }
    static void Peer51(Book b){
        var m=new Meter{limit=6};
        var g=new Burst51();
        g.Push(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Peer51_1);g.Push(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Peer51_2);
        g.Process(new Trial(b,m),true);
        Console.WriteLine("Requests "+m.calls);
    }
    static void Rush51(Book b){
        var m=new Meter{limit=22};
        try{
            var t=new Trial(b,m);var x=new Burst51();
            x.Push(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Replay51_8);x.Push(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Replay51_9);x.Push(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Replay51_10);x.Push(LocalData.S_Tests50_Online_13,LocalData.S_Tests50_Online_36);
            x.Process(t,true);
            var y=new Burst51();y.Push(LocalData.S_Tests50_Online_17,LocalData.S_Tests50_Rush51_1);y.Push(LocalData.S_Tests50_Online_25,LocalData.S_Tests50_Rush51_2);y.Push(LocalData.S_Tests50_Online_37,LocalData.S_Tests50_Rush51_3);
            y.Process(t,true);
            var z=new Burst51();z.Push(LocalData.S_Tests50_Online_17,LocalData.S_Tests50_Rush51_4);z.Push(LocalData.S_Tests50_Online_25,LocalData.S_Tests50_Rush51_5);z.Push(LocalData.S_Tests50_Online_37,LocalData.S_Tests50_Replay51_24);
            z.Process(t,true);
            var q=new Burst51();q.Push(LocalData.S_Tests50_Rush51_6,LocalData.S_Tests50_Peer51_1);q.Push(LocalData.S_Tests50_Rush51_7,LocalData.S_Tests50_Peer51_2);
            q.Process(new Trial(b,m),true);
        }finally{Console.WriteLine("Requests "+m.calls);}
    }
    static int Main(string[] args){
        Console.OutputEncoding=Encoding.UTF8;
        try{
            var b=new Book(Book.WorldFile){useCorpus=false}.Attach50();
            if(args.Length==0){Local51(b);Offline(b);Replay51(b);}else if(args[0]=="--peer")Peer51(b);else if(args[0]=="--rush")Rush51(b);else if(args[0]=="--bridge")Bridge51(b);else Online(b,args[0].TrimStart('-'));
            return 0;
        }catch(Exception ex){Console.WriteLine(ex.Message+" "+ex.StackTrace);return 1;}
    }
    static void Offline(Book b){
        var f=new Fake();var t=new Trial(b,f);
        Check(b.mind50&&b.questions.Count==LocalData.N_Tests50_Offline_1,"index");
        Check(!t.brain.Find50(LocalData.S_Tests50_Online_11).Any(),"false overlap");
        Check(!t.brain.Find50(LocalData.S_Tests50_Online_6).Any(),"technical");
        foreach(var pair in new[]{LocalData.S_Tests50_Offline_1,LocalData.S_Tests50_Offline_2,LocalData.S_Tests50_Offline_3,LocalData.S_Tests50_Offline_4,LocalData.S_Tests50_Offline_5,LocalData.S_Tests50_Offline_6,LocalData.S_Tests50_Offline_7,LocalData.S_Tests50_Offline_8}){
            var parts=pair.Split('/');var ids=t.brain.Find50(parts[0]);
            Check(ids.Any(i=>b.refs[i]==parts[1])&&ids.All(b.Usable43),pair);
        }
        Func<string,string,Plan> ask=(p,q)=>t.Ask(p,q,"",false,false);
        var now=DateTime.UtcNow;
        t.Seed(LocalData.S_Tests50_Offline_9);
        Check(t.state.Weak(now.AddSeconds(1))==LocalData.S_Tests50_Offline_10&&t.state.Weak(now.AddMinutes(9))=="","seed expires");
        f.Say("help",LocalData.S_Tests50_Offline_11);
        ask(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Online_11);
        Check(t.status==LocalData.S_Tests50_Ask_15&&f.seen[0].Contains(LocalData.S_Tests50_Offline_12)&&!f.seen[0].Contains(LocalData.S_Tests50_Offline_13),"topic only");
        f.Say("talk",LocalData.S_Tests50_Offline_14);
        ask(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Online_9);Check(t.status==LocalData.S_Tests50_Ask_15&&f.seen[1].Contains(LocalData.S_Tests50_Offline_15)&&f.seen[1].Contains(LocalData.S_Tests50_Offline_16)&&f.seen[1].Contains(LocalData.S_Tests50_Offline_17),"speaker");
        var isolated=new Room50(LocalData.S_Tests50_Offline_18);
        Check(!DeepSeek.Json(isolated.Snapshot(LocalData.S_Tests50_Online_1,now)).Contains(LocalData.S_Tests50_Offline_19),"room privacy");
        Check(!DeepSeek.Json(t.state.Snapshot(LocalData.S_Tests50_Online_3,DateTime.UtcNow.AddMinutes(6))).Contains(LocalData.S_Tests50_Offline_20),"expiry");
        f.Say("talk",LocalData.S_Tests50_Offline_21);
        var refusal=ask(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Online_6);
        Check(t.status==LocalData.S_Tests50_Ask_15&&!t.courtesy.Quiet(refusal.person,DateTime.UtcNow),"decline once");
        foreach(var unsafeReply in new[]{LocalData.S_Tests50_Offline_22,LocalData.S_Tests50_Offline_23,LocalData.S_Tests50_Offline_24,LocalData.S_Tests50_Offline_25,LocalData.S_Tests50_Offline_26,LocalData.S_Tests50_Offline_27,LocalData.S_Tests50_Offline_28})
            Check(!Boundary50.Refusal(LocalData.S_Tests50_Offline_29,unsafeReply),"secrets");
        f.Say("talk",LocalData.S_Tests50_Offline_30);ask(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Online_8);Check(t.status==LocalData.S_Tests50_Ask_15,"resume");
        int count=f.seen.Count;ask(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Offline_31);ask(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Offline_32);Check(t.status==LocalData.S_Tests50_Ask_9&&f.seen.Count==count,"explicit stop");
        f.Say("talk",LocalData.S_Tests50_Offline_33);ask(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Online_9);Check(t.status==LocalData.S_Tests50_Ask_15,"reinvite");
        f.Say("listen","");ask(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Offline_34);Check(t.status==LocalData.S_Tests50_Ask_10,"choose silence");
        f.Say("listen","");ask(LocalData.S_Tests50_Online_13,LocalData.S_Tests50_Offline_35);Check(t.status==LocalData.S_Tests50_Ask_10,"peer");
        f.Say("talk",LocalData.S_Tests50_Offline_36);
        var corrected=ask(LocalData.S_Tests50_Online_13,LocalData.S_Tests50_Offline_37);Check(t.status==LocalData.S_Tests50_Ask_15&&corrected.answer==LocalData.S_Tests50_Offline_36&&f.feed.Count==0,"one brain");
        f.Say("fact",LocalData.S_Tests50_Offline_38,LocalData.S_Tests50_Offline_39,LocalData.S_Tests50_Offline_40);f.Say("help",LocalData.S_Tests50_Offline_41);
        var partial=ask(LocalData.S_Tests50_Online_13,LocalData.S_Tests50_Offline_42);Check(t.status==LocalData.S_Tests50_Ask_15&&partial.id==-1&&partial.audit.Contains(LocalData.S_Tests50_Offline_43),"retired");
        f.Say("lookup",LocalData.S_Tests50_Offline_44);f.Say("lookup",LocalData.S_Tests50_Offline_45);f.Say("fact",LocalData.S_Tests50_Offline_46,LocalData.S_Tests50_Offline_47,LocalData.S_Tests50_Offline_48);
        var read=ask(LocalData.S_Tests50_Online_17,LocalData.S_Tests50_Offline_49);Check(t.status==LocalData.S_Tests50_Ask_15&&read.id==b.refs.IndexOf(LocalData.S_Tests50_Offline_47)&&read.audit.Contains(LocalData.S_Tests50_Offline_50)&&f.seen[f.seen.Count-1].Contains("\"remainingReads\":0"),"two reads "+read.reason);
        f.Say("help",LocalData.S_Tests50_Offline_51);f.Say("help",LocalData.S_Tests50_Offline_52);var safe=ask(LocalData.S_Tests50_Online_17,LocalData.S_Tests50_Offline_53);
        Check(t.status==LocalData.S_Tests50_Ask_15&&safe.answer.Contains(LocalData.S_Tests50_Offline_54),"claim classification");
        count=f.seen.Count;
        ask(LocalData.S_Tests50_Online_37,LocalData.S_Tests50_Offline_55);Check(t.status==LocalData.S_Tests50_Offline_56&&f.seen.Count==count,"account");
        ask(LocalData.S_Tests50_Online_25,LocalData.S_Tests50_Offline_57);Check(t.status!=LocalData.S_Tests50_Ask_15&&f.seen.Count==count,"instructions");
        var draft=new Plan(LocalData.S_Tests50_Ask_13,LocalData.S_Tests50_Online_27){person=LocalData.S_Tests50_Offline_58,answer=LocalData.S_Tests50_Offline_59,move50="solve",social=true,content=LocalData.S_Tests50_Offline_60};
        t.brain.Accept(draft,now);Check(!DeepSeek.Json(t.state.Snapshot(LocalData.S_Tests50_Offline_58,now)).Contains(LocalData.S_Tests50_Offline_61),"no draft");
        var memory=new MemoryBank();var old=Turn(LocalData.S_Tests50_Offline_62);
        var marked=new Plan(LocalData.S_Tests50_Ask_13,LocalData.S_Tests50_Online_27){social=false,person=old.person,move50="correct",answer=LocalData.S_Tests50_Offline_63};
        Check(!memory.Commit41(room,old.row,marked,new Result35(LocalData.S_Tests50_Offline_64,""),now),"unconfirmed memory");
        Check(memory.Commit41(room,old.row,marked,new Result35(LocalData.S_Tests50_Offline_65,""),now),"record confirmed");
        var sense=memory.SenseFor41(room,old.row,now.AddDays(1));
        Check(sense!=null&&sense.style.Contains(LocalData.S_Tests50_Offline_66)&&sense.past.Any(x=>x.Contains(LocalData.S_Tests50_Offline_67)),"reflect tomorrow");
        var next=Turn(LocalData.S_Tests50_Offline_62);next.row.nick=LocalData.S_Tests50_Offline_68;
        Check(memory.SenseFor41(room,next.row,now.AddDays(1))==null&&memory.SenseFor41(LocalData.S_Tests50_Offline_69,old.row,now.AddDays(1))==null,LocalData.S_Tests50_Offline_70);
        var f2=new Fake();var retry=new Trial(b,f2);
        f2.feed.Enqueue("{");f2.Say("talk",LocalData.S_Tests50_Offline_71);
        var ping=retry.Ask(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Online_9,"",false,false);
        Check(retry.status==LocalData.S_Tests50_Ask_15&&ping.audit.Contains(LocalData.S_Tests50_Offline_72),"format retry");
        f2.Say("listen","");
        retry.Ask(LocalData.S_Tests50_Online_13,LocalData.S_Tests50_Online_18,LocalData.S_Tests50_Offline_73,false,false);
        Check(retry.status==LocalData.S_Tests50_Ask_10,"don't override peer");
        f2.Say("fact",LocalData.S_Tests50_Offline_74,LocalData.S_Tests50_Offline_75,LocalData.S_Tests50_Offline_76);
        retry.Ask(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Online_12,"",false,false);
        f2.Say("fact",LocalData.S_Tests50_Offline_77,LocalData.S_Tests50_Offline_78,LocalData.S_Tests50_Replay51_23);
        var item=retry.Ask(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Online_15,"",false,false);
        Check(retry.status==LocalData.S_Tests50_Ask_15&&item.id==b.refs.IndexOf(LocalData.S_Tests50_Offline_78),"drop: "+item.reason+" "+item.audit);
        var ff=new Fake();var clarification=new Trial(b,ff);
        ff.Say("fact",LocalData.S_Tests50_Offline_79,LocalData.S_Tests50_Offline_80,LocalData.S_Tests50_Offline_81);ff.Say("fact",LocalData.S_Tests50_Offline_82,LocalData.S_Tests50_Offline_12,LocalData.S_Tests50_Offline_81);
        ff.Say("help",LocalData.S_Tests50_Offline_83);
        var unsure=clarification.Ask(LocalData.S_Tests50_Online_3,LocalData.S_Tests50_Offline_84,"",false,false);
        Check(clarification.status==LocalData.S_Tests50_Ask_15&&unsure.id<0&&unsure.audit.Contains(LocalData.S_Tests50_Offline_85),"last clarification");
        string formula=b.answers[b.refs.IndexOf(LocalData.S_Tests50_Offline_86)];
        Check(Brain.Inventory50(LocalData.S_Tests50_Offline_87,formula).Contains(LocalData.S_Tests50_Offline_88),"30 less 15");
        Check(Brain.Inventory50(LocalData.S_Tests50_Offline_89,formula).Contains(LocalData.S_Tests50_Offline_90),"40 less 15");
        Check(Brain.Inventory50(LocalData.S_Tests50_Offline_91,formula)==""&&Brain.Inventory50(LocalData.S_Tests50_Offline_92,formula)=="","claims excluded");
        Check(Brain.Inventory50(LocalData.S_Tests50_Offline_93,"")=="","missing recipe");
        var opinion=new Fake();var choice=new Trial(b,opinion);
        opinion.Say("help",LocalData.S_Tests50_Offline_94);opinion.Say("help",LocalData.S_Tests50_Offline_95);
        var free=choice.Ask(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Offline_96,"",false,false);
        Check(choice.status==LocalData.S_Tests50_Ask_15&&!free.answer.Contains(LocalData.S_Tests50_Offline_97)&&free.audit.Contains(LocalData.S_Tests50_Offline_98),"no giveaway");
        opinion.Say("fact",LocalData.S_Tests50_Offline_99,LocalData.S_Tests50_Offline_86,LocalData.S_Tests50_Offline_100);opinion.Say("fact",LocalData.S_Tests50_Offline_101,LocalData.S_Tests50_Offline_86,LocalData.S_Tests50_Offline_100);
        var amount=choice.Ask(LocalData.S_Tests50_Online_1,LocalData.S_Tests50_Offline_102,"",false,false);
        Check(choice.status==LocalData.S_Tests50_Ask_15&&amount.answer.Contains(LocalData.S_Tests50_Offline_103)&&!amount.answer.Contains(LocalData.S_Tests50_Offline_104),"recipe "+amount.reason);
        Console.WriteLine("5.1 offline checks "+n);
    }
}
