using System;
using System.Text;
using System.Threading;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Web.Script.Serialization;

class Sim54:Model {

    readonly Cost52 meter;
    readonly DeepSeek api;
    readonly long initial;
    int cap;
    public Sim54(int limit){
        string path=System.IO.Path.GetFullPath(System.IO.Path.Combine(Store52.Dir,"..",LocalData.S_Sim54_Sim54_1,LocalData.S_Sim54_Sim54_2));
        if(System.IO.File.Exists(System.IO.Path.Combine(Store52.Dir,LocalData.S_Sim54_Sim54_3)))path=System.IO.Path.Combine(Store52.Dir,LocalData.S_Sim54_Sim54_2);
        if(!System.IO.File.Exists(path))throw new ModelIssue(LocalData.S_Sim54_Sim54_4);
        meter=new Cost52(path);meter.Load();initial=meter.last;
        if(meter.warning!=""||meter.day!=Cost52.Day(DateTime.Now))throw new ModelIssue(LocalData.S_Sim54_Sim54_5);
        cap=limit;api=new DeepSeek(KeyStore.Startup(),meter);
    }
    int calls;
    string hint="";
    public string Ask(string guide,object data,CancellationToken ct){
        meter.Load();
        if(calls>=cap||meter.warning!=""||meter.last-initial>180000||meter.last>(cap==2?1370000:1350000)||meter.day!=Cost52.Day(DateTime.Now))throw new ModelIssue(LocalData.S_Sim54_Ask_1);
        calls++;
        var packet=new JavaScriptSerializer().Deserialize<Dictionary<string,object>>(DeepSeek.Json(data));
        if(packet.ContainsKey("experience"))hint=packet["experience"].ToString();
        return api.Ask(guide,data,ct);
    }
    Book b;
    readonly MemoryBank m=new MemoryBank();
    const string test=LocalData.S_Sim54_test_1, a=LocalData.S_Sim54_a_1, z=LocalData.S_Sim54_z_1,other=LocalData.S_Sim54_other_1;
    class Scene {
        public Brain brain; public Policy policy; public Courtesy41 courtesy=new Courtesy41();
        public Demo53 sim; public List<Tuple<string,string>> recent=new List<Tuple<string,string>>();
        public Scene(Sim54 f,string room=test){
            sim=new Demo53(f.b,f.m,room);brain=new Brain(f.b,f,CancellationToken.None,f.m);
            policy=new Policy(f.b);brain.Bind50(new Room50(room));
        }
    }
    Scene scene;
    void Fresh(string room=test){scene=new Scene(this,room);}
    Plan Ask(string name,string q,string after=""){
        var t=scene;var room=t.sim.room;var now=DateTime.UtcNow;t.sim.now=now;
        var r=t.sim.Say(name,q);var p=r.Binding(room);
        var w=new WindowTurn{row=r,first=now,at=now,person=p,queue51=true};
        var peers=t.recent.TakeLastCompat(6).ToList();
        var names=peers.Select(k=>k.Item1).Distinct().Where(k=>k!=name).ToList();
        var ctx=peers.Select(x=>new ContextLine{who=x.Item1==name?LocalData.S_Sim54_Ask_2:LocalData.S_Sim54_Ask_3+(names.IndexOf(x.Item1)+1),when=LocalData.S_Sim54_Ask_4,text=x.Item2,subject=""}).ToList();
        if(after!="")ctx.Add(new ContextLine{who=LocalData.S_Sim54_Ask_5,when=LocalData.S_Sim54_Ask_6,text=after,subject=""});
        r.floor41=t.courtesy.Snapshot(p,now,after!="");
        hint="";int n=calls;var clock=Stopwatch.StartNew();
        var d=t.brain.Decide(t.policy,room,r,now,ctx.ToArray());
        var hold=t.courtesy.Hold(w,d,after!="",DateTime.UtcNow);
        var gate=Session35.Block(w,d,DateTime.UtcNow);
        var state=hold!=""?LocalData.S_Sim54_Ask_7+hold:d.kind!=LocalData.S_Sim54_Ask_8?d.kind:gate!=""?LocalData.S_Sim54_Ask_9+gate:LocalData.S_Sim54_Ask_10;
        Console.WriteLine(name+" "+q+" "+(after==""?"":LocalData.S_Sim54_Ask_11+after)+" → "+state+" "+d.answer+" ｜ "+d.reason+" ["+d.move50+" "+d.focus53+" "+d.axis53+" "+d.gap53+"] "+(calls-n)+LocalData.S_Sim54_Ask_12+clock.ElapsedMilliseconds+"ms");
        if(state!=LocalData.S_Sim54_Ask_10&&d.kind!=LocalData.S_Sim54_Ask_13)Console.WriteLine(d.audit);
        if(hint!="")Console.WriteLine(LocalData.S_Sim54_Ask_14+hint);
        if(d.reason.Contains(LocalData.S_Sim54_Ask_15)||d.reason.Contains(LocalData.S_Sim54_Ask_16)||d.reason.Contains(LocalData.S_Sim54_Ask_17)||d.reason.Contains(LocalData.S_Sim54_Ask_18)||d.reason.Contains(LocalData.S_Sim54_Ask_19)||d.reason.Contains(LocalData.S_Sim54_Ask_1))throw new ModelIssue(d.reason);
        if(state==LocalData.S_Sim54_Ask_10){
            var at=DateTime.UtcNow;t.brain.Accept(d,at);t.brain.Echo43(d,at);t.courtesy.Echo(p,d,at);
            m.Commit41(room,r,d,new Result35(LocalData.S_Sim54_Ask_20,LocalData.S_Sim54_Ask_21),at);
        }
        t.recent.Add(Tuple.Create(name,q));return d;
    }
    void Test(string mode){
        b=new Book(LocalData.S_Sim54_Test_1).Attach50();
        var s=new Demo53(b,m,test);
        s.now=DateTime.UtcNow.AddDays(-5);
        string rice=LocalData.S_Sim54_Test_2;
        s.Sent(a,rice,LocalData.S_Sim54_Test_3,"joke","",LocalData.S_Sim54_Test_4);
        s.now=s.now.AddDays(2);
        s.Sent(a,rice,LocalData.S_Sim54_Test_5,"joke","",LocalData.S_Sim54_Test_6);
        s.now=DateTime.UtcNow.AddDays(-1);
        s.Sent(a,LocalData.S_Sim54_Test_7,LocalData.S_Sim54_Test_8,"uncertain",LocalData.S_Sim54_Test_9);
        s.Sent(z,LocalData.S_Sim54_Test_10,LocalData.S_Sim54_Test_11,"uncertain",LocalData.S_Sim54_Test_9);
        m.Study53(test,b,s.now);m.Study53(test,b,s.now);
        if(mode=="pickup"){
            Fresh(LocalData.S_Sim54_Test_12);
            Ask(other,LocalData.S_Sim54_Test_13);
        }
        if(mode=="card"){
            Fresh(LocalData.S_Sim54_Test_14);
            Ask(z,LocalData.S_Sim54_Test_15);
            Ask(other,LocalData.S_Sim54_Test_13);
        }
        if(mode=="retry"){
            Fresh(LocalData.S_Sim54_Test_16);
            Ask(a,LocalData.S_Sim54_Test_17,LocalData.S_Sim54_Test_18);
            Ask(z,LocalData.S_Sim54_Test_19);
            Ask(a,LocalData.S_Sim54_Test_20);
            Fresh(LocalData.S_Sim54_Test_14);
            Ask(other,LocalData.S_Sim54_Test_13);
            Ask(z,LocalData.S_Sim54_Test_15);
        }
        if(mode=="market"){
            Fresh(LocalData.S_Sim54_Test_16);
            Ask(a,LocalData.S_Sim54_Test_17,LocalData.S_Sim54_Test_18);
            Ask(z,LocalData.S_Sim54_Test_19);
            Ask(a,LocalData.S_Sim54_Test_20);
            Ask(other,LocalData.S_Sim54_Test_21);
            Fresh(LocalData.S_Sim54_Test_14);scene.recent.Add(Tuple.Create(other,LocalData.S_Sim54_Test_22));
            Ask(a,LocalData.S_Sim54_Test_23);
            Ask(z,LocalData.S_Sim54_Test_24);
        }
        if(mode=="rules"){
            Fresh(LocalData.S_Sim54_Test_25);
            Ask(other,LocalData.S_Sim54_Test_26);
            Ask(a,LocalData.S_Sim54_Test_13);
            Ask(other,LocalData.S_Sim54_Test_27);
            Fresh(LocalData.S_Sim54_Test_28);
            Ask(a,LocalData.S_Sim54_Test_29);
            Ask(z,LocalData.S_Sim54_Test_30);
        }
        if(mode=="mix"||mode=="skill"){
            Fresh();
            Ask(a,LocalData.S_Sim54_Test_31,LocalData.S_Sim54_Test_32);
            Ask(z,LocalData.S_Sim54_Test_33);
            Ask(a,LocalData.S_Sim54_Test_34);
            Ask(a,LocalData.S_Sim54_Test_35);
            Ask(z,LocalData.S_Sim54_Test_36);
            Ask(a,LocalData.S_Sim54_Test_37);
            Ask(other,LocalData.S_Sim54_Test_38);
            Fresh(LocalData.S_Sim54_Test_39);Ask(a,LocalData.S_Sim54_Test_40);
        }
        if(mode=="mix"||mode=="rel"){
            Fresh();var result=Ask(a,rice);
            if(result.kind==LocalData.S_Sim54_Ask_8){
                Console.WriteLine(LocalData.S_Sim54_Test_41+m.React53(test,s.Say(a,LocalData.S_Sim54_Test_42),DateTime.UtcNow.AddMilliseconds(1)));
            }
            Ask(a,LocalData.S_Sim54_Test_43);
            Ask(a,LocalData.S_Sim54_Test_44);
            Fresh();Ask(other,rice);
            Fresh();Ask(a,LocalData.S_Sim54_Test_45);
        }
        if(mode=="mix"||mode=="mem"){
            Fresh();Ask(a,LocalData.S_Sim54_Test_46);
            Ask(z,LocalData.S_Sim54_Test_47);
            Ask(a,LocalData.S_Sim54_Test_48);
            Ask(z,LocalData.S_Sim54_Test_49);
            Fresh(LocalData.S_Sim54_Test_39);Ask(a,LocalData.S_Sim54_Test_46);
        }
        if(mode=="mix"||mode=="room"){
            Fresh();Ask(other,LocalData.S_Sim54_Test_50,LocalData.S_Sim54_Test_51);
            Ask(z,LocalData.S_Sim54_Test_51);
            Ask(other,LocalData.S_Sim54_Test_52);
            Fresh();Ask(a,LocalData.S_Sim54_Test_53,LocalData.S_Sim54_Test_54);
            Fresh();scene.recent.Add(Tuple.Create(a,LocalData.S_Sim54_Test_55));
            Ask(other,LocalData.S_Sim54_Test_56);
        }
    }
    static int Main(string[] args){
        if(args.Length!=1||!new[]{"mix","skill","mem","rel","room","market","rules","retry","card","pickup"}.Contains(args[0]))return 2;
        Console.OutputEncoding=new UTF8Encoding(false);
        Pilot52.Current=new Pilot52("","",2,false);
        Sim54 run=null;
        try{run=new Sim54(args[0]=="mix"?23:args[0]=="retry"?8:args[0]=="card"?4:args[0]=="pickup"?2:12);run.Test(args[0]);return 0;}
        catch(ModelIssue ex){Console.WriteLine(ex.Message);return 1;}
        catch(Exception ex){Console.WriteLine(ex.GetType().Name);return 1;}
        finally{Console.WriteLine("requests "+(run==null?0:run.calls)+" | daily "+(run==null?0:run.meter.last)/1000000m+" | delta "+(run==null?0:run.meter.last-run.initial)/1000000m);}
    }
}
