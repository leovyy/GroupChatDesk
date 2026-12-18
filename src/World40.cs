using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Threading;
using System.Text;
using System.Text.RegularExpressions;

partial class Book {
    public const string WorldFile=LocalData.S_World40_WorldFile_1;
    const string ReleasedWorld=LocalData.S_World40_ReleasedWorld_1;
    const string ReleasedIndex=LocalData.S_World40_ReleasedIndex_1;
    public readonly bool World;
    public readonly List<string> topics=new List<string>(),refs=new List<string>(),legacyHashes=new List<string>();
    public readonly List<string[]> facts=new List<string[]>();
    public string Title(int i){return World?refs[i]+" "+topics[i]:questions[i];}
    public object Evidence(int i){
        if(!World)return new {id=i,question=questions[i],answer=answers[i]};
        return new {id=i,refId=refs[i],domain=sections[i],topic=topics[i],facts=facts[i]};
    }
    public bool Cites(int i,string quote){
        return i>=0&&i<answers.Count&&!String.IsNullOrWhiteSpace(quote)&&quote.Trim().Length>=4&&
            (World?facts[i].Any(f=>f.Contains(quote)):answers[i].Contains(quote));
    }
    bool LoadWorld(string path,byte[] raw){
        var index=File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(Path.GetFullPath(path)),LocalData.S_World40_LoadWorld_1));
        if(Corpus.Hash(index)!=ReleasedIndex)throw new InvalidDataException(LocalData.S_World40_LoadWorld_2);
        var map=Encoding.UTF8.GetString(index).Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries)
            .Select(x=>x.Split('\t')).ToDictionary(x=>x[0]);
        string domain="",id="",topic="";
        var items=new List<string>();
        Action flush=()=>{
            if(id=="")return;
            if(items.Count==0||refs.Contains(id)||domain=="")throw new InvalidDataException(LocalData.S_World40_LoadWorld_3+id);
            string[] link;
            int i=questions.Count;
            string alias=map.TryGetValue(id,out link)?link[2]:topic;
            refs.Add(id);topics.Add(topic);facts.Add(items.ToArray());sections.Add(domain);
            legacyHashes.Add(link==null?"":link[3]);questions.Add(alias);answers.Add(String.Join("\n",items));
            Link(topic,i);Link(alias,i);AddAliases(alias,i);
            items.Clear();id="";
        };
        foreach(string value in new UTF8Encoding(false,true).GetString(raw).TrimStart('\uFEFF').Split('\n')){
            var line=value.Trim();
            if(line==""||line.StartsWith("# ")||line.StartsWith(LocalData.S_World40_LoadWorld_4))continue;
            if(line.StartsWith("## ")){flush();domain=line.Substring(3).Trim();continue;}
            var m=Regex.Match(line,@"^### (M\d{3,5}) (.+)$");
            if(m.Success){flush();id=m.Groups[1].Value;topic=m.Groups[2].Value.Trim();continue;}
            if(id==""||!line.StartsWith("- ")||line.Length<4||line.Contains(LocalData.S_World40_LoadWorld_5)||line.Contains(LocalData.S_World40_LoadWorld_6)||line.Contains("？"))
                throw new InvalidDataException(LocalData.S_World40_LoadWorld_7+id);
            items.Add(line.Substring(2).Trim());
        }
        flush();
        if(refs.Count==0)throw new InvalidDataException(LocalData.S_World40_LoadWorld_8);
        return Corpus.Hash(raw)==ReleasedWorld&&map.Keys.All(k=>refs.Contains(k));
    }
}

partial class Brain {
    const string WorldGuide=LocalData.S_World40_WorldGuide_1;
    public static string Coverage40(string raw){
        var q=Book.Key(raw);
        if(Regex.IsMatch(q,LocalData.S_World40_Coverage40_1)&&Regex.IsMatch(q,LocalData.S_World40_Coverage40_2))
            return LocalData.S_World40_Coverage40_3;
        if(Regex.IsMatch(q,LocalData.S_World40_Coverage40_4)&&Regex.IsMatch(q,LocalData.S_World40_Coverage40_5))
            return LocalData.S_World40_Coverage40_6;
        if(q.Contains(LocalData.S_World40_Coverage40_7)&&Regex.IsMatch(q,LocalData.S_World40_Coverage40_8))return LocalData.S_World40_Coverage40_9;
        if(q.Contains(LocalData.S_World40_Coverage40_10)&&q.Contains(LocalData.S_World40_Coverage40_11))return LocalData.S_World40_Coverage40_12;
        if(Talk42.Ring(q))return LocalData.S_World40_Coverage40_13;
        return "";
    }
    public static bool MechanicAdvice40(string reply){
        return Regex.IsMatch(reply??"",LocalData.S_World40_MechanicAdvice40_1);
    }

    public static bool Observation40(string q,string line,string gap){
        if(!MayHold(q)||!SafeReply(line)||line.Length>58||Manual(line)||Restricted(line)||Untrusted(line)||
            Regex.IsMatch(q,LocalData.S_World40_Observation40_1)||
            Regex.IsMatch(line,LocalData.S_World40_Observation40_2,RegexOptions.IgnoreCase))return false;
        if(!Regex.IsMatch(line,@"^[^?？!！\r\n]+[？?]$"))return false;
        if(gap!=""&&!Regex.IsMatch(line,LocalData.S_World40_Observation40_3))return false;
        var parts=Regex.Split(line.TrimEnd('？','?'),@"[，,。；;]").Where(x=>x!="").ToArray();
        if(parts.Length==0||parts.Length>3)return false;
        if(parts.Length>1&&!Regex.IsMatch(parts[0],LocalData.S_World40_Observation40_4))return false;
        var ask=parts.Last();
        return Regex.IsMatch(ask,LocalData.S_World40_Observation40_5)&&
            Regex.IsMatch(ask,LocalData.S_World40_Observation40_6);
    }
    const string Rework40=LocalData.S_World40_Rework40_1;
    public Plan Revise40(string mode,string question,string draft,string gap,List<int> ids,object recent,ContextLine[] room,object thread,ThreadNote topic,string profile,CancellationToken ct){
        if(!b.World||!b.baseline||!MayHold(question)||Coach.AdviceBlocked(question)||
           room.Any(x=>x.when==LocalData.S_World40_Revise40_1)||!(mode=="advice"&&gap==""||mode=="assist"&&gap!=""))return null;
        var next=Parse(model.Ask(Rework40+(Covered41(question,Past41(thread))?Next41:""),new{mode,question,draft,gap,recent,room,thread},ct));
        if(Field(next,"action")!=mode||FalseHistory(Field(next,"reply"))||Number(next,"id")!=-1||Number(next,"id2")!=-1)return null;
        if(mode=="advice"&&MechanicAdvice40(Field(next,"reply")))return null;
        next["audience"]="group";
        var result=Assess(next,question,false,ids,recent,false,room,profile,thread,topic,true,ct);
        result=WorldDecision(result,next,question,false,room,gap);
        if(!result.inquiry35&&!result.verifiedOpinion||result.inquiry35&&Repeated41(question,result.answer,thread))return null;
        result.reason+=LocalData.S_World40_Revise40_2;
        return result;
    }
    Plan WorldDecision(Plan plan,Dictionary<string,object> d,string q,bool addressed,ContextLine[] room,string gap){
        var act=Field(d,"action");
        if(plan.kind!="可答")return plan;
        if(plan.advice&&MechanicAdvice40(plan.answer))return new Plan("待核对",LocalData.S_World40_WorldDecision_1);
        if(Talk42.Ring(q)){
            if(act=="answer"&&plan.id>=0&&(b.atlas==null?b.refs[plan.id]==LocalData.S_World40_WorldDecision_2:plan.id==b.atlas.ring)&&plan.second==-1&&Talk42.Partial(plan.answer,q)){
                plan.reason+=LocalData.S_World40_WorldDecision_3;return plan;
            }
            return new Plan("待补答",LocalData.S_World40_WorldDecision_4){noLearn=true};
        }
        if(gap!=""&&(act=="answer"||act=="supplement"||act=="correct"||plan.social||plan.advice))
            return new Plan("待补答",LocalData.S_World40_WorldDecision_5+gap){noLearn=true};
        if(room.Any(x=>x.when==LocalData.S_World40_Revise40_1)||(!addressed&&Audience(d)!="group"&&Audience(d)!="bot"))return plan;
        if(plan.advice&&gap==""&&!Coach.AdviceBlocked(q)&&Regex.IsMatch(q,LocalData.S_World40_WorldDecision_6)&&
           Regex.IsMatch(plan.answer,LocalData.S_World40_WorldDecision_7)&&
           !Regex.IsMatch(plan.answer,LocalData.S_World40_WorldDecision_8)){
            plan.verifiedOpinion=true;
        }
        if(act=="assist"&&plan.exploratory&&plan.unresolved&&plan.id<0&&plan.second<0&&
            Observation40(q,plan.answer,gap)){
            plan.inquiry35=true;plan.clarification=true;plan.noLearn=true;
            plan.reason=LocalData.S_World40_WorldDecision_9+(gap==""?"":" · "+gap);
        }
        return plan;
    }
}
