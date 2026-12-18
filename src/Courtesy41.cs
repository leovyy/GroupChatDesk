using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;

sealed class Courtesy41 {
    public const string Guide=LocalData.S_Courtesy41_Guide_1;
    readonly Dictionary<string,DateTime> quiet=new Dictionary<string,DateTime>();
    DateTime steppedBack,lastEcho,lastSocial,activity;
    string lastPerson="";
    int ignored;
    readonly Dictionary<string,DateTime> mutual=new Dictionary<string,DateTime>();
    bool Warm(string p,DateTime now){
        DateTime t;return mutual.TryGetValue(p,out t)&&Recent(t,now,240)&&!Quiet(p,now);
    }
    public static bool Called(string line){
        return Regex.IsMatch(Book.Key(line),LocalData.S_Courtesy41_Called_1);
    }
    static bool Recent(DateTime at,DateTime now,int seconds){return at!=default(DateTime)&&at<=now&&(now-at).TotalSeconds<seconds;}
    public bool Quiet(string p,DateTime now){DateTime t;return quiet.TryGetValue(p,out t)&&now<t;}
    public void Back(string p,DateTime now,bool explicitStop=true){
        var until=now.AddMinutes(explicitStop?30:3);
        if(!Quiet(p,now)||until>quiet[p])quiet[p]=until;
        mutual.Remove(p);steppedBack=now;
    }
    public bool Stop(Row row,string p,DateTime now){
        if(!row.Plain||row.role!="玩家")return false;
        string q=Book.Key(row.text);
        if(!Regex.IsMatch(q,LocalData.S_Courtesy41_Stop_1))return false;
        if(!row.isolated&&row.listed&&(Called(q)||q.StartsWith(LocalData.S_Courtesy41_Stop_2)||Recent(lastEcho,now,100)&&lastPerson==p))Back(p,now);
        return true;
    }
    public void Echo(string p,Plan d,DateTime now){

        if(d.social&&d.audience==LocalData.S_Courtesy41_Echo_1&&d.timing41=="join"&&lastPerson==p&&Recent(lastEcho,now,90))mutual[p]=now;
        else if(!d.social)mutual.Remove(p);
        lastEcho=now;lastPerson=p;
        if(d.social){
            lastSocial=now;
            ignored=d.timing41=="join"&&d.audience==LocalData.S_Courtesy41_Echo_1?0:Math.Min(ignored+1,3);
        }else ignored=0;
    }
    public void Activity(DateTime now){activity=now;}
    public string Snapshot(string p,DateTime now,bool busy){
        var notes=new List<string>();
        if(Warm(p,now))notes.Add(LocalData.S_Courtesy41_Snapshot_1);
        if(Recent(lastSocial,now,65)&&lastPerson!=p)notes.Add(LocalData.S_Courtesy41_Snapshot_2);
        if(busy)notes.Add(LocalData.S_Courtesy41_Snapshot_3);
        if(Recent(lastEcho,now,90))notes.Add(lastPerson==p?LocalData.S_Courtesy41_Snapshot_4:LocalData.S_Courtesy41_Snapshot_5);
        if(ignored>=2&&Recent(lastSocial,now,240))notes.Add(LocalData.S_Courtesy41_Snapshot_6);
        if(Quiet(p,now))notes.Add(LocalData.S_Courtesy41_Snapshot_7);
        else if(Recent(steppedBack,now,300))notes.Add(LocalData.S_Courtesy41_Snapshot_8);
        return notes.Count==0?LocalData.S_Courtesy41_Snapshot_9:String.Join("。",notes);
    }
    public string Hold(WindowTurn t,Plan d,bool busy,DateTime now){
        if(d.kind!="可答")return "";
        bool direct=Called(t.row.text);
        if(Quiet(t.person,now)&&!direct)return LocalData.S_Courtesy41_Hold_1;
        if(d.audience==LocalData.S_Courtesy41_Hold_2||d.audience==LocalData.S_Courtesy41_Hold_3)return LocalData.S_Courtesy41_Hold_4;
        if(d.native51||direct||d.direct50&&(!busy||d.reviewed51))return "";
        bool continuation=d.audience==LocalData.S_Courtesy41_Echo_1&&lastPerson==t.person&&Recent(lastEcho,now,100);
        if(d.social&&!continuation){
            if(Recent(steppedBack,now,300))return LocalData.S_Courtesy41_Hold_5;
            if(busy)return LocalData.S_Courtesy41_Hold_6;
            if(d.intro43&&(d.audience==LocalData.S_Courtesy41_Echo_1||d.audience==LocalData.S_Courtesy41_Hold_7)&&
               (d.timing41=="join"||d.timing41=="wait")&&ignored<2)return "";
            if(Recent(lastSocial,now,Warm(t.person,now)?18:65)||ignored>=2&&Recent(lastSocial,now,240))return LocalData.S_Courtesy41_Hold_8;
            if(d.timing41==""||d.audience==LocalData.S_Courtesy41_Hold_9||d.audience=="")return LocalData.S_Courtesy41_Hold_10;
        }
        if(busy&&!continuation&&d.audience!=LocalData.S_Courtesy41_Hold_7&&d.audience!=LocalData.S_Courtesy41_Echo_1)return LocalData.S_Courtesy41_Hold_11;
        return "";
    }
    public bool Voluntary(WindowTurn t,Plan d){
        return !d.native51&&d.kind=="可答"&&!d.direct50&&!Called(t.row.text)&&(d.timing41=="wait"||d.social&&
            !(d.audience==LocalData.S_Courtesy41_Echo_1&&lastPerson==t.person&&Recent(lastEcho,t.at,100)));
    }
    public bool Waiting(WindowTurn t,Plan d,DateTime now){
        int seconds=d.social?(Warm(t.person,now)?4:ignored>0&&Recent(lastSocial,now,240)?9:7):5;
        return Voluntary(t,d)&&(now-t.at).TotalSeconds<seconds;
    }
    public bool Interrupted(WindowTurn t,Plan d){return Voluntary(t,d)&&activity>t.at;}
}
partial class Timeline {
    public bool Busy41(WindowTurn t){
        var group=lines.Where(x=>Math.Abs((x.at-t.at).TotalSeconds)<=20&&!x.row.isolated&&x.person!="").Select(x=>x.person).ToArray();
        return group.Length>=3&&group.Zip(group.Skip(1),(a,b)=>a!=b).Count(x=>x)>=2;
    }
    public Row[] Queued52(string p){return waiting.Where(t=>t.person==p).Select(t=>t.row).ToArray();}
    public void Withdraw41(string p){
        waiting.RemoveAll(t=>t.person==p);
        lines.RemoveAll(t=>t.person==p);
        if(media!=null)media.Drop(p);
        Barrier();
    }
}
partial class Brain {
    internal static string Nudge41(string q,ContextLine[] room,string[] sent){
        if(sent.Length!=0||room.Length==0||!Regex.IsMatch(Book.Key(q),LocalData.S_Courtesy41_Nudge41_1))return "";
        var x=room.Last();
        if(!x.adjacent41||x.who!=LocalData.S_Courtesy41_Nudge41_2||x.when!=LocalData.S_Courtesy41_Nudge41_3||String.IsNullOrEmpty(x.text)||!AtMe(x.text)||!MayHold(x.text)||
           !Regex.IsMatch(x.text,LocalData.S_Courtesy41_Nudge41_4)||
           !Regex.IsMatch(x.text,LocalData.S_Courtesy41_Nudge41_5)||
           Regex.IsMatch(x.text,LocalData.S_Courtesy41_Nudge41_6))return "";
        return x.text;
    }
    static Plan CourtesyRoute41(Dictionary<string,object> d,DraftLog audit){
        string t=Field(d,"timing");
        audit.timing41=(t=="join"||t=="wait"||t=="listen"||t=="retreat")?t:"";
        if(Field(d,"action")=="human")return null;
        string opening=Field(d,"opening");
        if(opening=="private"&&Field(d,"action")=="chat")return Listen(LocalData.S_Courtesy41_CourtesyRoute41_1);
        if(opening=="spark"&&t=="wait"&&Field(d,"action")=="chat"&&Field(d,"audience")=="aside")
            d["audience"]="group";
        if(t=="retreat")return Listen(LocalData.S_Courtesy41_CourtesyRoute41_2);
        if(t=="listen")return Listen(LocalData.S_Courtesy41_CourtesyRoute41_3);
        return null;
    }
}
