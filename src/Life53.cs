using System;
using System.Linq;
using System.Threading;
using System.Collections.Generic;
using System.Text.RegularExpressions;

// One aggregate for a particular player, subject and question dimension. No free text.
sealed class Chapter53 {
    public string group,person,subject,aspect,stamp,lastMove="",response="",refs="",digest="",version="";
    public long first,last,reacted,studied,opened,goodDay,badDay,previousGood,previousBad;
    public int count,days,corrections,stuck,flat,warm,solved;
    public bool pending;
    public Chapter53 Copy(){return (Chapter53)MemberwiseClone();}
}
sealed class Recall53 {
    public string subject="",aspect="",relation="",mood="",strategy="",question="",reason="";
    public int[] candidates=new int[0];
    public bool usedOld,calm;
    public string habit="";
    public string Hints(){
        return String.Join(" ",new[]{relation,mood,strategy,question,habit}.Where(x=>x!=""));
    }
}
static class Life53 {
    public const string Guidance=LocalData.S_Life53_Guidance_1;
    static readonly string[] facets={LocalData.S_Life53_facets_1,LocalData.S_Life53_facets_2,LocalData.S_Life53_facets_3,LocalData.S_Life53_facets_4,LocalData.S_Life53_facets_5,LocalData.S_Life53_facets_6,"步骤","取舍",LocalData.S_Life53_facets_7};
    public static bool Facet(string s){return facets.Contains(s);}
    public static string Gap(string tag){
        return Facet(tag)&&tag!=LocalData.S_Life53_facets_7?tag:"";
    }
    public static string Aspect(string q){
        if(Regex.IsMatch(q,LocalData.S_Life53_Aspect_1))return LocalData.S_Life53_facets_6;
        if(Regex.IsMatch(q,LocalData.S_Life53_Aspect_2))return LocalData.S_Life53_facets_3;
        if(Regex.IsMatch(q,LocalData.S_Life53_Aspect_3))return LocalData.S_Life53_facets_1;
        if(Regex.IsMatch(q,LocalData.S_Life53_Aspect_4))return LocalData.S_Life53_facets_2;
        if(Regex.IsMatch(q,LocalData.S_Life53_Aspect_5))return LocalData.S_Life53_facets_5;
        if(Regex.IsMatch(q,LocalData.S_Life53_Aspect_6))return "取舍";
        if(Regex.IsMatch(q,LocalData.S_Life53_Aspect_7))return "步骤";
        return LocalData.S_Life53_facets_4;
    }
    public static bool AsksBack(string q){
        return Regex.IsMatch(q,LocalData.S_Life53_AsksBack_1);
    }
    public static bool Returning531(string q){
        // Resolve conversational particles separately from the subject. Never strip ownership/negation.
        if(IsOther531(q)||q.Length>42)return false;
        string s=Regex.Replace(q,LocalData.S_Life53_Returning531_1,"");
        if(Regex.IsMatch(s,LocalData.S_Life53_Returning531_2))return true;
        var head=Regex.Match(s,LocalData.S_Life53_Returning531_3);
        return head.Success&&Regex.IsMatch(s.Substring(head.Length),LocalData.S_Life53_Returning531_4);
    }
    static bool IsOther531(string s){return Regex.IsMatch(s,LocalData.S_Life53_IsOther531_1);}
    public static bool Follows(string q){
        return AsksBack(q)||Regex.IsMatch(q,LocalData.S_Life53_Follows_1);
    }
    public static bool Valid(Chapter53 c){
        return c!=null&&new[]{c.group,c.person,c.stamp}.All(s=>s!=null&&Regex.IsMatch(s,"^[A-F0-9]{20}$"))
            &&c.subject!=null&&Regex.IsMatch(c.subject,LocalData.S_Life53_Valid_1)&&Facet(c.aspect)
            &&c.count>=c.days&&c.days>0&&c.first>0&&c.last>=c.first&&c.last<DateTime.MaxValue.AddDays(-1).Ticks
            &&new[]{c.reacted,c.opened,c.studied,c.badDay,c.goodDay,c.previousGood,c.previousBad}.All(t=>t>=0&&t<DateTime.MaxValue.AddDays(-1).Ticks)
            &&new[]{"","解决",LocalData.S_Life53_Valid_2,LocalData.S_Life53_Valid_3,LocalData.S_Life53_Valid_4,LocalData.S_Life53_Valid_5,LocalData.S_Life53_Valid_6,LocalData.S_Life53_Valid_7}.Contains(c.response)
            &&new[]{"intro","joke","care","solve","ask","correct","uncertain"}.Contains(c.lastMove)
            &&c.refs!=null&&Regex.IsMatch(c.refs,@"^([KM]\d{3,5}(,[KM]\d{3,5})?)?$")&&c.digest!=null;
    }
    // Only a clear reaction to a verified, adjacent response. Silence is not feedback.
    public static string Reaction(string text,string move){
        string q=Book.Key(text);
        q=Regex.Replace(q,LocalData.S_Life53_Reaction_1,"");
        if(Regex.IsMatch(text,LocalData.S_Life53_Reaction_2))return "";
        if(Regex.IsMatch(q,LocalData.S_Life53_Reaction_3))return LocalData.S_Life53_Valid_4;
        if(Regex.IsMatch(q,LocalData.S_Life53_Reaction_4))return LocalData.S_Life53_Valid_2;
        if(Regex.IsMatch(q,LocalData.S_Life53_Reaction_5))return LocalData.S_Life53_Valid_3;
        if(Regex.IsMatch(q,LocalData.S_Life53_Reaction_6))return LocalData.S_Life53_Valid_7;
        if(move=="joke"){
            if(Regex.IsMatch(q,LocalData.S_Life53_Reaction_7))return LocalData.S_Life53_Valid_5;
            if(Regex.IsMatch(q,LocalData.S_Life53_Reaction_8))return LocalData.S_Life53_Valid_6;
        }
        if(move!="joke"&&move!="intro"&&Rhythm.Solved(q))return "解决";
        return "";
    }
}
// A real echo must also be observed in order by the same capture stream.
sealed class ReplyLink53 {
    string who="",key="";
    DateTime sent;
    bool observed;
    public void Clear(){who=key="";observed=false;}
    public void Sent(string person,Row echo,DateTime now){
        Clear();if(echo==null||echo.role!="本人"||echo.key==""||person=="")return;
        who=person;key=echo.key;sent=now;
    }
    public bool Next(Row r,string person,DateTime now){
        if(who==""||now<sent||now-sent>TimeSpan.FromSeconds(120)){Clear();return false;}
        if(!observed&&r.role=="本人"&&r.key==key){observed=true;return false;}
        bool yes=observed&&who==person&&r.Plain&&r.listed&&!r.isolated&&r.role=="玩家";
        Clear();return yes;
    }
}
partial class MemoryBank {
    internal static string Focus53(Book book,string s){
        if(String.IsNullOrWhiteSpace(s))return "";
        string q=Book.Key(s);
        if(Is(q,LocalData.S_Life53_Focus53_1))return LocalData.S_Life53_Focus53_2;
        if(Is(q,LocalData.S_Life53_Focus53_3))return LocalData.S_Life53_Focus53_4;
        if(Is(q,LocalData.S_Life53_Focus53_5))return LocalData.S_Life53_Focus53_5;
        if(Is(q,LocalData.S_Life53_Focus53_6))return LocalData.S_Life53_Focus53_6;
        if(Is(q,LocalData.S_Life53_Focus53_7))return LocalData.S_Life53_Focus53_8;
        if(Is(q,LocalData.S_Life53_Focus53_9))return LocalData.S_Life53_Focus53_10;
        if(book!=null){
            string found=book.Named53(q);
            if(found!="")return found;
        }
        return Subject41(q);
    }
    static bool Researchable53(string s){
        return !String.IsNullOrEmpty(s)&&!Toy41(s)&&!new[]{LocalData.S_Life53_Researchable53_1,LocalData.S_Life53_Researchable53_2,LocalData.S_Life53_Researchable53_3,LocalData.S_Life53_Researchable53_4,LocalData.S_Life53_Researchable53_5}.Contains(s);
    }
    static string Aspect53(string subject,string q){return Researchable53(subject)?Life53.Aspect(q):LocalData.S_Life53_facets_7;}
    bool Active53{get{return Enabled&&Learning&&Warning=="";}}
    // Called under the same lock and saved in the same atomic write as the confirmed diary.
    void Commit53(string g,string p,string receipt,string q,string fallback,Plan a,DateTime now){
        if(!a.native51||a.operator35||a.teaching51!=null||a.refusal50!="")return;
        string subject=a.focus53!=""?a.focus53:fallback;
        string aspect=Aspect53(subject,q);
        string gap=Life53.Gap(a.gap53);
        if(gap!=""&&Researchable53(subject))aspect=gap;
        else if(a.axis53!=""&&Life53.Facet(a.axis53))aspect=a.axis53;
        var c=db.chapters53.FirstOrDefault(z=>z.group==g&&z.person==p&&z.subject==subject&&z.aspect==aspect);
        if(c==null){
            c=new Chapter53{group=g,person=p,subject=subject,aspect=aspect,first=now.Ticks};
            db.chapters53.Add(c);
        }
        if(c.last==0||Day(new DateTime(c.last))!=Day(now))c.days++;
        c.count++;c.last=now.Ticks;c.stamp=receipt;
        c.lastMove=new[]{"intro","joke","care","solve","ask","correct","uncertain"}.Contains(a.move50)?a.move50:"solve";
        if(!Researchable53(subject))return;
        if(c.lastMove=="uncertain"||gap!=""||a.unresolved){
            c.pending=true;c.opened=now.Ticks;
        }else if(a.id>=0&&c.lastMove!="ask"){
            c.pending=false;
        }
    }
    public bool React53(string room,Row r,DateTime now){
        if(r==null||!r.listed||r.isolated||!r.Plain||r.visual!=""||r.picture!=null||r.Binding(room)==""||r.text.Length>90||
           Brain.Manual(r.text)||Brain.Sensitive(r.text)||Brain.Untrusted(Regex.Replace(r.text,LocalData.S_Life53_React53_1,""))||Brain.Restricted(r.text))return false;
        string g=Hash(room),p=Hash(room+"|"+r.Binding(room));
        lock(gate){
            if(!Active53)return false;
            var c=db.chapters53.Where(z=>z.group==g&&z.person==p).OrderByDescending(z=>z.last).FirstOrDefault();
            if(c==null||now.Ticks<=c.last||c.reacted>=c.last||now.Ticks-c.last>TimeSpan.FromMinutes(2).Ticks)return false;
            string signal=Life53.Reaction(r.text,c.lastMove);
            if(signal=="")return false;
            c.response=signal;c.reacted=now.Ticks;
            switch(signal){
                case "解决":c.solved++;c.pending=false;break;
                case LocalData.S_Life53_Valid_6:if(c.goodDay!=Day(now)){c.warm++;c.previousGood=c.goodDay;c.goodDay=Day(now);}break;
                case LocalData.S_Life53_Valid_5:case LocalData.S_Life53_Valid_7:if(c.badDay!=Day(now)){c.flat++;c.previousBad=c.badDay;c.badDay=Day(now);}break;
                case LocalData.S_Life53_Valid_4:c.corrections++;break;
                default:c.stuck++;break;
            }
            if((signal==LocalData.S_Life53_Valid_3||signal==LocalData.S_Life53_Valid_2||signal==LocalData.S_Life53_Valid_4)&&Researchable53(c.subject)){
                c.pending=true;c.opened=now.Ticks;
            }
            Write();return Warning=="";
        }
    }

    static string Digest53(Book b,int[] ids){return Hash(String.Join("|",ids.Select(i=>Source(b,i))));}
    static int[] Checked53(Book b,Chapter53 c){
        if(c.refs==""||b==null||!b.baseline||c.version!=b.indexVersion53)return new int[0];
        int[] ids=c.refs.Split(',').Select(x=>b.refs.IndexOf(x)).ToArray();
        if(ids.Any(i=>!b.Usable43(i)||i==16)||Digest53(b,ids)!=c.digest)return new int[0];
        return ids;
    }
    static string Key53(string s){
        switch(s){
            case LocalData.S_Life53_Key53_1:return LocalData.S_Life53_Key53_2;
            case LocalData.S_Life53_Key53_3:return LocalData.S_Life53_Key53_4;
            case LocalData.S_Life53_Focus53_10:return LocalData.S_Life53_Key53_5;
            case LocalData.S_Life53_Key53_6:return LocalData.S_Life53_Key53_7;
            case LocalData.S_Life53_Key53_8:return LocalData.S_Life53_Key53_9;
            case LocalData.S_Life53_Key53_10:return LocalData.S_Life53_Key53_11;
            case LocalData.S_Life53_Key53_12:return LocalData.S_Life53_Key53_13;
            case LocalData.S_Life53_Key53_14:return LocalData.S_Life53_Key53_15;
            default:return s;
        }
    }
    // Search the local current book, never the player's proposed answer. No network or sending.
    public bool Study53(string room,Book b,DateTime now){
        if(b==null||!b.baseline||b.atlas==null)return false;
        Chapter53 original,job;
        string g=Hash(room);
        lock(gate){
            if(!Active53)return false;
            original=db.chapters53.Where(c=>c.group==g&&c.pending&&c.last<=now.Ticks&&
                (c.studied==0||Day(new DateTime(c.studied))<Day(now))&&
                (c.studied<c.opened||c.version!=b.indexVersion53||c.refs!=""&&Checked53(b,c).Length==0))
                .OrderBy(c=>c.studied).ThenBy(c=>c.opened).FirstOrDefault();
            if(original==null)return false;
            job=original.Copy();
        }
        string key=Key53(job.subject);
        var searcher=new Brain(b,null,CancellationToken.None);
        var ids=searcher.Find50(key+" "+job.aspect).Concat(searcher.Find50(key));
        if(b.terms53.ContainsKey(key))ids=b.terms53[key].OrderByDescending(i=>b.sections[i].StartsWith(job.aspect==LocalData.S_Life53_facets_1?"23 ":job.aspect==LocalData.S_Life53_facets_3?"19 ":job.aspect==LocalData.S_Life53_facets_2?"14 ":"00 ")).Concat(ids);
        if(b.equipment51.ContainsKey(key)&&job.aspect==LocalData.S_Life53_facets_1){
            // Pair the item entry with a monster entry instead of attaching two similar loot lists.
            var item=ids.Where(i=>b.sections[i].StartsWith("23 ")&&b.answers[i].StartsWith("【"+key+"】")).Take(1).ToArray();
            ids=item.Concat(b.equipment51[key]).Concat(ids);
        }
        var hits=ids.Distinct().Where(i=>b.Usable43(i)&&i!=16&&Regex.IsMatch(b.refs[i],"^[KM][0-9]{3,5}$")&&
            Book.Key(b.answers[i]).Contains(Book.Key(key))).OrderByDescending(i=>b.answers[i].Contains(job.aspect)).Take(2).ToArray();
        lock(gate){
            if(!Active53||!original.pending||original.last!=job.last||original.reacted!=job.reacted||original.studied!=job.studied)return false;
            original.studied=now.Ticks;original.refs=String.Join(",",hits.Select(i=>b.refs[i]));
            original.version=b.indexVersion53;original.digest=Digest53(b,hits);Write();return Warning=="";
        }
    }
    public Recall53 RecallGrowth53(Book b,string room,Row row,DateTime now,bool allowOld=true){
        var x=new Recall53();
        string q=Target41(room,row);
        if(q==""||row.request51)return x;
        string g=Hash(room),who=Hash(room+"|"+row.Binding(room));
        x.subject=Focus53(b,q);
        x.aspect=Aspect53(x.subject,q);
        lock(gate){
            if(!Active53)return new Recall53();
            var mine=db.chapters53.Where(c=>c.group==g&&c.person==who&&c.last<=now.Ticks&&c.reacted<=now.Ticks)
                .OrderByDescending(c=>c.last).ToList();
            var all=db.life.Where(c=>c.group==g&&c.person==who&&c.latest<=now.Ticks).ToList();
            bool joking=Toy41(x.subject)||Is(q,LocalData.S_Life53_RecallGrowth53_1);
            x.habit=Signature53(g,now,joking);
            if(all.Count==0)return x;
            int days=all.Select(c=>Day(new DateTime(c.latest))).Distinct().Count();
            bool back=Life53.AsksBack(q);
            bool upset=Hurt41(q)||Is(q,LocalData.S_Life53_RecallGrowth53_2);
            bool social=joking;
            var last=mine.OrderByDescending(c=>c.reacted).FirstOrDefault(c=>c.reacted>0);
            double age=last==null?Double.MaxValue:(now.Ticks-last.reacted)/(double)TimeSpan.TicksPerMinute;
            var recent=mine.Where(c=>now.Ticks-c.last<=TimeSpan.FromDays(60).Ticks).ToList();
            var warm=recent.Where(c=>c.goodDay>0&&now.Ticks-c.goodDay<TimeSpan.FromDays(60).Ticks).ToList();
            bool rapport=warm.Any(c=>c.previousGood>0&&now.Ticks-c.previousGood<TimeSpan.FromDays(60).Ticks)||warm.Select(c=>c.goodDay).Distinct().Count()>=2;
            bool repeatedFlat=recent.Any(c=>c.previousBad>0&&c.badDay>c.goodDay&&now.Ticks-c.previousBad<TimeSpan.FromDays(14).Ticks);
            bool cooldown=last!=null&&age<45&&(last.response==LocalData.S_Life53_Valid_5||last.response==LocalData.S_Life53_Valid_7);
            if(days>=2)x.relation=days>=5?LocalData.S_Life53_RecallGrowth53_3:LocalData.S_Life53_RecallGrowth53_4;
            if(upset||cooldown||repeatedFlat&&social){
                x.calm=true;x.habit="";x.mood=LocalData.S_Life53_RecallGrowth53_5;
            }else if(age<20&&(last.response==LocalData.S_Life53_Valid_4||last.response==LocalData.S_Life53_Valid_3||last.response==LocalData.S_Life53_Valid_2)){
                x.calm=true;x.habit="";x.mood=LocalData.S_Life53_RecallGrowth53_6;
            }else if(age<12&&last.response=="解决"&&social)x.mood=LocalData.S_Life53_RecallGrowth53_7;
            else if(social&&rapport&&days>=2){
                x.relation=LocalData.S_Life53_RecallGrowth53_8;
            }else if(social&&age<15&&last.response==LocalData.S_Life53_Valid_6)x.mood=LocalData.S_Life53_RecallGrowth53_9;
            if(social||!allowOld)return x;
            if(x.subject==""&&Life53.Follows(q)&&!Is(q,LocalData.S_Life53_RecallGrowth53_10)){
                var choices=mine.Where(c=>c.pending&&now.Ticks-c.last<TimeSpan.FromDays(back?30:1).Ticks&&
                    (back||now.Ticks-c.last<TimeSpan.FromMinutes(5).Ticks)).ToList();
                bool gear=Is(q,LocalData.S_Life53_RecallGrowth53_11);
                if(gear)choices=choices.Where(c=>b!=null&&b.equipment51.ContainsKey(c.subject)).ToList();
                if(choices.Count==1&&Life53.Returning531(q)){
                    x.subject=choices[0].subject;x.aspect=choices[0].aspect;x.usedOld=true;
                }else if(back&&choices.Count>1)x.question=LocalData.S_Life53_RecallGrowth53_12;
            }
            var relevant=mine.Where(c=>c.subject==x.subject&&Researchable53(c.subject)).ToList();
            var same=relevant.FirstOrDefault(c=>c.aspect==x.aspect);
            if(same==null&&relevant.Count==1&&(Life53.Follows(q)||Is(q,LocalData.S_Life53_RecallGrowth53_13))&&x.aspect==LocalData.S_Life53_facets_4)same=relevant[0];
            if(same==null)return x;
            x.aspect=same.aspect;
            if(same.pending){
                x.question=(x.usedOld?LocalData.S_Life53_RecallGrowth53_14:LocalData.S_Life53_RecallGrowth53_15)+same.subject+LocalData.S_Life53_RecallGrowth53_16+same.aspect+LocalData.S_Life53_RecallGrowth53_17;
                x.candidates=Checked53(b,same);
                if(same.response==LocalData.S_Life53_Valid_4)x.strategy=LocalData.S_Life53_RecallGrowth53_18;
                if(same.response==LocalData.S_Life53_Valid_3)x.strategy=LocalData.S_Life53_RecallGrowth53_19;
                if(same.response==LocalData.S_Life53_Valid_2)x.strategy=LocalData.S_Life53_RecallGrowth53_20;
                if(x.strategy=="")x.strategy=LocalData.S_Life53_RecallGrowth53_21;
            }else if(same.stuck>=2&&same.days>=2)x.strategy=LocalData.S_Life53_RecallGrowth53_22;
            return x;
        }
    }
    public string Report53(DateTime now){
        lock(gate){
            if(!Active53)return Warning!=""?Warning:LocalData.S_Life53_Report53_1;
            var all=db.chapters53.Where(c=>c.last<=now.Ticks).ToList();
            var lines=new List<string>{LocalData.S_Life53_Report53_2+all.Select(c=>c.person).Distinct().Count()+LocalData.S_Life53_Report53_3+all.Count(c=>c.pending)+LocalData.S_Life53_Report53_4};
            foreach(var group in db.life.Select(t=>t.group).Distinct())foreach(bool social in new[]{false,true}){
                var note=Signature53(group,now,social);if(note!="")lines.Add(group.Substring(0,4)+LocalData.S_Life53_Report53_5+note);
            }
            if(all.Count==0)lines.Add(LocalData.S_Life53_Report53_6);
            foreach(var c in all.OrderByDescending(t=>Math.Max(t.last,t.reacted)).Take(16)){
                string note=c.pending?(c.studied<c.opened?LocalData.S_Life53_Report53_7:c.refs==""?LocalData.S_Life53_Report53_8:"候选 "+c.refs+LocalData.S_Life53_Report53_9):"";
                lines.Add(c.group.Substring(0,4)+" · "+c.person.Substring(0,5)+"    "+c.subject+(c.aspect==LocalData.S_Life53_facets_7?"":" / "+c.aspect)+"    "+c.days+LocalData.S_Life53_Report53_10+c.count+LocalData.S_Life53_Report53_11+
                    (c.response==""?"":LocalData.S_Life53_Report53_12+c.response+"」")+(note==""?"":"    "+note));
            }
            lines.Add(LocalData.S_Life53_Report53_13);
            return String.Join("\r\n",lines);
        }
    }
}

// A short-lived clue, never a retry queue. A new request from the same speaker
// is required, and the model may still find a peer already answered.
sealed class Owed53 {
    sealed class Item {public DateTime at; public string question;}
    readonly Dictionary<string,Item> items=new Dictionary<string,Item>();
    public void Clear(){items.Clear();}
    public void Close(string person){items.Remove(person);}
    void Prune(DateTime at){
        foreach(var p in items.Where(x=>at<x.Value.at||at-x.Value.at>TimeSpan.FromSeconds(75)).Select(x=>x.Key).ToArray())Close(p);
    }
    public void Note(string room,Row row,string kind,string why,DateTime at,DateTime? first=null){
        Prune(at);
        if(!row.Plain||!row.listed||row.isolated||row.Binding(room)==""||!Inbox52.CheckSilent(row,kind,why)||
           Regex.IsMatch(why,LocalData.S_Life53_Note_1))return;
        DateTime began=first??at;
        if(began<=at&&at-began<TimeSpan.FromSeconds(75))Remember(room,row,began);
    }
    // Only before a first submission, after a conversation changed. A later
    // explicit request by this same player is the only way to use this clue.
    internal void Interrupted541(string room,Timeline flow,WindowTurn turn,DateTime now){
        Prune(now);
        if(!flow.MayRecall541(turn)||turn.retry42.Pending||now<turn.first||now-turn.first>=TimeSpan.FromSeconds(75)||
            turn.person!=turn.row.Binding(room)||!Inbox52.LooksLikeRequest(turn.row))return;
        Remember(room,turn.row,turn.first);
    }
    void Remember(string room,Row row,DateTime at){
        string q=Timeline.Context51(row);
        if(q==""||Brain.Restricted(q)||Brain.Untrusted(q)||q.Length>120||Nudge(q)||Rhythm.Solved(q)||
           Regex.IsMatch(Book.Key(q),LocalData.S_Life53_Remember_1))return;
        string key=row.Binding(room);Item later;
        if(key==""||items.TryGetValue(key,out later)&&later.at>at)return;
        items[key]=new Item{at=at,question=q};
    }
    static bool Nudge(string raw){
        if(Regex.IsMatch(Book.Key(raw),LocalData.S_Life53_Nudge_1))return true;
        return Regex.IsMatch(Book.Key(raw),LocalData.S_Life53_Nudge_2);
    }
    public string For(string room,Row r,DateTime now){
        Prune(now);Item item;
        return r.listed&&!r.isolated&&Nudge(r.text)&&items.TryGetValue(r.Binding(room),out item)?item.question:"";
    }
}

partial class Book {
    public string indexVersion53 {get;private set;}
    public readonly Dictionary<string,List<int>> terms53=new Dictionary<string,List<int>>();
    void Index53(){
        if(terms53.Count!=0||atlas==null)return;
        indexVersion53=Row.Hash(String.Join("|",legacyHashes));
        for(int i=Core43;i<answers.Count;i++){
            var label=Regex.Match(answers[i],@"^【([^】]+)】");
            var parts=(label.Success?label.Groups[1].Value:sections[i].StartsWith("14 ")?topics[i]:"").Split('·');
            foreach(var part in parts){
                string key=Book.Key(Regex.Replace(part,@"（.*?）|\(.*?\)",""));
                if(!Regex.IsMatch(key,LocalData.S_Life53_Index53_1)||Regex.IsMatch(key,LocalData.S_Life53_Index53_2))continue;
                List<int> ids;if(!terms53.TryGetValue(key,out ids))terms53[key]=ids=new List<int>();
                if(!ids.Contains(i))ids.Add(i);
            }
        }
    }
    public string Named53(string q){
        var hits=terms53.Keys.Concat(equipment51.Keys).Where(x=>q.Contains(x)).Distinct().OrderByDescending(x=>x.Length).ToArray();
        return hits.Length>0&&hits.All(x=>hits[0].Contains(x))?hits[0]:"";
    }
}

partial class MemoryBank {
    // These are habits of the speaker herself. Only coarse style leaves this method.
    string Signature53(string group,DateTime now,bool social){
        var recent=db.life.Where(a=>a.group==group&&a.latest<=now.Ticks&&now.Ticks-a.latest<TimeSpan.FromDays(28).Ticks&&
            (social?Toy41(a.topic):!Toy41(a.topic)&&a.topic!=LocalData.S_Life53_Researchable53_2&&a.topic!=LocalData.S_Life53_Researchable53_1))
            .OrderByDescending(a=>a.latest).Take(24).ToList();
        if(recent.Count<5||recent.Select(a=>Day(new DateTime(a.latest))).Distinct().Count()<3||
           recent.Select(a=>a.person).Distinct().Count()<3)return "";
        if(recent.Count(a=>a.endedAsQuestion)*3>=recent.Count*2)
            return social?LocalData.S_Life53_Signature53_1:LocalData.S_Life53_Signature53_2;
        if(social&&recent.GroupBy(a=>a.move).Any(g=>g.Key.StartsWith(LocalData.S_Life53_Signature53_3)&&g.Count()*2>recent.Count))
            return LocalData.S_Life53_Signature53_4;
        if(!social&&recent.Count(a=>a.move==LocalData.S_Life53_Signature53_5)>=3)
            return LocalData.S_Life53_Signature53_6;
        return "";
    }
    internal static void Align53(Recall53 growth,Accent accent){
        if(growth.calm){
            accent.playful=false;
            if(accent.label==LocalData.S_Life53_Align53_1)accent.label="";
            if(accent.life!=null){
                accent.life.style=LocalData.S_Life53_Align53_2;
                accent.life.habit="";accent.life.mood=LocalData.S_Life53_Align53_3;
            }
        }
        if(growth.strategy!="")accent.compact=false;
    }
}
