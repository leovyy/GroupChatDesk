using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;

partial class Brain {
    const string DialogueGuide=LocalData.S_Threads32_DialogueGuide_1;
    static string Audience(Dictionary<string,object> d){
        string a=Field(d,"audience").Trim().ToLowerInvariant();
        return a=="peer"||a=="bot"||a=="aside"||a=="group"||a=="unclear"?a:"";
    }
    static string AudienceName(string a){
        switch(a){
            case "bot":return LocalData.S_Threads32_AudienceName_1;
            case "group":return "向全群";
            case "peer":return "群友互聊";
            case "aside":return "随口感叹";
            case "unclear":return "对象待确认";
            default:return "";
        }
    }
    static bool FalseHistory(string line){
        return Regex.IsMatch(Book.Key(line??""),LocalData.S_Threads32_FalseHistory_1);
    }
    static bool Reference(string q){
        return Regex.IsMatch(Book.Key(q),LocalData.S_Threads32_Reference_1);
    }
    static bool OptionStatement(string q){
        var x=Book.Key(q);
        if(Regex.IsMatch(q,"[?？]")||Regex.IsMatch(x,"怎么|哪|还是|该|应该|吗|呢|么|请问|纠结|选什么|要不要|哪个好"))return false;
        return Regex.IsMatch(x,LocalData.S_Threads32_OptionStatement_1);
    }
    static Plan Listen(string why){
        return new Plan("旁听",why){relation="aside",noLearn=true};
    }
    static Plan AskObject(){
        return new Plan("可答","指代不清 · 不冒认前文"){answer="你指的是哪一句呀？",clarification=true,reviewOnly=true,exploratory=true,noLearn=true};
    }
    static Plan Direction(Dictionary<string,object> d,string question,bool addressed,ContextLine[] room,bool confirmed=false){
        string act=Field(d,"action"),a=Audience(d);
        if(act=="human")return null;
        if(!addressed&&Regex.IsMatch(question.Trim(),@"^6{1,6}[!！。~～]*$")&&
           (!confirmed||Regex.IsMatch(Field(d,"reply"),@"猜谜|数字|收到|考我|谜语|什么意思|暗号"))&&
           (act=="chat"||act=="banter"||act=="greet"||act=="clarify"||act=="common"))
            return Listen(LocalData.S_Threads32_Direction_1);
        if(!confirmed&&!addressed&&Reference(question))return Listen(LocalData.S_Threads32_Direction_2);
        if(!addressed&&OptionStatement(question))return Listen("群友在给选项，没有提出新问题");
        if(!addressed&&(a=="peer"||a=="aside")&&act!="correct"&&act!="supplement"&&act!="answered"&&act!="resolved")
            return Listen(a=="peer"?"两位群友在对话":"群友随口一说");
        if(a=="unclear"&&!addressed&&(act=="answer"||act=="supplement"||act=="correct")&&ThreadNote.Topic(Book.Key(question))==""&&!Regex.IsMatch(question,"[?？]|求助|怎么|哪里|咋|吗|呢"))
            return Listen("对象不清，不拿知识候选补全提问");
        if(FalseHistory(Field(d,"reply"))||!confirmed&&addressed&&Reference(question)&&act!="clarify")
            return addressed&&Reference(question)?AskObject():Listen("拟答冒认了未发生的对话");
        return null;
    }
    static bool MissingSkill(string raw){
        var q=Book.Key(raw);
        return Regex.IsMatch(q,LocalData.S_Threads32_MissingSkill_1)&&
            !Regex.IsMatch(q,LocalData.S_Threads32_MissingSkill_2);
    }
    Plan SkillStep(string question,List<int> ids){
        if(!MissingSkill(question))return null;
        int id=ids.FirstOrDefault(i=>b.answers[i].Contains(LocalData.S_Threads32_SkillStep_1));
        if(!ids.Contains(id)||!b.answers[id].Contains(LocalData.S_Threads32_SkillStep_1))return null;
        string msg=Regex.IsMatch(question,LocalData.S_Threads32_SkillStep_2)?LocalData.S_Threads32_SkillStep_3:
            LocalData.S_Threads32_SkillStep_4;
        return new Plan("可答",LocalData.S_Threads32_SkillStep_5){id=id,answer=msg,clarification=true,reviewOnly=true,exploratory=true,unresolved=true};
    }
    static bool UnsupportedSkill(string text){
        return Regex.IsMatch(text,LocalData.S_Threads32_UnsupportedSkill_1);
    }
    Plan SupportedPC(string question,List<int> ids,Plan plan,ContextLine[] room){
        if(!b.baseline||plan.kind!="待核对"&&plan.kind!="待补答"||room.Any(x=>x.when==LocalData.S_Threads32_SupportedPC_1)||
            !Regex.IsMatch(Book.Key(question),LocalData.S_Threads32_SupportedPC_2))return null;
        int id=ids.FindIndex(i=>b.answers[i].StartsWith(LocalData.S_Threads32_SupportedPC_3));
        if(id<0)return null;
        return new Plan("可答",LocalData.S_Threads32_SupportedPC_4){id=ids[id],answer=LocalData.S_Threads32_SupportedPC_5};
    }
    const string RepairScene=LocalData.S_Threads32_RepairScene_1;
    public static Plan SceneFallback(string q,string visual){
        if(MayHold(q)&&Regex.IsMatch(q,LocalData.S_Threads32_SceneFallback_1)&&Regex.IsMatch(q,LocalData.S_Threads32_SceneFallback_2)&&
           !Regex.IsMatch(q,LocalData.S_Threads32_SceneFallback_3)&&
           Regex.IsMatch(visual,LocalData.S_Threads32_SceneFallback_4)){
            var values=Regex.Matches(visual,LocalData.S_Threads32_SceneFallback_5)
                 .Cast<Match>().Select(x=>x.Groups[1].Value).Distinct().ToArray();
            if(values.Length==1)return new Plan("可答",LocalData.S_Threads32_SceneFallback_6){answer=LocalData.S_Threads32_SceneFallback_7+values[0]+"%。",noLearn=true,reviewOnly=true,exploratory=true};
        }
        if(Regex.IsMatch(q,LocalData.S_Threads32_SceneFallback_1))return null;
        if(!MayHold(q)||!Regex.IsMatch(q,LocalData.S_Threads32_SceneFallback_8)||
            !Regex.IsMatch(visual,LocalData.S_Threads32_SceneFallback_9))return null;
        var percent=Regex.Match(visual,LocalData.S_Threads32_SceneFallback_10);
        if(!percent.Success||percent.NextMatch().Success)return null;
        if(Regex.IsMatch(q,LocalData.S_Threads32_SceneFallback_11)&&Regex.IsMatch(q,LocalData.S_Threads32_SceneFallback_2)&&!Regex.IsMatch(q,LocalData.S_Threads32_SceneFallback_12)){
            return new Plan("可答",LocalData.S_Threads32_SceneFallback_13){answer=LocalData.S_Threads32_SceneFallback_14+percent.Groups[1].Value+"%。",noLearn=true,reviewOnly=true,exploratory=true};
        }
        bool sound=Regex.IsMatch(q,LocalData.S_Threads32_SceneFallback_15);
        string a=LocalData.S_Threads32_SceneFallback_16+percent.Groups[1].Value+LocalData.S_Threads32_SceneFallback_17;
        a+=sound?(visual.Contains(LocalData.S_Threads32_SceneFallback_18)?LocalData.S_Threads32_SceneFallback_19:LocalData.S_Threads32_SceneFallback_20):LocalData.S_Threads32_SceneFallback_21;
        if(!SafeReply(a))return null;
        return new Plan("可答",LocalData.S_Threads32_SceneFallback_22){answer=a,noLearn=true,reviewOnly=true,exploratory=true};
    }
    public static bool Mechanism(string q){
        return Regex.IsMatch(q,LocalData.S_Threads32_Mechanism_1)&&Regex.IsMatch(q,LocalData.S_Threads32_Mechanism_2);
    }
    public static bool UnsafeScene(string reply,string visual){
        if(String.IsNullOrWhiteSpace(reply))return true;
        if(Regex.IsMatch(reply,LocalData.S_Threads32_UnsafeScene_1))return true;
        if(Regex.IsMatch(reply,LocalData.S_Threads32_UnsafeScene_2))return true;
        if(!visual.Contains(LocalData.S_Threads32_SceneFallback_18)&&Regex.IsMatch(reply,LocalData.S_Threads32_UnsafeScene_3))return true;
        if(String.IsNullOrEmpty(reply)||Regex.IsMatch(reply,LocalData.S_Threads32_UnsafeScene_4))return true;
        if(!visual.Contains(LocalData.S_Threads32_SceneFallback_18)&&Regex.IsMatch(reply,LocalData.S_Threads32_UnsafeScene_5))return true;
        if(visual.Contains(LocalData.S_Threads32_UnsafeScene_6)&&!visual.Contains(LocalData.S_Threads32_UnsafeScene_7)&&Regex.IsMatch(reply,LocalData.S_Threads32_UnsafeScene_8))return true;
        return false;
    }
    const string SceneCheck=LocalData.S_Threads32_SceneCheck_1;
    Plan ObserveScene(string question,string visual,string reply,CancellationToken ct){
        if(!MayHold(question)||String.IsNullOrEmpty(visual)||UnsafeScene(reply,visual)||!SafeReply(reply)||Manual(reply)||Restricted(reply)||Untrusted(reply)||FalseHistory(reply)||
            Regex.IsMatch(question+reply,LocalData.S_Threads32_ObserveScene_1)||
            Regex.IsMatch(reply,LocalData.S_Threads32_ObserveScene_2))return null;
        foreach(Match n in Regex.Matches(reply,@"\d+(?:\.\d+)?%?"))if(!Regex.IsMatch(visual,@"(?<!\d)"+Regex.Escape(n.Value)+@"(?!\d)"))return null;
        if(!b.mind50){
            var v=Parse(model.Ask(SceneCheck,new{question,visual,reply},ct));
            if(!Pass(v,"sameGoal")||!Pass(v,"grounded")||!Pass(v,"useful"))return null;
        }
        return new Plan("可答",LocalData.S_Threads32_ObserveScene_3){answer=reply,noLearn=true,reviewOnly=true,exploratory=true};
    }
    const string Repair32=LocalData.S_Threads32_Repair32_1;
    static bool MissingProof(Plan p){
        return p.reason==LocalData.S_Threads32_MissingProof_1||p.reason==LocalData.S_Threads32_MissingProof_2||p.reason==LocalData.S_Threads32_MissingProof_3;
    }
}
