using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;


sealed class Moment41 {
    public string group,person,topic,move,tone,last;
    public long first,latest;
    public bool endedAsQuestion;
    public int count;
}
sealed class Sense41 {
    public string[] past=new string[0];
    public string mood=LocalData.S_Life41_mood_1,habit="",style="";
    public string Label{get{return String.Join(" · ",new[]{past.Length>0?LocalData.S_Life41_Label_1:"",mood==LocalData.S_Life41_mood_1?"":mood,habit}.Where(x=>x!=""));}}
    public string Guide(){
        return LocalData.S_Life41_Guide_1+style+
            LocalData.S_Life41_Guide_2+
            (past.Length==0?LocalData.S_Life41_Guide_3:
            LocalData.S_Life41_Guide_4);
    }
}
partial class MemoryBank {
    static readonly string[] Subjects41={LocalData.S_Life41_Subjects41_1,LocalData.S_Life41_Subjects41_2,LocalData.S_Life41_Subjects41_3,LocalData.S_Life41_Subjects41_4,LocalData.S_Life41_Subjects41_5,LocalData.S_Life41_Subjects41_6,LocalData.S_Life41_Subjects41_7,LocalData.S_Life41_Subjects41_8,LocalData.S_Life41_Subjects41_9,LocalData.S_Life41_Subjects41_10,LocalData.S_Life41_Subjects41_11,LocalData.S_Life41_Subjects41_12,LocalData.S_Life41_Subjects41_13,LocalData.S_Life41_Subjects41_14,LocalData.S_Life41_Subjects41_15,LocalData.S_Life41_Subjects41_16,LocalData.S_Life41_Subjects41_17,LocalData.S_Life41_Subjects41_18,LocalData.S_Life41_Subjects41_19,LocalData.S_Life41_Subjects41_20};
    static readonly string[] Moves41={LocalData.S_Life41_Moves41_1,LocalData.S_Life41_Moves41_2,LocalData.S_Life41_Moves41_3,LocalData.S_Life41_Moves41_4,LocalData.S_Life41_Moves41_5,LocalData.S_Life41_Moves41_6,LocalData.S_Life41_Moves41_7,LocalData.S_Life41_Moves41_8,LocalData.S_Life41_Moves41_9,LocalData.S_Life41_Moves41_10,LocalData.S_Life41_Moves41_11,LocalData.S_Life41_Moves41_12,LocalData.S_Life41_Moves41_13,LocalData.S_Life41_Moves41_14,LocalData.S_Life41_Moves41_15,LocalData.S_Life41_Moves41_16,LocalData.S_Life41_Moves41_17,LocalData.S_Life41_Moves41_18,LocalData.S_Life41_Moves41_19};
    static readonly string[] Tones41={LocalData.S_Life41_Tones41_1,LocalData.S_Life41_Tones41_2,LocalData.S_Life41_Tones41_3,LocalData.S_Life41_Tones41_4,LocalData.S_Life41_mood_1};
    static bool Valid41(Moment41 x){
        return x!=null&&new[]{x.group,x.person,x.last}.All(s=>s!=null&&Regex.IsMatch(s,"^[A-F0-9]{20}$"))&&
            Subjects41.Contains(x.topic)&&Moves41.Contains(x.move)&&Tones41.Contains(x.tone)&&x.count>0&&
            x.first>0&&x.first<=x.latest&&x.latest<DateTime.MaxValue.AddDays(-1).Ticks&&
            Day(new DateTime(x.first))==Day(new DateTime(x.latest));
    }
    static string Target41(string room,Row r){
        if(String.IsNullOrWhiteSpace(room)||r==null||!r.Plain||!r.listed||r.isolated||r.Binding(room)==""||
            !String.IsNullOrEmpty(r.visual)||r.picture!=null||String.IsNullOrWhiteSpace(r.text))return "";
        var q=Regex.Replace(Book.Key(r.text),LocalData.S_Life41_Target41_1,"");
        if(Disallowed(q)||Noise(Regex.Replace(q,LocalData.S_Life41_Target41_2,""))||Is(q,LocalData.S_Life41_Target41_3))return "";
        return q;
    }
    static string Subject41(string q){
        if(Study43.Goal(q)!="")return LocalData.S_Life41_Subjects41_1;
        if(Is(q,LocalData.S_Life41_Subject41_1))return LocalData.S_Life41_Subjects41_3;
        if(Is(q,LocalData.S_Life41_Subject41_2))return LocalData.S_Life41_Subjects41_2;
        if(Is(q,LocalData.S_Life41_Subject41_3))return LocalData.S_Life41_Subjects41_7;
        if(Is(q,LocalData.S_Life41_Subject41_4))return LocalData.S_Life41_Subjects41_8;
        if(Is(q,LocalData.S_Life41_Subject41_5))return LocalData.S_Life41_Subjects41_9;
        var t=Topic(q);if(t!="")return t;
        if(Is(q,LocalData.S_Life41_Subject41_6))return LocalData.S_Life41_Subjects41_18;
        if(Is(q,LocalData.S_Life41_Subject41_7))return LocalData.S_Life41_Subjects41_4;
        if(Is(q,LocalData.S_Life41_Subject41_8))return LocalData.S_Life41_Subjects41_5;
        if(Is(q,LocalData.S_Life41_Subject41_9))return LocalData.S_Life41_Subjects41_6;
        return "";
    }
    static bool Hurt41(string q){return Is(q,LocalData.S_Life41_Hurt41_1);}
    static bool Toy41(string t){return t==LocalData.S_Life41_Subjects41_4||t==LocalData.S_Life41_Subjects41_5||t==LocalData.S_Life41_Subjects41_6;}
    static string Move41(Plan p,string t,string q){
        if(p.move50=="correct")return LocalData.S_Life41_Moves41_1;
        if(p.move50=="uncertain")return LocalData.S_Life41_Moves41_2;
        if(p.move50=="intro")return LocalData.S_Life41_Moves41_3;
        if(p.move50=="care"&&p.tone50==LocalData.S_Life41_Tones41_3)return LocalData.S_Life41_Moves41_4;
        if(p.help50!=""&&!p.clarification)return LocalData.S_Life41_Moves41_5;
        if(p.inquiry35||p.clarification){
            if(t==LocalData.S_Life41_Subjects41_7&&Is(p.answer,LocalData.S_Life41_Move41_1)&&Is(p.answer,LocalData.S_Life41_Move41_2)){
                if(Is(p.answer,LocalData.S_Life41_Move41_3))return Is(q,LocalData.S_Life41_Move41_4)?LocalData.S_Life41_Moves41_14:LocalData.S_Life41_Moves41_8;
                if(Is(p.answer,LocalData.S_Life41_Move41_5))return LocalData.S_Life41_Moves41_15;
            }
            return LocalData.S_Life41_Moves41_9;
        }
        if(p.social){
            if(t==LocalData.S_Life41_Subjects41_4){
                foreach(string motif in new[]{LocalData.S_Life41_Move41_6,LocalData.S_Life41_Move41_7,LocalData.S_Life41_Move41_8,LocalData.S_Life41_Move41_9})
                    if(p.answer.Contains(motif))return LocalData.S_Life41_Move41_10+motif+LocalData.S_Life41_Move41_11;
                if(Is(p.answer,LocalData.S_Life41_Move41_12))return LocalData.S_Life41_Moves41_12;
            }
            if(t==LocalData.S_Life41_Subjects41_5&&Is(p.answer,LocalData.S_Life41_Move41_13))return LocalData.S_Life41_Moves41_13;
            if(t==LocalData.S_Life41_Subjects41_6)return LocalData.S_Life41_Moves41_6;
            return LocalData.S_Life41_Moves41_7;
        }
        return p.advice?LocalData.S_Life41_Moves41_10:p.id>=0?LocalData.S_Life41_Moves41_11:LocalData.S_Life41_Moves41_7;
    }
    public bool Commit41(string room,Row r,Plan plan,Result35 result,DateTime now){
        if(result==null||!result.sent||plan==null||plan.operator35||plan.noLearn&&!plan.inquiry35||
            plan.kind!="可答"||String.IsNullOrWhiteSpace(plan.answer))return false;
        string q=Target41(room,r);
        if(q==""||plan.person!=r.Binding(room)||String.IsNullOrEmpty(r.key)||String.IsNullOrEmpty(r.receipt)||
            Brain.Sensitive(plan.answer)||Brain.Untrusted(plan.answer)||Brain.Manual(plan.answer))return false;
        string t=Subject41(q);if(t=="")t=plan.social?LocalData.S_Life41_Subjects41_19:LocalData.S_Life41_Subjects41_20;
        string move=Move41(plan,t,q);
        string tone=Hurt41(q)?LocalData.S_Life41_Tones41_3:!plan.social?LocalData.S_Life41_Tones41_1:Is(q,LocalData.S_Life41_Commit41_1)?LocalData.S_Life41_Tones41_2:
            Toy41(t)||plan.tone50==LocalData.S_Life41_Tones41_4||Is(q,LocalData.S_Life41_Commit41_2)?LocalData.S_Life41_Tones41_4:LocalData.S_Life41_mood_1;
        var group=Hash(room);var who=Hash(room+"|"+plan.person);
        string receipt=Hash(r.arrived.Ticks+"|"+r.receipt+"|"+r.key);
        lock(gate){
            if(!Enabled||!Learning||Warning!="")return false;
            var mine=db.life.Where(x=>x.group==group&&x.person==who);
            if(mine.Any(x=>x.last==receipt||x.latest>=now.Ticks))return false;
            bool asked=Regex.IsMatch(plan.answer.Trim(),"[?？]$");
            var m=mine.FirstOrDefault(x=>x.endedAsQuestion==asked&&Day(new DateTime(x.latest))==Day(now)&&x.topic==t&&x.move==move&&x.tone==tone);
            if(m==null){m=new Moment41{group=group,person=who,endedAsQuestion=asked,first=now.Ticks,topic=t,move=move,tone=tone};db.life.Add(m);}
            m.latest=now.Ticks;m.last=receipt;m.count++;
            Commit53(group,who,receipt,q,t,plan,now);
            Write();return Warning=="";
        }
    }
    public Sense41 SenseFor41(string room,Row r,DateTime now){
        var q=Target41(room,r);
        if(q=="")return null;
        lock(gate){
            if(!Enabled||!Learning||Warning!="")return null;
            string group=Hash(room),who=Hash(room+"|"+r.Binding(room));
            var mine=db.life.Where(x=>x.group==group&&x.person==who&&x.latest<=now.Ticks).OrderByDescending(x=>x.latest).ToList();
            if(mine.Count==0)return null;
            string t=Subject41(q);
            var s=new Sense41();
            var previous=mine.FirstOrDefault(x=>x.topic==t);
            if(previous!=null){
                var memories=new List<string>{previous.topic+LocalData.S_Life41_SenseFor41_1+previous.move};
                if(Toy41(t)){
                    var origin=mine.LastOrDefault(x=>x.topic==t&&x.move.StartsWith(LocalData.S_Life41_Move41_10));
                    if(origin!=null&&origin.move!=previous.move)memories.Add(LocalData.S_Life41_SenseFor41_2+origin.move);
                }
                s.past=memories.ToArray();
            }

            var recent=mine.Where(x=>now.Ticks-x.latest<TimeSpan.FromDays(60).Ticks).ToList();
            var jokes=recent.Where(x=>x.tone==LocalData.S_Life41_Tones41_4&&Toy41(x.topic)).Select(x=>Day(new DateTime(x.latest))).Distinct().Count();
            var help=recent.Where(x=>x.tone==LocalData.S_Life41_Tones41_1&&x.topic==t).Select(x=>Day(new DateTime(x.latest))).Distinct().Count();
            var last=mine[0];
            double minutes=(now.Ticks-last.latest)/(double)TimeSpan.TicksPerMinute;
            bool hurt=Hurt41(q);
            bool helpNow=t!=""&&!Toy41(t)||Is(q,LocalData.S_Life41_SenseFor41_3);
            if(hurt){s.mood=LocalData.S_Life41_SenseFor41_4;s.style=LocalData.S_Life41_SenseFor41_5;}
            else if(helpNow){
                s.mood=LocalData.S_Life41_Tones41_1;
                s.style=LocalData.S_Life41_SenseFor41_6;
                if(help>=2){s.habit=LocalData.S_Life41_SenseFor41_7;s.style+=LocalData.S_Life41_SenseFor41_8;}
                if(previous!=null&&previous.move.Contains(LocalData.S_Life41_SenseFor41_9))s.style+=LocalData.S_Life41_SenseFor41_10;
            }else if(minutes<45&&last.tone==LocalData.S_Life41_Tones41_3&&!Is(q,LocalData.S_Life41_SenseFor41_11)){
                s.mood=minutes<15?LocalData.S_Life41_Tones41_3:LocalData.S_Life41_SenseFor41_12;s.style=LocalData.S_Life41_SenseFor41_13;
            }else{
                if(minutes<30&&(last.tone==LocalData.S_Life41_Tones41_4||last.tone==LocalData.S_Life41_Tones41_2)){
                    s.mood=minutes<10?last.tone:LocalData.S_Life41_SenseFor41_14;s.style=minutes<10?LocalData.S_Life41_SenseFor41_15:LocalData.S_Life41_SenseFor41_16;
                }
                if(jokes>=2&&(Toy41(t)||Is(q,LocalData.S_Life41_SenseFor41_17))){
                    s.habit=LocalData.S_Life41_SenseFor41_18;s.style+=LocalData.S_Life41_SenseFor41_19;
                }
            }

            if(!helpNow&&!hurt&&QuestionHabit41(recent)){
                s.style+=LocalData.S_Life41_SenseFor41_20;
                s.habit+=(s.habit==""?"":" · ")+LocalData.S_Life41_SenseFor41_21;
            }
            if(previous!=null&&previous.move==LocalData.S_Life41_Moves41_1)s.style+=LocalData.S_Life41_SenseFor41_22;
            if(previous!=null&&previous.move==LocalData.S_Life41_Moves41_2)s.style+=LocalData.S_Life41_SenseFor41_23;
            return s.past.Length==0&&s.Label==""?null:s;
        }
    }
    static bool QuestionHabit41(IEnumerable<Moment41> mine){
        var latest=mine.OrderByDescending(x=>x.latest).Take(3).ToArray();
        return latest.Length==3&&latest.All(x=>x.endedAsQuestion&&x.tone==LocalData.S_Life41_Tones41_4)&&latest.Select(x=>Day(new DateTime(x.latest))).Distinct().Count()>=2;
    }
    public string LifeDiary41(DateTime now){
        lock(gate){
            if(Warning!="")return Warning;
            if(!Enabled||!Learning)return LocalData.S_Life41_LifeDiary41_1;
            var history=db.life.Where(x=>x.latest<=now.Ticks).OrderByDescending(x=>x.latest).ToList();
            if(history.Count==0)return LocalData.S_Life41_LifeDiary41_2;
            var start=new DateTime(history.Min(x=>x.first)).AddHours(8);
            int days=history.Select(x=>Day(new DateTime(x.latest))).Distinct().Count();
            var lines=new List<string>{LocalData.S_Life41_LifeDiary41_3+start.ToString("yyyy.MM.dd")+"   /   "+days+LocalData.S_Life41_LifeDiary41_4+history.Sum(x=>x.count)+LocalData.S_Life41_LifeDiary41_5};
            int habits=history.Where(x=>now.Ticks-x.latest<TimeSpan.FromDays(60).Ticks).GroupBy(x=>x.person).Count(g=>QuestionHabit41(g));
            if(habits>0)lines.Add(LocalData.S_Life41_LifeDiary41_6+habits+LocalData.S_Life41_LifeDiary41_7);
            foreach(var x in history.Take(12)){
                string id=x.group.Substring(0,4)+" · "+x.person.Substring(0,5);
                lines.Add(new DateTime(x.latest).AddHours(8).ToString("MM.dd HH:mm")+"   "+id+"   "+x.topic+LocalData.S_Life41_LifeDiary41_8+x.move+"。"+(x.count>1?" × "+x.count:"")+"   "+x.tone);
            }
            lines.Add(LocalData.S_Life41_LifeDiary41_9);
            return String.Join("\r\n",lines);
        }
    }
}
