using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Threading;


static class Study43 {
    public static string Goal(string raw,string prior=""){
        string q=Book.Key(raw??"");
        bool direct=Regex.IsMatch(q,LocalData.S_Study43_Goal_1);
        bool linked=Regex.IsMatch(Book.Key(prior??""),LocalData.S_Study43_Goal_2)&&
            Regex.IsMatch(q,LocalData.S_Study43_Goal_3);
        if(!(direct||linked)||Regex.IsMatch(q,LocalData.S_Study43_Goal_4))return "";
        if(Regex.IsMatch(q,LocalData.S_Study43_Goal_5))return LocalData.S_Study43_Goal_6;
        if(Regex.IsMatch(q,LocalData.S_Study43_Goal_7)&&!Regex.IsMatch(q,LocalData.S_Study43_Goal_8))return LocalData.S_Study43_Goal_9;
        if(Regex.IsMatch(q,LocalData.S_Study43_Goal_10))return LocalData.S_Study43_Goal_11;
        if(Regex.IsMatch(q,LocalData.S_Study43_Goal_12))return LocalData.S_Study43_Goal_13;
        return LocalData.S_Study43_Goal_14;
    }
    public static List<int> Rank(Book b,string q,string prior,List<int> list){
        if(!b.World)return list;
        if(b.atlas!=null)return b.atlas.Rank(q,Goal(q,prior),list);
        var goal=Goal(q,prior);
        string[] refs;
        if(goal!=""){
            refs=goal==LocalData.S_Study43_Goal_13?new[]{LocalData.S_Study43_Rank_1,LocalData.S_Study43_Rank_2,LocalData.S_Study43_Rank_3}:goal==LocalData.S_Study43_Goal_9?new[]{LocalData.S_Study43_Rank_3,LocalData.S_Study43_Rank_2,LocalData.S_Study43_Rank_1}:new[]{LocalData.S_Study43_Rank_2,LocalData.S_Study43_Rank_3,LocalData.S_Study43_Rank_1};
        }else{
            var s=Book.Key(q);
            if(Regex.IsMatch(s,LocalData.S_Study43_Rank_4)&&Regex.IsMatch(s,LocalData.S_Study43_Rank_5))refs=new[]{LocalData.S_Study43_Rank_6,LocalData.S_Study43_Rank_7,LocalData.S_Study43_Rank_8};
            else if(Regex.IsMatch(s,LocalData.S_Study43_Rank_9))refs=new[]{LocalData.S_Study43_Rank_10,LocalData.S_Study43_Rank_11,LocalData.S_Study43_Rank_12};
            else if(Regex.IsMatch(s,LocalData.S_Study43_Rank_13))refs=new[]{LocalData.S_Study43_Rank_14};
            else if(Regex.IsMatch(s,LocalData.S_Study43_Rank_15)&&Regex.IsMatch(s,LocalData.S_Study43_Rank_16))refs=new[]{LocalData.S_Study43_Rank_17,LocalData.S_Study43_Rank_18,LocalData.S_Study43_Rank_19,LocalData.S_Study43_Rank_20};
            else return list;
        }

        int exact=b.Find(q);
        return new[]{exact}.Concat(refs.Take(1).Select(x=>b.refs.IndexOf(x))).Concat(list.Take(1))
            .Concat(refs.Skip(1).Select(x=>b.refs.IndexOf(x))).Concat(list).Where(i=>i>=0).Distinct().Take(6).ToList();
    }
    public static string Catalog(Book b){
        return String.Join(" / ",Enumerable.Range(0,b.Core43).Where(b.Usable43).Select(i=>b.refs[i]+" "+b.topics[i]))+(b.atlas==null?"":LocalData.S_Study43_Catalog_1+b.atlas.catalog);
    }
    public static List<int> Locate(Book b,Search search,string terms,List<int> existing){
        var found=new List<int>();
        if(String.IsNullOrWhiteSpace(terms)||terms.Length>58||Brain.Sensitive(terms)||Brain.Untrusted(terms)||
           !Regex.IsMatch(terms,@"^[\p{L}\d 、，,]+$"))return found;
        foreach(string s in Regex.Split(terms,"[ 、，,]+")){
            if(s.Length==0)continue;
            if(Regex.IsMatch(s,@"^[MmKk]\d{3,5}$")){
                int id=b.refs.IndexOf(s.ToUpperInvariant());
                if(b.Usable43(id))found.Add(id);
            }else if(s.Length>=2)found.AddRange(search.Rank(s,-1,"").Take(3));
        }
        return found.Where(x=>!existing.Contains(x)).Distinct().Take(4).ToList();
    }
    public const string Guide=LocalData.S_Study43_Guide_1;
    public static string Hint(string goal){
        if(goal==LocalData.S_Study43_Goal_14)return LocalData.S_Study43_Hint_1;
        if(goal==LocalData.S_Study43_Goal_6)return LocalData.S_Study43_Hint_2;
        if(goal==LocalData.S_Study43_Goal_11)return LocalData.S_Study43_Hint_3;
        if(goal==LocalData.S_Study43_Goal_9)return LocalData.S_Study43_Hint_4;
        return "";
    }
    public static string Unproved(string question,string answer){
        var a=Book.Key(answer??"");
        if(Regex.IsMatch(a,LocalData.S_Study43_Unproved_1))return LocalData.S_Study43_Unproved_2;
        if(Regex.IsMatch(question,LocalData.S_Study43_Unproved_3)&&Regex.IsMatch(a,LocalData.S_Study43_Unproved_4))return LocalData.S_Study43_Unproved_5;
        return "";
    }
    public static string Problem(string goal,string answer){
        if(String.IsNullOrEmpty(goal)||String.IsNullOrEmpty(answer))return "";
        var a=Book.Key(answer);
        if(Regex.IsMatch(a,LocalData.S_Study43_Problem_1))return LocalData.S_Study43_Problem_2;

        if((goal==LocalData.S_Study43_Goal_11||goal==LocalData.S_Study43_Goal_6)&&Regex.IsMatch(a,LocalData.S_Study43_Problem_3)&&!Regex.IsMatch(a,LocalData.S_Study43_Problem_4))return LocalData.S_Study43_Problem_5;
        return "";
    }
}

partial class Brain {
    sealed class Exchange43 {
        public DateTime time;public string question,answer,topic;
        public int[] sourceIds=new int[0];
        public string askedDevice541="";
    }
    readonly Dictionary<string,Exchange43> last43=new Dictionary<string,Exchange43>();
    public void Echo43(Plan d,DateTime now){
        if(d==null||d.kind!="可答"||String.IsNullOrEmpty(d.person)||String.IsNullOrWhiteSpace(d.answer))return;
        if(room50!=null)room50.Sent(d,now);
        last43.Remove(d.person);
        if(d.operator35||d.noLearn&&!d.inquiry35)return;
        Confirm35(d.person,d.answer,now);
        if(String.IsNullOrEmpty(d.content)||!MayHold(d.content)||Sensitive(d.answer)||Untrusted(d.answer)||Restricted(d.answer))return;
        last43[d.person]=new Exchange43{time=now,question=d.content,answer=d.answer,topic=d.id>=0&&d.id<b.questions.Count?b.Title(d.id):"",
            sourceIds=new[]{d.id,d.second}.Where(i=>i>=b.Core43&&b.Usable43(i)).Distinct().ToArray(),askedDevice541=d.askedDevice541};
    }
    Exchange43 Match43(string p,string[] confirmed,DateTime now){
        Exchange43 pair;
        if(!last43.TryGetValue(p,out pair)||pair.time>now||now-pair.time>TimeSpan.FromMinutes(5)||confirmed.LastOrDefault()!=pair.answer)return null;
        return pair;
    }
    static string Previous43(Exchange43 pair){
        if(pair==null)return "";
        return pair.question+" "+pair.topic;
    }
}

partial class Book {
    public Atlas43 atlas;
    internal ChapterGuide guide541;
    public int Core43 {get{return atlas==null?questions.Count:atlas.first;}}
    public bool Usable43(int i){return i>=0&&i<questions.Count&&(atlas==null||i>=atlas.first||atlas.keep.Contains(i));}
    public Book Attach43(){
        if(atlas!=null)return this;
        if(!World||!baseline)throw new System.IO.InvalidDataException(LocalData.S_Study43_Attach43_1);
        atlas=new Atlas43(this);
        foreach(var key in index.Keys.Where(k=>!Usable43(index[k])).ToArray())index.Remove(key);
        foreach(var key in current.Keys.Where(k=>!Usable43(current[k])).ToArray())current.Remove(key);
        return this;
    }
}
sealed class Atlas43 {
    public int ChapterCount { get { return chapters.Distinct().Count(); } }
    public readonly int first;

    public readonly HashSet<int> keep=new HashSet<int>(Enumerable.Range(1,14).Concat(new[]{17,27,39,40,41,42,57}).Select(i=>i-1));
    const string Digest=LocalData.S_Study43_Digest_1;
    readonly Dictionary<string,List<int>> postings=new Dictionary<string,List<int>>();
    readonly List<string> names=new List<string>(),labels=new List<string>(),tableNames=new List<string>();
    readonly Dictionary<int,string> bosses=new Dictionary<int,string>();
    readonly List<Encounter> monsters=new List<Encounter>();
    readonly List<int> chapters=new List<int>();
    readonly Book book;
    public readonly int ring;
    public readonly string catalog;
    static string Normal(string x){return Book.Key(x).Replace(LocalData.S_Study43_Normal_1,LocalData.S_Study43_Normal_2).Replace(LocalData.S_Study43_Normal_3,LocalData.S_Study43_Normal_2).Replace(LocalData.S_Study43_Normal_4,LocalData.S_Study43_Normal_5).Replace(LocalData.S_Study43_Goal_14,LocalData.S_Study43_Normal_6).Replace(LocalData.S_Study43_Goal_11,LocalData.S_Study43_Normal_6);}
    static IEnumerable<string> Tokens(string s,int max){
        var keys=new HashSet<string>();
        foreach(Match m in Regex.Matches(s,@"[\p{L}\d]+"))
            for(int n=2;n<=max;n++)for(int i=0;i+n<=m.Length;i++)keys.Add(m.Value.Substring(i,n));
        return keys;
    }
    public Atlas43(Book b){
        first=b.refs.Count;book=b;
        var bytes=System.IO.File.ReadAllBytes(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,LocalData.S_Study43_Atlas43_1,LocalData.S_Study43_Atlas43_2));
        if(Corpus.Hash(bytes)!=Digest)throw new System.IO.InvalidDataException(LocalData.S_Study43_Atlas43_3);
        var json=new System.Web.Script.Serialization.JavaScriptSerializer();
        var utf=new System.Text.UTF8Encoding(false,true);
        foreach(var line in utf.GetString(bytes).Split(new[]{'\n'},StringSplitOptions.RemoveEmptyEntries)){
            var row=json.Deserialize<Dictionary<string,string>>(line);
            string title=row[LocalData.S_Study43_Atlas43_4],body=row[LocalData.S_Study43_Atlas43_5],note=row[LocalData.S_Study43_Atlas43_6];
            int cut=title.IndexOf(" · ",StringComparison.Ordinal),ch=int.Parse(title.Substring(0,2));
            string domain=title.Substring(0,cut),part=title.Substring(cut+3);
            int j=names.Count;
            var name=Regex.Match(body,@"^【([^】]+)】");
            string head=name.Success?name.Groups[1].Value:ch==14?part:"";


            string exactLabel=ch==15?Regex.Replace(head,LocalData.S_Study43_Atlas43_7,""):head;
            tableNames.Add(ch>=14&&exactLabel.Length<=48?Compact(Normal(exactLabel)):"");
            if(ch==16&&name.Success&&head.Contains("（"))bosses.Add(j,Normal(head.Split('（')[0]));
            if(ch==14||ch==15){
                var titleLine=Regex.Match(body,LocalData.S_Study43_Atlas43_8);
                if(titleLine.Success)monsters.Add(new Encounter{id=first+j,table=ch,map=Normal(titleLine.Groups[1].Value),
                    name=Normal(titleLine.Groups[2].Value),level=titleLine.Groups[3].Value});
            }
            if(ch==14||ch==15||ch==16)head=Regex.Replace(head,LocalData.S_Study43_Atlas43_9,"");
            if(ch==24&&body.StartsWith(LocalData.S_Study43_Atlas43_10))ring=first+j;
            var key=Normal(head);
            names.Add(key);labels.Add(Normal(part));chapters.Add(ch);
            foreach(string gram in Tokens(Normal(body+part),3)){
                List<int> list;
                if(!postings.TryGetValue(gram,out list))postings[gram]=list=new List<int>();
                list.Add(j);
            }
            b.refs.Add("K"+(j+1).ToString("D4"));b.sections.Add(domain);b.topics.Add(part);
            b.questions.Add(title);b.facts.Add(new[]{body,note}.Where(v=>v!="").ToArray());
            b.answers.Add(String.Join("\n",b.facts.Last()));b.legacyHashes.Add(Corpus.Hash(utf.GetBytes(title+"\n"+b.answers.Last())));
        }
        if(names.Count!=LocalData.N_Study43_Atlas43_1||ring==0||chapters.Distinct().Count()!=LocalData.N_Study43_Atlas43_2)throw new System.IO.InvalidDataException(LocalData.S_Study43_Atlas43_11);
        catalog=String.Join(" / ",b.sections.Skip(first).Distinct());
    }
    static string Compact(string s){return s.Replace("·","").Replace(LocalData.S_Study43_Compact_1,"");}
    static bool TableIntent(string q,int chapter){
        switch(chapter){
            case 14:case 18:return Regex.IsMatch(q,LocalData.S_Study43_TableIntent_1);
            case 15:case 16:return Regex.IsMatch(q,LocalData.S_Study43_TableIntent_2);
            case 17:return Regex.IsMatch(q,LocalData.S_Study43_TableIntent_3);
            case 19:return Regex.IsMatch(q,LocalData.S_Study43_TableIntent_4);
            case 22:return Regex.IsMatch(q,LocalData.S_Study43_TableIntent_5);
            case 23:return Regex.IsMatch(q,LocalData.S_Study43_TableIntent_6);
            case 25:return Regex.IsMatch(q,LocalData.S_Study43_TableIntent_7);
            case 26:return q.Contains(LocalData.S_Study43_TableIntent_8);
        }
        return false;
    }
    bool ExactTable(int j,string full){
        string title=tableNames[j];
        return (title.Length>=2&&full.Contains(title)||chapters[j]==16&&bosses.ContainsKey(j)&&full.Contains(bosses[j]))&&
            TableIntent(full,chapters[j]);
    }
    internal bool NamedBoss(string clue){
        string key=Normal(clue);return bosses.Values.Any(name=>key.Contains(name));
    }
    sealed class Encounter {
        internal int id,table;
        internal string map,name,level;
    }
    internal sealed class LevelSelection {
        internal int[] ids;
        internal string cue;
    }


    internal LevelSelection ByLevel(string question,string prior){
        string q=Normal(question);
        if(q.Length>68||!Regex.IsMatch(q,@"\d")||Regex.IsMatch(q,LocalData.S_Study43_ByLevel_1))return null;
        bool shortTurn=Regex.IsMatch(q,LocalData.S_Study43_ByLevel_2);
        string clue=shortTurn?Normal(prior):q;
        var number=Regex.Matches(q,shortTurn?@"[1-9]\d{0,2}":LocalData.S_Study43_ByLevel_3);
        if(number.Count!=1)return null;
        if(clue==""&&shortTurn){
            if(!Regex.IsMatch(q,LocalData.S_Study43_ByLevel_4))return null;
            return new LevelSelection{ids=new int[0],cue=LocalData.S_Study43_ByLevel_5};
        }
        if(NamedBoss(clue))return null;
        bool drops=TableIntent(clue,15),spot=TableIntent(clue,14)||Regex.IsMatch(clue,LocalData.S_Study43_ByLevel_6);
        if(drops==spot)return null;
        var pool=monsters.Where(x=>x.table==(drops?15:14)&&clue.Contains(x.name)).ToList();
        pool=pool.Where(x=>!pool.Any(y=>y.name!=x.name&&y.name.Contains(x.name))).ToList();
        if(pool.Any(x=>clue.Contains(x.map)))pool=pool.Where(x=>clue.Contains(x.map)).ToList();
        if(pool.Count<2||pool.Select(x=>x.name).Distinct().Count()!=1||pool.Select(x=>x.level).Distinct().Count()<2)return null;
        var hit=pool.Where(x=>x.level==number[0].Value).ToArray();
        if(hit.Length>1)return null;
        string topic=pool[0].name+LocalData.S_Study43_Compact_1+(drops?LocalData.S_Study43_ByLevel_7:LocalData.S_Study43_ByLevel_8);
        if(hit.Length==0)return new LevelSelection{ids=new int[0],cue=LocalData.S_Study43_ByLevel_9+topic+LocalData.S_Study43_ByLevel_10};
        return new LevelSelection{ids=new[]{hit[0].id},cue=(shortTurn?LocalData.S_Study43_ByLevel_11:"")+LocalData.S_Study43_ByLevel_12+hit[0].level+LocalData.S_Study43_ByLevel_13+topic+LocalData.S_Study43_ByLevel_14};
    }
    internal bool Specific(string raw,IEnumerable<int> ranked){
        string full=Compact(Normal(raw));
        return ranked.Where(i=>i>=first).Take(4).Any(i=>ExactTable(i-first,full));
    }
    public List<int> Rank(string raw,string goal,List<int> previous){
        string q=Normal(raw);
        string full=book.mind50?Compact(q):"";
        var score=new Dictionary<int,double>();
        foreach(string gram in Tokens(q,3)){
            if(book.mind50&&ChapterGuide.WeakWord(q,gram))continue;
            if(book.mind50&&Regex.IsMatch(gram,LocalData.S_Study43_Rank_21))continue;
            List<int> rows;
            if(!postings.TryGetValue(gram,out rows)||rows.Count>600)continue;
            double w=Math.Log(1+LocalData.R_Study43_Rank_1/rows.Count)*(gram.Length-1);
            foreach(int j in rows){
                double v;score.TryGetValue(j,out v);
                score[j]=v+w*(labels[j].Contains(gram)?2.2:1);
            }
        }
        int group=Regex.IsMatch(q,LocalData.S_Study43_Rank_22)?21:Regex.IsMatch(q,LocalData.S_Study43_Rank_23)?22:Regex.IsMatch(q,LocalData.S_Study43_Rank_24)?15:
            Regex.IsMatch(q,LocalData.S_Study43_Rank_25)?14:
            Regex.IsMatch(q,LocalData.S_Study43_Rank_26)?26:Regex.IsMatch(q,LocalData.S_Study43_Rank_27)?17:
            Regex.IsMatch(q,LocalData.S_Study43_Rank_28)?19:Regex.IsMatch(q,LocalData.S_Study43_Rank_29)?23:0;


        var exactRows=book.mind50?score.Keys.Where(j=>ExactTable(j,full)).ToArray():new int[0];
        foreach(int j in score.Keys.ToArray()){
            string key=names[j];bool exact=key.Length>=2&&q.Contains(key);
            if(exact)score[j]+=44+7*key.Length;
            if(chapters[j]==group)score[j]*=group==21?4:2.2;
            if(chapters[j]==23&&exact)score[j]+=16;
            if(chapters[j]==26&&!q.Contains(LocalData.S_Study43_TableIntent_8))score[j]*=.66;
            if(chapters[j]==14&&group==15||chapters[j]==15&&group==14)score[j]*=.65;
            if(exactRows.Contains(j)){
                bool partial=exactRows.Any(x=>tableNames[x].Length>tableNames[j].Length&&tableNames[x].Contains(tableNames[j]));
                if(!partial)score[j]+=140+12*tableNames[j].Length;
            }
        }
        var pin=new List<int>();
        if(Regex.IsMatch(q,LocalData.S_Study43_Rank_30))pin.Add(9);
        if(goal!=""&&!Regex.IsMatch(q,LocalData.S_Study43_Rank_31)){

            pin.AddRange((goal==LocalData.S_Study43_Goal_13?new[]{LocalData.N_Study43_Rank_1,LocalData.N_Study43_Rank_2,LocalData.N_Study43_Rank_3}:new[]{LocalData.N_Study43_Rank_3,LocalData.N_Study43_Rank_4,LocalData.N_Study43_Rank_5,LocalData.N_Study43_Rank_1}).Select(n=>first+n-1));
        }
        if(Regex.IsMatch(q,LocalData.S_Study43_Rank_32))pin.AddRange(new[]{first+LocalData.N_Study43_Rank_6,first+LocalData.N_Study43_Rank_7});
        if(q.Contains(LocalData.S_Study43_Normal_2))pin.Add(ring);
        var top=score.Where(x=>x.Value>=(book.mind50?10:4.4)).OrderByDescending(x=>x.Value).ThenBy(x=>x.Key).Select(x=>first+x.Key).Take(4);
        var old=previous.Where(k=>book.Usable43(k)&&(goal==""||k>=first)).ToArray();
        return pin.Concat(top.Take(2)).Concat(old.Take(2)).Concat(top).Concat(old).Distinct().Take(6).ToList();
    }
}

sealed class ChapterGuide {
    readonly Book book;
    internal sealed class Section {
        internal int id,chapter,order;
        internal string raw,title,key,head;
    }
    internal sealed class Reading {
        internal Section part;
        internal double score;
        internal bool header;
    }
    readonly List<Section> sections=new List<Section>();
    readonly Dictionary<string,List<int>> hits=new Dictionary<string,List<int>>();


    static readonly Regex Stop=new Regex(LocalData.S_Study43_Stop_1,RegexOptions.Compiled);
    internal static bool WeakWord(string q,string g){
        if(g==LocalData.S_Study43_WeakWord_1&&q.Contains(LocalData.S_Study43_WeakWord_2)&&!q.Replace(LocalData.S_Study43_WeakWord_2,"").Contains(g))return true;
        if(g==LocalData.S_Study43_Atlas43_6&&q.Contains(LocalData.S_Study43_WeakWord_3)&&!q.Replace(LocalData.S_Study43_WeakWord_3,"").Contains(g))return true;
        return g==LocalData.S_Study43_WeakWord_4||g==LocalData.S_Study43_WeakWord_5||g==LocalData.S_Study43_WeakWord_6||g==LocalData.S_Study43_WeakWord_7||g==LocalData.S_Study43_WeakWord_8||g==LocalData.S_Study43_WeakWord_9||g==LocalData.S_Study43_WeakWord_10;
    }
    static IEnumerable<string> Grams(string s){
        var seen=new HashSet<string>();
        foreach(Match z in Regex.Matches(s,@"[\p{L}\d]+"))
            for(int size=2;size<=5;size++)
                for(int j=0;j+size<=z.Length;j++){
                    string term=z.Value.Substring(j,size);
                    if(seen.Add(term))yield return term;
                }
    }
    static string Normalize(string s){
        string key=Book.Key(s).Replace(LocalData.S_Study43_Normal_1,LocalData.S_Study43_Normal_2).Replace(LocalData.S_Study43_Normal_3,LocalData.S_Study43_Normal_2);
        return Regex.Replace(key,LocalData.S_Study43_Normalize_1,LocalData.S_Study43_Normalize_2);
    }
    static bool Heading(string line){
        return line.Length>=2&&line.Length<32&&!Regex.IsMatch(line,@"[。？！!?，：:×]|^•|^「|^[0-9]{2} ");
    }
    void Add(int id,int chapter,string header,string text){
        if(text.Length<2||Regex.IsMatch(text,@"^\d\d [^\n]+$")||text==header)return;
        var v=new Section{id=id,chapter=chapter,order=sections.Count,raw=text,title=header,key=Normalize(text),head=Normalize(header)};
        foreach(string g in Grams(v.key)){
            List<int> ids;if(!hits.TryGetValue(g,out ids))hits.Add(g,ids=new List<int>());
            ids.Add(v.order);
        }
        sections.Add(v);
    }
    public ChapterGuide(Book b){
        book=b;
        for(int i=b.Core43;i<b.answers.Count;i++){
            int ch;
            if(!b.Usable43(i)||b.sections[i].Length<2||!int.TryParse(b.sections[i].Substring(0,2),out ch)||ch>13)continue;
            string raw=b.facts[i][0],heading="";
            int from=0;
            foreach(Match m in Regex.Matches(raw,@"(?m)^[^\r\n]+")){
                string line=m.Value.Trim();
                if(!Heading(line))continue;
                Add(i,ch,heading,raw.Substring(from,m.Index-from).Trim());
                from=m.Index;heading=line;
            }
            Add(i,ch,heading,raw.Substring(from).Trim());
        }
    }
    internal List<Reading> Find(string raw){
        string q=Normalize(raw);
        var scores=new Dictionary<int,double>();
        var headingHits=new HashSet<int>();
        var evidence=new Dictionary<int,HashSet<string>>();
        foreach(var word in Grams(Stop.Replace(q," "))){
            List<int> list;
            if(WeakWord(q,word)||!hits.TryGetValue(word,out list))continue;
            double weight=Math.Log(1+sections.Count/(double)list.Count)*(word.Length-1);
            foreach(int pos in list){
                var x=sections[pos];double prior;scores.TryGetValue(pos,out prior);
                bool heading=x.head.Contains(word);
                if(heading)headingHits.Add(pos);
                scores[pos]=prior+weight*(heading?2.3:1);
                HashSet<string> matched;if(!evidence.TryGetValue(pos,out matched))evidence[pos]=matched=new HashSet<string>();
                matched.Add(word);
            }
        }
        bool travel=Regex.IsMatch(q,LocalData.S_Study43_Find_1);
        bool starter=Regex.IsMatch(q,LocalData.S_Study43_Find_2);
        bool action=Regex.IsMatch(q,LocalData.S_Study43_Find_3);
        var found=new List<Reading>();
        foreach(var pair in scores){
            var x=sections[pair.Key];var words=evidence[pair.Key];
            bool header=headingHits.Contains(pair.Key);
            bool inTitle=words.Any(w=>book.sections[x.id].Contains(w));
            double value=pair.Value;
            if(header&&x.head.Length>=2&&q.Contains(x.head))value+=20;
            if(inTitle)value+=4;
            if(x.chapter==3&&starter){
                value+=18;
                if(Regex.IsMatch(q,LocalData.S_Study43_Find_4)&&x.head.Contains(LocalData.S_Study43_Find_5))value+=16;
                if(Regex.IsMatch(q,LocalData.S_Study43_Find_6)&&Regex.IsMatch(x.head,LocalData.S_Study43_Find_7))value+=14;
            }
            if(x.chapter==5&&travel&&x.key.Contains(LocalData.S_Study43_Find_8)&&x.key.Contains(LocalData.S_Study43_Find_9))value+=33;
            if(x.chapter==10&&Regex.IsMatch(q,LocalData.S_Study43_Find_10)&&Regex.IsMatch(x.key,LocalData.S_Study43_Find_11)){
                value+=6;
                if(Regex.IsMatch(q,LocalData.S_Study43_Find_12)&&x.head.Contains(LocalData.S_Study43_Find_13))value+=8;
            }
            if(x.chapter==11&&Regex.IsMatch(q,LocalData.S_Study43_Find_14)&&Regex.IsMatch(x.key,LocalData.S_Study43_Find_15))value+=10;
            if(x.chapter==7&&Regex.IsMatch(q,LocalData.S_Study43_Find_16))value+=5;
            if(action&&(header||inTitle))value+=3;
            if(words.Count==1&&!header&&!inTitle&&value<10)continue;
            if(words.Count==1&&value<7||value<5)continue;
            found.Add(new Reading{part=x,score=value,header=header});
        }
        return found.OrderByDescending(a=>a.score).ThenBy(a=>a.part.order).ToList();
    }
    internal List<int> Mix(string q,List<int> raw){
        if(book.atlas.Specific(q,raw))return raw;
        var c=Find(q);
        if(c.Count==0)return raw;


        var first=c[0];
        int index=first.part.id;
        bool alternative=c.Any(x=>x.part.id!=index&&x.score>=Math.Max(12,first.score*.69));
        var also=alternative?c.First(x=>x.part.id!=index).part.id:-1;
        if(raw.Count>0&&raw[0]==index&&(also<0||raw.Contains(also)))return raw;
        bool specific=Regex.IsMatch(q,LocalData.S_Study43_Mix_1)||
          raw.Count!=0&&raw[0]<book.Core43;
        int take=specific?Math.Min(2,raw.Count):first.score>16?0:1;
        var mixed=raw.Take(take).Concat(new[]{index}).Concat(raw).Distinct().ToList();
        if(also>=0&&!specific&&!mixed.Take(3).Contains(also))mixed.Insert(Math.Min(2,mixed.Count),also);
        return mixed.Distinct().Take(5).ToList();
    }

    internal sealed class View {
        readonly Book source;
        readonly Dictionary<int,string[]> extracts=new Dictionary<int,string[]>();
        public View(Book b){source=b;}
        public void Put(int id,string[] slices){extracts[id]=slices;}
        public bool Has(int id){return extracts.ContainsKey(id);}
        public bool Any {get{return extracts.Count!=0;}}
        public object Evidence(int id){
            string[] v;
            if(!extracts.TryGetValue(id,out v))return source.Evidence(id);
            return new{id=id,refId=source.refs[id],domain=source.sections[id],topic=source.topics[id],excerpt=true,facts=v};
        }
        public bool Shown(int id,string quote){
            string[] v;
            return !extracts.TryGetValue(id,out v)||!String.IsNullOrEmpty(quote)&&v.Any(s=>s.Contains(quote));
        }
    }
    internal View Read(string question,List<int> ids){
        var result=new View(book);
        if(ids.Count==0||question.Length<2||Regex.IsMatch(question,LocalData.S_Study43_Read_1))return result;
        var entries=Find(question);
        foreach(var row in entries.Where(x=>ids.Contains(x.part.id)).GroupBy(x=>x.part.id)){
            int id=row.Key;
            if(book.facts[id][0].Length<480)continue;
            var lead=row.First();


            if(lead.part.chapter==11||lead.part.chapter==12)continue;
            if(lead.score<9)continue;
            int n=Regex.IsMatch(question,LocalData.S_Study43_Read_2)?3:2;
            var selected=row.Where(x=>x==lead||x.score>=Math.Max(7,lead.score*.34)).Take(n).Select(x=>x.part).ToList();
            if(selected.Count==0)continue;


            if(lead.part.chapter==2||lead.part.chapter==3||lead.part.chapter==6){
                var opening=sections.FirstOrDefault(t=>t.id==id&&t.head=="");
                if(opening!=null&&opening.raw.Length<380&&!selected.Contains(opening))selected.Add(opening);
            }
            var facts=selected.OrderBy(x=>x.order).Select(x=>x.raw).Concat(book.facts[id].Skip(1)).ToArray();
            if(facts.Any(f=>!book.facts[id].Any(s=>s.Contains(f)))||facts.Sum(s=>s.Length)>book.answers[id].Length*.87)continue;
            result.Put(id,facts);
        }
        return result;
    }
}
