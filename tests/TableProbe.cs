using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

class TableProbe:Model {
    static readonly JavaScriptSerializer codec=new JavaScriptSerializer{MaxJsonLength=8000000};
    static readonly string listen=DeepSeek.Json(new{action="listen",target="peer",timing="listen",move="aside",tone=LocalData.S_TableProbe_listen_1,reply="",silence="peer"});
    string[] first=null;
    int payload;
    int rounds;
    public string Ask(string prompt,object data,CancellationToken token){
        if(++rounds>1)throw new InvalidOperationException("unexpected repeat");
        var p=codec.Deserialize<Dictionary<string,object>>(DeepSeek.Json(data));
        string docs=DeepSeek.Json(p["knowledge"]);
        payload=Encoding.UTF8.GetByteCount(DeepSeek.Pack(prompt,data));
        first=Regex.Matches(docs,LocalData.S_TableProbe_Ask_1).Cast<Match>().Select(z=>z.Groups[1].Value).ToArray();
        return listen;
    }
    static string Query(int ch,string heading){
        string h=Regex.Match(heading,@"^【([^】]+)】").Groups[1].Value;
        if(ch==14&&heading.Contains(" · ")&&heading.Length<35)return heading.Replace(" · ",LocalData.S_TableProbe_Query_1)+LocalData.S_TableProbe_Query_2;
        if(h.Length<2||h.Length>32)return "";
        var name=h.Replace(" · ",LocalData.S_TableProbe_Query_1);
        switch(ch){
            case 15:return Regex.Replace(name,LocalData.S_TableProbe_Query_3,"")+LocalData.S_TableProbe_Query_4;
            case 16:if(!h.Contains(" · "))return h+LocalData.S_TableProbe_Query_5;break;
            case 17:if(!h.Contains(" · "))return h+LocalData.S_TableProbe_Query_6;break;
            case 18:if(heading.Contains(LocalData.S_TableProbe_Query_7)&&Regex.IsMatch(heading,@"\d"))return h+LocalData.S_TableProbe_Query_2;break;
            case 19:if(heading.Contains(LocalData.S_TableProbe_Query_8))return h+LocalData.S_TableProbe_Query_9;break;
            case 22:return h+LocalData.S_TableProbe_Query_10;
            case 23:return h+LocalData.S_TableProbe_Query_11;
            case 25:return name+LocalData.S_TableProbe_Query_12;
            case 26:if(h.EndsWith(LocalData.S_TableProbe_Query_13))return h.Replace(" · ","")+LocalData.S_TableProbe_Query_14;break;
        }
        return "";
    }
    static int Main(){
        Console.OutputEncoding=new UTF8Encoding(false);
        try{
            Pilot52.Current=new Pilot52();
            var b=new Book(LocalData.S_TableProbe_Main_1).Attach50();
            var demo=new Demo53(b,new MemoryBank()){now=DateTime.UtcNow};
            var m=new TableProbe();
            var brain=new Brain(b,m,CancellationToken.None,demo.memory);
            int n=0;
            for(int i=b.Core43;i<b.refs.Count;i++){
                int ch=int.Parse(b.sections[i].Substring(0,2));
                var q=Query(ch,b.topics[i]);if(q=="")continue;
                n++;
                brain.Bind50(new Room50(demo.room));m.first=null;m.payload=0;m.rounds=0;
                var r=demo.Say("D"+i,q);
                var res=brain.Decide(new Policy(b),demo.room,r,demo.now,new ContextLine[0]);
                if(m.rounds>1||m.first==null&&m.rounds!=0||res.kind==LocalData.S_TableProbe_Main_2&&res.reason.Contains(LocalData.S_TableProbe_Main_3))throw new Exception("request "+i);
                var ids=m.first??new string[0];
                Console.WriteLine(String.Join("\t",new[]{ch.ToString(),b.refs[i],q,(Array.IndexOf(ids,b.refs[i])+1).ToString(),String.Join(" ",ids),m.payload.ToString()}));
            }
            if(n<LocalData.N_TableProbe_Main_1)return 2;
            return 0;
        }catch(Exception ex){Console.Error.WriteLine("Table probe "+ex.GetType().Name+" "+ex.Message);return 3;}
    }
}
