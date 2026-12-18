using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Collections.Generic;

partial class Brain {

    internal static string OutputIssue54(string a){
        if(String.IsNullOrWhiteSpace(a))return LocalData.S_Voice54_OutputIssue54_1;
        if(Regex.IsMatch(a,@"(?i)https?://|www\.|[a-z\d-]+\.[a-z]{2,}([/?#:]|$|[^a-z])"))return LocalData.S_Voice54_OutputIssue54_2;
        if(Sensitive(a)||Regex.IsMatch(a,LocalData.S_Voice54_OutputIssue54_3))return LocalData.S_Voice54_OutputIssue54_4;
        if(Manual(a))return LocalData.S_Voice54_OutputIssue54_5;
        if(Regex.IsMatch(a,LocalData.S_Voice54_OutputIssue54_6))return LocalData.S_Voice54_OutputIssue54_7;
        if(Regex.IsMatch(a,LocalData.S_Voice54_OutputIssue54_8))return LocalData.S_Voice54_OutputIssue54_9;
        if(a.Any(Char.IsControl)||Regex.IsMatch(a,LocalData.S_Voice54_OutputIssue54_10))return LocalData.S_Voice54_OutputIssue54_11;
        if(Regex.IsMatch(a,@"[@＠#{}\[\]*<>]"))return LocalData.S_Voice54_OutputIssue54_12;
        if(Instruction54(a)||Regex.IsMatch(a,LocalData.S_Voice54_OutputIssue54_13))return LocalData.S_Voice54_OutputIssue54_14;
        return "";
    }
    internal static string Normalize54(string s){
        return Regex.Replace((s??"").Trim(),@"[ \t]*[\r\n]+[ \t]*"," ");
    }
}

partial class Book {
    internal readonly Dictionary<string,int> skills54=new Dictionary<string,int>();
    internal Builds541 builds541;
    void Index54(){
        if(builds541==null)builds541=new Builds541(this);
        if(skills54.Count!=0)return;
        for(int i=Core43;i<answers.Count;i++){
            if(!Usable43(i)||!sections[i].StartsWith("22 "))continue;
            var m=Regex.Match(answers[i],@"^【[^】]+】([^\s　，。、]{2,18})");
            if(m.Success&&!skills54.ContainsKey(m.Groups[1].Value))skills54.Add(m.Groups[1].Value,i);
        }
    }
    internal string[] Skills54(string text){
        return skills54.Keys.Where(name=>text.Contains(name)).OrderByDescending(x=>x.Length)
           .Where(name=>!skills54.Keys.Any(x=>x!=name&&x.Contains(name)&&text.Contains(x)))
           .OrderBy(name=>text.IndexOf(name,StringComparison.Ordinal)).Take(4).ToArray();
    }
}
sealed class Interaction54 {
    internal string[] names;
    internal int[] ids;
    internal bool supported;
    internal string cue;
    internal bool peerOnly;
    internal bool reversed;
    internal string attributes;
    internal bool objection541;
    internal string before541="",after541="";
    Book currentBook541;
    static string Spell541(string s){

        return Regex.Replace(s??"",LocalData.S_Voice54_Spell541_1,LocalData.S_Voice54_Spell541_2);
    }
    static string Order541(string raw,string[] pair){
        string s=Spell541(raw);
        if(Regex.IsMatch(s,LocalData.S_Voice54_Order541_1))return "";
        string a=Regex.Escape(pair[0]),b=Regex.Escape(pair[1]);
        Func<string,string,bool> explicitOrder=(first,second)=>Regex.IsMatch(s,LocalData.S_Voice54_Order541_2+first+LocalData.S_Voice54_Order541_3+second);
        Func<string,string,bool> effect=(first,second)=>
            Regex.IsMatch(s,first+LocalData.S_Voice54_Order541_4+second+LocalData.S_Voice54_Order541_5)||
            Regex.IsMatch(s,second+LocalData.S_Voice54_Order541_6+first+LocalData.S_Voice54_Order541_7)||
            Regex.IsMatch(s,second+LocalData.S_Voice54_Order541_8+first);
        Func<string,string,bool> report=(first,second)=>Regex.IsMatch(s,LocalData.S_Voice54_Order541_9+first+@"[^。！？?!]{1,16}"+second+@"[^。！？?!]{0,6}"+first+LocalData.S_Voice54_Order541_10);
        bool ab=explicitOrder(a,b)||report(a,b),ba=explicitOrder(b,a)||report(b,a);
        if(!ab&&!ba){ab=effect(a,b);ba=effect(b,a);}
        return ab==ba?"":ab?pair[0]:pair[1];
    }
    void History541(Book b,string question,string samePlayer){
        currentBook541=b;
        objection541=Regex.IsMatch(question,LocalData.S_Voice54_History541_1);
        if(objection541)cue+=LocalData.S_Voice54_History541_2;
        if(supported)return;
        before541=Order541(question,names);
        if(before541==""&&b.Skills54(Spell541(question)).Length<2)before541=Order541(samePlayer,names);
        if(before541!=""){
            after541=names.First(n=>n!=before541);
            cue+=LocalData.S_Voice54_History541_3+before541+LocalData.S_Voice54_History541_4+after541+"。";
            if(!reversed&&!objection541)cue+=LocalData.S_Voice54_History541_5+after541+LocalData.S_Voice54_History541_4+before541+LocalData.S_Voice54_History541_6;
        }
        if(Regex.IsMatch(question,LocalData.S_Voice54_History541_7)&&Regex.IsMatch(question,LocalData.S_Voice54_History541_8))cue+=LocalData.S_Voice54_History541_9;
    }
    string Mismatch541(string line){
        if(peerOnly||supported)return "";

        if(before541!=""){
            var s=Spell541(line);
            var a=Regex.Escape(before541);var b=Regex.Escape(after541);
            const string relation=LocalData.S_Voice54_Mismatch541_1;
            foreach(string part in Regex.Split(s,@"[。？！!?；;]")){
                if(Regex.IsMatch(part,LocalData.S_Voice54_Mismatch541_2))continue;
                if(Regex.IsMatch(part,LocalData.S_Voice54_Mismatch541_3+b+relation+a+LocalData.S_Voice54_Mismatch541_4+a+relation+b+LocalData.S_Voice54_Mismatch541_5))
                    return LocalData.S_Voice54_Mismatch541_6+after541+LocalData.S_Voice54_History541_4+before541+LocalData.S_Voice54_Mismatch541_7;
                if(Regex.IsMatch(part,LocalData.S_Voice54_Mismatch541_8+a+LocalData.S_Voice54_Mismatch541_9+b))
                    return LocalData.S_Voice54_Mismatch541_10+after541+LocalData.S_Voice54_History541_4+before541+LocalData.S_Voice54_Mismatch541_11;
            }
        }
        if(objection541&&Regex.IsMatch(line,LocalData.S_Voice54_Mismatch541_12))return LocalData.S_Voice54_Mismatch541_13;
        if(currentBook541!=null&&Regex.IsMatch(line,LocalData.S_Voice54_Mismatch541_14)&&
            currentBook541.Skills54(line).Any(x=>!names.Contains(x)&&!attributes.Contains(x)))return LocalData.S_Voice54_Mismatch541_15;
        return "";
    }
    public static Interaction54 Resolve(Book b,string current,string self,ContextLine[] room){
        var own=Match(b,current,self);
        if(own!=null)return own;

        if(!Regex.IsMatch(current,LocalData.S_Voice54_Resolve_1)||
           !Regex.IsMatch(current,LocalData.S_Voice54_Resolve_2)||
           b.Skills54(current+" "+self).Length!=0)return null;
        var earlier=room.Where(x=>x.when==LocalData.S_Voice54_Resolve_3&&x.who!=LocalData.S_Voice54_Resolve_4).Select(x=>x.text).ToArray();
        var candidates=earlier.Select(line=>Match(b,current,line)).Where(x=>x!=null).ToArray();
        if(candidates.Length==0||b.Skills54(String.Join(" ",earlier)).Length!=2)return null;
        var borrowed=candidates.Last();borrowed.peerOnly=true;borrowed.reversed=false;borrowed.attributes="";
        borrowed.before541=borrowed.after541="";borrowed.objection541=false;
        borrowed.cue=LocalData.S_Voice54_Resolve_5+String.Join(LocalData.S_Voice54_Resolve_6,borrowed.names)+LocalData.S_Voice54_Resolve_7;
        return borrowed;
    }
    internal static Interaction54 Match(Book b,string question,string samePlayer){
        var current=b.Skills54(Spell541(question));
        bool overlap=Regex.IsMatch(question,LocalData.S_Voice54_Match_1);
        bool detail=Regex.IsMatch(question,LocalData.S_Voice54_Match_2);
        bool doubt=Regex.IsMatch(question,LocalData.S_Voice54_Match_3)&&
            Regex.IsMatch(question+" "+samePlayer,LocalData.S_Voice54_Match_4)&&!Regex.IsMatch(question,LocalData.S_Voice54_Match_5);
        if(!overlap&&!detail&&!doubt)return null;
        var prior=b.Skills54(Spell541(samePlayer));
        var pair=current.Length>=2?current:current.Concat(prior).Distinct().ToArray();
        if(pair.Length!=2||!overlap&&!Regex.IsMatch(samePlayer,LocalData.S_Voice54_Match_6)&&current.Length<2)return null;
        if(current.Length==0&&(!detail&&!doubt&&!Regex.IsMatch(question,LocalData.S_Voice54_Match_7)))return null;
        var ids=pair.Select(x=>b.skills54[x]).ToList();
        var rules=Enumerable.Range(b.Core43,b.answers.Count-b.Core43)
          .Where(i=>b.Usable43(i)&&pair.All(name=>b.answers[i].Contains(name))&&
             b.answers[i].Split('。','\n').Any(s=>pair.All(name=>s.Contains(name))&&Regex.IsMatch(s,LocalData.S_Voice54_Match_8))).Take(2).ToArray();
        var cue=LocalData.S_Voice54_Match_9+String.Join("、",pair)+LocalData.S_Voice54_Match_10;
        if(rules.Length==0)cue+=LocalData.S_Voice54_Match_11;
        else cue+=LocalData.S_Voice54_Match_12;
        var done=Regex.IsMatch(question+" "+(current.Length<2?samePlayer:""),LocalData.S_Voice54_Match_13);
        if(done)cue+=LocalData.S_Voice54_Match_14;
        if(rules.Length==0)cue+=LocalData.S_Voice54_Match_15;
        var relation=new Interaction54{names=pair,ids=rules.Concat(ids).Distinct().ToArray(),supported=rules.Length>0,cue=cue,
            reversed=done,attributes=question+" "+samePlayer+" "+String.Join(" ",rules.Select(i=>b.answers[i]))};
        relation.History541(b,question,samePlayer);return relation;
    }
    internal string Check(string line,bool fact){
        if(peerOnly&&Regex.IsMatch(line,LocalData.S_Voice54_Check_1))return LocalData.S_Voice54_Check_2;
        if(supported)return "";
        var contradiction=Mismatch541(line);if(contradiction!="")return contradiction;
        if(Regex.IsMatch(line,LocalData.S_Voice54_Check_3)&&!Regex.IsMatch(attributes??"",LocalData.S_Voice54_Check_3))
            return LocalData.S_Voice54_Check_4;
        if(Regex.IsMatch(line,LocalData.S_Voice54_Check_5))
            return LocalData.S_Voice54_Check_6;
        if(reversed&&Regex.IsMatch(line,LocalData.S_Voice54_Check_7))return LocalData.S_Voice54_Check_8;
        if(fact&&Regex.IsMatch(line,LocalData.S_Voice54_Check_9))return LocalData.S_Voice54_Check_10;
        var claims=Regex.Split(Regex.Replace(line,"[“「『][^”」』]*[”」』]",""),"[。？！!?；;]");
        foreach(string s in claims){
            if(Regex.IsMatch(s,LocalData.S_Voice54_Check_11))continue;
            if(Regex.IsMatch(s,LocalData.S_Voice54_Check_12)&&Regex.IsMatch(s,LocalData.S_Voice54_Check_13))return LocalData.S_Voice54_Check_14;
            if(Regex.IsMatch(s,LocalData.S_Voice54_Check_15)&&!Regex.IsMatch(s,LocalData.S_Voice54_Check_16))return LocalData.S_Voice54_Check_17;
        }
        return "";
    }
}

sealed class Hunt54 {
    public string item,area,monster,quote,grade;
    public int id;
    public bool follow;
    static string Singular(Book b,string text){
        var list=b.equipment51.Keys.Where(x=>text.Contains(x)).OrderByDescending(x=>x.Length).ToArray();
        return list.Length>0&&list.All(x=>list[0].Contains(x))?list[0]:"";
    }
    internal static Hunt54 Find(Book b,string text,string previous,string confirmed){
        if(String.IsNullOrWhiteSpace(text)||text.Length>60||Regex.IsMatch(text,
            LocalData.S_Voice54_Find_1))return null;
        string name=Singular(b,text);bool follow=false;
        if(name==""){
            if(b.equipment51.Keys.Any(x=>text.Contains(x))||!Regex.IsMatch(text,LocalData.S_Voice54_Find_2))return null;
            name=Singular(b,previous);
            if(name==""||!Regex.IsMatch(previous,LocalData.S_Voice54_Find_3)||
               !Regex.IsMatch(confirmed??"",LocalData.S_Voice54_Find_4))return null;
            follow=true;
        }
        if(!Regex.IsMatch(text,LocalData.S_Voice54_Find_5)&&
            !(follow&&Regex.IsMatch(text,LocalData.S_Voice54_Find_6)))return null;
        bool rare=Regex.IsMatch(text,LocalData.S_Voice54_Find_7)||follow&&!text.Contains(LocalData.S_Voice54_Find_8)&&previous.Contains(LocalData.S_Voice54_Find_7);
        if(text.Contains(LocalData.S_Voice54_Find_8)&&text.Contains(LocalData.S_Voice54_Find_7))return null;
        string prefix=rare?LocalData.S_Voice54_Find_7:LocalData.S_Voice54_Find_9;
        for(int i=b.Core43;i<b.answers.Count;i++){
            if(!b.Usable43(i)||!b.sections[i].StartsWith("23 ")||!b.answers[i].StartsWith("【"+name+"】"))continue;
            var m=Regex.Match(b.answers[i],prefix+LocalData.S_Voice54_Find_10);
            if(!m.Success||!b.Cites(i,m.Value))return null;
            return new Hunt54{item=name,id=i,grade=rare?LocalData.S_Voice54_Find_7:LocalData.S_Voice54_Find_8,area=m.Groups[1].Value,monster=m.Groups[2].Value,quote=m.Value,follow=follow};
        }
        return null;
    }
    public bool Exact(string line){
        return line.Contains(area)&&line.Contains(monster)&&!Regex.IsMatch(line,LocalData.S_Voice54_Exact_1);
    }
}

sealed class Topic54 {
    internal string label="",hint="";
    internal int[] refs=new int[0];
    internal bool continuation,marketCardGap;
    internal static Topic54 Read(Book book,string current,IEnumerable<string> own,string last,ContextLine[] room){
        if(book.atlas==null||String.IsNullOrWhiteSpace(current))return null;
        var q=Regex.Replace(current,LocalData.S_Voice54_Read_1,"");
        var earlier=own.Concat(new[]{last??""}).Where(t=>!String.IsNullOrWhiteSpace(t)).Take(3).ToArray();
        string follow=earlier.FirstOrDefault()??"";
        var plan=new Topic54();
        bool fragment=Regex.IsMatch(q,LocalData.S_Voice54_Read_2);
        bool trade=Regex.IsMatch(q,LocalData.S_Voice54_Read_3);
        bool material=Regex.IsMatch(q,LocalData.S_Voice54_Read_4);
        bool source=Regex.IsMatch(q,LocalData.S_Voice54_Read_5);
        bool brief=q.Length<=17&&Regex.IsMatch(q,LocalData.S_Voice54_Read_6);
        bool relay=brief&&Regex.IsMatch(q,LocalData.S_Voice54_Read_7);
        bool timed=Regex.IsMatch(q,LocalData.S_Voice54_Read_8)||
            brief&&Regex.IsMatch(q,LocalData.S_Voice54_Read_9)&&Regex.IsMatch(follow,LocalData.S_Voice54_Read_10);
        bool calendar=timed&&Regex.IsMatch(q,LocalData.S_Voice54_Read_11);
        string ownMarket="";
        if(relay&&!Regex.IsMatch(q,LocalData.S_Voice54_Read_12)){
            var match=Regex.Matches(follow,LocalData.S_Voice54_Read_13);
            string[] venues=match.Cast<Match>().Select(x=>x.Value).Distinct().ToArray();
            if(venues.Length==1)ownMarket=venues[0];
            if(ownMarket!="")trade=true;
            if(!fragment&&!material&&!source&&Regex.IsMatch(follow,LocalData.S_Voice54_Read_14)&&Regex.IsMatch(q,LocalData.S_Voice54_Read_15))fragment=true;
        }
        bool peerConflict=room.Any(x=>x.when==LocalData.S_Voice54_Resolve_3&&x.who!=LocalData.S_Voice54_Resolve_4&&Regex.IsMatch(x.text,LocalData.S_Voice54_Read_16));
        if(calendar){
            plan.label=LocalData.S_Voice54_Read_17;
            plan.hint=LocalData.S_Voice54_Read_18;
        }else if(Regex.IsMatch(q,LocalData.S_Voice54_Read_19)&&
                  !Regex.IsMatch(q,LocalData.S_Voice54_Read_20)){
            plan.label=LocalData.S_Voice54_Read_21;
            plan.hint=LocalData.S_Voice54_Read_22;
        }else if((fragment||source&&Regex.IsMatch(follow,LocalData.S_Voice54_Read_14))&&(trade||Regex.IsMatch(q,LocalData.S_Voice54_Read_23))){
            plan.label=LocalData.S_Voice54_Read_24;
            bool earlierSource=!material&&!source&&Regex.IsMatch(follow,LocalData.S_Voice54_Read_25);
            bool earlierNormal=!material&&!source&&Regex.IsMatch(follow,LocalData.S_Voice54_Read_26);
            bool lottery=source||earlierSource;
            bool regular=material||earlierNormal;
            plan.continuation=earlierSource||earlierNormal;
            if(Regex.IsMatch(q,LocalData.S_Voice54_Read_27))regular=false;
            if(Regex.IsMatch(q,LocalData.S_Voice54_Read_28))lottery=false;
            plan.hint=regular&&!lottery?LocalData.S_Voice54_Read_29:
                lottery&&!regular?LocalData.S_Voice54_Read_30:
                LocalData.S_Voice54_Read_31;
            if(peerConflict)plan.hint+=LocalData.S_Voice54_Read_32;
            plan.Add(book,LocalData.S_Voice54_Read_33,LocalData.S_Voice54_Read_34);
        }else if(q.Contains(LocalData.S_Voice54_Read_35)&&Regex.IsMatch(q,LocalData.S_Voice54_Read_36)&&!trade&&!Talk42.Currency(q)){
            plan.label=LocalData.S_Voice54_Read_37;
            plan.hint=LocalData.S_Voice54_Read_38;
            plan.Add(book,LocalData.S_Voice54_Read_33);
        }else if(trade){
            var venue=Regex.Match(q,LocalData.S_Voice54_Read_13);
            string field=venue.Success?venue.Value:ownMarket;
            plan.continuation=!venue.Success&&field!="";
            plan.label=LocalData.S_Voice54_Read_39;
            plan.hint=(plan.continuation?LocalData.S_Voice54_Read_40+field+LocalData.S_Voice54_Read_41:"")+
                LocalData.S_Voice54_Read_42;
            plan.Add(book,LocalData.S_Voice54_Read_33);
        }else if(Regex.IsMatch(q,LocalData.S_Voice54_Read_43)){
            plan.label=LocalData.S_Voice54_Read_44;
            plan.hint=LocalData.S_Voice54_Read_45;
            plan.Add(book,LocalData.S_Voice54_Read_46,LocalData.S_Voice54_Read_34);
        }else if(Regex.IsMatch(q,LocalData.S_Voice54_Read_47)||
            q.Length<=13&&q.Contains(LocalData.S_Voice54_Read_48)&&Regex.IsMatch(follow,LocalData.S_Voice54_Read_49)){
            plan.label=LocalData.S_Voice54_Read_50;
            plan.hint=LocalData.S_Voice54_Read_51;
            plan.Add(book,LocalData.S_Voice54_Read_52,LocalData.S_Voice54_Read_53,LocalData.S_Voice54_Read_54);
        }else if(q.Contains(LocalData.S_Voice54_Read_55)&&Regex.IsMatch(q,LocalData.S_Voice54_Read_56)){
            plan.label=LocalData.S_Voice54_Read_57;plan.hint=LocalData.S_Voice54_Read_58;
            plan.Add(book,LocalData.S_Voice54_Read_34);
        }else if(Regex.IsMatch(q,LocalData.S_Voice54_Read_59)){
            plan.label=LocalData.S_Voice54_Read_60;
            plan.hint=LocalData.S_Voice54_Read_61;
        }else if(Regex.IsMatch(q,LocalData.S_Voice54_Read_62)&&Regex.IsMatch(q,LocalData.S_Voice54_Read_63)){
            plan.label=LocalData.S_Voice54_Read_64;
            plan.hint=LocalData.S_Voice54_Read_65;
        }else return null;
        if((plan.label==LocalData.S_Voice54_Read_39||plan.label==LocalData.S_Voice54_Read_24)&&(q.Contains(LocalData.S_Voice54_Read_66)||ownMarket==LocalData.S_Voice54_Read_66&&!Regex.IsMatch(q,LocalData.S_Voice54_Read_67))&&
           (q.Contains(LocalData.S_Voice54_Read_55)||relay&&follow.Contains(LocalData.S_Voice54_Read_55))){
            var channel=book.refs.IndexOf(LocalData.S_Voice54_Read_33);
            plan.marketCardGap=channel<0||!book.Usable43(channel)||!book.answers[channel].Split('。','\n').Any(line=>line.Contains(LocalData.S_Voice54_Read_66)&&line.Contains(LocalData.S_Voice54_Read_55)&&!line.Contains(LocalData.S_Voice54_Read_68));
            if(plan.marketCardGap)plan.hint+=LocalData.S_Voice54_Read_69;
        }
        return plan;
    }
    void Add(Book b,params string[] names){
        refs=names.Select(n=>b.refs.IndexOf(n)).Where(b.Usable43).ToArray();
    }
}

static class PublicGame54 {


    internal static bool Context541(string s){
        return General(s)&&Regex.IsMatch(s,LocalData.S_Voice54_Context541_1)&&
            Regex.IsMatch(s,LocalData.S_Voice54_Context541_2)&&
            !Regex.IsMatch(s,LocalData.S_Voice54_Context541_3);
    }
    internal static bool General(string text){
        string s=Book.Key(text);
        if(Brain.Restricted(s.Replace(LocalData.S_Voice54_General_1,"").Replace(LocalData.S_Voice54_Read_55,""))||Brain.Manual(s)||Brain.Instruction54(s)||Brain.Sensitive(s))return false;
        return !Regex.IsMatch(s,LocalData.S_Voice54_General_2);
    }
    internal static bool Uncertain(string a){
        return Regex.IsMatch(a,LocalData.S_Voice54_Uncertain_1);
    }
    internal static bool CardClaim(Topic54 t,string a){
        if(t==null)return false;
        string clean=Regex.Replace(a,LocalData.S_Voice54_CardClaim_1,LocalData.S_Voice54_CardClaim_2);
        if(t.marketCardGap&&!Uncertain(clean))return true;
        foreach(var part in Regex.Split(clean,@"[。；！？\r\n]")){
            if(!part.Contains(LocalData.S_Voice54_Read_66)&&!t.marketCardGap)continue;
            if(Regex.IsMatch(part,LocalData.S_Voice54_CardClaim_3))return true;
        }
        return false;
    }
    internal static bool Clarify(Topic54 t,string q,string a){
        if(t!=null&&t.marketCardGap&&General(q)&&General(a)&&!CardClaim(t,a)&&Uncertain(a)&&!Regex.IsMatch(a,LocalData.S_Voice54_Clarify_1))return true;
        var claims=Regex.Replace(a,LocalData.S_Voice54_Clarify_2,"待确认");
        if(t==null||!General(q)||!General(a)||Regex.IsMatch(claims,LocalData.S_Voice54_Clarify_3))return false;
        if(t.label!=LocalData.S_Voice54_Read_24&&t.label!=LocalData.S_Voice54_Read_39&&t.label!=LocalData.S_Voice54_Read_44&&t.label!=LocalData.S_Voice54_Read_57)return false;
        return Regex.IsMatch(a,LocalData.S_Voice54_Clarify_4)&&!Regex.IsMatch(claims,LocalData.S_Voice54_Clarify_5);
    }
    static bool ValidSource(Book b,int id){
        return id>=0&&b.Usable43(id)&&Regex.IsMatch(b.refs[id],LocalData.S_Voice54_ValidSource_1);
    }
    static string Mark(Plan p,string q){
        return Row.Hash("public-rule54|"+p.id+"|"+p.second+"|"+q.Trim()+"|"+p.answer);
    }
    internal static void Seal(Book b,Plan p,string q,Topic54 t){
        if(t==null||p.social||p.operator35||p.reviewOnly||!p.native51||!b.baseline||!General(q)||!General(p.answer))return;
        if(!Brain.Restricted(q)&&!Brain.Restricted(p.answer))return;
        if(p.id>=0){
            if(!ValidSource(b,p.id)||p.second!=-1&&!ValidSource(b,p.second))return;
            if((b.refs[p.id]==LocalData.S_Voice54_Seal_1||p.second>=0&&b.refs[p.second]==LocalData.S_Voice54_Seal_1)&&t.label!=LocalData.S_Voice54_Read_44)return;
            if(t.label!=LocalData.S_Voice54_Read_24&&t.label!=LocalData.S_Voice54_Read_39&&t.label!=LocalData.S_Voice54_Read_44&&t.label!=LocalData.S_Voice54_Read_50&&t.label!=LocalData.S_Voice54_Read_57)return;
            if(t.label==LocalData.S_Voice54_Read_39&&p.id!=b.refs.IndexOf(LocalData.S_Voice54_Read_33)&&p.second!=b.refs.IndexOf(LocalData.S_Voice54_Read_33))return;
            if(CardClaim(t,p.answer)||Regex.IsMatch(p.answer,LocalData.S_Voice54_Seal_2))return;
        }else if(!Clarify(t,q,p.answer)||String.IsNullOrEmpty(p.help50))return;
        p.game54=Mark(p,q);
    }
    internal static bool Allowed(Plan p,string q){
        return p.game54!=""&&p.game54==Mark(p,q)&&p.native51&&!p.social&&!p.reviewOnly&&!p.operator35&&General(q)&&General(p.answer);
    }
}

sealed class Builds541 {
    internal sealed class Hit {
        public readonly List<int> ids=new List<int>();
        public readonly Dictionary<int,List<string>> passages=new Dictionary<int,List<string>>();
        public readonly List<string> names=new List<string>();
        public bool colloquial,follow;
        internal void Add(int id,string section){
            if(!passages.ContainsKey(id)){passages[id]=new List<string>();ids.Add(id);}
            if(!passages[id].Contains(section))passages[id].Add(section);
        }
        public string Cue(){
            return (follow?LocalData.S_Voice54_Cue_1:"")+
              (colloquial?LocalData.S_Voice54_Cue_2:
               LocalData.S_Voice54_Cue_3)+
              LocalData.S_Voice54_Cue_4;
        }
        public object Evidence(Book b,int id){
            List<string> lines;
            return !passages.TryGetValue(id,out lines)?b.Evidence(id):new{id=id,refId=b.refs[id],domain=b.sections[id],topic=b.topics[id],facts=lines.ToArray()};
        }
    }
    sealed class Section {
        public int id;
        public string text;
        public readonly List<KeyValuePair<int,string>> parent=new List<KeyValuePair<int,string>>();
    }
    readonly Dictionary<string,Section> source=new Dictionary<string,Section>();
    readonly string[] keys;
    public Builds541(Book b){
        Section previous=null;
        for(int i=b.Core43;i<b.answers.Count;i++){
            if(!b.Usable43(i)||!b.sections[i].StartsWith("02 "))continue;
            string body=b.facts[i][0].Replace("\r","");
            foreach(string part in Regex.Split(body,@"(?m)(?=^[\p{Lo}]{2,7}（[^，。\n]{1,16}）\s*$)")){
                string s=part.Trim();if(s=="")continue;
                bool head=Regex.IsMatch(s,@"^[\p{Lo}]{2,7}（[^，。\n]{1,16}）");
                var cur=new Section{id=i,text=s};
                if(!head&&s.StartsWith(LocalData.S_Voice54_Builds541_1)&&previous!=null)
                    cur.parent.Add(new KeyValuePair<int,string>(previous.id,previous.text));
                if(head)previous=cur;
                foreach(Match m in Regex.Matches(s,@"(?m)^•\s*([\p{Lo}]{2,8})　")){
                    string name=m.Groups[1].Value;
                    if(!source.ContainsKey(name))source[name]=cur;
                }
            }
        }
        if(source.ContainsKey(LocalData.S_Voice54_Builds541_2)&&source[LocalData.S_Voice54_Builds541_2].text.Contains(LocalData.S_Voice54_Builds541_3))source[LocalData.S_Voice54_Builds541_3]=source[LocalData.S_Voice54_Builds541_2];
        keys=source.Keys.OrderByDescending(s=>s.Length).ThenBy(s=>s,StringComparer.Ordinal).ToArray();
    }
    public int Count {get{return keys.Length;}}
    internal static string Expand(string normalized){
        return Regex.Replace(normalized,LocalData.S_Voice54_Expand_1,LocalData.S_Voice54_Builds541_2);
    }
    public Hit Lookup(string raw){
        if(String.IsNullOrWhiteSpace(raw)||raw.Length>220)return null;
        string q=Book.Key(raw);
        if(Regex.IsMatch(q,LocalData.S_Voice54_Lookup_1))return null;
        string expanded=Expand(q);
        bool common=q!=expanded;
        if(common)q=expanded;
        q=q.Replace(LocalData.S_Voice54_Lookup_2,LocalData.S_Voice54_Builds541_2).Replace(LocalData.S_Voice54_Lookup_3,LocalData.S_Voice54_Lookup_4).Replace(LocalData.S_Voice54_Lookup_5,LocalData.S_Voice54_Builds541_2).Replace(LocalData.S_Voice54_Lookup_6,LocalData.S_Voice54_Lookup_4);
        var hit=new Hit{colloquial=common};
        foreach(string name in keys){
            if(!q.Contains(name))continue;

            if(name==LocalData.S_Voice54_Lookup_7&&!Regex.IsMatch(q,LocalData.S_Voice54_Lookup_8))continue;
            if(name.StartsWith(LocalData.S_Voice54_Lookup_9)&&Regex.IsMatch(q,LocalData.S_Voice54_Lookup_10+name)&&!Regex.IsMatch(q,LocalData.S_Voice54_Lookup_11+name))continue;
            q=q.Replace(name," ");hit.names.Add(name);var cur=source[name];
            hit.Add(cur.id,cur.text);
            foreach(var parent in cur.parent)hit.Add(parent.Key,parent.Value);
        }
        return hit.ids.Count==0?null:hit;
    }
    public Hit For(string q,string prior){
        var direct=Lookup(q);
        if(direct!=null||String.IsNullOrWhiteSpace(prior)||q.Length>24)return direct;
        if(!Regex.IsMatch(Book.Key(q),LocalData.S_Voice54_For_1))return null;
        var old=Lookup(prior);
        if(old==null||old.names.Count!=1)return null;
        old.follow=true;return old;
    }
}

static class Presence541 {
    internal const string Voice=LocalData.S_Voice54_Voice_1;
    static bool StyleFeedback(string q){
        return Regex.IsMatch(q,LocalData.S_Voice54_StyleFeedback_1,RegexOptions.IgnoreCase);
    }
    internal static bool Restate(string q){
        return Regex.IsMatch(Book.Key(q),LocalData.S_Voice54_Restate_1);
    }
    internal static bool OtherEchoes(string q){
        if(Regex.IsMatch(q,LocalData.S_Voice54_OtherEchoes_1))return true;
        if(StyleFeedback(q)||Restate(q))return false;
        return !Regex.IsMatch(q,LocalData.S_Voice54_OtherEchoes_2);
    }
    internal static bool Vent(string q){
        if(Regex.IsMatch(q,LocalData.S_Voice54_Vent_1))return false;
        if(Regex.IsMatch(q,LocalData.S_Voice54_Vent_2))return true;
        return Regex.IsMatch(q,LocalData.S_Voice54_Vent_3)&&
            !Regex.IsMatch(q,LocalData.S_Voice54_Vent_4);
    }
    internal static string SkillGuide(Interaction54 skill,bool vent,bool askedForTest){
        string common=LocalData.S_Voice54_SkillGuide_1;
        if(vent)return common+LocalData.S_Voice54_SkillGuide_2;
        if(skill.peerOnly)return common+LocalData.S_Voice54_SkillGuide_3;
        if(skill.objection541&&!askedForTest)return common+LocalData.S_Voice54_SkillGuide_4;
        if(skill.reversed)return common+LocalData.S_Voice54_SkillGuide_5;
        return common+LocalData.S_Voice54_SkillGuide_6;
    }
    internal static string Cue(string question,string last,string[] delivered,Interaction54 skill,bool shared,string relation){
        var cues=new List<string>();
        if(Vent(question))return LocalData.S_Voice54_Cue_5;
        if(!String.IsNullOrEmpty(last)&&Restate(question))
            return LocalData.S_Voice54_Cue_6;
        if(StyleFeedback(question)&&(Rhythm.BriefRequest(question)||Regex.IsMatch(question,LocalData.S_Voice54_Cue_7)))
            return LocalData.S_Voice54_Cue_8;
        if(!String.IsNullOrEmpty(last)){
            if(Regex.IsMatch(last,@"[?？]$"))cues.Add(LocalData.S_Voice54_Cue_9);
            if(Regex.IsMatch(last,LocalData.S_Voice54_Cue_10))cues.Add(LocalData.S_Voice54_Cue_11);
            if(last.Length>62)cues.Add(LocalData.S_Voice54_Cue_12);
            if(skill!=null&&!skill.peerOnly&&skill.objection541&&skill.before541!=""&&Regex.IsMatch(skill.Check(last,false),LocalData.S_Voice54_Cue_13))
                return LocalData.S_Voice54_Cue_14;
        }
        if(delivered!=null&&delivered.Length>=2){
            var recent=delivered.Skip(delivered.Length-2).ToArray();
            if(recent.All(s=>Regex.IsMatch(s,"[?？]$")))cues.Add(LocalData.S_Voice54_Cue_15);
            if(recent.All(s=>Regex.IsMatch(s,LocalData.S_Voice54_Cue_16)))cues.Add(LocalData.S_Voice54_Cue_17);
        }
        if(StyleFeedback(question))
            cues.Add(last==""?LocalData.S_Voice54_Cue_18:LocalData.S_Voice54_Cue_19);
        else if(skill!=null&&skill.objection541&&!Regex.IsMatch(question,LocalData.S_Voice54_Cue_20))cues.Add(LocalData.S_Voice54_Cue_21);
        else if(skill!=null&&skill.reversed)cues.Add(LocalData.S_Voice54_Cue_22);
        else if(skill!=null&&!skill.supported)cues.Add(LocalData.S_Voice54_Cue_23);
        else if(shared&&(relation??"").Contains(LocalData.S_Voice54_Cue_24))cues.Add(LocalData.S_Voice54_Cue_25);
        else cues.Add(LocalData.S_Voice54_Cue_26);
        return String.Join("",cues);
    }
}

sealed class Download541 {
    public readonly int id;
    public readonly string platform;
    readonly string link;
    readonly string question;
    Download541(Book b,int i,string target,string q){
        id=i;platform=target;question=q;
        link=Address(b,i,target);
    }
    static string Address(Book b,int i,string target){
        if(b==null||!b.baseline||!b.World||b.atlas==null||!b.Usable43(i)||i!=1||b.refs[i]!=LocalData.S_Voice54_Address_1)return "";
        if(target!="pc"&&target!="android")return "";
        string prefix=target=="pc"?LocalData.S_Voice54_Address_2:LocalData.S_Voice54_Address_3;
        var src=Regex.Matches(b.facts[i][0],prefix+LocalData.S_Voice54_Address_4+target+@")(?=\s*[，。])");
        return src.Count==1&&b.facts[i][0].Contains(LocalData.S_Voice54_Address_5)?src[0].Groups[1].Value:"";
    }
    static string Device(string q){
        bool pc=Regex.IsMatch(q,LocalData.S_Voice54_Device_1);
        bool android=Regex.IsMatch(q,LocalData.S_Voice54_Device_2);
        bool apple=Regex.IsMatch(q,LocalData.S_Voice54_Device_3);
        if((pc?1:0)+(android?1:0)+(apple?1:0)!=1||Regex.IsMatch(q,LocalData.S_Voice54_Device_4))return "";
        return pc?"pc":android?"android":"ios";
    }
    static bool Request(string q){

        q=Regex.Replace(q,LocalData.S_Voice54_Request_1,"");
        q=Regex.Replace(q,LocalData.S_Voice54_Request_2,LocalData.S_Voice54_Request_3);
        string subject=Regex.Replace(q,LocalData.S_Voice54_Request_4,"");
        if(subject!="")return false;
        return q.Length<70&&Regex.IsMatch(q,LocalData.S_Voice54_Request_5)&&
           !Regex.IsMatch(q,LocalData.S_Voice54_Request_6);
    }
    static bool Safe(string q){
        return q!=""&&!Brain.Sensitive(q)&&!Brain.Manual(q)&&!Brain.Untrusted(q)&&!Brain.Restricted(q)&&!Regex.IsMatch(q,LocalData.S_Voice54_Safe_1);
    }

    internal static string DeviceQuestion(string original,Plan plan){
        if(String.IsNullOrEmpty(original)||plan==null||!plan.inquiry35||!plan.clarification||
            !Regex.IsMatch(plan.answer,LocalData.S_Voice54_DeviceQuestion_1))return "";
        string key=Book.Key(original);
        return Safe(key)&&Request(key)&&Device(key)==""?Row.Hash(key):"";
    }
    internal static Download541 AfterReminder(Book b,string question,string stamp,string reminder,ContextLine[] room){
        if(String.IsNullOrEmpty(stamp)||String.IsNullOrEmpty(reminder))return null;
        var pair=room.Where(x=>x.when==LocalData.S_Voice54_Resolve_3&&x.who==LocalData.S_Voice54_Resolve_4).Reverse().Take(2).ToArray();
        if(pair.Length!=2||Book.Key(pair[0].text)!=Book.Key(reminder)||Row.Hash(Book.Key(pair[1].text))!=stamp)return null;
        return Read(b,question,pair[1].text,new ContextLine[0]);
    }
    public static Download541 Read(Book b,string question,string own,ContextLine[] room){
        if(!b.baseline||b.atlas==null||b.refs.Count<=1||b.refs[1]!=LocalData.S_Voice54_Address_1||!b.Usable43(1))return null;
        string key=Book.Key(question);
        if(!Safe(key))return null;
        string target=Device(key);
        if(!Request(key)){
            if(target==""||!Regex.IsMatch(key,LocalData.S_Voice54_Read_70))return null;
            var prev=room.LastOrDefault(x=>x.when==LocalData.S_Voice54_Resolve_3&&x.who==LocalData.S_Voice54_Resolve_4);
            string earlier=Book.Key(prev!=null?prev.text:(own??""));
            if(!Request(earlier)||!Safe(earlier))return null;
        }
        return new Download541(b,1,target,question);
    }
    public static object PublicEvidence(Book b,int i){
        return new{id=i,refId=b.refs[i],topic=b.topics[i],facts=b.facts[i].Select(x=>Regex.Replace(x,LocalData.S_Voice54_PublicEvidence_1,LocalData.S_Voice54_PublicEvidence_2)).ToArray()};
    }
    public string Cue(){
        if(platform=="")return LocalData.S_Voice54_Cue_27;
        if(platform=="ios")return LocalData.S_Voice54_Cue_28;
        if(link=="")return LocalData.S_Voice54_Cue_29;
        return LocalData.S_Voice54_Cue_30+(platform=="pc"?LocalData.S_Voice54_Cue_31:LocalData.S_Voice54_Cue_32)+LocalData.S_Voice54_Cue_33;
    }
    public string Check(string a,bool fact,int cited,int second){
        if((platform=="ios"||platform=="")&&Regex.IsMatch(a,LocalData.S_Voice54_Check_18))
            return LocalData.S_Voice54_Check_19;
        if(link=="")return "";
        if(Regex.IsMatch(a,LocalData.S_Voice54_Check_20))
            return LocalData.S_Voice54_Check_21;
        if(!fact||cited!=id||second!=-1||!a.Contains(LocalData.S_Voice54_Check_22)||Device(Book.Key(a))!=platform||
            Regex.IsMatch(a,LocalData.S_Voice54_Check_23))
            return LocalData.S_Voice54_Check_24;
        return "";
    }
    public sealed class Receipt {
        readonly string prompt,body,full,key,stamp,owner,endpoint;
        readonly int source;
        public Receipt(Download541 authorization,string caption,Row row,string sender){
            prompt=authorization.question;body=caption;key=row.key;stamp=row.receipt;owner=sender;endpoint=authorization.link;source=authorization.id;
            full=caption+" "+endpoint;
        }
        public string Full {get{return full;}}
        public string CheckedCaption(WindowTurn t,Plan p,string q){
            if(t==null||t.row==null||t.bundle!=null||t.image51!=""||!p.native51||p.operator35||p.social||!p.noLearn||p.exploratory||
               p.reviewOnly||p.unresolved||p.id!=1||p.id!=source||p.second!=-1||p.game54!=""||p.public42!=""||p.person!=owner||t.person!=owner||
               t.row.key!=key||t.row.receipt!=stamp||String.IsNullOrEmpty(key)||p.answer!=full||q!=prompt||!Safe(q)||Brain.OutputIssue54(body)!="")return "";
            string device=Device(Book.Key(body));
            if(device!="pc"&&device!="android"||endpoint!=LocalData.S_Voice54_CheckedCaption_1+device||!body.Contains(LocalData.S_Voice54_Check_22))return "";
            return body;
        }
    }
    public void Attach(Plan p,Row row,string person){
        if(link==""||row.isolated||!row.Plain||!row.listed||String.IsNullOrEmpty(row.key)||String.IsNullOrEmpty(row.receipt)||person==""||
           p.social||p.operator35||p.exploratory||!p.native51||p.id!=id||p.second!=-1||Brain.OutputIssue54(p.answer)!=""||Check(p.answer,true,p.id,p.second)!="")return;
        p.download541=new Receipt(this,p.answer,row,person);
        p.noLearn=true;p.answer=p.download541.Full;
    }
}
