using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Collections.Generic;

// A short-lived, per-binding sketch. Only taxonomy terms, never model-generated text.
class ThreadNote {
    public const string Labels=LocalData.S_Conversation_Labels_1;
    public static bool Allowed(string s){return !String.IsNullOrEmpty(s)&&Labels.Split('|').Contains(s);}
    public string topic="",goal="",problem="",tried="";
    public DateTime at;
    public bool carried,reset,inferred;
    public int failures;
    public string focus="";
    public string Key {get{return topic+" "+goal+" "+problem+" "+tried+" "+focus;}}
    public ThreadNote Continue(DateTime time){
        var result=(ThreadNote)MemberwiseClone();result.at=time;result.carried=true;result.reset=false;return result;
    }
    public object Summary(){
        return new {topic,inferred,focus,goal,problem,tried,failures,continuation=carried};
    }
    static bool Has(string q,string p){return Regex.IsMatch(q,p);}
    public static string Topic(string q){
        if(Has(q,LocalData.S_Conversation_Topic_1))return LocalData.S_Conversation_Topic_2;
        if(Has(q,LocalData.S_Conversation_Topic_3))return LocalData.S_Conversation_Topic_4;
        if(Has(q,LocalData.S_Conversation_Topic_5))return LocalData.S_Conversation_Topic_6;
        var added=Guidance.Topic(q);if(added!="")return added;
        if(Has(q,LocalData.S_Conversation_Topic_7))return LocalData.S_Conversation_Topic_8;
        if(Has(q,LocalData.S_Conversation_Topic_9))return LocalData.S_Conversation_Topic_10;
        if(Has(q,LocalData.S_Conversation_Topic_11))return LocalData.S_Conversation_Topic_12;
        if(Has(q,LocalData.S_Conversation_Topic_13)&&!Has(q,LocalData.S_Conversation_Topic_14))return LocalData.S_Conversation_Topic_15;
        if(Has(q,LocalData.S_Conversation_Topic_16)&&!Has(q,LocalData.S_Conversation_Topic_17))return LocalData.S_Conversation_Topic_18;
        if(Has(q,LocalData.S_Conversation_Topic_19))return LocalData.S_Conversation_Topic_20;
        if(Has(q,LocalData.S_Conversation_Topic_21))return LocalData.S_Conversation_Topic_22;
        if(Has(q,LocalData.S_Conversation_Topic_23))return LocalData.S_Conversation_Topic_24;
        if(Has(q,LocalData.S_Conversation_Topic_25)&&Has(q,LocalData.S_Conversation_Topic_26))return LocalData.S_Conversation_Topic_27;
        if(Has(q,LocalData.S_Conversation_Topic_28))return LocalData.S_Conversation_Topic_29;
        if(Has(q,LocalData.S_Conversation_Topic_30))return LocalData.S_Conversation_Topic_31;
        if(Has(q,LocalData.S_Conversation_Topic_32))return LocalData.S_Conversation_Topic_33;
        if(Has(q,LocalData.S_Conversation_Topic_34))return LocalData.S_Conversation_Topic_34;
        if(Has(q,LocalData.S_Conversation_Topic_35))return LocalData.S_Conversation_Topic_36;
        return "";
    }
    public static ThreadNote Read(ThreadNote old,string q,string progress,DateTime time){
        var n=new ThreadNote{at=time};
        string focus=Topic(q);
        bool explicitSwitch=Has(q,LocalData.S_Conversation_Read_1);
        bool reconnect=Has(q,LocalData.S_Conversation_Read_2);
        bool link=Guidance.Returns(q)||Guidance.ClarifyAgain(q)||Has(q,LocalData.S_Conversation_Read_3);
        bool hasOld=old!=null&&old.topic!=""&&(time-old.at).TotalMinutes<8;
        if(hasOld&&!explicitSwitch&&focus==""&&Has(q,LocalData.S_Conversation_Read_4))link=true;
        if(hasOld&&old.topic==LocalData.S_Conversation_Topic_27&&!explicitSwitch&&focus==LocalData.S_Conversation_Topic_36)focus=old.topic;
        if(hasOld&&old.topic==LocalData.S_Conversation_Topic_22&&!explicitSwitch&&focus==LocalData.S_Conversation_Topic_34&&Has(q,LocalData.S_Conversation_Read_5))focus=old.topic;
        n.reset=explicitSwitch||hasOld&&focus!=""&&focus!=old.topic;
        if(!n.reset&&hasOld&&(link||focus==old.topic)){
            n.carried=true;n.inferred=old.inferred;n.topic=old.topic;n.goal=old.goal;n.focus=old.focus;n.problem=old.problem;n.tried=old.tried;n.failures=old.failures;
        }else if(!explicitSwitch&&focus==""&&reconnect&&progress!=""){
            n.topic=progress;n.carried=true;
        }
        if(focus!=""){n.topic=focus;n.inferred=false;}
        if(n.topic==LocalData.S_Conversation_Topic_12&&Has(q,LocalData.S_Conversation_Read_6)&&!Has(q,LocalData.S_Conversation_Read_7)){
            n.focus=LocalData.S_Conversation_Read_8;
            if(Has(q,LocalData.S_Conversation_Read_9)&&!Has(q,LocalData.S_Conversation_Read_10))n.tried=LocalData.S_Conversation_Read_11;
        }
        if(Has(q,LocalData.S_Conversation_Read_7)&&n.topic==LocalData.S_Conversation_Topic_12){n.focus=LocalData.S_Conversation_Read_12;n.tried="";}
        if(Has(q,LocalData.S_Conversation_Read_13))n.focus=LocalData.S_Conversation_Read_14;
        if(Has(q,LocalData.S_Conversation_Read_15))n.focus=LocalData.S_Conversation_Read_16;
        if(Has(q,LocalData.S_Conversation_Read_17))n.focus=LocalData.S_Conversation_Read_18;
        if(Has(q,LocalData.S_Conversation_Read_19))n.focus=LocalData.S_Conversation_Read_19;
        if(n.topic==LocalData.S_Conversation_Topic_27||n.topic==LocalData.S_Conversation_Topic_36||n.topic==LocalData.S_Conversation_Topic_29){
            string choice=Regex.Replace(q,LocalData.S_Conversation_Read_20,"");
            bool pvp=Has(choice,LocalData.S_Conversation_Read_21),pve=Has(choice,LocalData.S_Conversation_Read_22);
            if(n.goal==LocalData.S_Conversation_Read_23&&Has(q,LocalData.S_Conversation_Read_24)||n.goal==LocalData.S_Conversation_Read_25&&Has(q,LocalData.S_Conversation_Read_26)){n.goal="";n.problem="";}
            if(pvp!=pve&&!Has(q,LocalData.S_Conversation_Read_27)){string current=pvp?LocalData.S_Conversation_Read_23:LocalData.S_Conversation_Read_25;if(current!=n.goal&&Has(q,LocalData.S_Conversation_Read_28))n.problem="";n.goal=current;}
            if(Has(q,LocalData.S_Conversation_Read_29)&&!Has(q,LocalData.S_Conversation_Read_30))n.problem=LocalData.S_Conversation_Read_31;
            else if(Has(q,LocalData.S_Conversation_Read_32))n.problem=LocalData.S_Conversation_Read_33;
            else if(Has(q,LocalData.S_Conversation_Read_34))n.problem=LocalData.S_Conversation_Read_35;
            else if(Has(q,LocalData.S_Conversation_Read_36))n.problem="";
            if(Has(q,LocalData.S_Conversation_Read_30)&&n.problem==LocalData.S_Conversation_Read_31)n.problem="";
        }
        if(n.topic==LocalData.S_Conversation_Topic_22){
            if(Has(q,LocalData.S_Conversation_Read_37))n.problem=LocalData.S_Conversation_Read_38;
            else if(Has(q,LocalData.S_Conversation_Read_39))n.problem=LocalData.S_Conversation_Read_40;
            if(Has(q,LocalData.S_Conversation_Read_41))n.tried=LocalData.S_Conversation_Read_42;
        }
        if(n.topic==LocalData.S_Conversation_Topic_15&&Has(q,LocalData.S_Conversation_Read_43)&&!Has(q,LocalData.S_Conversation_Read_44)){
            var target=Regex.Match(q,LocalData.S_Conversation_Read_45);
            if(target.Success)n.focus=LocalData.S_Conversation_Read_46+target.Groups[1].Value;
        }
        if(n.topic==LocalData.S_Conversation_Topic_18&&!Has(q,LocalData.S_Conversation_Read_47)&&Has(q,LocalData.S_Conversation_Read_48))n.tried=LocalData.S_Conversation_Read_49;
        if(n.topic!=""&&Has(q,LocalData.S_Conversation_Read_50))n.failures++;
        return n;
    }
    public string Retrieval(){
        switch(topic){
            case LocalData.S_Conversation_Topic_15:return LocalData.S_Conversation_Retrieval_1;
            case LocalData.S_Conversation_Topic_27:return LocalData.S_Conversation_Retrieval_2+goal+" "+problem;
            case LocalData.S_Conversation_Topic_22:return problem==""?LocalData.S_Conversation_Retrieval_3:problem;
            case LocalData.S_Conversation_Topic_18:return LocalData.S_Conversation_Retrieval_4;
            case LocalData.S_Conversation_Topic_20:return LocalData.S_Conversation_Retrieval_5;
            case LocalData.S_Conversation_Topic_31:return LocalData.S_Conversation_Retrieval_6;
            case LocalData.S_Conversation_Topic_12:return LocalData.S_Conversation_Retrieval_7;
            case LocalData.S_Conversation_Topic_36:return LocalData.S_Conversation_Retrieval_8;
            default:return topic;
        }
    }
    public Plan Example(Book b,string q,string profile,ContextLine[] ctx){
        if(!b.baseline||Coach.AdviceBlocked(q)||topic==""||Has(q,LocalData.S_Conversation_Example_1)||ctx.Any(x=>x.when==LocalData.S_Conversation_Example_2&&x.who!=LocalData.S_Conversation_Example_3))return null;
        if(failures>=2)return new Plan("转人工",LocalData.S_Conversation_Example_4);
        if(failures==1&&Has(q,LocalData.S_Conversation_Example_5))return new Plan("可答",LocalData.S_Conversation_Example_6){answer=LocalData.S_Conversation_Example_7,clarification=true};
        if(topic==LocalData.S_Conversation_Topic_22&&carried){
            int pick=b.questions.FindIndex(x=>x.StartsWith(LocalData.S_Conversation_Example_8));
            int sell=b.questions.FindIndex(x=>x.StartsWith(LocalData.S_Conversation_Example_9));
            if(problem==LocalData.S_Conversation_Read_40&&sell>=0&&Has(q,LocalData.S_Conversation_Example_10))
                return new Plan("可答",LocalData.S_Conversation_Example_11){id=sell,answer=LocalData.S_Conversation_Example_12,reviewOnly=true};
            if(problem==LocalData.S_Conversation_Read_38&&focus==LocalData.S_Conversation_Read_16&&pick>=0&&Has(q,LocalData.S_Conversation_Example_13)&&tried=="")
                return new Plan("可答",LocalData.S_Conversation_Example_14){id=pick,answer=LocalData.S_Conversation_Example_15};
        }
        if(topic==LocalData.S_Conversation_Topic_18&&carried&&tried!=""&&Has(q,LocalData.S_Conversation_Example_16)){
            int id=b.Find(LocalData.S_Conversation_Example_17);
            if(id>=0)return new Plan("可答",LocalData.S_Conversation_Example_18){id=id,answer=LocalData.S_Conversation_Example_19};
        }
        if(!b.useCorpus)return null;
        bool request=Has(q,LocalData.S_Conversation_Example_20);
        if(!request&&!(carried&&Has(q,LocalData.S_Conversation_Example_21)))return null;
        string mode=goal!=""?goal:profile.Contains(LocalData.S_Conversation_Example_22)?LocalData.S_Conversation_Read_23:profile.Contains(LocalData.S_Conversation_Example_23)?LocalData.S_Conversation_Read_25:"";
        string line="";
        if(topic==LocalData.S_Conversation_Topic_27||topic==LocalData.S_Conversation_Topic_36){
            if(problem==LocalData.S_Conversation_Read_31&&mode==LocalData.S_Conversation_Read_23)line=LocalData.S_Conversation_Example_24;
            else if(problem==LocalData.S_Conversation_Read_31)line=LocalData.S_Conversation_Example_25;
            else if(problem==LocalData.S_Conversation_Read_33)line=LocalData.S_Conversation_Example_26;
            else if(problem==LocalData.S_Conversation_Read_35)line=LocalData.S_Conversation_Example_27;
            else if(focus==LocalData.S_Conversation_Read_14&&mode==LocalData.S_Conversation_Read_23)line=LocalData.S_Conversation_Example_28;
            else if(focus==LocalData.S_Conversation_Read_14)line=LocalData.S_Conversation_Example_29;
            else if(mode==LocalData.S_Conversation_Read_25&&profile.Contains(LocalData.S_Conversation_Example_30))line=LocalData.S_Conversation_Example_31;
            else if(mode==LocalData.S_Conversation_Read_25)line=LocalData.S_Conversation_Example_32;
            else if(mode==LocalData.S_Conversation_Read_23)line=LocalData.S_Conversation_Example_33;
            else if(profile.Contains(LocalData.S_Conversation_Example_34))line=LocalData.S_Conversation_Example_35;
        }else if(topic==LocalData.S_Conversation_Topic_29&&Has(q,LocalData.S_Conversation_Example_36)&&Has(q,LocalData.S_Conversation_Example_37)&&!Has(q,LocalData.S_Conversation_Example_38))
            line=LocalData.S_Conversation_Example_39;
        return line==""?null:new Plan("可答",LocalData.S_Conversation_Example_40){advice=true,answer=line};
    }
}
