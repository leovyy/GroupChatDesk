using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Threading;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Web.Script.Serialization;

// One installation, one operator. Names are never inferred from message content.
static class Store52 {
    public static readonly string Dir=AppDomain.CurrentDomain.BaseDirectory;
    public static void Save(string path,string value){
        string tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try{
            var data=Encoding.UTF8.GetBytes(value);
            using(var fs=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
                fs.Write(data,0,data.Length);fs.Flush(true);
            }
            if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);
        }finally{if(File.Exists(tmp))File.Delete(tmp);}
    }
    public static string Protect(string s){
        return Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(s),null,DataProtectionScope.CurrentUser));
    }
    public static string Read(string path){
        return Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(File.ReadAllText(path)),null,DataProtectionScope.CurrentUser));
    }
}
sealed class Pilot52 {
    public static readonly string Path52=Path.Combine(Store52.Dir,"试运营.local");
    public static volatile Pilot52 Current=Load();
    public readonly string room,hash;
    public readonly int yuan;
    public readonly bool continuous;
    public bool Single{get{return room!="";}}
    public int Count{get{return Single?1:2;}}
    public string Title{get{return Single?room:LocalData.S_Pilot52_Title_1;}}
    public Pilot52(string name="",string id="",int daily=0,bool longRun=false){
        if(name==null||name.Length>160||name.Trim()!=name||name.Any(Char.IsControl)||
           (name==""?id!="":!Regex.IsMatch(id,"^[A-F0-9]{20}$"))||daily<0||daily>500)throw new FormatException();
        room=name;hash=id;yuan=daily;continuous=longRun;
    }
    // The explicit text-test button is the only one-step path. Preview, images,
    // extended or single-room sessions still display their complete separate notice.
    internal bool Quick54(int action,bool pictures,bool clips){
        return action==4&&!Single&&yuan==2&&!continuous&&!pictures&&!clips;
    }
    public bool Allows(int j,string name,string id){
        if(Single)return j==0&&name==room&&id==hash;
        return j==0&&name==LocalData.S_Pilot52_Allows_1&&id==LocalData.S_Pilot52_Allows_2||
               j==1&&name==LocalData.S_Pilot52_Allows_3&&id==LocalData.S_Pilot52_Allows_4;
    }
    public static bool Broken;
    public static Pilot52 Load(){
        try{
            if(!File.Exists(Path52))return new Pilot52(); // New installations stay offline.
            var a=Store52.Read(Path52).Split('\t');
            if(a.Length!=4)throw new FormatException();
            return new Pilot52(a[0],a[1],int.Parse(a[2]),bool.Parse(a[3]));
        }catch{Broken=true;return new Pilot52();}
    }
    public void Apply(){
        Store52.Save(Path52,Store52.Protect(room+"\t"+hash+"\t"+yuan+"\t"+continuous));
        Current=this;Broken=false;
    }
}

// Units are micro-yuan. The high tariff, no cache discounts, is deliberately conservative.
// Debit BEFORE opening a connection. An interrupted or unmetered request keeps its debit.
sealed class Cost52 {
    public static readonly Cost52 Local=new Cost52(Path.Combine(Store52.Dir,"每日用量.local"));
    readonly string file;
    static readonly object sync=new object();
    public volatile string warning="";
    public long last;
    public int day;
    public Cost52(string path){file=path;}
    public static int Day(DateTime t){return t.Year*10000+t.Month*100+t.Day;}
    public static long ReserveFor(string packet){
        return checked(2L*(Encoding.UTF8.GetByteCount(packet)+1024)+8L*620);
    }
    public static long Meter(string body,long fallback){
        try{
            var obj=(Dictionary<string,object>)new JavaScriptSerializer().DeserializeObject(body);
            var u=(Dictionary<string,object>)obj["usage"];
            int i=(int)u["prompt_tokens"],o=(int)u["completion_tokens"];
            return i>0&&o>=0?2L*i+8L*o:fallback;
        }catch{return fallback;}
    }
    long Change(int date,long delta,int cap,bool settle){
        lock(sync)try{
            using(var mutex=new Mutex(false,LocalData.S_Pilot52_Change_1)){
                try{if(!mutex.WaitOne(3000))throw new IOException();}catch(AbandonedMutexException){}
                try{
                    long used=0;int stamp=date;
                    if(File.Exists(file)){
                        var parts=File.ReadAllText(file).Split('|');
                        if(parts.Length!=3||Row.Hash(parts[0]+"|"+parts[1])!=parts[2])throw new IOException();
                        stamp=int.Parse(parts[0]);used=long.Parse(parts[1]);
                        if(used<0)throw new IOException();
                        if(settle&&stamp!=date)return used;
                        if(stamp>date)throw new IOException();
                        if(stamp<date)used=0;
                    }else if(settle)throw new IOException();
                    Interlocked.Exchange(ref last,used);day=date;
                    if(!settle&&delta>0&&(cap<=0||used+delta>1000000L*cap)){
                        warning=cap==0?"本机离线，已禁止模型请求":"当日预算不足，保留人工处理";
                        throw new ModelIssue(warning);
                    }
                    if(delta!=0){
                        used=checked(used+delta);
                        if(used<0)throw new IOException();
                        string data=date+"|"+used;Store52.Save(file,data+"|"+Row.Hash(data));
                        Interlocked.Exchange(ref last,used);
                        if(!settle)warning="";
                    }
                    return used;
                }finally{mutex.ReleaseMutex();}
            }
        }catch(ModelIssue){throw;}catch{warning="用量账本异常，暂停模型请求";throw new ModelIssue(warning);}
    }
    public void Load(){try{Change(Day(DateTime.Now),0,0,false);}catch(ModelIssue){}}
    // A rehearsal can share the daily meter from another process. Read through the
    // same mutex as Debit on a worker so the WinForms thread never waits on that lock.
    readonly object sampling54=new object();
    DateTime sampled54=DateTime.MinValue;
    System.Threading.Tasks.Task reader54;
    public System.Threading.Tasks.Task Refresh54(DateTime now){
        lock(sampling54){
            if(reader54!=null&&(!reader54.IsCompleted||now>=sampled54&&now-sampled54<TimeSpan.FromSeconds(5)))return reader54;
            sampled54=now;
            reader54=System.Threading.Tasks.Task.Run((Action)Load);
            return reader54;
        }
    }
    public void Debit(int date,long reserve,int cap){if(reserve<=0)throw new ArgumentException();Change(date,reserve,cap,false);}
    public void Finish(int date,long reserve,string response){Change(date,Meter(response,reserve)-reserve,0,true);}
}

// The only copy of an unanswered ticket on disk contains time, opaque room/player
// hashes, receipt and a fixed status. Never save the text, answer, model prompt or key.
sealed class Open52 {
    public string key,room,person,state;
    public long ticks;
    public Open52 Change(string status){return new Open52{key=key,room=room,person=person,state=status,ticks=ticks};}
    public string Line(){return String.Join("\t",key,room,person,state,ticks.ToString());}
    public static Open52 Parse(string line){
        var a=line.Split('\t');
        if(a.Length!=5||!Regex.IsMatch(a[0],@"^[a-f0-9]{12}-[01]-\d+-\d+$")||
           !Regex.IsMatch(a[1],"^[A-F0-9]{20}$")||!Regex.IsMatch(a[2],"^([A-F0-9]{20})?$")||
           !Regex.IsMatch(a[3],"^[一-龥]{1,12}$"))throw new FormatException();
        return new Open52{key=a[0],room=a[1],person=a[2],state=a[3],ticks=new DateTime(long.Parse(a[4])).Ticks};
    }
}
sealed class Inbox52 {
    readonly string file;
    readonly object gate=new object();
    readonly Dictionary<string,Open52> todo=new Dictionary<string,Open52>();
    readonly HashSet<string> held=new HashSet<string>();
    public volatile bool failed;
    int changes;
    public Inbox52(string path){
        file=path;
        try{
            if(File.Exists(file))foreach(string line in File.ReadLines(file)){
                if(line.Length==0)throw new FormatException();
                int k=line.LastIndexOf('|');
                if(k<=0||Row.Hash(line.Substring(0,k))!=line.Substring(k+1))throw new FormatException();
                Apply(line.Substring(0,k));changes++;
            }
        }catch{failed=true;}
    }
    public static bool Urgent(string kind){
        switch(kind){
            case "仅预览":case "待补答":case "待核对":case "缺口":case "转人工":case "暂停":case "参考预览":
            case "提交待确认":case "预算暂停":case "未读素材":case "身份未核实":case "模型异常":case "实回已暂停":case "疑似漏答":case "人工中":case "处理超时":case "中断未结":case "需核名单":case "心跳异常":return true;
            default:return false;
        }
    }
    public static string Classify(string kind,string why){
        if(kind!="待核对"&&kind!="仅预览")return kind;
        if(Regex.IsMatch(why,"回显|本人气泡|仍有原稿"))return "提交待确认";
        if(Regex.IsMatch(why,"预算|用量账本"))return "预算暂停";
        if(Regex.IsMatch(why,"超时|过时|等待过久"))return "处理超时";
        if(Regex.IsMatch(why,"画面功能未开启"))return "未读素材";
        if(Regex.IsMatch(why,"身份|昵称|头像"))return "身份未核实";
        if(Regex.IsMatch(why,"DeepSeek|调用上限|模型响应|处理异常"))return "模型异常";
        if(Regex.IsMatch(why,"实回已暂停"))return "实回已暂停";
        return kind;
    }
    internal static bool LooksLikeRequest(Row r){
        return r!=null&&r.Plain&&r.role=="玩家"&&
            (Regex.IsMatch(r.text,LocalData.S_Pilot52_LooksLikeRequest_1)||Rhythm.BriefRequest(r.text));
    }
    public static bool CheckSilent(Row r,string kind,string reason){
        return (kind=="旁听"||kind=="过滤")&&LooksLikeRequest(r)&&
            !Regex.IsMatch(reason,"不打扰|已经解决|已表示解决|对其他人说话|已处理|主动撤下");
    }
    static string Sign(string line){return line+"|"+Row.Hash(line)+Environment.NewLine;}
    void Apply(string s){
        if(s.StartsWith("H")||s.StartsWith("R")){
            string p=s.Substring(1);
            if(!Regex.IsMatch(p,"^[A-F0-9]{20}$"))throw new FormatException();
            if(s[0]=='H')held.Add(p);else held.Remove(p);
        }else if(s.StartsWith("-"))todo.Remove(s.Substring(1));
        else{var x=Open52.Parse(s);todo[x.key]=x;}
    }
    void Append(string s){
        lock(gate){
            if(failed)return;
            try{
                var bytes=Encoding.UTF8.GetBytes(Sign(s));
                using(var fs=new FileStream(file,FileMode.Append,FileAccess.Write,FileShare.Read)){
                    fs.Write(bytes,0,bytes.Length);fs.Flush(true);
                }
                Apply(s);
                if(++changes>2000+2*todo.Count+held.Count){
                    Store52.Save(file,String.Concat(held.Select(p=>Sign("H"+p)).Concat(todo.Values.Select(t=>Sign(t.Line())))));changes=0;
                }
            }catch{failed=true;}
        }
    }
    public void Hold(string p,bool yes){lock(gate)if(held.Contains(p)!=yes)Append((yes?"H":"R")+p);}
    public string[] Held(){lock(gate)return held.ToArray();}
    public Open52[] All(){lock(gate)return todo.Values.ToArray();}
    public int Count{get{lock(gate)return todo.Count;}}
    public void Done(string key){lock(gate)if(todo.ContainsKey(key))Append("-"+key);}
    public void Save(Open52 x){lock(gate){Open52 old;if(!todo.TryGetValue(x.key,out old)||old.state!=x.state)Append(x.Line());}}
    public int Flag(DateTime utc,string prefix,bool end){
        lock(gate){
            var lost=todo.Values.Where(t=>t.key.StartsWith(prefix)&&t.state=="处理中"&&(end||utc.Ticks-t.ticks>TimeSpan.FromSeconds(70).Ticks)).ToArray();
            foreach(var item in lost)Save(item.Change(end?"中断未结":"处理超时"));
            return lost.Length;
        }
    }
    public string[] Event(string prefix,string hash,string person,string receipt,string kind,DateTime utc){
        var keys=receipt.Split('+').Where(r=>Regex.IsMatch(r,@"^\d+$")).Select(r=>prefix+r).ToArray();
        foreach(string key in keys){
            if(kind=="处理中"||Urgent(kind))Save(new Open52{key=key,room=hash,person=person,state=kind,ticks=utc.Ticks});
            else if(kind=="本人回显"||kind=="答复预览"||kind=="旁听"||kind=="过滤"||kind=="忽略"||kind=="素材入队")Done(key);
        }
        return keys;
    }
}

sealed class Bridge52 {
    public Frame last;
    public IntPtr handle;
    public DateTime at;
    public int pending;
    public bool CanResume(Frame current,IntPtr window,DateTime now){
        if(last==null||handle!=window||!Cursor33.SameView(last,current)||now<at||now-at>TimeSpan.FromSeconds(20)||last.rows.Count<2)return false;
        int off=Frame.Offset(last,current);
        if(off<2||off>=current.rows.Count||current.rows.Select(r=>r.key).Distinct().Count()!=current.rows.Count)return false;
        var old=new HashSet<string>(last.rows.Select(x=>x.key));
        return old.Count==last.rows.Count&&!current.rows.Skip(off).Any(r=>old.Contains(r.key));
    }
}
