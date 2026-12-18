using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;

// A presentation preference is a bounded choice, never a sentence proposed by a player.
class Accent {
    public Sense41 life;
    public bool examples,compact,playful,beginner,solo,grouped,caution;
    public string label="";
    public string Instruction(){
        var hints=new List<string>();
        if(caution)hints.Add(LocalData.S_Growth_Instruction_1);
        if(beginner)hints.Add(LocalData.S_Growth_Instruction_2);
        if(examples)hints.Add(LocalData.S_Growth_Instruction_3);
        else if(compact)hints.Add(LocalData.S_Growth_Instruction_4);
        if(playful)hints.Add(LocalData.S_Growth_Instruction_5);
        if(solo)hints.Add(LocalData.S_Growth_Instruction_6);
        if(grouped)hints.Add(LocalData.S_Growth_Instruction_7);
        return hints.Count==0?"":LocalData.S_Growth_Instruction_8+String.Join("",hints);
    }
    public Plan Local(Plan p,Book b,string q,ThreadNote t,ContextLine[] context){
        if(!b.baseline||p.kind!="可答"||context.Any(x=>x.when=="之后")||p.clarification||p.second>=0||
            p.reason.Contains("纠正")||p.reason.Contains("补充"))return p;
        if(p.id>=0&&b.questions[p.id].StartsWith(LocalData.S_Growth_Local_1)&&
           !Regex.IsMatch(q,LocalData.S_Growth_Local_2)&&Regex.IsMatch(q,LocalData.S_Growth_Local_3)){
            if(examples||beginner)p.answer=LocalData.S_Growth_Local_4;
            else if(compact)p.answer=LocalData.S_Growth_Local_5;
        }
        if(p.id>=0&&b.questions[p.id].StartsWith(LocalData.S_Growth_Local_6)&&t.tried==""&&
           Regex.IsMatch(q,LocalData.S_Growth_Local_7)&&!Regex.IsMatch(q,LocalData.S_Growth_Local_8)){
            if(beginner||examples)p.answer=LocalData.S_Growth_Local_9;
        }
        if(p.advice&&t.topic=="组队经验"&&Regex.IsMatch(q,LocalData.S_Growth_Local_10)&&Regex.IsMatch(q,LocalData.S_Growth_Local_11)){
            if(solo)p.answer=LocalData.S_Growth_Local_12;
            if(grouped)p.answer=LocalData.S_Growth_Local_13;
        }
        if(playful&&p.reason.Contains("玩笑")&&Regex.IsMatch(q,LocalData.S_Growth_Local_14))p.answer=LocalData.S_Growth_Local_15;
        return p;
    }
}

partial class MemoryBank {
    // All clocks in the runtime are UTC. Bucket by local calendar day (China).
    static long Day(DateTime utc){return utc.AddHours(8).Date.Ticks;}
    const int Horizon=28;
    const string Explain="换说法", Brief="短问", Joke="轻松互动", Stuck="重复卡住", Gap="待补资料";
    static bool Is(string q,string re){return Regex.IsMatch(q,re);}
    static bool Noise(string q){
        return Is(q,LocalData.S_Growth_Noise_1);
    }
    static bool Fun(string q){
        return Is(q,LocalData.S_Growth_Fun_1);
    }
    static bool DirectAsk(string raw){
        return Is(raw,LocalData.S_Growth_DirectAsk_1);
    }
    static string Category(string q,Plan plan){
        if(Is(q,LocalData.S_Growth_Category_1))return LocalData.S_Growth_Category_2;
        if(Is(q,LocalData.S_Growth_Category_3))return LocalData.S_Growth_Category_4;
        if(Is(q,LocalData.S_Growth_Category_5))return LocalData.S_Growth_Category_6;
        if(Is(q,LocalData.S_Growth_Category_7))return "效率统计";
        string direct=ThreadNote.Topic(q);
        if(ThreadNote.Allowed(direct))return direct;
        if(plan.thread!=null&&plan.thread.carried&&!plan.thread.inferred&&ThreadNote.Allowed(plan.thread.topic))return plan.thread.topic;
        return "未归类";
    }
    // One daily vote per (room, anonymous member, signal, category). Counts never become facts.
    bool Mark(string g,string p,string kind,string subject,long time){
        long day=Day(new DateTime(time,DateTimeKind.Utc));
        if(db.signals.Any(x=>x.group==g&&x.person==p&&x.field==kind&&x.value==subject&&x.start==day))return false;
        db.signals.Add(new Memo{group=g,person=p,field=kind,value=subject,start=day,latest=time,count=1});
        return true;
    }
    static bool PlainBanter(string raw){
        return Fun(Regex.Replace(Book.Key(raw),LocalData.S_Growth_PlainBanter_1,LocalData.S_Growth_PlainBanter_2));
    }
    // Quarantined drafts only update operational counters. No text, alias, profile or claim is persisted here.
    static string AuditReason(Plan plan){
        if(plan.kind=="过滤"&&plan.reason.Contains("同群相同答复"))return "重复拟答";
        if(plan.kind!="待核对")return "";
        if(plan.reason.Contains("数字或单位"))return "数字退回";
        if(plan.reason.Contains("引用")&&!plan.reason.Contains("含指令"))return "引用退回";
        if(plan.reason.Contains("冲突说法")||plan.reason.Contains("二次核对未通过"))return "事实退回";
        return "";
    }
    static bool CheckSignal(Memo x){
        return x.field=="数字退回"||x.field=="引用退回"||x.field=="事实退回";
    }
    void Reflect(string g,string p,string raw,string q,Plan plan,long time){
        if(!Learning||Noise(q))return;
        string category=Category(q,plan);
        if(category=="时效信息")return;
        if(PlainBanter(raw)){Mark(g,p,Joke,"招呼",time);return;}
        if(Rhythm.Solved(raw)){Mark(g,p,"本人表示解决","不归因",time);return;}
        if(plan.relation=="aside")return;
        if(plan.reason.Contains("群友已经解答")||plan.reason.Contains("群友已答全")){
            Mark(g,p,"已有群友接话",category,time);return;
        }
        bool clarify=Is(q,LocalData.S_Growth_Reflect_1);
        bool retry=Is(q,LocalData.S_Growth_Reflect_2);
        if(category!="未归类"&&clarify)Mark(g,p,Explain,category,time);
        if(category!="未归类"&&retry)Mark(g,p,Stuck,category,time);
        if(plan.kind=="待补答"&&!clarify&&!retry&&DirectAsk(raw))Mark(g,p,Gap,category,time);
        if(category!="未归类"&&!clarify&&!retry&&q.Length<=10&&DirectAsk(raw)&&plan.kind=="可答"&&!plan.clarification)
            Mark(g,p,Brief,category,time);
    }
    void Milestones(string g,string p,string raw,long time){
        if(!Enabled||Noise(raw)||Is(raw,LocalData.S_Growth_Milestones_1))return;
        string text=Regex.Replace(Book.Key(raw),LocalData.S_Growth_Milestones_2,"");
        foreach(string s in Regex.Split(text,@"[,。!；;]")){
            string stage="",habit="";
            if(Is(s,LocalData.S_Growth_Milestones_3))stage="刚入门";
            else if(Is(s,LocalData.S_Growth_Milestones_4))stage=LocalData.S_Growth_Milestones_5;
            else if(Is(s,LocalData.S_Growth_Milestones_6))stage=LocalData.S_Growth_Milestones_7;
            else if(Is(s,LocalData.S_Growth_Milestones_8))stage="已撤回";
            if(Is(s,LocalData.S_Growth_Milestones_9))habit=LocalData.S_Growth_Milestones_10;
            else if(Is(s,LocalData.S_Growth_Milestones_11))habit=LocalData.S_Growth_Milestones_12;
            else if(Is(s,LocalData.S_Growth_Milestones_13)&&
              (s.Contains("单")?LocalData.S_Growth_Milestones_10:LocalData.S_Growth_Milestones_12)==LastValue(g,p,"组队习惯"))habit="已撤回";
            Record(g,p,"成长阶段",stage,time);Record(g,p,"组队习惯",habit,time);
        }
    }
    static IEnumerable<Memo> RecentSignals(IEnumerable<Memo> items,DateTime at){
        long day=Day(at);return items.Where(x=>x.start>day-TimeSpan.FromDays(Horizon).Ticks&&x.start<=day&&x.latest<=at.Ticks);
    }
    static bool Enough(IEnumerable<Memo> rows){
        // A single talkative person can't set the tone. Cap each person at two days.
        var v=rows.GroupBy(x=>x.person).Select(x=>x.Select(y=>y.start).Distinct().Take(2).Count()).ToList();
        return v.Count>=3&&v.Sum()>=5&&rows.Select(x=>x.start).Distinct().Count()>=2;
    }
    static string Theme(IEnumerable<Memo> rows){
        if(Enough(rows.Where(x=>x.field==Explain||x.field==Stuck)))return "多用例子";
        if(Enough(rows.Where(x=>x.field==Brief)))return "先说重点";
        return "日常";
    }
    static bool Twice(IEnumerable<Memo> items){return items.Select(x=>x.start).Distinct().Take(2).Count()==2;}
    public Accent Manner(string room,string player,string raw,ThreadNote thread,DateTime now){
        var a=new Accent();
        string q=Regex.Replace(Book.Key(raw),LocalData.S_Growth_PlainBanter_1,LocalData.S_Growth_PlainBanter_2);
        if(player==""||Noise(q)||Disallowed(q)||Is(q,LocalData.S_Growth_Manner_1))return a;
        lock(gate){
            if(Warning!="")return a;
            string g=Hash(room),p=Hash(room+"|"+player);
            var rows=Learning?RecentSignals(db.signals.Where(x=>x.group==g),now).ToList():new List<Memo>();
            var mine=rows.Where(x=>x.person==p&&Enabled);
            string topic=thread==null?"":thread.topic;
            bool fun=Fun(q);
            if(fun){
                a.playful=Twice(mine.Where(x=>x.field==Joke))||Enough(rows.Where(x=>x.field==Joke));
                if(a.playful)a.label="熟悉的玩笑";
                return a;
            }
            if(topic==""||topic=="时效信息"||topic==LocalData.S_Growth_Manner_2||topic==LocalData.S_Growth_Manner_3||topic==LocalData.S_Growth_Manner_4)return a;
            if(Enabled){
                var last=db.notes.Where(x=>x.group==g&&x.person==p&&x.field=="成长阶段"&&x.latest<=now.Ticks).OrderBy(x=>x.latest).LastOrDefault();
                a.beginner=last!=null&&last.value=="刚入门"&&now.Ticks-last.latest<TimeSpan.FromDays(14).Ticks&&!Is(q,LocalData.S_Growth_Manner_5);
                if(topic=="组队经验"&&!Is(q,LocalData.S_Growth_Manner_6)){
                    var habit=LastValue(g,p,"组队习惯");
                    a.solo=habit==LocalData.S_Growth_Milestones_10;a.grouped=habit==LocalData.S_Growth_Milestones_12;
                }
            }
            var close=rows.Where(x=>x.value==topic&&(x.field==Explain||x.field==Stuck));
            bool personal=Enabled&&Twice(close.Where(x=>x.person==p));
            bool shared=Enough(close);
            a.examples=personal||shared;
            var retries=rows.Where(x=>x.value==topic&&x.field=="重复拟答");
            if(Enabled&&Twice(retries.Where(x=>x.person==p))||Enough(retries))a.examples=true;
            var errors=rows.Where(x=>x.value==topic&&CheckSignal(x));
            a.caution=Enabled&&Twice(errors.Where(x=>x.person==p))||Enough(errors);
            a.compact=!a.beginner&&!a.examples&&!Is(q,LocalData.S_Growth_Manner_7)&&
                (Twice(mine.Where(x=>x.field==Brief))||Theme(rows)=="先说重点");
            a.label=a.caution?"优先保留原文":a.beginner?"新手分步":personal?"本人常追问，换个例子":shared?"同群常见卡点，举例":a.examples?"减少重复，换个讲法":a.compact?"简短直答":a.solo?LocalData.S_Growth_Manner_8:a.grouped?LocalData.S_Growth_Manner_9:"";
            return a;
        }
    }
    public string Diary(DateTime now){
        lock(gate){
            if(Warning!="")return Warning;
            var lines=new List<string>{LocalData.S_Growth_Diary_1,LocalData.S_Growth_Diary_2,""};
            if(!Learning)lines.Add(LocalData.S_Growth_Diary_3);
            var grouped=db.signals.Select(x=>x.group).Concat(db.notes.Where(x=>x.field=="成长阶段"||x.field=="组队习惯").Select(x=>x.group)).Distinct().ToArray();
            if(grouped.Length==0)lines.Add(LocalData.S_Growth_Diary_4);
            foreach(string g in grouped){
                var all=db.signals.Where(x=>x.group==g).ToArray();
                var r=RecentSignals(all,now).ToArray();
                var f=r.Where(x=>x.field==Joke);
                lines.Add((g==LocalData.S_Growth_Diary_5?LocalData.S_Growth_Diary_6:g==LocalData.S_Growth_Diary_7?LocalData.S_Growth_Diary_8:"模拟群")+LocalData.S_Growth_Diary_9+(Learning?Theme(r)+(Enough(f)?"，被点名时可接梗":""):"日常"));
                lines.Add("保留 "+all.Length+LocalData.S_Growth_Diary_10+r.Length+" 条，涉及 "+r.Select(x=>x.person).Distinct().Count()+LocalData.S_Growth_Diary_11);
                foreach(var h in r.GroupBy(x=>x.field).OrderByDescending(x=>x.Count()))
                    lines.Add("  "+h.Key+"    "+h.Count()+" 条，"+h.Select(x=>x.person).Distinct().Count()+" 人");
                foreach(var h in r.Where(x=>x.field==Gap||x.field==Explain||x.field==Stuck||CheckSignal(x)||x.field=="重复拟答").GroupBy(x=>x.value).OrderByDescending(x=>x.Select(y=>y.person).Distinct().Count()).ThenByDescending(x=>x.Count()).Take(8)){
                    var issues=h.Where(x=>x.field==Explain||x.field==Stuck);
                    string action=h.Any(x=>x.field==Gap)?"待核验原件，未写入知识库":"继续观察";
                    if(Enough(issues)&&Learning)action+=" · 同类问题优先举例";
                    if(Enough(h.Where(x=>x.field=="重复拟答"))&&Learning)action+=" · 改用例子，避免重复";
                    if(h.Any(CheckSignal))action+=Enough(h.Where(CheckSignal))&&Learning?" · 优先引用原文，保留单位":" · 核查引文和单位";
                    lines.Add("  → "+h.Key+"    "+h.Select(x=>x.person).Distinct().Count()+" 人    "+action);
                }
                foreach(var h in r.Where(x=>x.field==Explain||x.field==Stuck||x.field==Joke||x.field==Brief||CheckSignal(x)||x.field=="重复拟答").GroupBy(x=>x.person)){
                    var v=h.Where(x=>x.field==Explain||x.field==Stuck).GroupBy(x=>x.value).Where(x=>Twice(x)).Select(x=>x.Key+"用例子").ToList();
                    v.AddRange(h.Where(CheckSignal).GroupBy(x=>x.value).Where(x=>Twice(x)).Select(x=>x.Key+"优先保留原文"));
                    v.AddRange(h.Where(x=>x.field=="重复拟答").GroupBy(x=>x.value).Where(x=>Twice(x)).Select(x=>x.Key+"换种说法"));
                    if(Twice(h.Where(x=>x.field==Brief)))v.Add("简短直答");
                    if(Twice(h.Where(x=>x.field==Joke)))v.Add("受邀接梗");
                    if(v.Any()&&Enabled&&Learning)lines.Add("  成员 "+h.Key.Substring(0,5)+"    "+String.Join(" / ",v));
                }
                lines.Add("");
            }
            lines.Add(LocalData.S_Growth_Diary_12);
            return String.Join("\r\n",lines);
        }
    }
}
