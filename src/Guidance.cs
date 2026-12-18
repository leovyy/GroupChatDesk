using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;


static class Guidance {
    static bool Match(string s,string pattern){return Regex.IsMatch(s,pattern);}
    public static bool IsClaim(string raw){
        var q=Book.Key(raw);
        return !Regex.IsMatch(raw,@"[?？]")&&!Match(q,LocalData.S_Guidance_IsClaim_1);
    }
    public static bool RelevantClaim(string raw,string topic){
        if(!IsClaim(raw))return false;
        string other=ThreadNote.Topic(Book.Key(raw));
        if(topic==LocalData.S_Guidance_RelevantClaim_1&&other==LocalData.S_Guidance_RelevantClaim_2&&Match(Book.Key(raw),LocalData.S_Guidance_RelevantClaim_3)&&!Match(Book.Key(raw),LocalData.S_Guidance_RelevantClaim_4))return true;
        return topic==""||other==""||other==topic||
            topic==LocalData.S_Guidance_RelevantClaim_5&&other==LocalData.S_Guidance_RelevantClaim_6||
            topic==LocalData.S_Guidance_RelevantClaim_7&&other==LocalData.S_Guidance_RelevantClaim_8||topic==LocalData.S_Guidance_RelevantClaim_9&&other==LocalData.S_Guidance_RelevantClaim_8;
    }
    public static string Topic(string q){
        if(Match(q,LocalData.S_Guidance_Topic_1))return LocalData.S_Guidance_RelevantClaim_2;
        if(Match(q,LocalData.S_Guidance_Topic_2))return LocalData.S_Guidance_Topic_3;
        if(Match(q,LocalData.S_Guidance_Topic_4))return LocalData.S_Guidance_Topic_5;
        if(Match(q,LocalData.S_Guidance_Topic_6))return LocalData.S_Guidance_Topic_7;
        if(Match(q,LocalData.S_Guidance_Topic_8))return LocalData.S_Guidance_Topic_9;
        if(Match(q,LocalData.S_Guidance_Topic_10))return LocalData.S_Guidance_Topic_11;
        if(Match(q,LocalData.S_Guidance_Topic_12))return LocalData.S_Guidance_Topic_13;
        if(Match(q,LocalData.S_Guidance_Topic_14))return LocalData.S_Guidance_RelevantClaim_2;
        return "";
    }
    public static bool NoInvite(string q){
        return Match(q,LocalData.S_Guidance_NoInvite_1)&&
            !Match(q,LocalData.S_Guidance_NoInvite_2);
    }
    public static bool Incomplete(string q){
        return Match(q,LocalData.S_Guidance_Incomplete_1);
    }
    public static bool Returns(string q){return Match(q,LocalData.S_Guidance_Returns_1);}
    public static bool ClarifyAgain(string q){return Match(q,LocalData.S_Guidance_ClarifyAgain_1);}
    public static string Cue(ThreadNote n,string q){
        switch(n.topic){
          case LocalData.S_Guidance_Topic_11:return Match(q,LocalData.S_Guidance_Cue_1)?LocalData.S_Guidance_Cue_2:LocalData.S_Guidance_Cue_3;
          case LocalData.S_Guidance_Topic_9:return LocalData.S_Guidance_Cue_4;
          case LocalData.S_Guidance_Topic_3:return LocalData.S_Guidance_Cue_5;
          case LocalData.S_Guidance_Topic_5:return LocalData.S_Guidance_Cue_6;
          case LocalData.S_Guidance_Topic_7:return LocalData.S_Guidance_Cue_7;
          case LocalData.S_Guidance_Topic_13:return LocalData.S_Guidance_Cue_8;
          case LocalData.S_Guidance_RelevantClaim_2:if(n.focus==LocalData.S_Guidance_Cue_9)return LocalData.S_Guidance_Cue_10;break;
          case LocalData.S_Guidance_RelevantClaim_9:if(n.problem==LocalData.S_Guidance_Cue_11)return LocalData.S_Guidance_Cue_12;break;
        }
        return n.Retrieval();
    }
    public static string Direction(ThreadNote n,string q){
        if(n.topic=="")return "";
        if(ClarifyAgain(q))return LocalData.S_Guidance_Direction_1;
        if(n.topic==LocalData.S_Guidance_Topic_3)return LocalData.S_Guidance_Direction_2;
        if(n.topic==LocalData.S_Guidance_RelevantClaim_9&&n.tried!="")return LocalData.S_Guidance_Direction_3;
        if(n.topic==LocalData.S_Guidance_Topic_11)return LocalData.S_Guidance_Direction_4;
        if(n.topic==LocalData.S_Guidance_Topic_13)return LocalData.S_Guidance_Direction_5;
        if(n.tried!="")return LocalData.S_Guidance_Direction_6;
        return "";
    }

    public static Plan Local(Book b,string q,ThreadNote n,ContextLine[] room,int last){
        bool follow=n.carried;
        if(NoInvite(q)||Match(q,LocalData.S_Guidance_Local_1))return new Plan("旁听",LocalData.S_Guidance_Local_2);
        if(Match(q,LocalData.S_Guidance_Local_3))
            return new Plan("可答",LocalData.S_Guidance_Local_4){answer=LocalData.S_Guidance_Local_5,reviewOnly=true};
        if(Match(q,LocalData.S_Guidance_Local_6)&&Match(q,LocalData.S_Guidance_Local_7)&&b.Find(q)<0)
            return new Plan("待补答",LocalData.S_Guidance_Local_8);
        if(!follow&&last<0&&Incomplete(q))return new Plan("旁听",LocalData.S_Guidance_Local_9);
        if(!b.baseline||room.Any(x=>x.when==LocalData.S_Guidance_Local_10&&x.who!=LocalData.S_Guidance_Local_11&&RelevantClaim(x.text,n.topic)))return null;
        Func<string,bool> has=pattern=>Match(q,pattern);
        Func<string,string,Plan> say=(heading,answer)=>{
            int i=b.questions.FindIndex(x=>x.StartsWith(heading));
            if(i<0||!Brain.Numbers(answer,b.answers[i]))return null;
            return new Plan("可答",follow?LocalData.S_Guidance_Local_12:LocalData.S_Guidance_Local_13){answer=answer,id=i,reviewOnly=Brain.Restricted(q)||Brain.Restricted(b.questions[i])||Brain.Restricted(answer)};
        };
        if(n.failures>=2)return new Plan("转人工",LocalData.S_Guidance_Local_14);
        if(n.topic==LocalData.S_Guidance_RelevantClaim_2&&n.focus==LocalData.S_Guidance_Cue_9&&n.failures==1&&has(LocalData.S_Guidance_Local_15))
            return say(LocalData.S_Guidance_Local_16,LocalData.S_Guidance_Local_17);
        if(n.topic==LocalData.S_Guidance_RelevantClaim_1&&(follow&&ClarifyAgain(q)||has(LocalData.S_Guidance_Local_18))&&!has(LocalData.S_Guidance_Local_19))return say(LocalData.S_Guidance_Local_20,LocalData.S_Guidance_Local_21);
        if(n.topic==LocalData.S_Guidance_Topic_11&&!has(LocalData.S_Guidance_Local_22)){
            if(has(LocalData.S_Guidance_Local_23))return say(LocalData.S_Guidance_Local_24,LocalData.S_Guidance_Local_25);
            if(has(LocalData.S_Guidance_Local_26)){
                if(has(LocalData.S_Guidance_Local_27))return say(LocalData.S_Guidance_Local_28,LocalData.S_Guidance_Local_29);
                if(has(LocalData.S_Guidance_Local_30))return say(LocalData.S_Guidance_Local_28,LocalData.S_Guidance_Local_31);
            }else if(has(LocalData.S_Guidance_Local_32))return say(LocalData.S_Guidance_Local_24,LocalData.S_Guidance_Local_33);
            else if(has(LocalData.S_Guidance_Local_34))return say(LocalData.S_Guidance_Local_24,LocalData.S_Guidance_Local_35);
            else if(has(LocalData.S_Guidance_Local_36))return say(LocalData.S_Guidance_Local_24,LocalData.S_Guidance_Local_37);
        }
        if(n.topic==LocalData.S_Guidance_RelevantClaim_6&&has(LocalData.S_Guidance_Local_38)){
            if(has(LocalData.S_Guidance_Local_39))return say(LocalData.S_Guidance_Local_40,LocalData.S_Guidance_Local_41);
            if(has(LocalData.S_Guidance_Local_42))return say(LocalData.S_Guidance_Local_40,LocalData.S_Guidance_Local_43);
            if(has(LocalData.S_Guidance_Local_44))return say(LocalData.S_Guidance_Local_40,LocalData.S_Guidance_Local_45);
        }
        if(n.topic==LocalData.S_Guidance_Topic_13&&has(LocalData.S_Guidance_Local_46)){
            if(has(LocalData.S_Guidance_Local_47)&&!has(LocalData.S_Guidance_Local_48))return say(LocalData.S_Guidance_Local_49,LocalData.S_Guidance_Local_50);
            return say(LocalData.S_Guidance_Local_49,LocalData.S_Guidance_Local_51);
        }
        if(n.topic==LocalData.S_Guidance_RelevantClaim_9){
            if(n.problem==LocalData.S_Guidance_Cue_11&&has(LocalData.S_Guidance_Local_52))
                return say(LocalData.S_Guidance_Local_53,LocalData.S_Guidance_Local_54);
            if(n.problem==LocalData.S_Guidance_Local_55&&n.tried!=""&&has(LocalData.S_Guidance_Local_56)){
                if(has(LocalData.S_Guidance_Local_57))return say(LocalData.S_Guidance_Local_58,LocalData.S_Guidance_Local_59);
                if(n.focus==LocalData.S_Guidance_Local_60)return new Plan("可答",LocalData.S_Guidance_Local_61){clarification=true,answer=LocalData.S_Guidance_Local_62};
                return new Plan("可答",LocalData.S_Guidance_Local_63){clarification=true,answer=LocalData.S_Guidance_Local_64};
            }
            if(follow&&n.problem==LocalData.S_Guidance_Local_55&&has(LocalData.S_Guidance_Local_57))return say(LocalData.S_Guidance_Local_58,LocalData.S_Guidance_Local_65);
        }
        if(n.topic==LocalData.S_Guidance_RelevantClaim_2&&n.focus==LocalData.S_Guidance_Local_66&&has(LocalData.S_Guidance_Local_67))
            return say(LocalData.S_Guidance_Local_68,LocalData.S_Guidance_Local_69);
        if(n.topic==LocalData.S_Guidance_RelevantClaim_2&&n.focus==LocalData.S_Guidance_Cue_9&&has(LocalData.S_Guidance_Local_70)){
            if(n.tried==LocalData.S_Guidance_Local_71)return say(LocalData.S_Guidance_Local_16,LocalData.S_Guidance_Local_72);
            return say(LocalData.S_Guidance_Local_16,LocalData.S_Guidance_Local_73);
        }
        if(n.topic==LocalData.S_Guidance_Topic_9&&has(LocalData.S_Guidance_Local_74)){
            if(has(LocalData.S_Guidance_Local_75))return say(LocalData.S_Guidance_Local_76,LocalData.S_Guidance_Local_77);
            return say(LocalData.S_Guidance_Local_76,LocalData.S_Guidance_Local_78);
        }
        if(n.topic==LocalData.S_Guidance_Topic_3){
            if(has(LocalData.S_Guidance_Local_79)&&has(LocalData.S_Guidance_Local_80))return say(LocalData.S_Guidance_Local_81,LocalData.S_Guidance_Local_82);
            if(has(LocalData.S_Guidance_Local_83)&&!has(LocalData.S_Guidance_Local_84))return say(LocalData.S_Guidance_Local_81,LocalData.S_Guidance_Local_85);
            if(has(LocalData.S_Guidance_Local_86))return say(LocalData.S_Guidance_Local_81,LocalData.S_Guidance_Local_87);
        }
        if(n.topic==LocalData.S_Guidance_Topic_7&&has(LocalData.S_Guidance_Local_88))return say(LocalData.S_Guidance_Local_89,LocalData.S_Guidance_Local_90);
        if(n.topic==LocalData.S_Guidance_Topic_5&&has(LocalData.S_Guidance_Local_91)&&has(LocalData.S_Guidance_Local_92))
            return say(LocalData.S_Guidance_Local_93,LocalData.S_Guidance_Local_94);
        if(q.Contains(LocalData.S_Guidance_Local_95)&&has(LocalData.S_Guidance_Local_96)&&has(LocalData.S_Guidance_Local_97))
            return say(LocalData.S_Guidance_Local_98,LocalData.S_Guidance_Local_99);
        return null;
    }
}
