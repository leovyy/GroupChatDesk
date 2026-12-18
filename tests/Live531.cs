using System;
using System.Text;
using System.Threading;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Web.Script.Serialization;

class Live531:Model {
    readonly DeepSeek api=new DeepSeek(KeyStore.Startup());
    int calls;
    string hint="";
    public string Ask(string guide,object data,CancellationToken ct){
        if(calls>=23)throw new ModelIssue(LocalData.S_Live531_Ask_1);
        calls++;
        var packet=new JavaScriptSerializer().Deserialize<Dictionary<string,object>>(DeepSeek.Json(data));
        if(packet.ContainsKey("experience"))hint=packet["experience"].ToString();
        return api.Ask(guide,data,ct);
    }
    Book b;
    readonly MemoryBank m=new MemoryBank();
    const string test=LocalData.S_Live531_test_1, a=LocalData.S_Live531_a_1, z=LocalData.S_Live531_z_1,other=LocalData.S_Live531_other_1;
    class Scene {
        public Brain brain; public Policy policy; public Courtesy41 courtesy=new Courtesy41();
        public Demo53 sim; public List<Tuple<string,string>> recent=new List<Tuple<string,string>>();
        public Scene(Live531 f,string room=test){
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
        var ctx=peers.Select(x=>new ContextLine{who=x.Item1==name?LocalData.S_Live531_Ask_2:LocalData.S_Live531_Ask_3+(names.IndexOf(x.Item1)+1),when=LocalData.S_Live531_Ask_4,text=x.Item2,subject=""}).ToList();
        if(after!="")ctx.Add(new ContextLine{who=LocalData.S_Live531_Ask_5,when=LocalData.S_Live531_Ask_6,text=after,subject=""});
        r.floor41=t.courtesy.Snapshot(p,now,after!="");
        hint="";int n=calls;var clock=Stopwatch.StartNew();
        var d=t.brain.Decide(t.policy,room,r,now,ctx.ToArray());
        var hold=t.courtesy.Hold(w,d,after!="",DateTime.UtcNow);
        var gate=Session35.Block(w,d,DateTime.UtcNow);
        var state=hold!=""?LocalData.S_Live531_Ask_7+hold:d.kind!=LocalData.S_Live531_Ask_8?d.kind:gate!=""?LocalData.S_Live531_Ask_9+gate:LocalData.S_Live531_Ask_10;
        Console.WriteLine(name+" "+q+" "+(after==""?"":LocalData.S_Live531_Ask_11+after)+" → "+state+" "+d.answer+" ｜ "+d.reason+" ["+d.move50+" "+d.focus53+" "+d.axis53+" "+d.gap53+"] "+(calls-n)+LocalData.S_Live531_Ask_12+clock.ElapsedMilliseconds+"ms");
        if(state!=LocalData.S_Live531_Ask_10&&d.kind!=LocalData.S_Live531_Ask_13)Console.WriteLine(d.audit);
        if(hint!="")Console.WriteLine(LocalData.S_Live531_Ask_14+hint);
        if(d.reason.Contains(LocalData.S_Live531_Ask_15)||d.reason.Contains(LocalData.S_Live531_Ask_16)||d.reason.Contains(LocalData.S_Live531_Ask_17)||d.reason.Contains(LocalData.S_Live531_Ask_18)||d.reason.Contains(LocalData.S_Live531_Ask_19)||d.reason.Contains(LocalData.S_Live531_Ask_1))throw new ModelIssue(d.reason);
        if(state==LocalData.S_Live531_Ask_10){
            var at=DateTime.UtcNow;t.brain.Accept(d,at);t.brain.Echo43(d,at);t.courtesy.Echo(p,d,at);
            m.Commit41(room,r,d,new Result35(LocalData.S_Live531_Ask_20,LocalData.S_Live531_Ask_21),at);
        }
        t.recent.Add(Tuple.Create(name,q));return d;
    }
    void Test(string mode){
        b=new Book(LocalData.S_Live531_Test_1).Attach50();
        var s=new Demo53(b,m,test);
        s.now=DateTime.UtcNow.AddDays(-5);
        string rice=LocalData.S_Live531_Test_2;
        s.Sent(a,rice,LocalData.S_Live531_Test_3,"joke","",LocalData.S_Live531_Test_4);
        s.now=s.now.AddDays(2);
        s.Sent(a,rice,LocalData.S_Live531_Test_5,"joke","",LocalData.S_Live531_Test_6);
        s.now=DateTime.UtcNow.AddDays(-1);
        s.Sent(a,LocalData.S_Live531_Test_7,LocalData.S_Live531_Test_8,"uncertain",LocalData.S_Live531_Test_9);
        s.Sent(z,LocalData.S_Live531_Test_10,LocalData.S_Live531_Test_11,"uncertain",LocalData.S_Live531_Test_9);
        m.Study53(test,b,s.now);m.Study53(test,b,s.now);
        if(mode=="all"||mode=="rel"){
            Fresh();var result=Ask(a,rice);
            if(result.kind==LocalData.S_Live531_Ask_8){
                Console.WriteLine(LocalData.S_Live531_Test_12+m.React53(test,s.Say(a,LocalData.S_Live531_Test_13),DateTime.UtcNow.AddMilliseconds(1)));
            }
            Ask(a,LocalData.S_Live531_Test_14);
            Ask(a,LocalData.S_Live531_Test_15);
            Fresh();Ask(other,rice);
            Fresh();Ask(a,LocalData.S_Live531_Test_16);
        }
        if(mode=="all"||mode=="mem"){
            Fresh();Ask(a,LocalData.S_Live531_Test_17);
            Ask(z,LocalData.S_Live531_Test_18);
            Ask(a,LocalData.S_Live531_Test_19);
            Ask(z,LocalData.S_Live531_Test_20);
            Fresh(LocalData.S_Live531_Test_21);Ask(a,LocalData.S_Live531_Test_17);
        }
        if(mode=="all"||mode=="room"){
            Fresh();Ask(other,LocalData.S_Live531_Test_22,LocalData.S_Live531_Test_23);
            Ask(z,LocalData.S_Live531_Test_23);
            Ask(other,LocalData.S_Live531_Test_24);
            Fresh();Ask(a,LocalData.S_Live531_Test_25,LocalData.S_Live531_Test_26);
            Fresh();scene.recent.Add(Tuple.Create(a,LocalData.S_Live531_Test_27));
            Ask(other,LocalData.S_Live531_Test_28);
        }
    }
    static int Main(string[] args){
        if(args.Length!=1||!new[]{"all","mem","rel","room"}.Contains(args[0]))return 2;
        Console.OutputEncoding=new UTF8Encoding(false);
        Pilot52.Current=new Pilot52("","",2,false);
        Live531 run=null;
        try{run=new Live531();run.Test(args[0]);return 0;}
        catch(ModelIssue ex){Console.WriteLine(ex.Message);return 1;}
        catch(Exception ex){Console.WriteLine(ex.GetType().Name);return 1;}
        finally{Console.WriteLine("requests "+(run==null?0:run.calls)+" | estimate "+Cost52.Local.last/1000000m);}
    }
}
