using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

class ArchiveProbe:Model {
    static readonly JavaScriptSerializer json=new JavaScriptSerializer{MaxJsonLength=8000000};
    static readonly string silence=DeepSeek.Json(new{action="listen",target="peer",timing="listen",move="aside",tone=LocalData.S_ArchiveProbe_silence_1,reply="",silence="peer"});
    static readonly string[] tagPatterns={
        LocalData.S_ArchiveProbe_tagPatterns_1,
        LocalData.S_ArchiveProbe_tagPatterns_2,
        LocalData.S_ArchiveProbe_tagPatterns_3,
        LocalData.S_ArchiveProbe_tagPatterns_4,
        LocalData.S_ArchiveProbe_tagPatterns_5,
        LocalData.S_ArchiveProbe_tagPatterns_6,
        LocalData.S_ArchiveProbe_tagPatterns_7
    };
    static readonly string[] sources={LocalData.S_ArchiveProbe_sources_1,LocalData.S_ArchiveProbe_sources_2,LocalData.S_ArchiveProbe_sources_3,LocalData.S_ArchiveProbe_sources_4,LocalData.S_ArchiveProbe_sources_5,LocalData.S_ArchiveProbe_sources_6,LocalData.S_ArchiveProbe_sources_7};
    static int n,manual,ignored,failure,requests,withText,bytes,related,match,unique,uniqueMatch,named,anchored;
    static readonly int[] groups=new int[tagPatterns.Length],hits=new int[tagPatterns.Length];
    static readonly List<int> sizes=new List<int>();
    static bool showMiss;
    string input;
    string[] names;
    bool called;
    public string Ask(string prompt,object data,CancellationToken token){
        if(called)throw new InvalidOperationException();
        called=true;
        var p=json.Deserialize<Dictionary<string,object>>(DeepSeek.Json(data));
        string docs=DeepSeek.Json(p["knowledge"]);
        int size=Encoding.UTF8.GetByteCount(DeepSeek.Pack(prompt,data));
        sizes.Add(size);bytes+=size;requests++;
        if(docs!="[]")withText++;
        bool tag=false,one=false;
        for(int i=0;i<tagPatterns.Length;i++){
            if(!Regex.IsMatch(input,tagPatterns[i],RegexOptions.IgnoreCase))continue;
            tag=true;groups[i]++;related++;
            if(Regex.IsMatch(docs,LocalData.S_ArchiveProbe_Ask_1+sources[i]+LocalData.S_ArchiveProbe_Ask_2)){hits[i]++;match++;one=true;}
        }
        if(tag)unique++;if(one)uniqueMatch++;
        if(showMiss&&tag&&!one)Console.Error.WriteLine(n+"\t"+String.Join(" ",Regex.Matches(docs,LocalData.S_ArchiveProbe_Ask_3).Cast<Match>().Select(x=>x.Groups[1].Value)));
        var terms=names.Where(x=>input.Contains(x)).ToArray();
        if(terms.Length>0){named++;if(terms.Any(x=>docs.Contains(x)))anchored++;}
        return silence;
    }
    static int Main(string[] args){
        showMiss=args.Length==1&&args[0]=="--indices";
        Console.OutputEncoding=new UTF8Encoding(false);Console.InputEncoding=new UTF8Encoding(false);
        try {
            Pilot52.Current=new Pilot52();
            var book=new Book(LocalData.S_ArchiveProbe_Main_1).Attach50();
            var words=book.equipment51.Keys.Concat(book.skills54.Keys).Where(x=>x.Length>=3).Distinct().ToArray();
            var inputs=json.Deserialize<string[]>(Console.In.ReadToEnd());
            if(inputs.Length<1||inputs.Length>LocalData.N_ArchiveProbe_Main_1)throw new ArgumentException();
            var d=new Demo53(book,new MemoryBank()){now=DateTime.UtcNow};
            var m=new ArchiveProbe{names=words};
            var brain=new Brain(book,m,CancellationToken.None,d.memory);
            foreach(var line in inputs){
                n++;
                if(line==""||line.Length>165||Brain.Manual(line)||Brain.Sensitive(line)||Brain.Untrusted(line)){
                    manual++;continue;
                }
                m.input=line;m.called=false;
                brain.Bind50(new Room50(d.room));
                var r=d.Say("player"+n,line);
                var outcome=brain.Decide(new Policy(book),d.room,r,d.now,new ContextLine[0]);
                if(!m.called)ignored++;
                if(outcome.kind==LocalData.S_ArchiveProbe_Main_2&&outcome.reason.Contains(LocalData.S_ArchiveProbe_Main_3))failure++;
            }
            sizes.Sort();
            if(failure!=0||sizes.Count==0||requests+ignored+manual!=n)return 4;
            Console.WriteLine(DeepSeek.Json(new{n,manual,ignored,failure,requests,withText,bytes,related,match,groups,hits,unique,uniqueMatch,named,anchored,
                median=sizes[(sizes.Count-1)/2],p95=sizes[(int)Math.Ceiling(sizes.Count*.95)-1],max=sizes.Last()}));return 0;
        }catch(Exception ex){Console.Error.WriteLine("Local probe "+ex.GetType().Name);return 3;}
    }
}
