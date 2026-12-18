using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

// One timeline per group, owned by its capture worker. No actual identifiers are serialized.
class ContextLine {
    public bool adjacent41;
    public string subject {get;set;}
    public string who {get;set;}
    public string text {get;set;}
    public string when {get;set;}
    public string[] bubbles {get;set;}
}
class WindowTurn {
    public readonly Retry42 retry42=new Retry42();
    public Row[] checked51;
    public int races51;
    public string image51="",answeredBy51="";public bool queue51;
    public Row row;
    public DateTime first,at;
    public string person;
    public int revision;
    public int count=1,attempts=0;
    public bool observed,closed;
    public Bundle33 bundle;
    public int MediaVersion{get{return bundle==null?0:bundle.version;}}
    public bool CanJoin(WindowTurn other,bool queued54=false){
        string a=ThreadNote.Topic(Book.Key(row.text)),b=ThreadNote.Topic(Book.Key(other.row.text));
        if(Bundles33.Separate(row.text,other.row.text)||bundle!=null&&Bundles33.Question(other.row.text))return false;
        if(a!=""&&b!=""&&a!=b&&Regex.IsMatch(row.text,"[?？]|怎么|咋|哪里|多少|吗$|呢$|怎么办|怎么弄|在哪"))return false;
        // If another model call still occupies the room, an unfinished sentence can arrive
        // in a second bubble before the first one is even scheduled. Do not hold the room open to wait for it.
        bool split=queued54&&(a==""||b==""||a==b)&&!Regex.IsMatch(row.text,@"[？?。！!]|怎么|哪里|什么|多久|咋|多少|为啥|几[点个]|能不能|有没有|吗$|呢$")&&
            !Regex.IsMatch(other.row.text,@"^(另外|换个|还有个|再问|对了|题外话|新的问题|我问的是|打断一下)|[＠@]|不用回|别插话|转人工");
        return !row.isolated&&!other.row.isolated&&!observed&&person==other.person&&count<5&&(other.at-at).TotalSeconds<=(split?8:4.5)&&
            (other.at-first).TotalSeconds<=8&&row.text.Length+other.row.text.Length < 195;
    }
    public bool Due(DateTime now,DateTime latest){
        double delay=Rhythm.Delay(row.text);
        return (now-first).TotalSeconds>=8||((now-at).TotalSeconds>=delay&&(now-latest).TotalSeconds>=1.25);
    }
}
static class Rhythm {
    public static double Delay(string raw){
        var q=Book.Key(raw);
        if(Regex.IsMatch(q,LocalData.S_Timing_Delay_1))return 4.2;
        if(Regex.IsMatch(raw.Trim(),@"[?？]$|怎么办$|怎么弄$|哪里搞$|咋整$|在哪$|吗$"))return 2.1;
        return q.Length<=9||Regex.IsMatch(q,@"[，,、…]$")?3.6:2.6;
    }
    public static int Backoff(int retries){return Math.Min(6000,700+Math.Min(8,retries)*650);}
    // These short requests often come without a question mark. This only changes
    // dispatch order, tracking, and possible context for an explicit same-person nudge.
    // It neither creates a draft nor preempts a model's decision to stay quiet.
    public static bool BriefRequest(string raw){
        if(String.IsNullOrWhiteSpace(raw)||raw.Length>72)return false;
        string q=Book.Key(raw);
        if(Regex.IsMatch(q,LocalData.S_Timing_BriefRequest_1))return false;
        return Regex.IsMatch(q,LocalData.S_Timing_BriefRequest_2)||
            Regex.IsMatch(q,LocalData.S_Timing_BriefRequest_3)||
            Regex.IsMatch(q,@"哪(刷|爆|掉|领|买|出|学|找|换|拿|接|下)(个|到|来|的|啊|呀|呢|好|哦|呗)*$|(?:能教教我|求指路|求解答|帮我看一下|求个办法|求解)$");
    }
    public static bool Solved(string s){
        if(Regex.IsMatch(s.Trim(),@"[?？]$"))return false;
        return Regex.IsMatch(Book.Key(s),@"^(噢|哦|好|嗯|啊|哈|行|懂|谢|了|的|啦|呀|，|,|我|已经)*(找到了|解决了|搞定了|明白了|弄好了|成功了|不用了|懂了|会了|可以了|知道了|没事了)(谢谢|感谢|啦|哈|哦|了|，|,|大佬|各位|啊)*$");
    }
    public static bool SafeContext(Row r){
        return r.role=="玩家"&&r.Plain&&r.text.Trim().Length>0&&r.text.Length<=180&&!Brain.Sensitive(r.text)&&
            !Brain.Manual(r.text)&&!Brain.Untrusted(r.text)&&!Regex.IsMatch(r.text,@"[@＠]|电话|私聊|加我|住址|邮箱|账号名|联系我|收货|微信号|真名|订单|身份证|发票|银行卡|群号|口令|学号|姓名|[a-zA-Z0-9_-]{10,}");
    }
    public static Row Copy(Row r,string txt){
        return new Row{type=r.type,key=r.key,receipt=r.receipt,arrived=r.arrived,text=txt,role=r.role,nick=r.nick,avatar=r.avatar,isolated=r.isolated,match=r.match,listed=r.listed,bubbles=r.bubbles,visual=r.visual,visionRead=r.visionRead};
    }
}
partial class Timeline {
    readonly string group;
    readonly List<WindowTurn> lines=new List<WindowTurn>();
    readonly List<WindowTurn> waiting=new List<WindowTurn>();
    public readonly Bundles33 media;
    public Timeline(string room,bool pictures):this(room){if(pictures)media=new Bundles33();}
    public int Pending{get{return waiting.Count;}}
    public int Revision{get;private set;}
    public DateTime Latest{get;private set;}
    public Timeline(string room){group=room;}
    public void Add(Row r,DateTime now){
        Revision++;Latest=now;Keep51(r);
        string who=r.Binding(group);pictures51.Remove(who);
        var t=new WindowTurn{revision=Revision,row=Rhythm.Copy(r,r.text),person=who,at=now,first=now};
        WindowTurn last=lines.LastOrDefault();
        if(who!=""&&last!=null&&last.CanJoin(t,Prioritize54&&media==null&&waiting.Count>=2&&last.row.listed&&t.row.listed)&&Rhythm.SafeContext(last.row)&&Rhythm.SafeContext(t.row)&&
           !Rhythm.Solved(r.text)&&!Rhythm.Solved(last.row.text)&&!Brain.Restricted(r.text)&&!Brain.Restricted(last.row.text)){
            var parts=(last.row.bubbles??new[]{last.row.text}).Concat(new[]{r.text}).ToArray();
            var read=last.row.visionRead;var receipts=last.row.receipt;
            last.row=Rhythm.Copy(r,last.row.text.TrimEnd()+"，"+r.text.TrimStart());
            last.row.receipt=receipts==""?r.receipt:receipts+"+"+r.receipt;
            last.revision=Revision;last.row.visionRead=last.row.visionRead??read;last.row.bubbles=parts;last.at=now;last.count++;if(media!=null)media.Text(last,now);return;
        }
        lines.Add(t);
        if(who!=""){waiting.Add(t);if(media!=null)media.Text(t,now);}
        Prune(now);
    }
    // If a player keeps typing during inference, carry their question into the newest
    // unsent turn. Never bridge a different speaker, an echo, a gap or a media boundary.
    public bool Fold51(WindowTurn a){
        int i=lines.IndexOf(a);
        if(i<0||i+1>=lines.Count||a.closed||a.bundle!=null||a.row.visionRead!=null||a.person=="")return false;
        var b=lines[i+1];
        if(!waiting.Contains(b)||b.closed||b.observed||b.bundle!=null||b.row.visionRead!=null||
           a.person!=b.person||a.row.isolated||b.row.isolated||!a.row.listed||!b.row.listed||
           a.revision+b.count!=b.revision||a.count+b.count>5||b.at<a.at||(b.at-a.first).TotalSeconds>16)return false;
        string head=Regex.Replace(a.row.text,LocalData.S_Timing_Fold51_1,LocalData.S_Timing_Fold51_2);
        bool ping=Regex.IsMatch(b.row.text,LocalData.S_Timing_Fold51_3);
        var clean=Rhythm.Copy(a.row,head);
        if(!Rhythm.SafeContext(clean)||!ping&&!Rhythm.SafeContext(b.row)||Brain.Restricted(head)||Brain.Restricted(b.row.text)||
           Rhythm.Solved(head)||Rhythm.Solved(b.row.text)||!ping&&Bundles33.Separate(head,b.row.text)||
           head.Length+b.row.text.Length>=176||Regex.IsMatch(head+"，"+b.row.text,"别回|别插话|不用回|问别人|不问你"))return false;
        var parts=(a.row.bubbles??new[]{a.row.text}).Concat(b.row.bubbles??new[]{b.row.text}).ToArray();
        var merged=Rhythm.Copy(b.row,ping?LocalData.S_Timing_Fold51_4+head:a.row.text.TrimEnd('，',' ')+"，"+b.row.text);
        merged.bubbles=parts;merged.receipt=a.row.receipt+"+"+b.row.receipt;
        b.row=merged;b.count+=a.count;b.first=a.first;
        lines.RemoveAt(i);a.closed=true;return true;
    }
    // Per-room receipts. Kept in memory only, never serialized into a model request.
    readonly List<Row> ledger51=new List<Row>();
    readonly Dictionary<string,Row> expected51=new Dictionary<string,Row>();
    readonly Dictionary<string,DateTime> pictures51=new Dictionary<string,DateTime>();
    void Keep51(Row r){
        ledger51.Add(Rhythm.Copy(r,r.text));
        if(ledger51.Count>128)ledger51.RemoveAt(0);
    }
    public bool AwaitEcho51 {get{return expected51.Count>0;}}
    public void Sent51(Row echo,string owner,string text,DateTime now){
        if(echo==null||!echo.Plain||echo.role!="本人"||echo.key==""||echo.text!=text)return;
        expected51[echo.key]=Rhythm.Copy(echo,text);
        pictures51.Remove(owner);
        if(Regex.IsMatch(text,"(截.{0,9}图|发.{0,8}(截图|张图|图片)|贴.{0,6}图|拍.{0,6}图|截.{0,7}界面)")&&!Regex.IsMatch(text,"别发|不要发|不用发|不用截|无需|别截|不需要"))pictures51[owner]=now;
    }
    public bool Own51(Row r){
        Row x;
        if(r.role!="本人"||!r.Plain||!expected51.TryGetValue(r.key,out x)||x.text!=r.text){
            Barrier();return false;
        }
        expected51.Remove(r.key);Keep51(r);
        if(lines.Count>0)lines.Last().observed=true;
        return true;
    }
    public bool Requested51(Row r,DateTime now){
        DateTime at;
        string p=r.Binding(group);
        return p!=""&&r.Media&&!r.Video&&r.listed&&!r.isolated&&r.key!=""&&r.handle!=""&&r.receipt!=""&&
            pictures51.TryGetValue(p,out at)&&now>=at&&now-at<=TimeSpan.FromSeconds(100)&&!waiting.Any(t=>t.person==p);
    }
    public bool Attach51(Row r,DateTime now){
        if(media==null||!Requested51(r,now))return false;
        string p=r.Binding(group);
        var b=media.Claim51(p,r.handle);
        if(b==null)return false;
        pictures51.Remove(p);
        var q=Rhythm.Copy(r,"这是你刚才要的截图，接着帮我看一下。");
        q.type="ChatTextItemView";q.handle=r.handle;
        var t=new WindowTurn{row=q,person=p,first=now,at=now,revision=++Revision,bundle=b,image51=r.handle,observed=true};
        Latest=now;lines.Add(t);waiting.Add(t);
        return true;
    }
    public static string Context51(Row r){
        var s=Regex.Replace(r.text,LocalData.S_Timing_Fold51_1,LocalData.S_Timing_Fold51_2);
        return Rhythm.SafeContext(Rhythm.Copy(r,s))?s:"";
    }
    public Row[] Tail51(WindowTurn t,int rev,ContextLine[] context){
        if(Revision!=rev||t.revision<=lastBarrier||t.bundle!=null||t.closed||t.row.isolated||!lines.Contains(t))return null;
        var later=lines.Where(x=>x.revision>t.revision).ToArray();
        var sent=context.Where(x=>x.when=="之后").ToArray();
        if(later.Length!=sent.Length||later.Length>6||rev-t.revision!=later.Sum(x=>x.count))return null;
        int ix=ledger51.FindLastIndex(r=>r.key==t.row.key);
        if(ix<0)return null;
        var tail=ledger51.Skip(ix+1).ToArray();
        if(tail.Length<1||tail.Length>14)return null;
        var peers=tail.Where(r=>r.role!="本人").ToArray();
        int n=0;
        for(int i=0;i<later.Length;i++){
            var x=later[i];
            if(x.person==""||!x.row.listed||x.row.isolated||x.bundle!=null||x.row.visionRead!=null||
               Context51(x.row)!=sent[i].text||Brain.Restricted(x.row.text)&&(!Adaptive541||!PublicGame54.Context541(x.row.text))||x.row.receipt==""||x.row.key=="")return null;
            var raw=x.row.bubbles??new[]{x.row.text};
            if(raw.Length!=x.count||n+raw.Length>peers.Length)return null;
            foreach(var s in raw){
                var row=peers[n++];
                if(row.text!=s||row.Binding(group)!=x.person||row.isolated||!row.listed||row.key==""||Context51(row)=="")return null;
            }
            if(peers[n-1].key!=x.row.key)return null;
        }
        return n==peers.Length?tail:null;
    }
    public void RememberAnswer51(WindowTurn t,Plan p,int rev,ContextLine[] snapshot){
        if(rev!=Revision||t.closed||p.kind!="旁听"||p.reason!="模型判断这道题已有回答")return;
        var after=snapshot.Where(x=>x.when=="之后"&&x.who!="当前玩家").ToArray();
        var rows=lines.Where(x=>x.revision>t.revision&&x.person!=t.person).ToArray();
        if(after.Length==1&&rows.Length==1&&t.revision>lastBarrier&&Context51(rows[0].row)==after[0].text)
            t.answeredBy51=rows[0].row.key;
    }
    public int Outstanding51 {get{return waiting.Count(x=>!x.closed);}}
    public bool Retain51(WindowTurn t,DateTime now){
        // A fresh, interrupted question gets its original place back ahead of later chit-chat.
        // The draft is discarded. We still require a full decision over the newest context.
        bool direct=Adaptive541&&Prioritize54&&media==null&&t.row.listed&&Demand(t.row.text);
        if(t.closed||t.attempts>=(direct?4:3)||t.bundle!=null||t.row.isolated||t.revision<=lastBarrier||
           now-t.first>=TimeSpan.FromSeconds(42)||!lines.Contains(t)||waiting.Contains(t))return false;
        t.checked51=null;
        // Keep order within a player when waiting for a stable view.
        int index=direct?0:waiting.FindIndex(x=>x.person==t.person);
        if(index<0)waiting.Add(t);else waiting.Insert(index,t);
        return true;
    }
    int lastBarrier;
    // A passive model verdict has no side effects. Another person's unrelated new turn
    // gets its own decision; it need not spend a second call on the already-closed discussion.
    public bool KeepPassive54(WindowTurn target,Plan plan,int rev){
        if(plan==null||plan.kind!="旁听"||!Prioritize54||rev==Revision||rev<target.revision||rev<lastBarrier||
            target.closed||target.bundle!=null||target.row.isolated||!target.row.listed||target.revision<=lastBarrier||
            !lines.Contains(target)||!(plan.reason=="群友之间的对话"||plan.reason=="对方已收尾"||plan.reason=="模型判断这道题已有回答"))return false;
        var later=lines.Where(x=>x.revision>rev).ToList();
        if(later.Count==0||later.Sum(x=>x.count)!=Revision-rev)return false;
        // Also finish an unambiguous non-question between peers when its author has
        // just sent a separate, still queued turn. That new turn keeps its own context.
        bool independent=Adaptive541&&media==null&&plan.reason=="群友之间的对话"&&!Demand(target.row.text)&&Context51(target.row)!=""&&
            later.Any(x=>x.person==target.person&&waiting.Contains(x)&&!x.closed);
        return later.All(x=>x.person!=""&&(x.person!=target.person||independent)&&x.row.listed&&!x.row.isolated&&x.bundle==null&&
            Context51(x.row)!=""&&!Regex.IsMatch(x.row.text,LocalData.S_Timing_KeepPassive54_1));
    }
    public bool ChangedSince(WindowTurn target,int rev){
        if(rev==Revision)return false;
        if(lastBarrier>rev||target.row.isolated||!lines.Contains(target))return true;
        string a=ThreadNote.Topic(Book.Key(target.row.text));
        if(a=="")return true;
        foreach(var x in lines.Where(y=>y.revision>rev)){
            string b=ThreadNote.Topic(Book.Key(x.row.text));
            if(x.person==target.person||x.row.isolated||!Rhythm.SafeContext(x.row)||b==""||a==b||
                !Regex.IsMatch(x.row.text,"[?？]$")||Regex.IsMatch(x.row.text,"[，,。；;！!]|也|但是|不过|对了|可以|不行|上面|那个|这样|你|他|同样|一样"))return true;
        }
        return false;
    }
    public event Action OnBarrier;
    public void Barrier(){
        pictures51.Clear();expected51.Clear();ledger51.Clear();lastBarrier=++Revision;
        if(lines.Count>0)lines.Last().observed=true;
        if(OnBarrier!=null)OnBarrier();
    }
    void Prune(DateTime now){
        lines.RemoveAll(x=>(now-x.at).TotalSeconds>75);
        if(lines.Count>256)lines.RemoveRange(0,lines.Count-256);
    }
    // Dispatch order only. No utterance is classified as a reply, dismissed, merged or removed
    // by this scheduler. Same-player order and the original 52s follow-up cutoff apply.
    public bool Prioritize54;
    public bool Adaptive541;
    public bool Brief541;
    bool Demand(string text){return Need54.IsMatch(text)||Brief541&&Rhythm.BriefRequest(text);}
    public bool MayRecall541(WindowTurn t){
        return t!=null&&Brief541&&Adaptive541&&Prioritize54&&media==null&&t.bundle==null&&!t.closed&&
            t.person!=""&&t.row.listed&&!t.row.isolated&&t.revision>lastBarrier&&lines.Contains(t)&&
            !lines.Any(x=>x.person==t.person&&x.revision>t.revision);
    }
    static readonly Regex Need54=new Regex(LocalData.S_Timing_Need54_1,RegexOptions.Compiled);
    int Front54(DateTime now){
        if(!Prioritize54||media!=null||waiting.Count<3||(now-waiting[0].first).TotalSeconds<6)return -1;
        // Under a sustained burst keep FIFO for turns approaching their time limit.
        if(waiting.Count>=6&&(now-waiting[0].first).TotalSeconds>=27)return -1;
        int pick=-1;
        double best=Double.NegativeInfinity;
        var heads=new Dictionary<string,int>();
        for(int i=0;i<Math.Min(32,waiting.Count);i++){
            var item=waiting[i];
            if(item.closed||item.bundle!=null||item.row.isolated||!item.row.listed||item.person==""||item.revision<=lastBarrier)break;
            if(!heads.ContainsKey(item.person))heads.Add(item.person,i);
            int at=heads[item.person];var first=waiting[at];
            if(!first.Due(now,Latest))continue;
            double age=(now-first.first).TotalSeconds;
            bool demand=Demand(item.row.text)||item.attempts>0;
            // The oldest messages cannot be postponed repeatedly at peak load.
            double score=age+(age>=46?80:demand?30:0);
            if(score>best){best=score;pick=at;}
        }
        return pick;
    }
    public WindowTurn Next(DateTime now){
        Prune(now);
        int pick=Front54(now);
        if(pick>=0){
            var lead=waiting[pick];waiting.RemoveAt(pick);lead.observed=true;return lead;
        }
        var block=new HashSet<string>();
        for(int i=0;i<waiting.Count;i++){
            var t=waiting[i];
            if(!block.Add(t.person))continue;
            if(!t.Due(now,Latest)||media!=null&&!Bundles33.Settled(t,now)){if(media==null)return null;continue;}
            waiting.RemoveAt(i);t.observed=true;return t;
        }
        return null;
    }
    public ContextLine[] Context(WindowTurn target,DateTime now,Func<string,bool> excluded){
        Prune(now);
        var names=new Dictionary<string,string>();var result=new List<ContextLine>();
        var eligible=lines.Where(x=>x!=target&&!x.row.isolated&&x.person!=""&&!excluded(x.person)&&x.image51==""&&Context51(x.row)!=""&&
            (x.at-target.at).TotalSeconds<=55).ToList();
        int targetIx=lines.IndexOf(target);
        if(target.row.isolated||targetIx<0)return result.ToArray();
        var following=eligible.Where(x=>lines.IndexOf(x)>targetIx).Reverse().ToArray();
        var after=following.Where(x=>x.person==target.person&&Rhythm.Solved(x.row.text))
            .Concat(following.Where(x=>x.person==target.person).Take(2)).Concat(following)
            .Distinct().Take(6).OrderBy(x=>lines.IndexOf(x)).ToArray();
        // Reserve earlier turns from the same speaker even when the group is busy.
        var previous=eligible.Where(x=>lines.IndexOf(x)<targetIx).Reverse().ToArray();
        var before=previous.Where(x=>x.person==target.person).Take(2).Concat(previous)
            .Distinct().Take(6-after.Length).OrderBy(x=>lines.IndexOf(x));
        foreach(var x in before.Concat(after)){
            if(x.person!=target.person&&!names.ContainsKey(x.person))names[x.person]="群友"+(names.Count+1);
            string speaker=x.person==target.person?"当前玩家":names[x.person];
            result.Add(new ContextLine{adjacent41=targetIx>0&&lines[targetIx-1]==x&&x.revision+1==target.revision&&(target.at-x.at).TotalSeconds<=16,subject=x.answeredBy51!=""&&x.answeredBy51==target.row.key?"当前玩家刚答清这道题":ThreadNote.Topic(Book.Key(x.row.text)),who=speaker,text=Context51(x.row),bubbles=x.row.bubbles==null?null:x.row.bubbles.Select(y=>Regex.Replace(y,LocalData.S_Timing_Fold51_1,LocalData.S_Timing_Fold51_2)).ToArray(),when=lines.IndexOf(x)<targetIx?"之前":"之后"});
        }
        return result.ToArray();
    }
    public static bool Closed(ContextLine[] context){
        foreach(var x in context.Where(x=>x.when=="之后"&&x.who=="当前玩家")){
            if(Rhythm.Solved(x.text))return true;
            if(Regex.IsMatch(x.text,"[?？]|怎么办|吗$|怎么|哪里|求助"))return false;
        }
        return false;
    }
}
class LinkState {
    public string bound;public int failures;
    public bool Accept(string id){if(bound==null)bound=id;return bound==id;}
    public int Retry(){if(failures<1000)failures++;return Rhythm.Backoff(failures);}
    public void Ready(){failures=0;}
}
