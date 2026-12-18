using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;


sealed class Cursor33 {
    readonly Queue<string> order=new Queue<string>();
    readonly HashSet<string> ids=new HashSet<string>();
    readonly Dictionary<string,DateTime> media=new Dictionary<string,DateTime>();
    public void Seed(Frame f){foreach(var r in f.rows)Mark(r.key);}
    public bool Known(string key){return ids.Contains(key);}
    public bool Mark(string key){
        if(!ids.Add(key))return false;
        order.Enqueue(key);while(order.Count>1800)ids.Remove(order.Dequeue());return true;
    }
    public static bool SameView(Frame a,Frame b){
        return a!=null&&b!=null&&a.bottom&&b.bottom&&a.group==b.group&&a.list.Size==b.list.Size&&Math.Abs(a.scale-b.scale)<.01;
    }
    public static bool Same(Row x,Row y){
        return x.key==y.key||x.Video&&y.Video&&x.handle!=""&&x.handle==y.handle&&x.ClipSeconds==y.ClipSeconds;
    }
    public static string Shape(Row r){return r.Video?"V"+r.ClipSeconds:r.type+"|"+r.text;}
    public int Recover(Frame prev,Frame now,DateTime last,DateTime at,bool allowBurst,out string mode){
        mode="";
        if(prev==null||!now.bottom||!prev.bottom||prev.group!=now.group)return -1;
        var off=Frame.Offset(prev,now);
        if(off>=0)return off;
        if(!SameView(prev,now)||now.rows.Count==0||at<last||at-last>TimeSpan.FromSeconds(20))return -1;

        var old=prev.rows.Last();
        var anchors=now.rows.Select((r,i)=>new{r,i}).Where(k=>Same(old,k.r)).ToArray();
        if(anchors.Length==1&&prev.rows.Count(r=>Same(old,r))==1){
            var n=anchors[0].i+1;
            if(now.rows.Skip(n).Any(r=>ids.Contains(r.key)))return -1;
            mode="尾行衔接";return n;
        }

        for(int n=Math.Min(prev.rows.Count,now.rows.Count-1);n>=2;n--){
            var oldTail=prev.rows.Skip(prev.rows.Count-n).ToList();
            if(oldTail.Where(x=>x.Plain&&x.text.Length>=4).Select(x=>x.text).Distinct().Count()<2)continue;
            if(!oldTail.Select(Shape).SequenceEqual(now.rows.Take(n).Select(Shape)))continue;
            if(now.rows.Skip(n).Any(x=>ids.Contains(x.key)||prev.rows.Any(y=>Shape(y)==Shape(x))))return -1;
            mode="文字衔接";return n;
        }

        if(!allowBurst||at-last>TimeSpan.FromSeconds(5)||now.rows.Count>9||now.rows.Any(x=>ids.Contains(x.key)))return -1;
        var active=now.rows.Where(x=>x.Plain||x.Media).ToList();
        if(!active.Any(x=>x.Media)||!active.Any(x=>x.Plain&&Bundles33.Question(x.text))||
            now.rows.Any(x=>!x.Plain&&!x.Media)||prev.rows.Select(Shape).SequenceEqual(now.rows.Select(Shape)))return -1;
        if(active.Any(x=>x.Plain&&prev.rows.Any(y=>y.Plain&&y.text==x.text))&&
                !(active.Any(x=>x.Video&&x.text.Contains("下载"))&&active.Any(x=>x.Media&&!x.Video)&&
                  !prev.rows.Any(x=>x.Video&&x.text.Contains("下载"))))return -1;
        mode="连续素材补采";return 0;
    }
    public bool Upgrade(Row r,DateTime now){
        if(!r.Video||r.handle==""||r.Binding("")=="")return false;
        string k=r.handle+"/"+r.Binding("")+"/"+r.ClipSeconds;
        foreach(var old in media.Where(p=>now-p.Value>TimeSpan.FromSeconds(45)).Select(p=>p.Key).ToArray())media.Remove(old);
        if(r.localClip==""){media[k]=now;return false;}
        return media.Remove(k);
    }
}

sealed class Bundle33 {
    public DateTime first,updated;
    public string owner;
    public readonly List<Task<string>> jobs=new List<Task<string>>();
    public readonly List<string> keys=new List<string>();
    public readonly List<string> receipts=new List<string>();
    public readonly List<string> types=new List<string>();
    public int version;
    public bool Ready {get{return jobs.All(t=>t.IsCompleted);}}
    public void Put(string key,Task<string> read,DateTime at,string label="",string type=""){
        int index=keys.IndexOf(key);
        if(index<0){
            if(jobs.Count>=4){jobs.RemoveAt(0);keys.RemoveAt(0);receipts.RemoveAt(0);types.RemoveAt(0);}
            keys.Add(key);jobs.Add(read);receipts.Add(label);types.Add(type);
        }else jobs[index]=read;
        updated=at;version++;
    }
    public int ReadCount{get{return jobs.Count(t=>t.Status==TaskStatus.RanToCompletion&&!String.IsNullOrEmpty(t.Result));}}
    public string ForQuestion(string q){
        bool audio=Regex.IsMatch(q,"视频|录屏|音效|声音|听|音乐|动图|这段");
        bool image=Regex.IsMatch(q,"截图|图上|图里|图片|这张|那张|第.张|抽奖券|一轮多少|十连");
        var items=new List<string>();
        for(int i=0;i<jobs.Count;i++){
            var value=jobs[i].Status==TaskStatus.RanToCompletion?jobs[i].Result??"":"";
            bool video=types[i]=="视频"||types[i]==""&&Regex.IsMatch(value,"^(视频|短视频)|声音观察");
            if(audio!=image&&audio!=video)continue;
            items.Add(value);
        }
        var ordinal=Regex.Match(q,@"第([一二三四1234])张");
        if(ordinal.Success){
            int index="一二三四1234".IndexOf(ordinal.Groups[1].Value)%4;
            return index<items.Count?items[index]:"";
        }
        if(items.Count>0&&Regex.IsMatch(q,"最后|最新"))return items.Last();
        if(items.Count>1&&Regex.IsMatch(q,LocalData.S_Stream33_ForQuestion_1))return "";
        return String.Join("\n",items.Where(v=>v!="").Distinct());
    }
    public string Snapshot(){
        return String.Join("\n",jobs.Where(t=>t.Status==TaskStatus.RanToCompletion).Select(t=>t.Result)
            .Where(v=>!String.IsNullOrEmpty(v)).Distinct());
    }
}


sealed class Bundles33 {
    readonly Dictionary<string,Bundle33> waiting=new Dictionary<string,Bundle33>();
    readonly Dictionary<string,Bundle33> previous=new Dictionary<string,Bundle33>();
    readonly Dictionary<string,WindowTurn> recent=new Dictionary<string,WindowTurn>();
    static bool Other(string text){return Regex.IsMatch(text,@"(别人|他|她|楼上|前面那位|群友|刚才那人)(刚才|刚|之前)?(发|贴|的).{0,9}(图|视频|录屏|那张|那段)");}
    static bool Unrelated(string text){return Other(text)||Regex.IsMatch(text,LocalData.S_Stream33_Unrelated_1);}
    public static bool Separate(string a,string b){
        if(Other(a)!=Other(b))return true;
        if(Regex.IsMatch(a,LocalData.S_Stream33_Separate_1))return false;
        bool strong=Regex.IsMatch(b,@"[？?]|多少|怎么|哪里|吗$|咋办|有没有");
        if(strong&&Regex.IsMatch(a,"[？?]|多少|怎么|哪里|吗$|咋办|有没有"))return true;
        if(strong&&a.Length>=8&&Regex.IsMatch(a,LocalData.S_Stream33_Separate_2))return true;
        if(Question(a)&&Unrelated(b))return true;
        return false;
    }
    public static bool Question(string text){
        if(Regex.IsMatch(text,"^(万一|要是).{0,13}呢[？?]?$"))return false;
        return Regex.IsMatch(text,LocalData.S_Stream33_Question_1);
    }
    static bool Points(string text){return Regex.IsMatch(text,LocalData.S_Stream33_Points_1);}
    public static bool CanBind(Row row){
        return !Unrelated(row.text)&&!row.isolated&&row.Plain&&row.role=="玩家"&&!Brain.Restricted(row.text)&&
           !Rhythm.Solved(row.text)&&Rhythm.SafeContext(row)&&(row.bubbles==null?Question(row.text):row.bubbles.Any(Question));
    }
    void Prune(DateTime at){
        foreach(var p in waiting.Where(x=>at-x.Value.updated>TimeSpan.FromSeconds(45)).Select(x=>x.Key).ToArray())waiting.Remove(p);
        foreach(var p in previous.Where(x=>at-x.Value.updated>TimeSpan.FromSeconds(45)).Select(x=>x.Key).ToArray())previous.Remove(p);
        foreach(var p in recent.Where(x=>at-x.Value.at>TimeSpan.FromSeconds(20)||x.Value.closed).Select(x=>x.Key).ToArray())recent.Remove(p);
    }
    public Bundle33 Claim51(string owner,string handle){
        Bundle33 b;
        if(!waiting.TryGetValue(owner,out b)||b.owner!=owner||b.keys.Count!=1||b.keys[0]!=handle)return null;
        waiting.Remove(owner);previous[owner]=b;return b;
    }
    public void Clear(){waiting.Clear();recent.Clear();previous.Clear();}
    public void Drop(string person){waiting.Remove(person);recent.Remove(person);previous.Remove(person);}
    public void Text(WindowTurn t,DateTime at){
        Prune(at);string p=t.person;
        if(p=="")return;
        if(!CanBind(t.row)){
            if(!Rhythm.SafeContext(t.row)||t.row.isolated||Rhythm.Solved(t.row.text)||Brain.Restricted(t.row.text))Drop(p);
            else if(Unrelated(t.row.text))Drop(p);

            return;
        }
        WindowTurn last;
        if(recent.TryGetValue(p,out last)&&last!=t){
            if(last.bundle!=null&&Points(t.row.text)&&at-last.at<=TimeSpan.FromSeconds(14)&&
               Regex.IsMatch(t.row.text,"刚才|还是这|刚发|同一|那张|那段|图上|图里|那声音"))t.bundle=last.bundle;
            recent.Remove(p);
        }
        Bundle33 b;
        if(waiting.TryGetValue(p,out b)){
            if(at>=b.first&&at-b.updated<=TimeSpan.FromSeconds(Points(t.row.text)?45:10)){
                waiting.Remove(p);t.bundle=b;
            }
        }
        if(t.bundle==null&&Regex.IsMatch(t.row.text,"刚才那(张|段)|同一(张|段)|还是这(张|段)|上张图|刚才的(截图|视频)|那(声音|音效|配乐)")&&
           previous.TryGetValue(p,out b)&&at>=b.updated)t.bundle=b;
        if(t.bundle!=null)previous[p]=t.bundle;
        recent[p]=t;
    }
    public bool Image(string p,string key,Task<string> read,DateTime at,bool upgrade=false,string label="",string type=""){
        if(p=="")return false;
        Prune(at);
        WindowTurn t;
        if(upgrade){
            Bundle33 original;
            if(recent.TryGetValue(p,out t)&&t.bundle!=null&&t.bundle.keys.Contains(key)){
                t.bundle.Put(key,read,at,label,type);return true;
            }
            if(waiting.TryGetValue(p,out original)&&original.keys.Contains(key))original.Put(key,read,at,label,type);
            return false;
        }
        if(recent.TryGetValue(p,out t)&&!t.closed&&at>=t.at&&at-t.at<=TimeSpan.FromSeconds(Points(t.row.text)?20:9)){
            if(upgrade&&(t.bundle==null||!t.bundle.keys.Contains(key)))return false;
            if(t.bundle==null)t.bundle=new Bundle33{owner=p,first=at};
            t.bundle.Put(key,read,at,label,type);previous[p]=t.bundle;return true;
        }
        Bundle33 b;
        if(!waiting.TryGetValue(p,out b)||at-b.first>TimeSpan.FromSeconds(45)){
            if(upgrade)return false;
            waiting[p]=b=new Bundle33{owner=p,first=at};
        }
        if(!upgrade||b.keys.Contains(key))b.Put(key,read,at,label,type);
        return false;
    }
    public static bool Settled(WindowTurn t,DateTime at){
        if(t.bundle!=null){
            if(at-t.first>=TimeSpan.FromSeconds(38))return true;
            return t.bundle.Ready&&(at-t.bundle.updated).TotalSeconds>=2.6&&(at-t.at).TotalSeconds>=3.5;
        }
        if(!CanBind(t.row))return true;
        return (at-t.at).TotalSeconds>=(Points(t.row.text)?6.5:3.6);
    }
}
