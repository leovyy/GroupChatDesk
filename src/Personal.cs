using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Collections.Generic;

partial class MemoryBank {

    class Change {
        public string role="",mode="",priority="",retire="",stop="";
    }
    const string roles=LocalData.S_Personal_roles_1;
    static string Mode(string s){return s==""?"":Regex.IsMatch(s,LocalData.S_Personal_Mode_1)?LocalData.S_Personal_Mode_2:LocalData.S_Personal_Mode_3;}
    static Change ParseSelf(string s){
        var c=new Change();if(Regex.IsMatch(s,"[?？]$")&&!Regex.IsMatch(s,"[,，。]"))return c;
        var text=Regex.Replace(Book.Key(s)+(Regex.IsMatch(s.TrimEnd(),"[?？]$")?"?":""),LocalData.S_Personal_ParseSelf_1,"");
        if(Disallowed(text)||Regex.IsMatch(text,LocalData.S_Personal_ParseSelf_2))return c;
        if(Regex.IsMatch(text,LocalData.S_Personal_ParseSelf_3+roles+LocalData.S_Personal_ParseSelf_4))text=LocalData.S_Personal_ParseSelf_5+text;
        bool mine=false;
        foreach(string piece in Regex.Split(text,@"[,。!！；;]")){
            if(Regex.IsMatch(piece,LocalData.S_Personal_ParseSelf_6)){mine=false;continue;}
            var role=Regex.Match(piece,LocalData.S_Personal_ParseSelf_7+roles+LocalData.S_Personal_ParseSelf_8);
            var drop=Regex.Match(piece,LocalData.S_Personal_ParseSelf_9+roles+LocalData.S_Personal_ParseSelf_10);
            if(drop.Success){c.retire=drop.Groups[1].Value;mine=true;continue;}
            if(role.Success){c.role=role.Groups[1].Value;mine=true;continue;}
            if(mine){
                role=Regex.Match(piece,LocalData.S_Personal_ParseSelf_11+roles+LocalData.S_Personal_ParseSelf_10);
                if(role.Success){c.role=role.Groups[1].Value;continue;}
            }
            var stop=Regex.Match(piece,LocalData.S_Personal_ParseSelf_12);
            if(stop.Success){c.stop=Mode(stop.Groups[1].Value);mine=true;continue;}
            var play=Regex.Match(piece,LocalData.S_Personal_ParseSelf_13);
            if(play.Success&&(mine||play.Groups[1].Value==LocalData.S_Personal_ParseSelf_5)){
                c.mode=Mode(play.Groups[2].Value);mine=true;
            }
            var pref=Regex.Match(piece,LocalData.S_Personal_ParseSelf_14);
            if(pref.Success&&(mine||pref.Groups[1].Value==LocalData.S_Personal_ParseSelf_5)){c.priority=pref.Groups[2].Value;mine=true;}
        }
        return c;
    }
    public static string Current(string profile,string q){
        var update=ParseSelf(q);
        var pieces=profile.Split('；').Where(s=>s!="").ToList();
        pieces.RemoveAll(s=>s.StartsWith(LocalData.S_Personal_Current_1)&&(update.role!=""||s==LocalData.S_Personal_Current_1+update.retire)||
            s.StartsWith(LocalData.S_Personal_Current_2)&&(update.mode!=""||s==LocalData.S_Personal_Current_2+update.stop)||
            s.StartsWith(LocalData.S_Personal_Current_3)&&update.priority!="");
        return String.Join("；",pieces);
    }
    string LastValue(string group,string person,string field){
        var prior=db.notes.Where(x=>x.group==group&&x.person==person&&x.field==field).OrderBy(x=>x.latest).LastOrDefault();
        return prior==null?"":prior.value;
    }
}
