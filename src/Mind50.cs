using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;

partial class Book {
    public bool mind50 {get;private set;}
    public Book Attach50(){
#if !DESK_PROFILE
        if(community){mind50=true;return this;}
#endif
        Attach43();Index51();Index53();Index54();if(guide541==null)guide541=new ChapterGuide(this);mind50=true;return this;}
}

// A room owns a short-lived public record. Only confirmed public output, never player profiles,
// can enter it. A restart can carry topical pointers but cannot reconstruct a conversation.
sealed class Room50 {
    sealed class Entry {
        public DateTime at;public string target,answer,tone,move;
    }
    readonly List<Entry> log=new List<Entry>();
    readonly List<string> topics=new List<string>();
    DateTime seedAt;
    readonly string room;
    public Room50(string key){room=key;}
    public bool Matches(string key){return room==key;}
    public void Seed(IEnumerable<Row> rows,DateTime now){
        topics.Clear();seedAt=now;
        foreach(var r in rows){
            if(!r.Plain||r.isolated||r.role!="本人"&&(!r.listed||!Rhythm.SafeContext(r))||Brain.Manual(r.text)||Brain.Untrusted(r.text))continue;
            string k=Book.Key(r.text);
            string t=Study43.Goal(k)!=""?LocalData.S_Mind50_Seed_1:ThreadNote.Topic(k);
            if(String.IsNullOrEmpty(t))continue;
            topics.Remove(t);topics.Add(t);
        }
    }
    public void ClearPerson(string p){log.RemoveAll(x=>x.target==p);}
    public string Weak(DateTime now){
        return now<seedAt||now-seedAt>TimeSpan.FromMinutes(8)?"":String.Join("、",topics.AsEnumerable().Reverse().Take(3));
    }
    public void Sent(Plan d,DateTime now){
        if(d==null||d.kind!="可答"||d.operator35||d.noLearn||d.move50==""||String.IsNullOrEmpty(d.person)||
           String.IsNullOrWhiteSpace(d.answer)||Brain.Manual(d.answer)||Brain.Restricted(d.answer)||Brain.Untrusted(d.answer))return;
        if(d.id>=0&&!String.IsNullOrEmpty(d.content)){
            string subject=Study43.Goal(d.content)!=""?LocalData.S_Mind50_Seed_1:ThreadNote.Topic(Book.Key(d.content));
            if(subject!=""){
                if(now-seedAt>TimeSpan.FromMinutes(8))topics.Clear();
                topics.Remove(subject);topics.Add(subject);seedAt=now;
                if(topics.Count>3)topics.RemoveAt(0);
            }
        }
        log.Add(new Entry{at=now,target=d.person,answer=d.answer,tone=d.tone50,move=d.move50});
        if(log.Count>10)log.RemoveAt(0);
    }
    public bool RecentIntro(DateTime now){return log.Any(x=>x.move=="intro"&&x.at<=now&&(now-x.at).TotalSeconds<90);}
    public bool Repeated(string answer,DateTime now){
        var key=Book.Key(answer);
        return key.Length>=9&&log.Any(x=>x.at<=now&&now-x.at<TimeSpan.FromSeconds(120)&&Book.Key(x.answer).StartsWith(key.Substring(0,9)));
    }
    static bool Question(Entry x,DateTime now){
        return x!=null&&now>=x.at&&now-x.at<=TimeSpan.FromSeconds(95)&&
            (x.move=="ask"||x.move!="joke"&&x.move!="intro"&&Regex.IsMatch(x.answer,"[？?]$"));
    }
    public string Open51(string p,DateTime now,out bool askedThisPlayer){
        // A more recent reply to someone else does not close this player's exchange.

        var mine=log.LastOrDefault(x=>x.target==p);
        var last=log.LastOrDefault();
        askedThisPlayer=Question(mine,now);
        if(askedThisPlayer)return LocalData.S_Mind50_Open51_1;
        if(Question(last,now)&&last.target!=p)return LocalData.S_Mind50_Open51_2;
        return "";
    }
    public object Snapshot(string p,DateTime now,bool publicLines=true){
        var live=log.Where(x=>x.at<=now&&(now-x.at).TotalSeconds<=300).ToArray();
        var mine=live.Where(x=>x.target==p).LastOrDefault();
        return new {
            topicOnly=Weak(now),
            publicEchoes=live.Where(x=>x.target==p||publicLines&&(now-x.at).TotalSeconds<=90).Reverse().Take(5).Reverse()
                .Select(x=>new{to=x.target==p?LocalData.S_Mind50_Snapshot_1:LocalData.S_Mind50_Snapshot_2,line=x.answer,ageSeconds=(int)(now-x.at).TotalSeconds}).ToArray(),
            mood=mine==null?LocalData.S_Mind50_Snapshot_3:mine.tone,
            previousMove=mine==null?"":mine.move,
            introductions=live.Count(x=>x.move=="intro"),
            repeatedQuestions=live.Where(x=>x.target==p).Reverse().Take(2).Count(x=>x.answer.EndsWith("？")||x.answer.EndsWith("?"))
        };
    }
}

static class Boundary50 {
    public static bool Refusal(string q,string line){
        return q.Contains(LocalData.S_Mind50_Refusal_1)&&line.Contains(LocalData.S_Mind50_Refusal_1)&&line.Length<=56&&
            Regex.IsMatch(line,@"^[\u4e00-\u9fff，。！、？～…,.!? ]+$")&&
            Regex.IsMatch(line,LocalData.S_Mind50_Refusal_2)&&
            !Regex.IsMatch(line,LocalData.S_Mind50_Refusal_3);
    }
}
partial class Brain {
    Room50 room50;
    public void Bind50(Room50 value){room50=value;}
    // Keep the character and actual relationship in every generation, including a specialised lookup.
    const string Voice50=LocalData.S_Mind50_Voice50_1;
    static string Tag50(string value,string choices,string fallback){
        return choices.Split('|').Contains(value)?value:fallback;
    }
    int Source50(Dictionary<string,object> d,string suffix,List<int> ids){
        string code=Field(d,"ref"+suffix).Trim().ToUpperInvariant();
        string quote=Field(d,"quote"+suffix).Trim();
        if(code==""&&quote=="")return -1;
        int i=b.refs.IndexOf(code);
        return b.Usable43(i)&&ids.Contains(i)&&b.Cites(i,quote)?i:-2;
    }
        // Only the player's inventory and exact arithmetic derived from a cited recipe.
    // Never add these operands to the book, to the learned facts or to unrelated questions.
    public static string Inventory50(string question,string support){
        var k=Book.Key(question);
        string source=Book.Key(support);
        if(!source.Contains(LocalData.S_Mind50_Inventory50_1)||!k.Contains(LocalData.S_Mind50_Inventory50_2)||!k.Contains(LocalData.S_Mind50_Inventory50_3)||
            Regex.IsMatch(k,LocalData.S_Mind50_Inventory50_4))return "";
        var m=Regex.Match(k,LocalData.S_Mind50_Inventory50_5);
        if(!m.Success)return "";
        int stock=int.Parse(m.Groups[1].Success?m.Groups[1].Value:m.Groups[2].Value);
        var rows=new List<string>();
        foreach(Match cost in Regex.Matches(source,LocalData.S_Mind50_Inventory50_6)){
            if(!k.Contains(cost.Groups[1].Value))continue;
            int unit=int.Parse(cost.Groups[2].Value);
            if(stock>=unit)rows.Add(LocalData.S_Mind50_Inventory50_7+cost.Groups[1].Value+LocalData.S_Mind50_Inventory50_8+(stock-unit)+LocalData.S_Mind50_Inventory50_9);
        }
        return rows.Count==0?"":LocalData.S_Mind50_Inventory50_10+stock+LocalData.S_Mind50_Inventory50_11+String.Join("。",rows)+LocalData.S_Mind50_Inventory50_12;
    }
    // Resolve a pronoun only from the originating player's own verified exchange.
    // Take a contiguous example from the requested table, rather than mixing similar lists.
    public int Loot51(string q,string prior){
        if(!Regex.IsMatch(q,LocalData.S_Mind50_Loot51_1))return -1;
        foreach(var clue in new[]{q,prior}){
            if(String.IsNullOrEmpty(clue))continue;

            // two-item shortcut cannot describe its event-specific drops.
            if(b.atlas!=null&&b.atlas.NamedBoss(clue))return -1;
            var hits=new List<Tuple<string,int>>();
            for(int i=b.Core43;i<b.refs.Count;i++){
                if(!b.sections[i].StartsWith("15 "))continue;
                var bits=b.topics[i].Split('·');
                if(bits.Length<3)continue;
                string name=bits[1].Trim();
                if(name.Length>=2&&clue.Contains(name))hits.Add(Tuple.Create(name,i));
            }
            var exact=hits.Where(x=>!hits.Any(y=>y.Item1!=x.Item1&&y.Item1.Contains(x.Item1))).ToArray();
            if(exact.Length!=0)return exact.Length==1?exact[0].Item2:-1;
        }
        return -1;
    }
    public string LootPair51(int i,string q){
        if(i<0||!Regex.IsMatch(q,LocalData.S_Mind50_LootPair51_1))return "";
        string kind=q.Contains(LocalData.S_Mind50_LootPair51_2)?LocalData.S_Mind50_LootPair51_3:LocalData.S_Mind50_LootPair51_4;
        var m=Regex.Match(b.answers[i],kind+@"[　 \t]+([^\r\n。]+)");
        if(!m.Success)return "";
        var pair=m.Groups[1].Value.Split('、').Where(x=>!Regex.IsMatch(x,LocalData.S_Mind50_LootPair51_5)).Take(2).ToArray();
        if(pair.Length!=2||!b.Cites(i,String.Join("、",pair)))return "";
        return String.Join("、",pair);
    }
    public List<int> Find50(string query){
        if(String.IsNullOrWhiteSpace(query)||query.Length>220)return new List<int>();
        var key=Book.Key(query);
        var role=b.builds541==null?null:b.builds541.Lookup(query);
        var raw=search.Rank(role!=null&&role.colloquial?Builds541.Expand(key):query,-1,"");
        var results=raw.Where(i=>b.Usable43(i)&&(i>=b.Core43||i==b.Find(query)||i==9&&Regex.IsMatch(key,LocalData.S_Mind50_Find50_1)||
            i==16&&Talk42.Currency(query)||Overlap50(key,b.questions[i]+b.topics[i]))).ToList();
        if(Talk42.Currency(query))results=new[]{16}.Concat(results).Distinct().ToList();
        if(b.guide541!=null)results=b.guide541.Mix(key,results);
        if(role!=null)results=role.ids.Concat(results).Distinct().ToList();
        return results.Take(5).ToList();
    }
    static bool Overlap50(string k,string title){
        var s=Book.Key(title);
        return Enumerable.Range(0,Math.Max(0,s.Length-1)).Any(i=>Regex.IsMatch(s.Substring(i,2),@"^[\p{L}]{2}$")&&
            !Regex.IsMatch(s.Substring(i,2),LocalData.S_Mind50_Overlap50_1)&&k.Contains(s.Substring(i,2)));
    }
    List<int> Read50(string query,List<int> known){
        var outIds=new List<int>();
        if(String.IsNullOrWhiteSpace(query)||query.Length>64||Manual(query)||Untrusted(query)||
            !Regex.IsMatch(query,@"^[\p{L}\d 、，,·+（）()]+$"))return outIds;
        foreach(string word in Regex.Split(query,"[ 、，,]+").Where(s=>s.Length>=2).Take(4)){
            int i=b.refs.IndexOf(word.ToUpperInvariant());
            if(b.Usable43(i))outIds.Add(i);
            else outIds.AddRange(Find50(word).Take(2));
        }
        return outIds.Where(x=>!known.Contains(x)).Distinct().Take(4).ToList();
    }
    Dictionary<string,object> ReadDecision50(string prompt,object packet,string slot,DraftLog audit,CancellationToken ct,ref int budget){
        for(int retry=0;retry<3;retry++){
            if(--budget<0)throw new ModelIssue(LocalData.S_Mind50_ReadDecision50_1);
            ct.ThrowIfCancellationRequested();
            string raw;
            try{raw=model.Ask(prompt,packet,ct);}
            catch(ModelIssue ex){
                // Retry at most one transient failure on the very first inference.
                // This never calls the send port and stays under the same turn deadline and cost cap.
                if(retry!=0||budget!=4||ct.IsCancellationRequested||
                   !Regex.IsMatch(ex.Message,LocalData.S_Mind50_ReadDecision50_2))throw;
                audit.read43.Add(LocalData.S_Mind50_ReadDecision50_3);
                prompt+=LocalData.S_Mind50_ReadDecision50_4;
                continue;
            }
            try{
                var data=Parse(raw);
                if(data!=null&&Field(data,slot)!="")return data;
            }catch(ArgumentException){}catch(InvalidOperationException){}catch(FormatException){}
            audit.read43.Add(LocalData.S_Mind50_ReadDecision50_5+slot);
            prompt+=LocalData.S_Mind50_ReadDecision50_6;
            if(retry==1)prompt+=LocalData.S_Mind50_ReadDecision50_7;
        }
        throw new ModelIssue(LocalData.S_Mind50_ReadDecision50_8);
    }
    Plan Think50(string group,string p,Row row,DateTime now,string text,object recent,ContextLine[] room,string profile,Accent accent,DraftLog audit,CancellationToken ct){
        if(room50==null||!room50.Matches(group))room50=new Room50(group);
        string question=text==""?LocalData.S_Mind50_Think50_1:text;
        var confirmed=Delivered35(p,now);
        var previous=Match43(p,confirmed,now);
        var previousExchange=previous==null?null:new {question=previous.question,answer=previous.answer};
        var own=Previous43(previous);
        bool called=AtMe(row.text);
        var roomState=room50.Snapshot(p,now,Presence541.OtherEchoes(question));
        bool ownQuestion;
        var openQuestion=room50.Open51(p,now,out ownQuestion);
        bool invited=called||Courtesy41.Called(row.text)||Regex.IsMatch(question,LocalData.S_Mind50_Think50_2)||
            ownQuestion&&Regex.IsMatch(Book.Key(question),LocalData.S_Mind50_Think50_3);
        var teaching=bank!=null&&bank.Learning&&row.listed&&!row.isolated&&row.visual==""?
            MemoryBank.Teaching51(b,question,previous==null?"":previous.question,previous==null?"":previous.answer):null;
        if(teaching==null&&bank!=null&&bank.Learning&&row.listed&&!row.isolated&&row.visual==""&&row.bubbles!=null&&row.bubbles.Length==2){
            var firstLine=Regex.Replace(row.bubbles[0],LocalData.S_Mind50_Think50_4,"");
            teaching=MemoryBank.Teaching51(b,row.bubbles[1],firstLine,"",true);
        }
        var alias=bank==null?null:bank.TermFor51(b,question);
        if(alias==null&&bank!=null&&previous!=null&&Regex.IsMatch(Book.Key(question),LocalData.S_Mind50_Think50_5)){
            var former=bank.TermFor51(b,previous.question);
            if(former!=null&&former.confirmed&&previous.answer.Contains(former.item)){
                alias=former;audit.read43.Add(LocalData.S_Mind50_Think50_6);
            }
        }
        if(alias==null&&teaching!=null)alias=teaching;
        if(alias==null&&bank!=null&&previous!=null&&Regex.IsMatch(question,LocalData.S_Mind50_Think50_7)){
            var prior=bank.TermFor51(b,previous.question);
            if(prior!=null&&prior.confirmed&&previous.answer.Contains(prior.item))alias=prior;
        }
        string termHint=alias==null?"":alias.conflict?alias.word+LocalData.S_Mind50_Think50_8:
            alias.word+LocalData.S_Mind50_Think50_9+alias.item+(alias.confirmed?LocalData.S_Mind50_Think50_10:LocalData.S_Mind50_Think50_11);
        var history50=new {unanswered=row.owed53,visual=row.visual,roomState,previousExchange,confirmed,recent,room,called,openQuestion,termHint,roomMood=row.floor41};
        string weak=room50.Weak(now);
        string ownClue=String.Join(" ",room.Where(x=>x.when==LocalData.S_Mind50_Think50_12&&x.who==LocalData.S_Mind50_Snapshot_1).Select(x=>x.text).Reverse().Take(2));
        string publicClue=String.Join(" ",room.Where(x=>x.when==LocalData.S_Mind50_Think50_12).Select(x=>x.text).Reverse().Take(4));
        string link=own!=""?own:ownClue!=""?ownClue:publicClue;
        bool vagueChance=Regex.IsMatch(question,LocalData.S_Mind50_Think50_13);
        string goal=Study43.Goal(question,link);
        if(goal==""&&vagueChance&&link==""&&!Regex.IsMatch(question,LocalData.S_Mind50_Think50_14))goal=Study43.Goal(question,weak);
        if(!vagueChance&&own==""&&ownClue=="")goal=Study43.Goal(question);
        if(!vagueChance&&Regex.IsMatch(question,LocalData.S_Mind50_Think50_15)&&!Regex.IsMatch(question,LocalData.S_Mind50_Think50_16))goal="";
        var direct=Find50(question);
        if(alias!=null&&!alias.conflict){
            var rows=b.equipment51[alias.item];
            direct=Find50(question.Replace(alias.word,alias.item)).Where(i=>b.answers[i].Contains(alias.item)).Take(2)
                .Concat(rows.Take(2)).Concat(direct).Distinct().Take(5).ToList();
            audit.read43.Add(alias.confirmed?LocalData.S_Mind50_Think50_17:teaching!=null?LocalData.S_Mind50_Think50_18:LocalData.S_Mind50_Think50_19);
        }
        var ids=direct.ToList();
        if(row.owed53!=""){ids=Find50(row.owed53).Concat(ids).Distinct().Take(6).ToList();audit.read43.Add(LocalData.S_Mind50_Think50_20);}
        if(Regex.IsMatch(Book.Key(question),LocalData.S_Mind50_Think50_21)||direct.Count==0){
            string carry=own!=""?own:ownClue;
            if(carry!=""){
                var related=Find50(question+" "+carry);
                ids=direct.Take(2).Concat(related.Take(3)).Concat(ids).Distinct().Take(6).ToList();
            }
        }
        if(goal!=""&&!Regex.IsMatch(question,LocalData.S_Mind50_Think50_22)){
            var focus=Find50(LocalData.S_Mind50_Think50_23+question);
            ids=focus.Take(3).Concat(ids).Distinct().Take(6).ToList();
        }
        if(Talk42.Ring(question))ids=new[]{b.atlas.ring}.Concat(ids.Where(i=>i>=b.Core43)).Distinct().Take(3).ToList();
        if(Talk42.Currency(question))ids=new List<int>{16};
        if(question.Contains(LocalData.S_Mind50_Inventory50_2)&&question.Contains(LocalData.S_Mind50_Inventory50_3))ids=new[]{b.refs.IndexOf(LocalData.S_Mind50_Think50_24)}.Concat(ids).Where(b.Usable43).Distinct().Take(5).ToList();
        bool buildGear=Regex.IsMatch(question,LocalData.S_Mind50_Think50_25);
        if(buildGear)ids=new[]{b.refs.IndexOf(LocalData.S_Mind50_Think50_26)}.Where(b.Usable43).ToList();
        bool statOnly=Regex.IsMatch(question,LocalData.S_Mind50_Think50_27)&&!Regex.IsMatch(question,LocalData.S_Mind50_Think50_28);
        if(statOnly)ids=ids.Where(i=>Regex.IsMatch(b.answers[i],LocalData.S_Mind50_Think50_27)).ToList();
        int loot=Loot51(question,own);
        string pair51=LootPair51(loot,question);
        if(loot>=0)ids=pair51!=""?new List<int>{loot}:new[]{loot}.Concat(ids).Distinct().Take(4).ToList();
        bool shortName=alias!=null&&alias.confirmed&&Regex.IsMatch(question,LocalData.S_Mind50_Think50_29)&&!Regex.IsMatch(question,LocalData.S_Mind50_Think50_30);
        if(shortName)ids.Clear();
        var growth=bank!=null&&teaching==null&&!row.isolated&&row.listed&&row.visual==""?
            bank.RecallGrowth53(b,group,row,now,room.All(x=>x.when!=LocalData.S_Mind50_Think50_31)&&alias==null):new Recall53();
        MemoryBank.Align53(growth,accent);
        string experience=growth.Hints();
        if(experience!="")audit.read43.Add(LocalData.S_Mind50_Think50_32+experience);
        if(growth.candidates.Length!=0&&!shortName&&!statOnly&&!buildGear&&loot<0&&alias==null&&goal==""&&!Talk42.Ring(question)&&!Talk42.Currency(question)){
            ids=growth.usedOld?growth.candidates.ToList():growth.candidates.Concat(ids).Distinct().Take(6).ToList();
            audit.read43.Add(LocalData.S_Mind50_Think50_33+String.Join(" ",growth.candidates.Select(i=>b.refs[i])));
        }
        var interaction54=Interaction54.Resolve(b,question,ownClue+" "+own+" "+row.owed53,room);
        if(interaction54!=null&&!Talk42.Currency(question)){
            ids=interaction54.ids.Concat(ids.Where(x=>!b.sections[x].StartsWith("15 "))).Distinct().Take(5).ToList();
            audit.read43.Add(LocalData.S_Mind50_Think50_34+String.Join(" / ",interaction54.names)+(interaction54.supported?LocalData.S_Mind50_Think50_35:LocalData.S_Mind50_Think50_36));
        }
        var hunt54=interaction54==null&&loot<0&&!row.isolated&&row.listed&&row.visual==""&&alias==null&&goal==""&&!Talk42.Currency(question)?
            Hunt54.Find(b,question,previous==null?"":previous.question,previous==null?"":previous.answer):null;
        if(hunt54!=null){
            ids=new List<int>{hunt54.id};
            audit.read43.Add((hunt54.follow?LocalData.S_Mind50_Think50_37:LocalData.S_Mind50_Think50_38)+hunt54.item+" · "+b.refs[hunt54.id]);
        }
        string style=accent.Instruction()+(accent.life==null?"":accent.life.Guide());
        var sharedHistory=accent.life==null?new string[0]:accent.life.past;
        var catalog=Study43.Catalog(b);
        string guide=Voice50+LocalData.S_Mind50_Think50_39+DeepSeek.Name+LocalData.S_Mind50_Think50_40+
            LocalData.S_Mind50_Think50_41;
        if(alias!=null)guide+=LocalData.S_Mind50_Think50_42;
        if(growth.usedOld)guide+=LocalData.S_Mind50_Think50_43;
        if(growth.candidates.Length!=0&&growth.aspect==LocalData.S_Mind50_Think50_44&&b.equipment51.ContainsKey(growth.subject)&&!buildGear&&loot<0&&alias==null){
            int item=growth.candidates.FirstOrDefault(i=>b.sections[i].StartsWith("23 ")&&b.answers[i].StartsWith("【"+growth.subject+"】"));
            if(item>=b.Core43&&ids.Contains(item)){
                var sample=Regex.Match(b.answers[item],LocalData.S_Mind50_Think50_45);
                if(sample.Success&&b.Cites(item,sample.Value)){
                    guide+=LocalData.S_Mind50_Think50_46+b.refs[item]+LocalData.S_Mind50_Think50_47+sample.Value+LocalData.S_Mind50_Think50_48;
                }
            }
        }
        bool vent541=Presence541.Vent(question);
        if(row.owed53!="")guide+=LocalData.S_Mind50_Think50_49;
        bool modelName=Regex.IsMatch(question,LocalData.S_Mind50_Think50_50)&&Regex.IsMatch(question+" "+own,LocalData.S_Mind50_Think50_51);
        if(modelName)guide+=LocalData.S_Mind50_Think50_52+DeepSeek.Name+LocalData.S_Mind50_Think50_53;
        if(alias!=null&&alias.confirmed&&Regex.IsMatch(question,LocalData.S_Mind50_Think50_7))guide+=LocalData.S_Mind50_Think50_54;
        else if(alias!=null&&alias.confirmed&&!question.Contains(alias.word))guide+=LocalData.S_Mind50_Think50_55;
        if(alias!=null)guide+=LocalData.S_Mind50_Think50_56;
        if(invited)guide+=LocalData.S_Mind50_Think50_57;
        if(vagueChance)guide+=LocalData.S_Mind50_Think50_58;
        if(question.Contains(LocalData.S_Mind50_Inventory50_2)&&question.Contains(LocalData.S_Mind50_Inventory50_3))guide+=LocalData.S_Mind50_Think50_59;
        if(goal==LocalData.S_Mind50_Think50_60||goal==LocalData.S_Mind50_Think50_61&&Regex.IsMatch(question,LocalData.S_Mind50_Think50_62))guide+=LocalData.S_Mind50_Think50_63;
        if(goal!="")guide+=LocalData.S_Mind50_Think50_64;
        if(room50.RecentIntro(now))guide+=LocalData.S_Mind50_Think50_65;
        if(Talk42.Currency(question))guide+=LocalData.S_Mind50_Think50_66;
        if(previous!=null&&Regex.IsMatch(question,LocalData.S_Mind50_Think50_67))guide+=LocalData.S_Mind50_Think50_68;
        if(Talk42.Ring(question))guide+=LocalData.S_Mind50_Think50_69;
        var later=room.Where(x=>x.when==LocalData.S_Mind50_Think50_31&&x.who!=LocalData.S_Mind50_Snapshot_1).Select(x=>x.text).ToArray();
        if(ownQuestion&&invited&&Regex.IsMatch(own+" "+(previous==null?"":previous.answer),LocalData.S_Mind50_Think50_70)&&Regex.IsMatch(question,LocalData.S_Mind50_Think50_71)){
            guide+=LocalData.S_Mind50_Think50_72;
            vagueChance=true;
        }
        if(room.Length>0)guide+=LocalData.S_Mind50_Think50_73;
        if(shortName)guide+=LocalData.S_Mind50_Think50_74;
        if(buildGear)guide+=LocalData.S_Mind50_Think50_75;
        if(statOnly&&ids.Count==0)guide+=LocalData.S_Mind50_Think50_76;
        if(pair51!="")guide+=LocalData.S_Mind50_Think50_77;
        if(Regex.IsMatch(question,LocalData.S_Mind50_Think50_78))guide+=LocalData.S_Mind50_Think50_79;
        var beforePeers=room.Where(x=>x.when==LocalData.S_Mind50_Think50_12&&x.who!=LocalData.S_Mind50_Snapshot_1).Select(x=>x.text).ToArray();
        if(later.Length>0||beforePeers.Length>0)guide+=LocalData.S_Mind50_Think50_80;
        if(!String.IsNullOrEmpty(row.visual)){
            guide+=LocalData.S_Mind50_Think50_81;
            if(row.request51)guide+=LocalData.S_Mind50_Think50_82;
        }
        if(room.Any(x=>x.subject==LocalData.S_Mind50_Think50_83))guide+=LocalData.S_Mind50_Think50_84;
        string feedback="";int reads=shortName||pair51!=""||statOnly||buildGear?0:2,reviews=0,budget=5;
        bool clarifyOnly=false;
        if(vagueChance&&Regex.IsMatch(question,LocalData.S_Mind50_Think50_85)&&direct.Count==0){
            guide+=LocalData.S_Mind50_Think50_86;
        }
        if(Regex.IsMatch(question,LocalData.S_Mind50_Think50_87))guide+=LocalData.S_Mind50_Think50_88;
        if(called&&text.Length==0)guide+=LocalData.S_Mind50_Think50_89;
        var topic54=interaction54==null&&hunt54==null&&loot<0&&!statOnly&&!buildGear&&alias==null&&!Talk42.Ring(question)&&!Talk42.Currency(question)&&row.visual==""?
            Topic54.Read(b,question,room.Where(x=>x.when==LocalData.S_Mind50_Think50_12&&x.who==LocalData.S_Mind50_Snapshot_1).Select(x=>x.text).Reverse(),own,room):null;
        var current541=room.LastOrDefault(x=>x.when==LocalData.S_Mind50_Think50_12&&x.who==LocalData.S_Mind50_Snapshot_1);
        var role541=topic54==null&&interaction54==null&&hunt54==null&&loot<0&&!statOnly&&!buildGear&&alias==null&&row.visual==""&&b.builds541!=null?
            b.builds541.For(question,current541!=null?current541.text:previous==null?"":previous.question):null;
        if(role541!=null){
            ids=role541.ids.Concat(ids).Distinct().Take(6).ToList();
            audit.read43.Add(LocalData.S_Mind50_Think50_90+String.Join("、",role541.names)+(role541.follow?LocalData.S_Mind50_Think50_91:""));
        }
        if(topic54!=null){
            if(topic54.refs.Length>0)ids=topic54.refs.Concat(ids).Distinct().Take(6).ToList();
            audit.read43.Add(LocalData.S_Mind50_Think50_92+topic54.label+(topic54.continuation?LocalData.S_Mind50_Think50_91:""));
        }
        bool allowDevice=!row.isolated&&row.listed&&row.visual==""&&interaction54==null&&hunt54==null&&alias==null&&topic54==null;
        var download541=allowDevice?Download541.Read(b,question,previous==null?"":previous.question,room):null;
        if(allowDevice&&download541==null&&previous!=null&&now-previous.time<TimeSpan.FromSeconds(75)&&previous.askedDevice541!="")
            download541=Download541.AfterReminder(b,question,previous.askedDevice541,previous.question,room);
        if(download541!=null){
            ids=new List<int>{download541.id};
            audit.read43.Add(LocalData.S_Mind50_Think50_93+(download541.platform==""?LocalData.S_Mind50_Think50_94:download541.platform));
        }
        var level541=role541==null&&topic54==null&&download541==null&&interaction54==null&&hunt54==null&&goal==""&&
            alias==null&&pair51==""&&row.listed&&!row.isolated&&row.visual==""&&!growth.usedOld&&row.owed53==""&&
            !statOnly&&!buildGear&&!Talk42.Currency(question)&&!Talk42.Ring(question)?
            b.atlas.ByLevel(question,current541!=null?current541.text:previous==null?"":previous.question):null;
        if(level541!=null){
            ids=level541.ids.ToList();
            audit.read43.Add(ids.Count==0?LocalData.S_Mind50_Think50_95:LocalData.S_Mind50_Think50_96);
        }
        // A request to explain the last reply deserves its original source. Use only
        // this player's confirmed exchange, never another player's most recent echo.
        bool restate541=previous!=null&&previous.sourceIds.Length>0&&Presence541.Restate(question)&&
            row.listed&&!row.isolated&&row.visual==""&&row.owed53==""&&level541==null&&download541==null&&
            role541==null&&topic54==null&&interaction54==null&&hunt54==null&&!growth.usedOld&&alias==null&&
            (current541==null||Book.Key(current541.text)==Book.Key(previous.question));
        if(restate541){
            ids=previous.sourceIds.ToList();
            audit.read43.Add(LocalData.S_Mind50_Think50_97);
        }
        audit.read43.Add(ids.Count==0?LocalData.S_Mind50_Think50_98:LocalData.S_Mind50_Think50_99+String.Join(" ",ids.Select(i=>b.refs[i])));
        if(weak!=""&&vagueChance)audit.read43.Add(LocalData.S_Mind50_Think50_100);
        if(previous!=null)audit.read43.Add(LocalData.S_Mind50_Think50_101);
        if(accent.life!=null&&accent.life.past.Length>0)audit.read43.Add(LocalData.S_Mind50_Think50_102);
        // Keep the current speaker's goal close to the end of the packet, after the long catalog.
        var focus531=new List<string>();
        if(level541!=null)focus531.Add(level541.cue);
        if(topic54!=null)focus531.Add(topic54.hint);
        if(role541!=null)focus531.Add(role541.Cue());
        if(download541!=null)focus531.Add(download541.Cue());
        string followup531=question;
        if(interaction54!=null){
            focus531.Add(interaction54.cue);
            if(!interaction54.supported){
                guide+="\n"+Presence541.SkillGuide(interaction54,vent541,Regex.IsMatch(question,LocalData.S_Mind50_Think50_103));
            }
        }
        if(hunt54!=null){
            focus531.Add((hunt54.follow?LocalData.S_Mind50_Think50_104:LocalData.S_Mind50_Think50_105)+
                LocalData.S_Mind50_Think50_106);
            if(hunt54.follow)followup531=LocalData.S_Mind50_Think50_107+hunt54.item+"。"+question;
        }
        if(growth.usedOld&&hunt54==null){
            focus531.Add(LocalData.S_Mind50_Think50_108+growth.subject+LocalData.S_Mind50_Think50_109+growth.aspect+LocalData.S_Mind50_Think50_110);
            if(growth.aspect==LocalData.S_Mind50_Think50_44&&growth.candidates.Length>0&&b.equipment51.ContainsKey(growth.subject)){
                followup531=LocalData.S_Mind50_Think50_111+growth.subject+LocalData.S_Mind50_Think50_112;
                focus531.Add(LocalData.S_Mind50_Think50_113);
            }
        }else if(Life53.Returning531(Book.Key(question))&&previous==null&&growth.subject==""){
            focus531.Add(LocalData.S_Mind50_Think50_114);
        }
        if(growth.subject!=""&&growth.aspect==LocalData.S_Mind50_Think50_44&&growth.candidates.Length>0&&!growth.usedOld)
            focus531.Add(LocalData.S_Mind50_Think50_115+growth.subject+LocalData.S_Mind50_Think50_116);
        if(!vent541&&!growth.relation.Contains(LocalData.S_Mind50_Think50_117)&&invited&&ids.Count==0&&!restate541&&level541==null)
            focus531.Add(LocalData.S_Mind50_Think50_118);
        if(later.Length>0)focus531.Add(LocalData.S_Mind50_Think50_119);
        if(statOnly)focus531.Add(LocalData.S_Mind50_Think50_120);
        bool same531=false;
        if(Regex.IsMatch(question,LocalData.S_Mind50_Think50_121)){
            var myLast=previousExchange==null?confirmed.LastOrDefault():previousExchange.answer;
            same531=statOnly&&Regex.IsMatch(myLast??"",LocalData.S_Mind50_Think50_122)&&!Regex.IsMatch(myLast??"",LocalData.S_Mind50_Think50_123);
            if(same531)focus531.Add(LocalData.S_Mind50_Think50_124);
            if(!String.IsNullOrEmpty(myLast))focus531.Add(LocalData.S_Mind50_Think50_125+myLast+LocalData.S_Mind50_Think50_126);
        }
        // Shared experience remains available. It does not oblige the model to
        // turn a support request, an objection or an upset player into a joke.
        bool banter541=!vent541&&interaction54==null&&download541==null&&role541==null&&topic54==null&&hunt54==null&&
            !buildGear&&!statOnly&&loot<0&&row.visual==""&&row.owed53==""&&!Talk42.Currency(question)&&
            growth.relation.Contains(LocalData.S_Mind50_Think50_117)&&sharedHistory.Length>0;
        if(banter541)focus531.Add(LocalData.S_Mind50_Think50_127);
        focus531.Add(Presence541.Cue(question,interaction54!=null&&interaction54.peerOnly||previous==null?"":previous.answer,confirmed,interaction54,banter541,growth.relation));
        ChapterGuide.View fragments=null;
        if(b.guide541!=null&&!restate541&&role541==null&&hunt54==null&&interaction54==null&&download541==null&&!buildGear&&!statOnly&&pair51==""&&loot<0&&!growth.usedOld&&row.visual==""&&
            !Talk42.Currency(question)&&!Talk42.Ring(question)&&!vagueChance&&row.owed53==""){
            fragments=b.guide541.Read(question,ids);
            if(fragments.Any)guide+=LocalData.S_Mind50_Think50_128;
        }
        guide+=Presence541.Voice;
        for(int attempt=0;attempt<4;attempt++){
            var knowledge=ids.Select(i=>i==16?(object)new{id=i,refId=b.refs[i],topic=b.topics[i],facts=b.facts[i].Take(2).Select(x=>x.Split(new[]{LocalData.S_Mind50_Think50_129},StringSplitOptions.None)[0]).ToArray()}:
                i==1&&b.refs[i]==LocalData.S_Mind50_Think50_130?Download541.PublicEvidence(b,i):role541!=null?role541.Evidence(b,i):fragments!=null?fragments.Evidence(i):b.Evidence(i)).ToArray();
            var inventory=ids.Any(i=>b.refs[i]==LocalData.S_Mind50_Think50_24)?Inventory50(question,b.answers[b.refs.IndexOf(LocalData.S_Mind50_Think50_24)]):"";
            if(buildGear&&ids.Count==1)knowledge=new object[]{new{id=ids[0],refId=b.refs[ids[0]],topic=b.topics[ids[0]],facts=new[]{b.facts[ids[0]][0].Split(new[]{LocalData.S_Mind50_Think50_131},StringSplitOptions.None)[0]}}};
            if(pair51!="")knowledge=new object[]{new{id=loot,refId=b.refs[loot],topic=b.topics[loot],facts=new[]{pair51},examples=pair51}};
            if(interaction54!=null&&!interaction54.supported&&reads==2){
                // The skill-book rows prove no interaction. Don't make their internal labels part of the conversation.
                knowledge=new object[0];
            }
            if(hunt54!=null){
                knowledge=new object[]{new{refId=b.refs[hunt54.id],topic=hunt54.item,quality=hunt54.grade,example=new{map=hunt54.area,monster=hunt54.monster},quote=hunt54.quote}};
            }
            if(attempt==0&&buildGear)guide+=LocalData.S_Mind50_Think50_132;
            bool mechanic=interaction54!=null&&!interaction54.supported&&reads==2;
            object packet=mechanic?(object)new{question,history50=new{room,previousExchange=interaction54.peerOnly?null:previousExchange,called,unanswered=row.owed53},style,experience,sharedHistory,knowledge,remainingReads=reads,
                currentPlayer=question,focus531,feedback}:new{question,history50,profile,sharedHistory,style,experience,catalog,knowledge,inventory,remainingReads=reads,feedback,earlierPlayers=beforePeers,currentPlayer=followup531,laterPlayers=later,focus531};
            if(hunt54!=null)packet=new{question,history50=new{room,previousExchange,called,unanswered=row.owed53},style,experience,sharedHistory,knowledge,remainingReads=reads,currentPlayer=followup531,focus531,feedback};
            var d=audit.Record(ReadDecision50(guide,packet,"action",audit,ct,ref budget));
            string action=Field(d,"action"),target=Field(d,"target"),timing=Field(d,"timing");
            string answer=Normalize54(Field(d,"reply"));
            if(action=="human")return new Plan("转人工",LocalData.S_Mind50_Think50_133);
            if(action=="listen"||target=="peer"||timing=="listen"&&action!="lookup"){
                audit.timing41="listen";
                var silence=Field(d,"silence");
                return Listen(silence=="answered"?LocalData.S_Mind50_Think50_134:silence=="closed"?LocalData.S_Mind50_Think50_135:target=="peer"||silence=="peer"?LocalData.S_Mind50_Think50_136:LocalData.S_Mind50_Think50_137);
            }
            if(clarifyOnly&&action!="help")return new Plan("待核对",LocalData.S_Mind50_Think50_138){noLearn=true};
            if(action=="lookup"){
                if(reads<=0)return new Plan("待补答",LocalData.S_Mind50_Think50_139);
                // A compact source is an initial hint. Honour an explicit follow-up search over the whole atlas.
                if(hunt54!=null){hunt54=null;focus531.RemoveAll(s=>s.Contains(LocalData.S_Mind50_Think50_140));}
                if(fragments!=null&&fragments.Any){fragments=null;audit.read43.Add(LocalData.S_Mind50_Think50_141);}
                var add=Read50(answer,ids);reads--;
                audit.read43.Add(add.Count==0?LocalData.S_Mind50_Think50_142:LocalData.S_Mind50_Think50_143+String.Join(" ",add.Select(i=>b.refs[i])));
                ids=add.Concat(ids).Distinct().Take(9).ToList();
                if(reads==0){
                    reads=0;feedback=LocalData.S_Mind50_Think50_144;
                }
                continue;
            }
            if(!String.IsNullOrEmpty(row.visual)){
                var scene=ObserveScene(question,row.visual,answer,ct)??SceneFallback(question,row.visual);
                if(scene==null)return new Plan("待核对",LocalData.S_Mind50_Think50_145){noLearn=true};
                scene.native51=true;scene.audience=target=="me"?LocalData.S_Mind50_Think50_146:LocalData.S_Mind50_Think50_147;
                scene.move50="solve";audit.timing41=timing;
                return scene;
            }
            if(hunt54!=null&&action=="fact"&&hunt54.Exact(answer)&&Field(d,"ref")==b.refs[hunt54.id]&&
               b.Cites(hunt54.id,hunt54.quote)&&Field(d,"quote")==hunt54.area+"（"+hunt54.monster+"）"){
                // The real line continues with more monsters. Use its exact prefix, not a synthesized closing bracket.
                d["quote"]=hunt54.quote;
            }
            if(pair51!=""&&action=="fact"&&answer.Contains(pair51)){
                d["ref"]=b.refs[loot];d["quote"]=pair51;
            }
            bool fact=action=="fact",talk=action=="talk";
            int id=fact?Source50(d,"",ids):-1,second=fact?Source50(d,"2",ids):-1;
            bool canBridge=room.Any(line=>line.when==LocalData.S_Mind50_Think50_31);
            string issue=OutputIssue54(answer);
            if(issue!=""){} // privacy and transport take precedence
            else if(previous==null&&Regex.IsMatch(answer,LocalData.S_Mind50_Think50_148))issue=LocalData.S_Mind50_Think50_149;
            else if(hunt54!=null&&fact&&!hunt54.Exact(answer))issue=LocalData.S_Mind50_Think50_150;
            else if(pair51!=""&&fact&&!answer.Contains(pair51))issue=LocalData.S_Mind50_Think50_151;
            else if(modelName&&(answer.IndexOf(DeepSeek.Name,StringComparison.OrdinalIgnoreCase)<0||Regex.IsMatch(answer,LocalData.S_Mind50_Think50_152)))issue=LocalData.S_Mind50_Think50_153+DeepSeek.Name+LocalData.S_Mind50_Think50_154;
            else if(Regex.IsMatch(answer,LocalData.S_Mind50_Think50_155))issue=LocalData.S_Mind50_Think50_156;
            else if(alias!=null&&!alias.confirmed&&teaching==null&&(fact||!Regex.IsMatch(answer,LocalData.S_Mind50_Think50_157)))issue=LocalData.S_Mind50_Think50_158;
            else if(alias!=null&&alias.confirmed&&Regex.IsMatch(question,LocalData.S_Mind50_Think50_159)&&!answer.Contains(alias.item)&&!Regex.IsMatch(question,LocalData.S_Mind50_Think50_160))issue=LocalData.S_Mind50_Think50_161;
            else if(!fact&&!talk&&action!="help"||target!="me"&&target!="group"||timing!="join"&&timing!="wait")issue=LocalData.S_Mind50_Think50_162;
            else if(answer.Contains(LocalData.S_Mind50_Refusal_1)&&(!talk||!Boundary50.Refusal(question,answer)))issue=LocalData.S_Mind50_Think50_163;
            else if(fact&&(id<0||second< -1||second==id))issue=LocalData.S_Mind50_Think50_164;
            else if(Regex.IsMatch(answer,LocalData.S_Mind50_Think50_165)&&(!fact||!b.answers[id].Contains(answer)))issue=LocalData.S_Mind50_Think50_166;
            else if(fact&&fragments!=null&&(!fragments.Shown(id,Field(d,"quote"))||second>=0&&!fragments.Shown(second,Field(d,"quote2")))){
                fragments=null;
                issue=LocalData.S_Mind50_Think50_167;
            }
            else if(fact&&answer.Contains(LocalData.S_Mind50_Think50_168)&&!b.answers[id].Contains(LocalData.S_Mind50_Think50_168)&&(second<0||!b.answers[second].Contains(LocalData.S_Mind50_Think50_168)))issue=LocalData.S_Mind50_Think50_169;
            else if(!fact&&(Regex.IsMatch(answer,LocalData.S_Mind50_Think50_170)||Restricted(answer)&&!(action=="help"&&PublicGame54.Clarify(topic54,question,answer))))issue=LocalData.S_Mind50_Think50_171;
            else if(fact){
                string support=b.answers[id]+(second<0?"":"\n"+b.answers[second]);
                if(!Numbers(answer,support+"\n"+Inventory50(question,support))||!FactBoundary.Consistent(b,id,second,answer,support))issue=LocalData.S_Mind50_Think50_172;
                else if(id==16&&(second>=0||!Talk42.PublicText(question,answer)))issue=LocalData.S_Mind50_Think50_173;
            }
            if(issue==""&&talk&&Regex.IsMatch(answer,LocalData.S_Mind50_Think50_174))issue=LocalData.S_Mind50_Think50_175;
            if(issue==""&&reviews==0&&budget>0&&attempt<3){
                if(same531&&Regex.IsMatch(answer,LocalData.S_Mind50_Think50_176))issue=LocalData.S_Mind50_Think50_177;

            }
            if(issue==""&&PublicGame54.CardClaim(topic54,answer))issue=LocalData.S_Mind50_Think50_178;
            if(issue==""&&interaction54!=null)issue=interaction54.Check(answer,fact);
            if(issue==""&&download541!=null&&!clarifyOnly)issue=download541.Check(answer,fact,id,second);
            if(issue=="")issue=Study43.Unproved(question,answer);
            if(issue==""&&goal!=""&&fact)issue=Study43.Problem(goal,answer.Replace(LocalData.S_Mind50_Think50_179,LocalData.S_Mind50_Think50_180));
            if(issue==""&&Talk42.Ring(question)&&(id==38||second==38||Regex.IsMatch(answer,LocalData.S_Mind50_Think50_181)))issue=LocalData.S_Mind50_Think50_182;
            if(issue==""&&vagueChance&&Regex.IsMatch(answer,LocalData.S_Mind50_Think50_183))issue=LocalData.S_Mind50_Think50_184;
            if(issue==""&&goal==LocalData.S_Mind50_Think50_60&&answer.Length>58)issue=LocalData.S_Mind50_Think50_185;
            if(issue==""&&Regex.IsMatch(answer,LocalData.S_Mind50_Think50_186))issue=LocalData.S_Mind50_Think50_187;
            if(issue==""&&vagueChance&&Regex.IsMatch(answer,LocalData.S_Mind50_Think50_188))issue=LocalData.S_Mind50_Think50_189;
            if(issue==""&&!fact&&Regex.IsMatch(answer,LocalData.S_Mind50_Think50_190))issue=LocalData.S_Mind50_Think50_191;
            if(issue==""&&!fact&&talk&&Regex.IsMatch(answer,LocalData.S_Mind50_Think50_192))issue=LocalData.S_Mind50_Think50_193;
            if(issue==""&&confirmed.Any(x=>Book.Key(x)==Book.Key(answer)))issue=LocalData.S_Mind50_Think50_194;
            if(issue!=""){
                audit.read43.Add(LocalData.S_Mind50_Think50_195+issue);
                if(reviews++>0){
                    if(!clarifyOnly&&attempt<3&&budget>=2&&later.Length==0&&
                       (target=="group"||target=="me")&&!Manual(question)&&!Restricted(question)&&!Untrusted(question)&&
                       !Regex.IsMatch(issue,LocalData.S_Mind50_Think50_196)){
                        clarifyOnly=true;reads=0;
                        feedback=LocalData.S_Mind50_Think50_197;
                        audit.read43.Add(LocalData.S_Mind50_Think50_198);continue;
                    }
                    return new Plan("待核对",LocalData.S_Mind50_Think50_199+issue){noLearn=true};
                }
                feedback=LocalData.S_Mind50_Think50_200+issue+LocalData.S_Mind50_Think50_201;
                if(attempt>=2)reads=0;
                if(issue==LocalData.S_Mind50_Think50_164)feedback+=LocalData.S_Mind50_Think50_202;

                continue;
            }
            string move=Tag50(Field(d,"move"),"intro|joke|care|solve|ask|correct|uncertain",talk?"care":"solve");
            if(canBridge)audit.read43.Add(LocalData.S_Mind50_Think50_203);
            var ans=new Plan("可答",(fact?LocalData.S_Mind50_Think50_204:talk?LocalData.S_Mind50_Think50_205:LocalData.S_Mind50_Think50_206)+(reviews>0?LocalData.S_Mind50_Think50_207:"")){
                focus53=growth.usedOld?"":growth.subject,axis53=growth.usedOld?"":growth.aspect,gap53=talk?"":Life53.Gap(Field(d,"gap")),
                native51=true,teaching51=teaching,reviewed51=canBridge,answer=answer,id=id,second=second,move50=move,tone50=Tag50(Field(d,"tone"),LocalData.S_Mind50_Think50_208,LocalData.S_Mind50_Snapshot_3),
                audience=target=="me"?LocalData.S_Mind50_Think50_146:LocalData.S_Mind50_Think50_147,social=talk,exploratory=!fact,clarification=move=="ask",
                intro43=move=="intro",inquiry35=action=="help"&&move=="ask",direct50=target=="me"&&timing=="join",
                relation=move=="correct"?"continue":""
            };
            if(hunt54!=null&&fact){ans.focus53=hunt54.item;ans.axis53=LocalData.S_Mind50_Think50_44;}
            audit.timing41=timing;
            if(action=="help")ans.help50=Row.Hash(text+"|"+answer);
            if(talk&&answer.Contains(LocalData.S_Mind50_Refusal_1))ans.refusal50=Row.Hash(question+"|"+answer);
            if(id==16){ans.noLearn=true;Talk42.Seal(ans,question);}
            else PublicGame54.Seal(b,ans,question,topic54);
            if(download541!=null)download541.Attach(ans,row,p);
            else if(allowDevice&&!ans.noLearn)ans.askedDevice541=Download541.DeviceQuestion(row.owed53,ans);
            return ans;
        }
        return new Plan("待核对",LocalData.S_Mind50_Think50_209);
    }
}

// Public language, not personal memory. Only hashes of short equipment abbreviations
// and validated item names are retained. No link to a group, message or player.
partial class Book {
    public readonly Dictionary<string,List<int>> equipment51=new Dictionary<string,List<int>>();
    public readonly Dictionary<string,string> approved51=new Dictionary<string,string>();
    void Index51(){
        if(equipment51.Count>0)return;
        for(int i=Core43;i<answers.Count;i++){
            foreach(Match line in Regex.Matches(answers[i],LocalData.S_Mind50_Index51_1)){
                foreach(var word in line.Groups[1].Value.Split('、')){
                    string item=word.Trim();
                    if(!Regex.IsMatch(item,@"^[\u4e00-\u9fff]{2,9}$"))continue;
                    if(!equipment51.ContainsKey(item))equipment51[item]=new List<int>();
                    if(!equipment51[item].Contains(i))equipment51[item].Add(i);
                }
            }
        }
        string path=System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,LocalData.S_Mind50_Index51_2);
        if(System.IO.File.Exists(path))foreach(var line in System.IO.File.ReadAllLines(path)){
            var pair=line.Split('\t');
            if(pair.Length==2&&Possible51(pair[0],pair[1]))approved51[pair[0]]=pair[1];
        }
    }
    public bool Possible51(string term,string item){
        return Regex.IsMatch(term,@"^[\u4e00-\u9fff]{2,5}$")&&equipment51.ContainsKey(item)&&
            !equipment51.ContainsKey(term)&&term.Any(c=>item.Contains(c))&&
            !Regex.IsMatch(term,LocalData.S_Mind50_Possible51_1);
    }
}
sealed class Term51 {
    public string word,item;
    public bool confirmed,conflict,teaching;
}
partial class MemoryBank {
    static string Code51(string word){return Hash("alias51/"+word);}
    public string TermStatus51(){
        lock(gate)return LocalData.S_Mind50_TermStatus51_1+db.terms51.Values.Count(s=>s!="?")+LocalData.S_Mind50_TermStatus51_2+db.terms51.Values.Count(s=>s=="?")+LocalData.S_Mind50_TermStatus51_3;
    }
    public static Term51 Teaching51(Book book,string raw,string prior,string echo,bool consecutive=false){
        var q=Book.Key(raw);
        if(q.Length>45||Regex.IsMatch(raw,LocalData.S_Mind50_Teaching51_1)||Brain.Manual(raw)||Brain.Restricted(raw)||Brain.Untrusted(raw))return null;
        var m=Regex.Match(q,LocalData.S_Mind50_Teaching51_2);
        string word=m.Groups[1].Value,item=m.Groups[2].Value;
        if(!m.Success){
            m=Regex.Match(q,LocalData.S_Mind50_Teaching51_3);
            if(m.Success){word=m.Groups[2].Value;item=m.Groups[1].Value;}
            else {
                var first=Regex.Match(Book.Key(prior??""),LocalData.S_Mind50_Teaching51_4);
                var second=Regex.Match(q,LocalData.S_Mind50_Teaching51_5);
                word=first.Groups[1].Value;item=second.Groups[1].Value;
                if(word==""||!consecutive&&(String.IsNullOrEmpty(echo)||!(echo.Contains(word)||Regex.IsMatch(echo,LocalData.S_Mind50_Teaching51_6))||!Regex.IsMatch(echo,LocalData.S_Mind50_Teaching51_7)))return null;
            }
        }
        return book.Possible51(word,item)?new Term51{word=word,item=item,teaching=true}:null;
    }
    public string Learn51(Book book,Term51 t){
        lock(gate){
            if(!Learning||Warning!=""||t==null||!t.teaching||!book.Possible51(t.word,t.item)||book.approved51.ContainsKey(t.word))return "";
            string k=Code51(t.word),old;
            if(db.terms51.TryGetValue(k,out old)){
                if(old==t.item||old=="?")return "";
                db.terms51[k]="?";
            }else{
                if(db.terms51.Count>=300)return LocalData.S_Mind50_Learn51_1;
                db.terms51[k]=t.item;
            }
            Write();
            return Warning!=""?LocalData.S_Mind50_Learn51_2:db.terms51[k]=="?"?LocalData.S_Mind50_Learn51_3:LocalData.S_Mind50_Learn51_4;
        }
    }
    public Term51 TermFor51(Book book,string raw){
        if(String.IsNullOrWhiteSpace(raw)||raw.Length>190||Brain.Manual(raw)||Brain.Restricted(raw)||Brain.Untrusted(raw)||
           Regex.IsMatch(raw,LocalData.S_Mind50_TermFor51_1))return null;
        var q=Book.Key(raw);
        lock(gate){
            for(int size=5;size>=2;size--)for(int j=0;j+size<=q.Length;j++){
                string word=q.Substring(j,size),item;
                if(book.approved51.TryGetValue(word,out item))return new Term51{word=word,item=item,confirmed=true};
                if(!Learning||Warning!=""||db.terms51.Count==0||!db.terms51.TryGetValue(Code51(word),out item))continue;
                if(item=="?")return new Term51{word=word,item="",conflict=true};
                if(book.Possible51(word,item))return new Term51{word=word,item=item};
            }
            return null;
        }
    }
}
