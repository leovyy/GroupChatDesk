using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

class Memo {
    public string group,person,field,value;
    public long start,latest;
    public int count;
}
class JournalData {
    public int version=1;
    public Dictionary<string,string> terms51=new Dictionary<string,string>();
    public List<Chapter53> chapters53=new List<Chapter53>();
    public List<Moment41> life=new List<Moment41>();
    public long packed;
    public List<Memo> notes=new List<Memo>();
    public List<Memo> signals=new List<Memo>();
}
partial class MemoryBank {
    // No transcript, contact identifier or raw profile text is accepted as a stored field.
    readonly object gate=new object();
    readonly string file;
    readonly JavaScriptSerializer codec=new JavaScriptSerializer{MaxJsonLength=67108864};
    JournalData db=new JournalData();
    public bool Enabled=true,Learning=true;
    public string Warning="";
    static string Hash(string s){return Row.Hash(LocalData.S_Memory_Hash_1+s);}
    public MemoryBank(string path=null){
        file=path;
        if(path==null||!File.Exists(path))return;
        try{
            byte[] data=ProtectedData.Unprotect(File.ReadAllBytes(path),null,DataProtectionScope.CurrentUser);
            using(var z=new GZipStream(new MemoryStream(data),CompressionMode.Decompress))
            using(var r=new StreamReader(z,Encoding.UTF8)){
                var d=codec.Deserialize<JournalData>(r.ReadToEnd());
                if(d==null||d.version!=1||d.notes==null||d.notes.Any(x=>x==null||x.person==null||x.field==null||x.value==null||x.group==null))throw new InvalidDataException();
                if(d.terms51==null)d.terms51=new Dictionary<string,string>();
                if(d.signals==null)d.signals=new List<Memo>();
                if(d.signals.Any(x=>x==null||x.group==null||x.person==null||x.field==null||x.value==null||x.person.Length<5))throw new InvalidDataException();
                if(d.life==null)d.life=new List<Moment41>();
                if(d.life.Any(x=>!Valid41(x)))throw new InvalidDataException();
                if(d.chapters53==null)d.chapters53=new List<Chapter53>();
                if(d.chapters53.Any(c=>!Life53.Valid(c)))throw new InvalidDataException();
                db=d;
            }
            Compact(DateTime.UtcNow,false);
        }catch{Warning=LocalData.S_Memory_MemoryBank_1;Enabled=Learning=false;}
    }
    void Write(){
        if(file==null||Warning!="")return;
        try{
            byte[] s=Encoding.UTF8.GetBytes(codec.Serialize(db));
            using(var mem=new MemoryStream()){
                using(var z=new GZipStream(mem,CompressionLevel.Optimal,true))z.Write(s,0,s.Length);
                string tmp=file+".tmp";
                File.WriteAllBytes(tmp,ProtectedData.Protect(mem.ToArray(),null,DataProtectionScope.CurrentUser));
                if(File.Exists(file))File.Replace(tmp,file,null);else File.Move(tmp,file);
            }
        }catch{Warning=LocalData.S_Memory_Write_1;Enabled=Learning=false;}
    }
    static string Key(Memo m){return String.Join("|",m.group,m.person,m.field,m.value);}
    // Compaction is lossless for per-value counts and first/last observations. No TTL.
    public void Compact(DateTime now,bool force){
        lock(gate){
            if(Warning!=""||(!force&&(db.notes.Count+db.signals.Count+db.life.Count==0||now.Ticks-db.packed<TimeSpan.FromDays(7).Ticks)))return;
            var reduced=new List<Memo>();
            foreach(var g in db.notes.GroupBy(Key)){
                var m=g.First();m.count=g.Sum(x=>x.count);m.start=g.Min(x=>x.start);m.latest=g.Max(x=>x.latest);reduced.Add(m);
            }
            db.notes=reduced;db.packed=now.Ticks;Write();
        }
    }
    void Record(string group,string person,string field,string value,long ticks){
        if(String.IsNullOrEmpty(value))return;
        db.notes.Add(new Memo{group=group,person=person,field=field,value=value,count=1,start=ticks,latest=ticks});
    }
    static string Topic(string q){
        if(Regex.IsMatch(q,LocalData.S_Memory_Topic_1))return LocalData.S_Memory_Topic_2;
        if(Regex.IsMatch(q,LocalData.S_Memory_Topic_3))return LocalData.S_Memory_Topic_4;
        if(Regex.IsMatch(q,LocalData.S_Memory_Topic_5))return LocalData.S_Memory_Topic_6;
        if(Regex.IsMatch(q,LocalData.S_Memory_Topic_7))return LocalData.S_Memory_Topic_8;
        if(Regex.IsMatch(q,LocalData.S_Memory_Topic_9))return LocalData.S_Memory_Topic_10;
        if(Regex.IsMatch(q,LocalData.S_Memory_Topic_11))return LocalData.S_Memory_Topic_12;
        if(Regex.IsMatch(q,LocalData.S_Memory_Topic_13))return "登录问题";
        if(Regex.IsMatch(q,LocalData.S_Memory_Topic_14))return "组队经验";
        return "";
    }
    static string Alias(string q){
        q=Regex.Replace(Book.Key(q),LocalData.S_Memory_Alias_1,"");
        if(q.Length<4||q.Length>36||Regex.IsMatch(q,LocalData.S_Memory_Alias_2)||
            !Regex.IsMatch(q,LocalData.S_Memory_Alias_3))return "";
        return Hash(q);
    }
    static string Source(Book book,int i){return Hash(book.questions[i]+"\n"+book.answers[i]);}
    static bool Disallowed(string q){return q==""||q.Length>180||Brain.Manual(q)||Brain.Untrusted(q)||Brain.Restricted(q)||
        Regex.IsMatch(q,LocalData.S_Memory_Disallowed_1);}
    public void Observe(string room,string player,string raw,Plan plan,Book book,DateTime at,bool verified){
        if(String.IsNullOrEmpty(player)||plan==null||plan.noLearn||plan.kind=="人工中"||plan.kind=="转人工")return;
        string q=Regex.Replace(Book.Key(raw),LocalData.S_Memory_Observe_1,"");
        if(Disallowed(q))return;
        lock(gate){
            if(Warning!=""||!Enabled&&!Learning)return;
            string g=Hash(room),who=Hash(room+"|"+player);
            if(plan.kind=="过滤"||plan.kind=="待核对"){
                string reason=AuditReason(plan);
                if(Learning&&reason!=""&&!Noise(q)){
                    var category=Category(q,plan);
                    if(category!="未归类"&&category!="时效信息"&&Mark(g,who,reason,category,at.Ticks))Write();
                }
                return;
            }
            int before=db.notes.Count+db.signals.Count;
            if(plan.exploratory){
                if(Learning&&plan.unresolved&&!Noise(q)){
                    var subject=Category(q,plan);
                    if(subject!="时效信息"&&Mark(g,who,Gap,subject,at.Ticks))Write();
                }
                return;
            }
            if(plan.reviewOnly&&!PlainBanter(raw))return;
            if(plan.relation=="aside"&&plan.reason.Contains("不用接话"))return;
            Reflect(g,who,raw,q,plan,at.Ticks);
            Milestones(g,who,raw,at.Ticks);
            string topic=Topic(q);
            long time=at.Ticks;
            var self=ParseSelf(raw);
            string job=self.role,mode=self.mode;
            if(job==""&&self.retire!=""&&LastValue(g,who,"职业")==self.retire)job="已撤回";
            if(mode==""&&self.stop!=""&&LastValue(g,who,"玩法")==self.stop)mode="已撤回";
            string experience=self.mode!=""&&self.priority!=""?self.mode+"时更看重"+self.priority:"";
            if(plan.thread!=null&&plan.thread.topic!=""&&!plan.thread.inferred&&plan.thread.topic!="时效信息")topic=plan.thread.topic;
            if(Enabled){
                Record(g,who,"取舍",self.priority,time);Record(g,who,"职业",job,time);Record(g,who,"玩法",mode,time);
                if(Rhythm.Solved(raw)||plan.reason.Contains("玩家已表示解决"))Record(g,who,"进度","已解决",time);
                else if((plan.kind=="待补答"||plan.clarification||plan.reason.Contains("没说完"))&&topic!="")Record(g,who,"进度",topic,time);
            }
            if(Learning){
                Record(g,who,"经验",experience,time);
                if(plan.kind=="待补答"&&topic!=""&&!Noise(q)&&!Guidance.ClarifyAgain(q))Record(g,who,"缺口",topic,time);
                string key=Alias(q);
                if(verified&&!Noise(q)&&key!=""&&plan.kind=="可答"&&!plan.advice&&!plan.clarification&&plan.id>=0&&plan.second<0&&
                    !Brain.Restricted(book.questions[plan.id])&&book.Find(raw)<0)
                    Record(g,who,"问法"+key,Source(book,plan.id),time);
            }
            if(before==db.notes.Count+db.signals.Count)return;
            if(db.packed==0)db.packed=time;
            if(time-db.packed>=TimeSpan.FromDays(7).Ticks||(db.notes.Count+db.signals.Count)%100==0)Compact(at,true);else Write();
        }
    }
    public static Plan Recall(string question,string profile){
        if(Regex.IsMatch(Book.Key(question),LocalData.S_Memory_Recall_1)){
            var pref=Regex.Match(profile,@"个人更看重([^；]+)");
            return pref.Success?new Plan("可答","本人偏好 · 可能已变更"){answer="你之前说更看重"+pref.Groups[1].Value+"。",reviewOnly=true}:new Plan("旁听","缺少可核实的偏好");
        }
        if(!Regex.IsMatch(Book.Key(question),LocalData.S_Memory_Recall_2)||
            !Regex.IsMatch(question,LocalData.S_Memory_Recall_3))return null;
        var role=Regex.Match(profile,@"曾自述职业：([^；]+)");
        var play=Regex.Match(profile,@"曾自述玩法：([^；]+)");
        var values=new List<string>();
        if(role.Success)values.Add("玩"+role.Groups[1].Value);
        if(play.Success)values.Add("主要"+play.Groups[1].Value);
        if(values.Count==0)return new Plan("旁听","没有可核实的本人游戏偏好");
        return new Plan("可答","同群本人自述 · 可能已变更"){answer="你之前说"+String.Join("，",values)+"。",reviewOnly=true};
    }
    public int Suggest(string room,string text,Book b){
        string key=Alias(text);if(key==""||Disallowed(Book.Key(text)))return -1;
        lock(gate){
            if(!Learning||Warning!="")return -1;
            string g=Hash(room);var a=db.notes.Where(m=>m.group==g&&m.field=="问法"+key).ToArray();
            if(a.Select(x=>x.person).Distinct().Count()<2||a.Select(x=>x.value).Distinct().Count()!=1)return -1;
            for(int i=0;i<b.questions.Count;i++)if(Source(b,i)==a[0].value)return i;
            return -1;
        }
    }
    public string Profile(string room,string player,string text,DateTime now){
        string q=Book.Key(text);
        if(Disallowed(q))return "";
        lock(gate){
            if(Warning!="")return "";
            string g=Hash(room),p=Hash(room+"|"+player);
            var all=db.notes.Where(x=>x.group==g).ToList();
            var result=new List<string>();
            bool related=Regex.IsMatch(q,LocalData.S_Memory_Profile_1);
            if(Enabled){
                foreach(string name in new[]{"职业","玩法","进度","取舍"}){
                    var m=all.Where(x=>x.person==p&&x.field==name).OrderBy(x=>x.latest).LastOrDefault();
                    if(m==null||m.value=="已撤回")continue;
                    if(name=="取舍"){if(related)result.Add("个人更看重"+m.value);continue;}
                    if(name=="进度"){
                        if(m.value!="已解决"&&Regex.IsMatch(q,LocalData.S_Memory_Profile_2))result.Add("上次待确认："+m.value);
                    }else if(related)result.Add("曾自述"+name+"："+m.value);
                }
            }
            if(Enabled&&related){
                var stage=all.Where(m=>m.person==p&&m.field=="成长阶段").OrderBy(m=>m.latest).LastOrDefault();
                if(stage!=null&&stage.value!="已撤回"&&stage.latest<=now.Ticks&&now.Ticks-stage.latest<TimeSpan.FromDays(14).Ticks&&!Is(q,LocalData.S_Memory_Profile_3))
                    result.Add("本人近期自述阶段："+stage.value);
                if(Is(q,LocalData.S_Memory_Profile_4)&&!Is(q,LocalData.S_Memory_Profile_5)){
                    string habit=LastValue(g,p,"组队习惯");
                    if(habit==LocalData.S_Memory_Profile_6||habit==LocalData.S_Memory_Profile_7)result.Add("曾自述组队习惯："+habit);
                }
            }
            if(Learning&&related){
                var exp=all.Where(x=>x.field=="经验"&&x.person!=p)
                    .GroupBy(x=>x.person).Select(gp=>gp.OrderBy(x=>x.latest).Last())
                    .Where(x=>!all.Any(y=>y.person==x.person&&y.latest>x.latest&&
                        (y.field=="玩法"||y.field=="取舍")&&!x.value.Contains(y.value))).GroupBy(x=>x.value)
                    .Where(x=>x.Select(y=>y.person).Distinct().Count()>=2).OrderByDescending(x=>x.Max(y=>y.latest)).Take(2);
                foreach(var e in exp)result.Add(LocalData.S_Memory_Profile_8+e.Key);
            }
            return String.Join("；",result);
        }
    }
    public string Describe(Book book){
        lock(gate){
            if(Warning!="")return Warning;
            var lines=new List<string>();
            lines.Add((db.packed==0?"测试群暂无新增记忆":"测试群上次整理  "+new DateTime(db.packed,DateTimeKind.Utc).ToLocalTime().ToString("yyyy-MM-dd HH:mm")));
            foreach(var group in db.notes.GroupBy(x=>x.group)){
                lines.Add("\r\n"+(group.Key==LocalData.S_Memory_Describe_1?LocalData.S_Memory_Describe_2:group.Key==LocalData.S_Memory_Describe_3?LocalData.S_Memory_Describe_4:"演练群")+"    ·    "+group.Sum(x=>x.count)+" 次有效记录");
                foreach(var player in group.Where(x=>x.field=="成长阶段"||x.field=="组队习惯"||x.field=="职业"||x.field=="玩法"||x.field=="取舍"||x.field=="进度").GroupBy(x=>x.person)){
                    var facts=player.GroupBy(x=>x.field).Select(x=>x.Key+" "+x.OrderBy(y=>y.latest).Last().value);
                    lines.Add("成员 "+player.Key.Substring(0,5)+"    "+String.Join("    ",facts));
                }
                foreach(var e in group.Where(x=>x.field=="经验"||x.field=="缺口").GroupBy(x=>x.field+" · "+x.value))
                    lines.Add(e.Key+"    "+e.Select(x=>x.person).Distinct().Count()+" 位成员，累计 "+e.Sum(x=>x.count)+" 次");
                foreach(var a in group.Where(x=>x.field.StartsWith("问法")).GroupBy(x=>x.field)){
                    int n=a.Select(x=>x.person).Distinct().Count();
                    int i=Enumerable.Range(0,book.questions.Count).FirstOrDefault(x=>Source(book,x)==a.First().value);
                    string status=a.Select(x=>x.value).Distinct().Count()>1?"有冲突，停用":Source(book,i)!=a.First().value?"资料已变，停用":(n>=2?"检索加权":"观察中")+" · "+book.questions[i];
                    lines.Add("问法 "+a.Key.Substring(2,5)+"    "+n+" 人    "+status);
                }
            }
            return String.Join("\r\n",lines);
        }
    }
}
