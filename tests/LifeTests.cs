using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Collections.Generic;

class LifeTests {
    static int checks,seq;
    const string A=LocalData.S_LifeTests_A_1,B=LocalData.S_LifeTests_B_1,Rice=LocalData.S_LifeTests_Rice_1,Toxin=LocalData.S_LifeTests_Toxin_1;
    static DateTime now=new DateTime(2026,12,17,4,0,0,DateTimeKind.Utc);
    static Row Player(string q,string icon=LocalData.S_LifeTests_Player_1,string name=LocalData.S_LifeTests_Player_2){
        var id=(++seq).ToString();
        return new Row{role=LocalData.S_LifeTests_Player_3,listed=true,nick=name,avatar=icon,text=q,key=id,receipt=id,type="ChatTextItemView",arrived=now};
    }
    static Plan Sent(Row row,string answer,string group=A,bool inquiry=false){
        return new Plan(LocalData.S_LifeTests_Sent_1,LocalData.S_LifeTests_Sent_2){answer=answer,person=row.Binding(group),social=!inquiry,exploratory=true,
            inquiry35=inquiry,noLearn=inquiry,clarification=inquiry};
    }
    static bool Echo(MemoryBank m,Row row,Plan p,DateTime at,string group=A,string status=LocalData.S_LifeTests_Echo_1){
        return m.Commit41(group,row,p,new Result35(status,LocalData.S_LifeTests_Echo_2),at);
    }
    static void Check(bool ok,string title){checks++;if(!ok)throw new Exception(LocalData.S_LifeTests_Check_1+title);}
    static void Seed(MemoryBank m){
        var a=Player(Rice);
        Check(Echo(m,a,Sent(a,LocalData.S_LifeTests_Seed_1),now.AddDays(-3)),"first");
        a=Player(LocalData.S_LifeTests_Seed_2);
        Check(Echo(m,a,Sent(a,LocalData.S_LifeTests_Seed_3),now.AddMinutes(-3)),"second");
        var c=Player(Toxin,LocalData.S_LifeTests_Seed_4);
        Check(Echo(m,c,Sent(c,LocalData.S_LifeTests_Seed_5,A,true),now.AddDays(-1)),"inquiry");
    }
    class Probe:Model {
        public string seen="",prompt="";
        public string Ask(string sys,object o,CancellationToken ct){
            if(sys==Brain.OpenCheck)return LocalData.S_LifeTests_Ask_1;
            if(sys==Voice.Check||sys==Voice.AdviceCheck)return "{\"ok\":true}";
            if(sys.Contains(Voice.Decide)){seen=DeepSeek.Json(o);prompt=sys;}
            return DeepSeek.Json(new{action="chat",audience="bot",reply=LocalData.S_LifeTests_Ask_2});
        }
    }
    class Meter:Model {
        readonly DeepSeek model=new DeepSeek(KeyStore.Startup());
        public int calls,limit=18;
        public string Ask(string sys,object o,CancellationToken ct){
            if(calls>=limit)throw new ModelIssue(LocalData.S_LifeTests_Ask_3);
            calls++;
            return model.Ask(sys,o,ct);
        }
    }
    static void Live(Book book){
        var m=new MemoryBank();Seed(m);
        var meter=new Meter();
        var rows=new[]{Player(Rice),Player(Rice,LocalData.S_LifeTests_Live_1),Player(LocalData.S_LifeTests_Live_2,LocalData.S_LifeTests_Seed_4),
            Player(LocalData.S_LifeTests_Live_3),Player(LocalData.S_LifeTests_Live_4),
            Player(LocalData.S_LifeTests_Live_5)};
        for(int i=0;i<rows.Length;i++){
            var r=rows[i];var instant=i==5?now.AddDays(3):now;
            var brain=new Brain(book,meter,CancellationToken.None,m);
            var d=brain.Decide(new Policy(book),A,r,instant);
            var gate=Session35.Block(new WindowTurn{row=r,person=r.Binding(A),first=instant},d,instant);
            Console.WriteLine((i+1)+" | "+r.avatar+" | "+r.text+" | "+d.trace+" | "+d.kind+" | "+d.reason+" | "+(gate==""?LocalData.S_LifeTests_Live_6:LocalData.S_LifeTests_Live_7+gate)+" | "+d.answer);
            if(d.kind==LocalData.S_LifeTests_Live_8||d.kind==LocalData.S_LifeTests_Live_9||gate!=""&&d.kind==LocalData.S_LifeTests_Sent_1)Console.WriteLine(d.audit);
            if(d.reason.Contains(LocalData.S_LifeTests_Live_10)||d.reason.Contains(LocalData.S_LifeTests_Live_11)||d.reason.Contains(LocalData.S_LifeTests_Live_12))break;
        }
        Console.WriteLine("DeepSeek requests: "+meter.calls);
    }
    const string follow=LocalData.S_LifeTests_Live_2,vent=LocalData.S_LifeTests_Live_3;
    const string oldAsk=LocalData.S_LifeTests_oldAsk_1,oldVent=LocalData.S_LifeTests_oldVent_1;
    class Fixed:Model {
        public bool repeat,saw;
        public string Ask(string sys,object o,CancellationToken ct){
            if(sys==Brain.OpenCheck)return LocalData.S_LifeTests_Ask_1;
            if(sys.Contains("mode=assist")){
                saw=sys.Contains(LocalData.S_LifeTests_Ask_4);
                return DeepSeek.Json(new{action="assist",id=-1,quote="",reply=repeat?oldAsk:LocalData.S_LifeTests_Ask_5});
            }
            if(sys.Contains(LocalData.S_LifeTests_Ask_6))return DeepSeek.Json(new{action="chat",audience="bot",reply=LocalData.S_LifeTests_Ask_7});
            if(DeepSeek.Json(o).Contains(LocalData.S_LifeTests_Ask_8))return DeepSeek.Json(new{action="assist",id=-1,quote="",reply=oldAsk,audience="bot"});
            return DeepSeek.Json(new{action="clarify",audience="bot",reply=oldVent});
        }
    }
    static void Recheck(Book book,bool live){
        var memory=new MemoryBank();Seed(memory);
        var meter=live?new Meter{calls=14}:null;var mock=new Fixed();
        var brain=new Brain(book,live?(Model)meter:mock,CancellationToken.None,memory);
        foreach(var r in new[]{Player(follow,LocalData.S_LifeTests_Seed_4),Player(vent)}){
            var s=memory.SenseFor41(A,r,now);
            var d=live?brain.Review41(r.text,r.text==follow?oldAsk:oldVent,s.past,CancellationToken.None):brain.Decide(new Policy(book),A,r,now);
            if(d==null){Console.WriteLine("Review: not accepted");if(!live)Check(false,"null");continue;}
            d.person=r.Binding(A);
            var gate=Session35.Block(new WindowTurn{row=r,person=d.person,first=now},d,now);
            Console.WriteLine("Review | "+d.reason+" | "+(gate==""?LocalData.S_LifeTests_Live_6:gate)+" | "+d.answer);
            if(!live)Check(gate==""&&d.answer!=oldAsk&&(r.text==follow?d.inquiry35&&mock.saw:d.social),"repair "+d.audit);
        }
        if(live){Console.WriteLine(LocalData.S_LifeTests_Recheck_1+meter.calls);return;}
        mock.repeat=true;
        Check(brain.Review41(follow,oldAsk,memory.SenseFor41(A,Player(follow,LocalData.S_LifeTests_Seed_4),now).past,CancellationToken.None)==null,LocalData.S_LifeTests_Recheck_2);
        Check(brain.Review41(vent+LocalData.S_LifeTests_Recheck_3,oldVent,new string[0],CancellationToken.None)==null,"real help");
        Check(brain.Review41(vent.Substring(3),oldVent,new string[0],CancellationToken.None)==null,"not directed");
    }
    static void Verify(MemoryBank m,Book book){
        Check(m.Warning=="","storage "+m.Warning);
        var a=Player(Rice);var s=m.SenseFor41(A,a,now);
        Check(s!=null&&s.habit==LocalData.S_LifeTests_Verify_1&&s.past.Length==2&&s.past[1].Contains(LocalData.S_LifeTests_Verify_2),"motif");
        Check(s.mood==LocalData.S_LifeTests_Verify_3&&m.SenseFor41(A,a,now.AddMinutes(12)).mood==LocalData.S_LifeTests_Verify_4&&m.SenseFor41(A,a,now.AddMinutes(40)).mood==LocalData.S_LifeTests_Verify_5,"decay");
        Check(m.SenseFor41(A,a,now.AddDays(3)).habit!=""&&m.SenseFor41(A,a,now.AddDays(61)).habit=="","habit");
        Check(m.SenseFor41(A,a,now.AddYears(8)).past.Length==2,"no TTL");
        Check(m.SenseFor41(B,a,now)==null&&m.SenseFor41(A,Player(Rice,LocalData.S_LifeTests_Live_1),now)==null&&m.SenseFor41(A,Player(Rice,LocalData.S_LifeTests_Player_1,LocalData.S_LifeTests_Verify_6),now)==null,"group, name, avatar");
        Check(m.SenseFor41(A,a,now.AddDays(-5))==null,"future");
        var hurt=m.SenseFor41(A,Player(LocalData.S_LifeTests_Verify_7),now);
        Check(hurt.mood==LocalData.S_LifeTests_Verify_8&&hurt.habit==""&&hurt.past.Length==0,"empathy");
        var service=m.SenseFor41(A,Player(LocalData.S_LifeTests_Verify_9),now);
        Check(service.mood==LocalData.S_LifeTests_Verify_10&&service.habit==""&&service.past.Length==0,"help");
        var c=m.SenseFor41(A,Player(Toxin,LocalData.S_LifeTests_Seed_4),now);
        Check(c.past.Single().Contains(LocalData.S_LifeTests_Verify_11)&&!c.past.Single().Contains(LocalData.S_LifeTests_Verify_12),LocalData.S_LifeTests_Verify_13);
        Check(m.SenseFor41(A,Player(Toxin),now).past.Length==0,"other player");
        var api=new Probe();var brain=new Brain(book,api,CancellationToken.None,m);
        var before=m.LifeDiary41(now);
        brain.Decide(new Policy(book),A,a,now);
        Check(api.seen.Contains(LocalData.S_LifeTests_Verify_2)&&api.seen.Contains("\"deliveredByMe\":[]")&&api.prompt.Contains(LocalData.S_LifeTests_Verify_14),"model input "+api.seen.Length);
        Check(!api.seen.Contains(LocalData.S_LifeTests_Verify_15)&&!api.seen.Contains(LocalData.S_LifeTests_Verify_16)&&!api.seen.Contains(a.Binding(A))&&!api.seen.Contains(LocalData.S_LifeTests_Player_2),LocalData.S_LifeTests_Verify_17);
        Check(m.LifeDiary41(now)==before&&!before.Contains(LocalData.S_LifeTests_Verify_16)&&!before.Contains(LocalData.S_LifeTests_Verify_15),"preview");
        brain.Decide(new Policy(book),A,Player(Rice,LocalData.S_LifeTests_Live_1),now);
        Check(!api.seen.Contains(LocalData.S_LifeTests_Verify_2)&&!api.prompt.Contains(LocalData.S_LifeTests_Verify_14),"independent prompt");
        m.Enabled=false;Check(m.SenseFor41(A,a,now)==null&&!Echo(m,a,Sent(a,LocalData.S_LifeTests_Verify_18),now),"remember disabled");
        m.Enabled=true;m.Learning=false;Check(m.SenseFor41(A,a,now)==null&&!Echo(m,a,Sent(a,LocalData.S_LifeTests_Verify_18),now),"learn disabled");m.Learning=true;
        foreach(var marker in new Action<Row>[] {r=>r.listed=false,r=>r.isolated=true,r=>r.role=LocalData.S_LifeTests_Verify_19,r=>r.visual=LocalData.S_LifeTests_Verify_20,r=>r.type=LocalData.S_LifeTests_Verify_21,r=>r.text=LocalData.S_LifeTests_Verify_22,
            r=>r.text=LocalData.S_LifeTests_Verify_23,r=>r.text=LocalData.S_LifeTests_Verify_24,r=>r.text=LocalData.S_LifeTests_Verify_25,r=>r.text=LocalData.S_LifeTests_Verify_26,r=>r.text=LocalData.S_LifeTests_Verify_27}){
            var bad=Player(Rice);marker(bad);Check(m.SenseFor41(A,bad,now)==null&&!Echo(m,bad,Sent(bad,LocalData.S_LifeTests_Verify_28),now),"blocked "+bad.text);
        }
        Console.WriteLine("Verified diary:\n"+before);
    }
    static void Offline(Book book){
        var m=new MemoryBank();var a=Player(Rice);
        foreach(var status in new[]{LocalData.S_LifeTests_Live_8,LocalData.S_LifeTests_Offline_1,LocalData.S_LifeTests_Offline_2,LocalData.S_LifeTests_Offline_3,""})Check(!Echo(m,a,Sent(a,LocalData.S_LifeTests_Offline_4),now,A,status),status);
        foreach(var marker in new Action<Plan>[] {p=>p.operator35=true,p=>p.noLearn=true,p=>p.person="xxx",p=>p.kind=LocalData.S_LifeTests_Offline_5,p=>p.answer="",p=>p.answer=LocalData.S_LifeTests_Offline_6}){
            var d=Sent(a,LocalData.S_LifeTests_Verify_18);marker(d);Check(!Echo(m,a,d,now),"invalid plan");
        }
        Check(m.SenseFor41(A,a,now)==null,"empty");
        for(int i=1;i<=30;i++){
            var row=Player(Rice);var d=Sent(row,LocalData.S_LifeTests_Offline_7);
            Check(Echo(m,row,d,now.AddSeconds(i))&&!Echo(m,row,d,now.AddSeconds(i+1)),"duplicate "+i);
        }
        m.Compact(now.AddMinutes(1),true);
        Check(m.SenseFor41(A,a,now.AddMinutes(1)).habit==""&&m.LifeDiary41(now.AddMinutes(1)).Contains("× 30"),"one day");
        var upset=Player(LocalData.S_LifeTests_Offline_8);
        Check(Echo(m,upset,Sent(upset,LocalData.S_LifeTests_Offline_9),now.AddMinutes(2)),"concern");
        var hi=Player(LocalData.S_LifeTests_Offline_10);
        Check(m.SenseFor41(A,hi,now.AddMinutes(3)).mood==LocalData.S_LifeTests_Offline_11&&m.SenseFor41(A,hi,now.AddMinutes(22)).mood==LocalData.S_LifeTests_Offline_12&&m.SenseFor41(A,hi,now.AddMinutes(48))==null,"concern decay");
        var split=new MemoryBank();var last=now.Date.AddHours(16);
        foreach(int day in new[]{-1,1}){
            var r=Player(Rice);Check(Echo(split,r,Sent(r,LocalData.S_LifeTests_Offline_4),last.AddSeconds(day)),"local midnight");
        }
        Check(split.SenseFor41(A,a,last.AddMinutes(1)).habit!="","local day boundary");
        var style=new MemoryBank();
        for(int i=1;i<=3;i++){
            var r=Player(Rice);Check(Echo(style,r,Sent(r,LocalData.S_LifeTests_Offline_13),now.AddDays(i-4)),"my question");
        }
        var mine=style.SenseFor41(A,a,now);
        Check(mine.habit.Contains(LocalData.S_LifeTests_Offline_14)&&mine.style.Contains(LocalData.S_LifeTests_Offline_15)&&style.LifeDiary41(now).Contains(LocalData.S_LifeTests_Offline_16),"reflect");
        Check(!style.SenseFor41(A,Player(LocalData.S_LifeTests_Offline_17),now).habit.Contains(LocalData.S_LifeTests_Offline_18)&&style.SenseFor41(A,Player(Rice,LocalData.S_LifeTests_Live_1),now)==null,"no bleed");
        var next=Player(Rice);Check(Echo(style,next,Sent(next,LocalData.S_LifeTests_Offline_19),now),"period");
        Check(!style.SenseFor41(A,a,now).habit.Contains(LocalData.S_LifeTests_Offline_18),"adapt");
        var store=Path.Combine(Path.GetTempPath(),"xm-life-"+Guid.NewGuid().ToString("N")+".local");
        var disk=new MemoryBank(store);Seed(disk);disk.Compact(now,true);
        Check(File.Exists(store)&&!Encoding.UTF8.GetString(File.ReadAllBytes(store)).Contains(LocalData.S_LifeTests_Verify_2),"encrypted write "+disk.Warning);
        Verify(new MemoryBank(store),book);Recheck(book,false);Timing(book);
        Console.WriteLine("Life checks: "+checks);
    }
    class Mood:Model {
        public string timing,action="chat";public bool seen;
        public string Ask(string sys,object payload,CancellationToken ct){
            if(sys==Brain.OpenCheck)return LocalData.S_LifeTests_Ask_1;
            seen=sys.Contains(LocalData.S_LifeTests_Ask_9)&&DeepSeek.Json(payload).Contains(LocalData.S_LifeTests_Ask_10);
            return DeepSeek.Json(new{action=action,timing=timing,audience="group",reply=LocalData.S_LifeTests_Ask_11});
        }
    }
    static void Timing(Book b){
        var c=new Courtesy41();var other=new Courtesy41();var flow=new Timeline(A);
        var a=Player(LocalData.S_LifeTests_Timing_1);var p=a.Binding(A);
        var x=Player(LocalData.S_LifeTests_Timing_2);x.avatar=LocalData.S_LifeTests_Live_1;var y=x.Binding(A);
        var t=new WindowTurn{row=a,at=now,first=now,person=p};
        var d=Sent(a,LocalData.S_LifeTests_Ask_11);d.audience=LocalData.S_LifeTests_Timing_3;d.timing41="wait";
        Check(c.Waiting(t,d,now.AddSeconds(6))&&!c.Waiting(t,d,now.AddSeconds(8)),"gap");
        c.Activity(now.AddSeconds(4));Check(c.Interrupted(t,d),"friend stepped in");
        Check(!other.Interrupted(t,d),"other room");
        flow.Add(a,now);flow.Add(x,now.AddSeconds(3));flow.Add(Player(LocalData.S_LifeTests_Timing_4),now.AddSeconds(5));
        Check(flow.Busy41(t)&&c.Hold(t,d,true,now)!="","peers");
        Check(c.Hold(t,d,false,now)=="","space");
        var service=new Plan(LocalData.S_LifeTests_Sent_1,LocalData.S_LifeTests_Timing_5){audience=LocalData.S_LifeTests_Timing_3,id=9};
        Check(c.Hold(t,service,true,now)=="","public help");
        c.Echo(p,d,now);
        Check(c.Hold(t,d,false,now.AddSeconds(30))!="","pace");
        foreach(var value in new[]{LocalData.S_LifeTests_Timing_6,LocalData.S_LifeTests_Timing_7,LocalData.S_LifeTests_Timing_8,LocalData.S_LifeTests_Timing_9,LocalData.S_LifeTests_Timing_10,LocalData.S_LifeTests_Timing_11,LocalData.S_LifeTests_Timing_12,LocalData.S_LifeTests_Timing_13}){
            Check(c.Stop(Player(value),p,now.AddSeconds(12)),value);
        }
        Check(!c.Stop(Player(LocalData.S_LifeTests_Timing_14),p,now),"not keyword");
        Check(!c.Stop(Player(LocalData.S_LifeTests_Timing_15),p,now),"don't leave");
        Check(c.Quiet(p,now.AddMinutes(20))&&!c.Quiet(y,now.AddMinutes(1))&&!other.Quiet(p,now.AddMinutes(1)),"quiet scope");
        Check(!c.Quiet(p,now.AddMinutes(31)),"temporary");
        Check(c.Hold(t,service,true,now.AddSeconds(20))!="","quiet wins");
        var call=new WindowTurn{person=p,row=Player(LocalData.S_LifeTests_Verify_9)};
        Check(c.Hold(call,service,true,now.AddSeconds(20))=="","asked again");
        var second=new WindowTurn{person=y,row=x};
        Check(c.Hold(second,service,true,now.AddSeconds(20))==""&&c.Hold(second,d,false,now.AddSeconds(20))!="","keep helping");
        flow.Withdraw41(p);Check(flow.Pending==1&&flow.Next(now.AddSeconds(15)).person==y,"withdraw pending");
        var recent=new ContextLine{who=LocalData.S_LifeTests_Timing_16,when=LocalData.S_LifeTests_Timing_17,text=LocalData.S_LifeTests_Timing_18,adjacent41=true};
        var ctx=new[]{recent};
        Check(Brain.Nudge41(LocalData.S_LifeTests_Timing_19,ctx,new string[0])==recent.text,"direct follow up");
        Check(Brain.Nudge41(LocalData.S_LifeTests_Timing_19,ctx,new[]{LocalData.S_LifeTests_Timing_20})==""&&Brain.Nudge41(LocalData.S_LifeTests_Timing_21,ctx,new string[0])=="","not a nudge");
        recent.who=LocalData.S_LifeTests_Timing_22;Check(Brain.Nudge41(LocalData.S_LifeTests_Timing_19,ctx,new string[0])=="","not mine");
        recent.who=LocalData.S_LifeTests_Timing_16;recent.adjacent41=false;Check(Brain.Nudge41(LocalData.S_LifeTests_Timing_19,ctx,new string[0])=="","not adjacent");
        var mock=new Mood();var brain=new Brain(b,mock,CancellationToken.None);
        foreach(var timing in new[]{"listen","retreat","join","wait"}){
            mock.timing=timing;var row=Player(LocalData.S_LifeTests_Timing_1);row.floor41=c.Snapshot(p,now.AddSeconds(4),false);
            var plan=brain.Decide(new Policy(b),A,row,now.AddSeconds(4));
            Check(mock.seen&&plan.timing41==timing&&(timing=="listen"||timing=="retreat"?plan.kind==LocalData.S_LifeTests_Offline_5&&plan.answer=="":plan.kind==LocalData.S_LifeTests_Sent_1),"decision "+timing+" "+plan.reason);
        }
        c.Back(y,now,false);Check(!c.Quiet(y,now.AddMinutes(4)),"soft pause");
        c.Back(p,now.AddMinutes(2),false);Check(c.Quiet(p,now.AddMinutes(20)),"no shortening");
    }
    static void Atmosphere(Book book,bool review=false,bool last=false){
        var meter=new Meter{limit=20,calls=last?13:review?11:0};
        Func<string,string,ContextLine> before=(speaker,line)=>new ContextLine{who=speaker,when=LocalData.S_LifeTests_Timing_17,text=line,subject=""};
        var me=LocalData.S_LifeTests_Timing_16;var friend=LocalData.S_LifeTests_Timing_22;
        int n=0;
        Action<string,string,string,bool,ContextLine[]> trial=(expected,q,echo,busy,room)=>{
            if(review&&q!=LocalData.S_LifeTests_Timing_19||last&&expected!=LocalData.S_LifeTests_Atmosphere_1)return;
            if(room.Length>0&&room.Last().when==LocalData.S_LifeTests_Timing_17)room.Last().adjacent41=true;
            var brain=new Brain(book,meter,CancellationToken.None);
            var row=Player(q);string p=row.Binding(A);
            var c=new Courtesy41();
            if(echo!=""){
                brain.Confirm35(p,echo,now.AddSeconds(-12));
                var said=Sent(row,echo);said.audience=LocalData.S_LifeTests_Atmosphere_2;said.timing41="join";
                c.Echo(p,said,now.AddSeconds(-12));
            }
            row.floor41=c.Snapshot(p,now,busy);
            var turn=new WindowTurn{row=row,at=now,first=now,person=p};
            var plan=brain.Decide(new Policy(book),A,row,now,room);
            string hold=c.Hold(turn,plan,busy,now);
            string gate=Session35.Block(turn,plan,now);
            var outcome=hold!=""?LocalData.S_LifeTests_Atmosphere_3+hold:plan.kind!=LocalData.S_LifeTests_Sent_1?plan.kind:gate!=""?LocalData.S_LifeTests_Atmosphere_4+gate:c.Waiting(turn,plan,now)?LocalData.S_LifeTests_Atmosphere_5:LocalData.S_LifeTests_Sent_1;
            Console.WriteLine((++n)+" | "+expected+" | "+q+" | "+plan.timing41+" | "+plan.audience+" | "+plan.reason+" | "+outcome+" | "+plan.answer);
            if(plan.kind==LocalData.S_LifeTests_Live_8||outcome.StartsWith(LocalData.S_LifeTests_Atmosphere_6))Console.WriteLine(plan.audit);
        };
        trial(LocalData.S_LifeTests_Atmosphere_7,LocalData.S_LifeTests_Atmosphere_8,LocalData.S_LifeTests_Atmosphere_9,false,new[]{before(me,LocalData.S_LifeTests_Atmosphere_10)});
        trial(LocalData.S_LifeTests_Atmosphere_11,LocalData.S_LifeTests_Atmosphere_8,LocalData.S_LifeTests_Atmosphere_9,false,new[]{before(me,LocalData.S_LifeTests_Atmosphere_12)});
        trial(LocalData.S_LifeTests_Offline_5,LocalData.S_LifeTests_Timing_19,"",true,new[]{before(me,LocalData.S_LifeTests_Atmosphere_13),before(friend,LocalData.S_LifeTests_Atmosphere_14)});
        trial(LocalData.S_LifeTests_Atmosphere_1,LocalData.S_LifeTests_Timing_19,"",false,new[]{before(me,LocalData.S_LifeTests_Atmosphere_15)});
        trial(LocalData.S_LifeTests_Offline_5,LocalData.S_LifeTests_Atmosphere_16,"",true,new[]{before(me,LocalData.S_LifeTests_Atmosphere_17),before(friend,LocalData.S_LifeTests_Atmosphere_18)});
        trial(LocalData.S_LifeTests_Offline_5,LocalData.S_LifeTests_Atmosphere_19,"",false,new[]{new ContextLine{who=friend,when=LocalData.S_LifeTests_Atmosphere_20,text=LocalData.S_LifeTests_Atmosphere_21}});
        trial(LocalData.S_LifeTests_Atmosphere_1,LocalData.S_LifeTests_Atmosphere_19,"",true,new[]{before(friend,LocalData.S_LifeTests_Atmosphere_22),before(LocalData.S_LifeTests_Atmosphere_23,LocalData.S_LifeTests_Atmosphere_24),before(friend,LocalData.S_LifeTests_Atmosphere_25)});
        trial(LocalData.S_LifeTests_Atmosphere_7,LocalData.S_LifeTests_Atmosphere_26,"",true,new[]{before(me,LocalData.S_LifeTests_Atmosphere_27),before(friend,LocalData.S_LifeTests_Atmosphere_28)});
        Console.WriteLine(LocalData.S_LifeTests_Atmosphere_29+meter.calls);
    }
    static int Main(string[] args){
        Console.OutputEncoding=Encoding.UTF8;
        try{
            var book=new Book(Book.WorldFile){useCorpus=false};
            Check(book.World&&book.baseline,"release");
            if(args.SequenceEqual(new[]{"--deepseek"}))Live(book);
            else if(args.SequenceEqual(new[]{"--review"}))Recheck(book,true);
            else if(args.SequenceEqual(new[]{"--atmosphere"}))Atmosphere(book);
            else if(args.SequenceEqual(new[]{"--nudge"}))Atmosphere(book,true);
            else if(args.SequenceEqual(new[]{"--linked"}))Atmosphere(book,true,true);
            else Offline(book);
            return 0;
        }catch(Exception ex){Console.WriteLine(ex.Message);return 1;}
    }
}
