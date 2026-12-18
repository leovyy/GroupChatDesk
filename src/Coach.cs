using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Collections.Generic;


static class Coach {

    public static string Guide(Book book,List<int> ids,string text,string profile,ContextLine[] ctx){
        if(!book.baseline)return "";
        string q=Book.Key(text);
        if(AdviceBlocked(q)&&!Regex.IsMatch(q,LocalData.S_Coach_Guide_1))return "";
        var idea=Offline(book,ids,q,-1,profile.Contains(LocalData.S_Coach_Guide_2)?LocalData.S_Coach_Guide_3:"",ctx,profile);
        if(idea.kind!="可答"||idea.answer=="")return "";
        const string prefix=LocalData.S_Coach_Guide_4;
        if(idea.advice){
            if(profile.Contains(LocalData.S_Coach_Guide_2))
                return prefix+LocalData.S_Coach_Guide_5;
            return prefix+LocalData.S_Coach_Guide_6;
        }
        if(idea.id<0||!ids.Contains(idea.id))return "";
        if(idea.second>=0&&ids.Contains(idea.second)){
            var first=book.answers[idea.id];
            var second=book.answers[idea.second];
            if(first.Contains(LocalData.S_Coach_Guide_7)&&second.Contains(LocalData.S_Coach_Guide_8)){
                var refs=DeepSeek.Json(new{id=idea.id,quote=LocalData.S_Coach_Guide_7,id2=idea.second,quote2=LocalData.S_Coach_Guide_8});
                return prefix+LocalData.S_Coach_Guide_9+refs+LocalData.S_Coach_Guide_10;
            }
        }
        if(idea.reason.Contains("补充"))return prefix+LocalData.S_Coach_Guide_11+idea.id+LocalData.S_Coach_Guide_12+idea.answer+"”";
        if(idea.answer.Contains(LocalData.S_Coach_Guide_13)&&q.Contains(LocalData.S_Coach_Guide_14))
            return prefix+LocalData.S_Coach_Guide_15+idea.answer+"”";
        return "";
    }
    public static bool AdviceBlocked(string s){
        return Brain.Restricted(s)||Brain.Manual(s)||Regex.IsMatch(Book.Key(s),
            LocalData.S_Coach_AdviceBlocked_1);
    }
    public static string Sources(Plan plan,Book b){
        return String.Join("",new[]{plan.id,plan.second}.Where(i=>i>=0&&i<b.questions.Count)
            .Select(i=>LocalData.S_Coach_Sources_1+b.Title(i)+"\r\n"+b.answers[i]));
    }
    static Plan Say(int id,string text,string why=LocalData.S_Coach_Say_1){
        return new Plan("可答",why){id=id,answer=text};
    }
    static Plan Quiet(){return new Plan("旁听",LocalData.S_Coach_Quiet_1);}
    public static Plan Offline(Book b,List<int> ids,string q,int last,string prior,ContextLine[] context,string profile){
        if(!b.baseline)return Rehearsal.Run(b,ids,q,last);
        var peers=context.Where(x=>x.when==LocalData.S_Coach_Offline_1&&x.who!=LocalData.S_Coach_Offline_2&&Guidance.RelevantClaim(x.text,ThreadNote.Topic(q))).Select(x=>Book.Key(x.text)).ToArray();
        Func<string,bool> peer=pattern=>peers.Any(x=>Regex.IsMatch(x,pattern)&&!Regex.IsMatch(x,LocalData.S_Coach_Offline_3));
        Func<string,bool> has=pattern=>Regex.IsMatch(q,pattern);
        if(has(LocalData.S_Coach_Offline_4))return new Plan("待核对",LocalData.S_Coach_Offline_5);
        if(has(LocalData.S_Coach_Offline_6))return Say(-1,LocalData.S_Coach_Offline_7,LocalData.S_Coach_Offline_8);
        if(has(LocalData.S_Coach_Offline_9))return Say(-1,LocalData.S_Coach_Offline_10,LocalData.S_Coach_Offline_11);
        if(has(LocalData.S_Coach_Offline_12))return new Plan("旁听",LocalData.S_Coach_Offline_13);
        bool comparing=has(LocalData.S_Coach_Offline_14)&&has(LocalData.S_Coach_Offline_15);
        if((comparing||Regex.IsMatch(prior,LocalData.S_Coach_Offline_16)&&has(LocalData.S_Coach_Offline_17))&&!AdviceBlocked(q)){
            if(peer(LocalData.S_Coach_Offline_18))return Quiet();
            string goal=q+profile;
            var line=Regex.IsMatch(goal,LocalData.S_Coach_Offline_19)?LocalData.S_Coach_Offline_20:
                Regex.IsMatch(goal,LocalData.S_Coach_Offline_21)?LocalData.S_Coach_Offline_22:
                LocalData.S_Coach_Offline_23;
            return new Plan("可答",LocalData.S_Coach_Offline_24){advice=true,answer=line};
        }
        int pc=b.Find(LocalData.S_Coach_Offline_25);
        if(pc>=0&&b.Answer(pc)==Book.Trial&&(has(LocalData.S_Coach_Offline_26)&&has(LocalData.S_Coach_Offline_27)||
              last==pc&&has(LocalData.S_Coach_Offline_28))){
            if(peer(LocalData.S_Coach_Offline_29))return Say(pc,LocalData.S_Coach_Offline_30,LocalData.S_Coach_Offline_31);
            if(has(LocalData.S_Coach_Offline_32)&&b.answers[pc].Contains(LocalData.S_Coach_Offline_33)){
                if(peer(LocalData.S_Coach_Offline_34))return Quiet();
                return Say(pc,LocalData.S_Coach_Offline_35,peer(LocalData.S_Coach_Offline_36)?LocalData.S_Coach_Offline_37:LocalData.S_Coach_Offline_38);
            }
            if(peer(LocalData.S_Coach_Offline_39)&&!has(LocalData.S_Coach_Offline_40))return Quiet();
            if(peer(LocalData.S_Coach_Offline_41))return Quiet();
            if(has(LocalData.S_Coach_Offline_42))return Say(pc,LocalData.S_Coach_Offline_43);
            return Say(pc,LocalData.S_Coach_Offline_44);
        }
        int stone=b.questions.FindIndex(x=>x.StartsWith(LocalData.S_Coach_Offline_45));
        if(stone>=0&&has(LocalData.S_Coach_Offline_46)&&has(LocalData.S_Coach_Offline_47)&&b.answers[stone].Contains(LocalData.S_Coach_Offline_48)){
            bool pieces=peer(LocalData.S_Coach_Offline_49),gold=peer(LocalData.S_Coach_Offline_50);
            bool wrong=peers.Any(x=>Regex.IsMatch(x,LocalData.S_Coach_Offline_51)&&!Regex.IsMatch(x,LocalData.S_Coach_Offline_49)||
                Regex.IsMatch(x,LocalData.S_Coach_Offline_52)&&!Regex.IsMatch(x,LocalData.S_Coach_Offline_53));
            if(wrong)return Say(stone,LocalData.S_Coach_Offline_54,LocalData.S_Coach_Offline_55);
            if(pieces&&gold)return Quiet();
            if(pieces)return Say(stone,LocalData.S_Coach_Offline_56,LocalData.S_Coach_Offline_57);
            if(gold)return Say(stone,LocalData.S_Coach_Offline_58,LocalData.S_Coach_Offline_59);
            return Say(stone,LocalData.S_Coach_Offline_60);
        }
        int chips=b.Find(LocalData.S_Coach_Offline_61);
        if(chips>=0&&has(LocalData.S_Coach_Offline_62)&&has(LocalData.S_Coach_Offline_63)&&b.answers[chips].Contains(LocalData.S_Coach_Offline_64))
            return peer(LocalData.S_Coach_Offline_65)?Quiet():Say(chips,LocalData.S_Coach_Offline_66);
        int sell=b.questions.FindIndex(x=>x.StartsWith(LocalData.S_Coach_Offline_67));
        int venue=b.questions.FindIndex(x=>x.StartsWith(LocalData.S_Coach_Offline_68));
        if(sell>=0&&has(LocalData.S_Coach_Offline_69)&&has(LocalData.S_Coach_Offline_70)&&b.answers[sell].Contains(LocalData.S_Coach_Guide_7)&&b.answers[sell].Contains(LocalData.S_Coach_Offline_71)){
            var p=Say(sell,LocalData.S_Coach_Offline_72,peer(LocalData.S_Coach_Offline_73)?LocalData.S_Coach_Offline_74:LocalData.S_Coach_Offline_75);
            if(q.Contains(LocalData.S_Coach_Offline_76)&&venue>=0&&b.answers[venue].Contains(LocalData.S_Coach_Offline_77)){
                p.second=venue;p.answer=LocalData.S_Coach_Offline_78;
            }
            p.reviewOnly=true;return p;
        }
        if(has(LocalData.S_Coach_Offline_79)&&has(LocalData.S_Coach_Offline_80))return new Plan("可答",LocalData.S_Coach_Offline_81){answer=LocalData.S_Coach_Offline_82,clarification=true};
        int pick=b.questions.FindIndex(x=>x.StartsWith(LocalData.S_Coach_Offline_83));
        if(pick>=0&&has(LocalData.S_Coach_Offline_84)&&has(LocalData.S_Coach_Offline_76)&&b.answers[pick].Contains(LocalData.S_Coach_Offline_77)&&b.answers[pick].Contains(LocalData.S_Coach_Offline_85)){
            if(peer(LocalData.S_Coach_Offline_86))return Quiet();
            var p=Say(pick,LocalData.S_Coach_Offline_87,peer(LocalData.S_Coach_Offline_88)?LocalData.S_Coach_Offline_89:LocalData.S_Coach_Offline_90);p.reviewOnly=true;return p;
        }
        int recycle=b.questions.FindIndex(x=>x.StartsWith(LocalData.S_Coach_Offline_91));
        if(recycle>=0&&has(LocalData.S_Coach_Offline_92)&&b.answers[recycle].Contains(LocalData.S_Coach_Offline_93)){
            var p=Say(recycle,LocalData.S_Coach_Offline_94);p.reviewOnly=true;return p;
        }
        var result=Rehearsal.Run(b,ids,q,last);
        if(result.kind=="可答"&&(Brain.Restricted(q)||Brain.Restricted(result.answer)||result.answer.Length>100))result.reviewOnly=true;
        if(result.kind=="待补答"&&!has(LocalData.S_Coach_Offline_95))
            return new Plan("旁听",LocalData.S_Coach_Offline_96);
        return result;
    }
}
