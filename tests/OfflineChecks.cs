using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Collections.Generic;
using System.Web.Script.Serialization;

// Only the fixed allowlist below is callable. Online diagnostic modes are excluded.
static class OfflineChecks {
    static int total;
    static void Check(bool ok,string label) {
        if (!ok) throw new InvalidDataException(label);
        total++;
    }
#if DESK_PROFILE
    static int Suite(Type target, string[] args) {
        var main=target.GetMethod("Main",BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic);
        if (main==null) throw new InvalidOperationException("Missing test entry");
        return (int)main.Invoke(null,main.GetParameters().Length==0?null:new object[]{args});
    }
    static int RunProfile(string group) {
        if (group=="archive-traffic")return Suite(typeof(Tests54),new[]{"--traffic-window"});
        if (group=="archive-arrivals")return Suite(typeof(Tests54),new[]{"--inflight541"});
        if (group=="aggregate") {
            Console.InputEncoding=new UTF8Encoding(false);
            MemoryBank.Seed(Console.In.ReadToEnd(),"aggregate.local",false,true);
            return 0;
        }
        if (group=="journals") {
            // The runner copies only allowlisted journal files into this directory.
            var paths=Directory.GetFiles(Directory.GetCurrentDirectory(),"*.local",SearchOption.AllDirectories);
            foreach (var path in paths) {
                var memory=new MemoryBank(path);
                Check(memory.Warning=="" && memory.Enabled,"journal compatibility");
            }
            Check(paths.Length>0,"journal inputs");
            Console.WriteLine("PASS {0} journal files",paths.Length);
            return 0;
        }
        if (group=="chapters")return Suite(typeof(RoomBench),new[]{"--chapters"});
        if (group=="tables")return Suite(typeof(TableProbe),new string[0]);
        if (group=="load") {
            var book=new Book(Book.WorldFile){useCorpus=false}.Attach50();
            Check(book.World && book.baseline && book.atlas!=null && book.mind50,"library digests");
            Check(book.atlas.ChapterCount>0 && book.questions.Count>0,"sections");
            Check(book.questions.Count==book.answers.Count && book.refs.Count==book.questions.Count,"alignment");
            Console.WriteLine("PASS local data load and index alignment");
            return 0;
        }
        var known=new Dictionary<string,Type>{
            {"cases",typeof(Cases)},{"world",typeof(WorldTests)},{"life",typeof(LifeTests)},
            {"timeline",typeof(Tests42)},{"atlas",typeof(Tests43)},{"memory",typeof(Tests50)},
            {"stability",typeof(Tests52)},{"relationships",typeof(Tests53)},{"delivery",typeof(Tests54)},
            {"replay",typeof(Playback)},{"room",typeof(RoomBench)}
        };
        if (group=="flow" || group=="voice" || group=="levels")return Suite(typeof(RoomBench),new[]{"--"+group});
        if (!known.ContainsKey(group)) throw new ArgumentException("Unknown offline suite");
        return Suite(known[group],new string[0]);
    }
#else
    sealed class MockModel : Model {
        internal int asked;
        internal string last;
        internal string response = "{\"action\":\"reply\",\"text\":\"preview\"}";
        public string Ask(string system,object data,CancellationToken stop) {
            asked++;
            last=new JavaScriptSerializer().Serialize(data);
            return response;
        }
    }
    static Row Message(string number,string actor,string text) {
        return new Row {key=number,nick=actor,avatar=actor,role="玩家",type="ChatTextItemView",text=text};
    }
    static void Portable(string dir) {
        string path=Path.Combine(dir,Book.WorldFile);
        var empty=new Book(path).Attach50();
        Check(empty.community&&!empty.baseline && empty.questions.Count==0,"empty startup");
        var actor=Message("a","one","你好");
        var now=DateTime.UtcNow;
        var offline=new Brain(empty,null,CancellationToken.None);
        var policy=new Policy(empty);
        var hello=offline.Decide(policy,"A",actor,now);
        Check(hello.kind=="可答"&&hello.reviewOnly && !String.IsNullOrEmpty(hello.answer),"local chat");
        Check(offline.Decide(policy,"A",actor,now).kind=="过滤","deduplicate");
        var self=Message("b","self","hello");self.role="本人";
        Check(offline.Decide(policy,"A",self,now).kind=="过滤","own message");
        var unknown=Message("c","","hello");
        Check(offline.Decide(policy,"A",unknown,now).kind=="待核对","unknown identity");
        string record=new JavaScriptSerializer().Serialize(new {title="Sample label",text="Synthetic value"});
        File.WriteAllText(path,record,new UTF8Encoding(false));
        var b=new Book(path).Attach50();
        Check(b.community&&!b.baseline&&b.CountLabel().Contains("1"),"read local file");
        var engine=new Brain(b,null,CancellationToken.None);
        var p=new Policy(b);
        var answer=engine.Decide(p,"A",Message("1","a","Sample label"),now);
        Check(answer.reviewOnly && answer.answer=="Synthetic value","local preview");
        Check(engine.Decide(p,"A",Message("2","a","然后呢"),now).answer==answer.answer,"follow-up");
        Check(engine.Decide(p,"A",Message("3","b","然后呢"),now).answer=="","speaker boundary");
        Check(engine.Decide(p,"B",Message("4","a","然后呢"),now).answer=="","room boundary");
        Check(engine.Decide(p,"A",Message("5","a","然后呢"),now.AddMinutes(10)).answer=="","topic expiry");
        var mock=new MockModel();
        var machine=new Brain(b,mock,CancellationToken.None);
        var cloud=new Policy(b);
        var first=machine.Decide(cloud,"A",Message("x","one","markerOne"),now);
        Check(first.reviewOnly&&first.answer=="preview"&&mock.asked==1,"scripted model");
        var sensitive=machine.Decide(cloud,"A",Message("y","two","密码"),now);
        Check(sensitive.kind=="待核对"&&mock.asked==1,"privacy");
        machine.Decide(cloud,"A",Message("z","two","markerTwo"),now);
        Check(!mock.last.Contains("markerOne"),"independent model calls");
        machine.Decide(cloud,"A",Message("j","one","markerThree"),now);
        Check(mock.last.Contains("markerOne")&&!mock.last.Contains("markerTwo"),"speaker continuity");
        mock.response="invalid";
        Check(machine.Decide(cloud,"A",Message("k","one","test"),now).kind=="待核对","malformed model response");
        mock.response="{\"action\":\"wait\"}";
        Check(machine.Decide(cloud,"B",Message("w","one","test"),now).kind=="旁听","wait");
        mock.response="{\"action\":\"human\"}";
        Check(machine.Decide(cloud,"B",Message("h","one","test"),now).kind=="待核对","handoff");
        File.WriteAllText(path,record+"\n"+record,new UTF8Encoding(false));
        bool failed=false;
        try{new Book(path);}catch(InvalidDataException){failed=true;}
        Check(failed,"duplicate record");
        File.WriteAllText(path,"{",new UTF8Encoding(false));
        failed=false;
        try{new Book(path);}catch(InvalidDataException){failed=true;}
        Check(failed,"invalid record");
        Check(!new Pilot52().Allows(0,"",""),"no profile authorization");
        Console.WriteLine("PASS {0} community checks",total);
    }
#endif
    [STAThread]
    static int Main(string[] args) {
        try {
#if DESK_PROFILE
            return RunProfile(args.Length==0?"load":args.Single());
#else
            string dir=Path.Combine(Path.GetTempPath(),"groupdesk-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            try { Portable(dir); }
            finally {
                string file=Path.Combine(dir,Book.WorldFile);
                if (File.Exists(file)) File.Delete(file);
                Directory.Delete(dir);
            }
            return 0;
#endif
        } catch (Exception e) {
            Console.Error.WriteLine("FAILED "+e.GetBaseException().GetType().Name);
#if !DESK_PROFILE
            Console.Error.WriteLine(e.GetBaseException().Message);
#endif
            return 1;
        }
    }
}
