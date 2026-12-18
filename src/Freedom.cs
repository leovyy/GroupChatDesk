using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;

partial class Brain{
    sealed class CurrentTurn {
        public string floor {get;set;}
        public object previousExchange {get;set;}
        internal bool barDiscussed42;
        public string visual {get;set;}
        public object state {get;set;}
        public string[] sharedHistory {get;set;}
        public string[] deliveredByMe {get;set;}
        public CurrentTurn(){sharedHistory=new string[0];deliveredByMe=new string[0];}
        public string openQuestion {get;set;}
        public string[] bubbles {get;set;}
    }
    static bool IsSocial(string act){
        return act=="chat"||act=="banter"||act=="greet"||act=="intro";
    }
    const string FlowGuide=LocalData.S_Freedom_FlowGuide_1;
    static bool TurnMath(string q,object thread,out string answer){
        var t=thread as CurrentTurn;
        if(t!=null&&t.bubbles!=null&&t.bubbles.Length>1){
            return Arithmetic(t.bubbles.Last(),out answer);
        }
        return Arithmetic(q,out answer);
    }
    static string MathShape(string s){
        return Book.Key(s).Replace('加','+').Replace('减','-').Replace('乘','*').Replace('×','*');
    }
    static bool ValidSum(string reply,string expected,string question,object thread){
        var s=Book.Key(reply);
        var t=thread as CurrentTurn;
        string prompt=t!=null&&t.bubbles!=null&&t.bubbles.Length>0?t.bubbles.Last():question;


        var formula=Regex.Match(MathShape(prompt),@"[0-9]{1,6}[+*\-][0-9]{1,6}");
        if(formula.Success){
            var expanded=MathShape(s);
            var m=Regex.Match(expanded,@"(?<![\d.+*/\-])"+Regex.Escape(formula.Value)+LocalData.S_Freedom_ValidSum_1);
            if(m.Success){
                if(m.Groups["answer"].Value!=expected)return false;
                s=expanded.Substring(0,m.Index)+expected+expanded.Substring(m.Index+m.Length);
            }
        }
        var nums=Regex.Matches(s,@"[+\-]?\d+(?:\.\d+)?");
        if(nums.Count!=1||nums[0].Value!=expected)return false;

        string before=s.Substring(0,nums[0].Index),after=s.Substring(nums[0].Index+nums[0].Length);
        return !Regex.IsMatch(before,LocalData.S_Freedom_ValidSum_2)&&
               !Regex.IsMatch(after,LocalData.S_Freedom_ValidSum_3);
    }
    static string FailedChecks(Dictionary<string,object> c){
        var labels=new List<string>();
        if(!Pass(c,"sameGoal"))labels.Add(LocalData.S_Freedom_FailedChecks_1);
        if(!Pass(c,"grounded"))labels.Add(LocalData.S_Freedom_FailedChecks_2);
        if(!Pass(c,"useful"))labels.Add(LocalData.S_Freedom_FailedChecks_3);
        return String.Join(" / ",labels);
    }

    sealed class DraftLog {
        public string timing41="",floor41="";
        public readonly List<string> read43=new List<string>();
        public readonly List<string> lines=new List<string>();
        public Dictionary<string,object> Record(Dictionary<string,object> d){
            string a=Field(d,"action"),text=Field(d,"reply");
            if(!Regex.IsMatch(a,@"^[a-z_]{1,20}$"))a=LocalData.S_Freedom_Record_1;
            if(a=="lookup")text="";
            if(text.Length>200||Sensitive(text)||Manual(text)||Untrusted(text)||text.Any(Char.IsControl)||
                Regex.IsMatch(text,LocalData.S_Freedom_Record_2))text=LocalData.S_Freedom_Record_3;
            lines.Add(a+(text==""?LocalData.S_Freedom_Record_4:" · "+text));
            return d;
        }
        public string Show(Plan p){
            if(lines.Count==0)return "";
            return (read43.Count==0?"":LocalData.S_Freedom_Show_1+String.Join(" / ",read43))+LocalData.S_Freedom_Show_2+String.Join(LocalData.S_Freedom_Show_3,lines)+LocalData.S_Freedom_Show_4+(p.kind=="可答"?(lines.Last().EndsWith(" · "+p.answer)?LocalData.S_Freedom_Show_5:LocalData.S_Freedom_Show_6):LocalData.S_Freedom_Show_7)+" · "+p.reason;
        }
    }
}
