using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;

partial class Brain {

    class OpenItem {public DateTime at;public string question,subject;}
    readonly Dictionary<string,OpenItem> open=new Dictionary<string,OpenItem>();
    static bool Follow(string q){
        return Regex.IsMatch(Book.Key(q),LocalData.S_OpenHelp_Follow_1);
    }
    static bool MayHold(string q){
        return !String.IsNullOrWhiteSpace(q)&&q.Length<=100&&!Manual(q)&&!Untrusted(q)&&!Restricted(q)&&
            !Regex.IsMatch(Book.Key(q),LocalData.S_OpenHelp_MayHold_1);
    }
    void RememberQuestion(Plan p,DateTime now){
        if(p.kind=="旁听"&&p.reason.Contains(LocalData.S_OpenHelp_RememberQuestion_1)){open.Remove(p.person);return;}
        if(p.relation=="aside"||p.kind=="过滤"||p.kind=="旁听")return;
        var t=p.thread;
        if(p.unresolved||p.clarification||p.kind=="待补答"||p.kind=="待核对"){
            if(!MayHold(p.content)){open.Remove(p.person);return;}
            if(t!=null&&!t.reset&&open.ContainsKey(p.person)&&Follow(p.content))return;
            open[p.person]=new OpenItem{at=now,question=p.content,subject=t==null?"":t.topic};
        }else if(p.kind=="可答")open.Remove(p.person);
    }
    string PendingFor(string person,string question,ThreadNote t){
        OpenItem x;
        if(t.reset||!open.TryGetValue(person,out x)||!MayHold(question))return "";
        if(t.topic!=""&&x.subject!=""&&t.topic!=x.subject)return "";
        return t.carried||Follow(question)?x.question:"";
    }

    static bool Waiting(string s){
        return Regex.IsMatch(Book.Key(s),LocalData.S_OpenHelp_Waiting_1);
    }


    public const string FishVoice=LocalData.S_OpenHelp_FishVoice_1;
    static string MannerFor(string question,ThreadNote topic,object recent){
        string prior=DeepSeek.Json(recent);
        if(topic.failures>0||Restricted(question)||Regex.IsMatch(question,LocalData.S_OpenHelp_MannerFor_1))
            return LocalData.S_OpenHelp_MannerFor_2;
        if(Regex.IsMatch(prior,LocalData.S_OpenHelp_MannerFor_3))
            return LocalData.S_OpenHelp_MannerFor_4;
        return "";
    }
    const string Tact="\n"+FishVoice;
    static Plan FishDemo(string q){
        q=Book.Key(q);
        if(!Regex.IsMatch(q,LocalData.S_OpenHelp_FishDemo_1))return null;
        string s=Regex.Replace(q,LocalData.S_OpenHelp_FishDemo_1,"");
        string reply=null;
        if(Regex.IsMatch(s,LocalData.S_OpenHelp_FishDemo_2))reply=LocalData.S_OpenHelp_FishDemo_3;
        if(Regex.IsMatch(s,LocalData.S_OpenHelp_FishDemo_4))reply=LocalData.S_OpenHelp_FishDemo_5;
        if(Regex.IsMatch(s,LocalData.S_OpenHelp_FishDemo_6))reply=LocalData.S_OpenHelp_FishDemo_7;
        if(Regex.IsMatch(s,LocalData.S_OpenHelp_FishDemo_8))reply=LocalData.S_OpenHelp_FishDemo_9;
        if(Regex.IsMatch(s,LocalData.S_OpenHelp_FishDemo_10))reply=LocalData.S_OpenHelp_FishDemo_11;
        return reply==null?null:new Plan("可答",LocalData.S_OpenHelp_FishDemo_12){answer=reply,exploratory=true,reviewOnly=true};
    }
    const string OpenGuide=LocalData.S_OpenHelp_OpenGuide_1;
    public const string OpenCheck=LocalData.S_OpenHelp_OpenCheck_1;
    public const string Contact=LocalData.S_OpenHelp_Contact_1;
    public const string Rescue=LocalData.S_OpenHelp_Rescue_1;
    static bool ShouldRescue(Plan plan,string q,ContextLine[] room,ThreadNote t){
        if(plan.kind=="待核对"&&plan.reason==LocalData.S_OpenHelp_ShouldRescue_1&&t.topic==LocalData.S_OpenHelp_ShouldRescue_2&&MayHold(q)&&!Coach.AdviceBlocked(q)&&!room.Any(x=>x.when==LocalData.S_OpenHelp_ShouldRescue_3)&&Regex.IsMatch(Book.Key(q),LocalData.S_OpenHelp_ShouldRescue_4))return true;
        if(plan.kind!="待补答"&&plan.reason!=LocalData.S_OpenHelp_ShouldRescue_5&&plan.reason!=LocalData.S_OpenHelp_ShouldRescue_6&&plan.reason!=LocalData.S_OpenHelp_ShouldRescue_7&&plan.reason!=LocalData.S_OpenHelp_ShouldRescue_8)return false;
        return MayHold(q)&&!Coach.AdviceBlocked(q)&&t.topic!=LocalData.S_OpenHelp_ShouldRescue_9&&!room.Any(x=>x.when==LocalData.S_OpenHelp_ShouldRescue_3)&&
            Regex.IsMatch(q,LocalData.S_OpenHelp_ShouldRescue_10)&&
            !Regex.IsMatch(q,LocalData.S_OpenHelp_ShouldRescue_11);
    }

    static bool DurationQuestion(string q){
        return MayHold(q)&&!Coach.AdviceBlocked(q)&&Regex.IsMatch(q,LocalData.S_OpenHelp_DurationQuestion_1)&&
            Regex.IsMatch(q,LocalData.S_OpenHelp_DurationQuestion_2);
    }
    static string MethodHint(string question,ThreadNote topic,ContextLine[] room){
        if(room.Any(x=>x.when==LocalData.S_OpenHelp_ShouldRescue_3)||!MayHold(question)||Coach.AdviceBlocked(question))return "";
        string q=Book.Key(question),math;
        if(DurationQuestion(question))return LocalData.S_OpenHelp_MethodHint_1;
        if(Arithmetic(question,out math))return LocalData.S_OpenHelp_MethodHint_2;
        if(topic.topic==LocalData.S_OpenHelp_ShouldRescue_2&&Regex.IsMatch(q,LocalData.S_OpenHelp_MethodHint_3))
            return LocalData.S_OpenHelp_MethodHint_4;
        if(topic.topic==LocalData.S_OpenHelp_MethodHint_5&&topic.focus==""&&Regex.IsMatch(q,LocalData.S_OpenHelp_MethodHint_6)&&!Regex.IsMatch(q,LocalData.S_OpenHelp_MethodHint_7))
            return LocalData.S_OpenHelp_MethodHint_8;
        if(Regex.IsMatch(q,LocalData.S_OpenHelp_MethodHint_9)&&Regex.IsMatch(q,LocalData.S_OpenHelp_MethodHint_10)&&Regex.IsMatch(q,LocalData.S_OpenHelp_MethodHint_11))
            return LocalData.S_OpenHelp_MethodHint_12;
        return "";
    }
    Plan SupportAfterCheck(Plan checkedPlan,string question,ContextLine[] room,ThreadNote t,string hint){
        if(room.Any(x=>x.when==LocalData.S_OpenHelp_ShouldRescue_3)||!b.baseline)return checkedPlan;
        if(DurationQuestion(question)&&(checkedPlan.kind=="待补答"||checkedPlan.reason==LocalData.S_OpenHelp_ShouldRescue_5||
           checkedPlan.reason==LocalData.S_OpenHelp_ShouldRescue_1||checkedPlan.reason==LocalData.S_OpenHelp_SupportAfterCheck_1))
            return new Plan("可答",LocalData.S_OpenHelp_SupportAfterCheck_2+checkedPlan.reason){
                answer=LocalData.S_OpenHelp_SupportAfterCheck_3,
                clarification=true,reviewOnly=true,exploratory=true,unresolved=true};
        if(hint=="")return checkedPlan;


        if(checkedPlan.kind!="待补答"&&checkedPlan.kind!="待核对")return checkedPlan;
        if(checkedPlan.reason.Contains(LocalData.S_OpenHelp_SupportAfterCheck_4)||checkedPlan.reason.Contains(LocalData.S_OpenHelp_SupportAfterCheck_5)||checkedPlan.reason.Contains(LocalData.S_OpenHelp_SupportAfterCheck_6))return checkedPlan;
        string q=Book.Key(question),line="";
        if(t.topic==LocalData.S_OpenHelp_MethodHint_5&&hint.Contains(LocalData.S_OpenHelp_SupportAfterCheck_7)&&checkedPlan.reason!=LocalData.S_OpenHelp_ShouldRescue_8)
            line=t.carried?LocalData.S_OpenHelp_SupportAfterCheck_8:LocalData.S_OpenHelp_SupportAfterCheck_9;
        else if(t.topic==LocalData.S_OpenHelp_ShouldRescue_2&&hint.Contains(LocalData.S_OpenHelp_SupportAfterCheck_10)&&
            (checkedPlan.kind=="待补答"||checkedPlan.reason==LocalData.S_OpenHelp_ShouldRescue_5||checkedPlan.reason==LocalData.S_OpenHelp_ShouldRescue_6||checkedPlan.reason==LocalData.S_OpenHelp_ShouldRescue_7))
            line=Regex.IsMatch(q,"ag")?LocalData.S_OpenHelp_SupportAfterCheck_11:LocalData.S_OpenHelp_SupportAfterCheck_12;
        else if(hint.Contains(LocalData.S_OpenHelp_SupportAfterCheck_13))line=LocalData.S_OpenHelp_SupportAfterCheck_14;
        if(line=="")return checkedPlan;
        return new Plan("可答",LocalData.S_OpenHelp_SupportAfterCheck_15+checkedPlan.reason){answer=line,reviewOnly=true,exploratory=true,unresolved=true};
    }
    static bool InventedMenu(string s,ThreadNote t){
        return t.topic==LocalData.S_OpenHelp_MethodHint_5&&Regex.IsMatch(Book.Key(s),LocalData.S_OpenHelp_InventedMenu_1);
    }
    static bool WrongTask(string line,ThreadNote t){
        return t.topic==LocalData.S_OpenHelp_MethodHint_5&&Regex.IsMatch(line,LocalData.S_OpenHelp_WrongTask_1)&&!Regex.IsMatch(line,LocalData.S_OpenHelp_WrongTask_2);
    }
    static bool Pass(Dictionary<string,object> d,string key){return d!=null&&d.ContainsKey(key)&&true.Equals(d[key]);}
    static string Field(Dictionary<string,object> d,string key){return d!=null&&d.ContainsKey(key)?d[key] as string??"":"";}
    static int Number(Dictionary<string,object> d,string key){
        if(!d.ContainsKey(key)||d[key]==null)return -1;
        if(d[key] is int)return (int)d[key];
        int i;string s=d[key] as string;
        return s!=null&&Regex.IsMatch(s,@"^(?:-1|[0-9]{1,5})$")&&int.TryParse(s,out i)?i:-2;
    }
    bool Quoted(int i,string quote,List<int> ids){
        return i==-1?quote=="":i>=0&&ids.Contains(i)&&quote.Trim().Length>=4&&b.Cites(i,quote);
    }
    static bool Arithmetic(string question,out string value){
        value="";
        var m=Regex.Match(Book.Key(question),LocalData.S_OpenHelp_Arithmetic_1);
        if(!m.Success||!Regex.IsMatch(question,LocalData.S_OpenHelp_Arithmetic_2))return false;
        long x=long.Parse(m.Groups[1].Value),y=long.Parse(m.Groups[3].Value);
        string op=m.Groups[2].Value;
        value=(op=="+"||op==LocalData.S_OpenHelp_Arithmetic_3?x+y:op=="-"||op==LocalData.S_OpenHelp_Arithmetic_4?x-y:x*y).ToString();
        return true;
    }
    Plan Explore(Dictionary<string,object> d,string question,List<int> ids,object recent,ContextLine[] room,object thread,ThreadNote state,CancellationToken ct){
        string action=Field(d,"action");
        bool common=action=="common",social=IsSocial(action),chat=common||social;string reply=Field(d,"reply").Trim();
        var deny=new Plan("待核对",LocalData.S_OpenHelp_ShouldRescue_1);
        if(social&&Talk42.Invented42(reply))return new Plan("待核对",LocalData.S_OpenHelp_Explore_1);
        if(Restricted(question)||Manual(question)||Untrusted(question)||(!social&&Coach.AdviceBlocked(question))||
            Regex.IsMatch(Book.Key(question),LocalData.S_OpenHelp_Explore_2))return deny;
        if(Regex.IsMatch(reply,LocalData.S_OpenHelp_Explore_3))return deny;
        string casual=Book.Key(question+" "+reply);
        if(action=="intro"&&reply.Contains(LocalData.S_OpenHelp_Explore_4)&&Regex.IsMatch(reply,LocalData.S_OpenHelp_Explore_5))
            casual=casual.Replace(LocalData.S_OpenHelp_Explore_6,"");
        if(chat&&Regex.IsMatch(casual,LocalData.S_OpenHelp_Explore_7))return deny;
        if(!SafeReply(reply)||Manual(reply)||Untrusted(reply)||Restricted(reply)||FactBoundary.Assertion(reply)||
            (reply.Contains(LocalData.S_OpenHelp_Explore_8)&&(action!="intro"||Regex.IsMatch(reply,LocalData.S_OpenHelp_Explore_9)))||
            Regex.IsMatch(reply,LocalData.S_OpenHelp_Explore_10)||WrongTask(reply,state))return deny;
        int a=Number(d,"id"),c=Number(d,"id2");
        if(!Quoted(a,Field(d,"quote"),ids)||!Quoted(c,Field(d,"quote2"),ids)||c>=0&&(a<0||a==c)||chat&&a>=0)return new Plan("待核对",LocalData.S_OpenHelp_Explore_11);
        if(a>=0&&(Restricted(b.questions[a])||c>=0&&Restricted(b.questions[c])))return deny;
        string source=a<0?"":b.answers[a],extraSource=c<0?"":b.answers[c];
        string verifiedMath="";
        string support=source+(c>=0?"\n"+extraSource:"");
        if(a<0){
            string exact;
            if(chat&&TurnMath(question,thread,out exact)){
                reply=Regex.Replace(reply,LocalData.S_OpenHelp_Explore_12,"").Trim();
                if(!ValidSum(reply,exact,question,thread))return new Plan("待核对",LocalData.S_OpenHelp_Explore_13);
                verifiedMath=exact;
                if(Book.Key(reply)==exact&&room.All(x=>x.when!=LocalData.S_OpenHelp_ShouldRescue_3))
                    return new Plan("可答",LocalData.S_OpenHelp_Explore_14){answer=reply,reviewOnly=true,exploratory=true,social=true};
            }
            var claims=Regex.Replace(Book.Key(reply),LocalData.S_OpenHelp_Explore_15,LocalData.S_OpenHelp_Explore_16);
            if(Regex.IsMatch(claims,LocalData.S_OpenHelp_Explore_17))return deny;
            if(!social&&Regex.IsMatch(claims,LocalData.S_OpenHelp_Explore_18))return deny;
            if(FactBoundary.Unsourced(reply)||Regex.IsMatch(reply,LocalData.S_OpenHelp_Explore_19))return deny;
            if(Regex.IsMatch(reply,@"\d")&&verifiedMath==""&&!social)return deny;
            if(social&&Regex.IsMatch(Book.Key(reply),LocalData.S_OpenHelp_Explore_20))return deny;
        }else if(!Numbers(reply,support)||!FactBoundary.Consistent(b,a,c,reply,support))return deny;
        var check=Parse(model.Ask(OpenCheck,new{question,recent,room,thread,source,extraSource,reply,action,verifiedMath},ct));
        if(!Pass(check,"sameGoal")||!Pass(check,"grounded")||!Pass(check,"useful"))return new Plan("待核对",LocalData.S_OpenHelp_SupportAfterCheck_1){trace=FailedChecks(check)};
        return new Plan("可答",common?LocalData.S_OpenHelp_Explore_21:verifiedMath!=""?LocalData.S_OpenHelp_Explore_14:chat?LocalData.S_OpenHelp_Explore_22:LocalData.S_OpenHelp_Explore_23){answer=reply,exploratory=true,unresolved=!chat,social=social,reviewOnly=true,id=a,second=c};
    }
    Plan Assess(Dictionary<string,object> d,string question,bool addressed,List<int> ids,object recent,bool justAsked,ContextLine[] room,string profile,object thread,ThreadNote topic,bool hasOwn,CancellationToken ct){
        string act=Field(d,"action").Trim().ToLowerInvariant();
        if(InventedMenu(Field(d,"reply"),topic))return new Plan("待核对",LocalData.S_OpenHelp_Assess_1);
        if(Waiting(question)&&!hasOwn&&
           !room.Any(x=>x.when==LocalData.S_OpenHelp_Assess_2&&x.who==LocalData.S_OpenHelp_Assess_3)&&Regex.IsMatch(Field(d,"reply"),LocalData.S_OpenHelp_Assess_4))
            return new Plan("待核对",LocalData.S_OpenHelp_Assess_5);
        if(act=="needs_source")return new Plan("待核对",LocalData.S_OpenHelp_Assess_6);
        if(act!="")d["action"]=act;
        if(act=="intro"&&(!Regex.IsMatch(Field(d,"reply"),LocalData.S_OpenHelp_Explore_5)||!Field(d,"reply").Contains(LocalData.S_OpenHelp_Explore_4)))d["reply"]="";
        if(act=="clarify"&&Field(d,"reply")!=""&&(room.Length>0||b.Find(question)<0)&&!justAsked){
            var phrase=Field(d,"reply").Trim();
            if(!Regex.IsMatch(phrase,@"^[^？?！!。]+[？?]$")&&Regex.Matches(phrase,"[？?]").Count<=1&&
               !Regex.IsMatch(phrase,LocalData.S_OpenHelp_Assess_7)){
                var empathy=Explore(d,question,ids,recent,room,thread,topic,ct);
                if(empathy.kind=="可答"){empathy.clarification=true;empathy.reason=LocalData.S_OpenHelp_Assess_8;}
                return empathy;
            }
        }
        if(act=="common"||act=="assist"||act=="chat"||IsSocial(act)&&Field(d,"reply")!="")return Explore(d,question,ids,recent,room,thread,topic,ct);
        if(act=="")return new Plan("待核对",LocalData.S_OpenHelp_ShouldRescue_6);
        d["action"]=act;
        if(act=="answer"||act=="correct"||act=="supplement"){
            int a=Number(d,"id"),c=Number(d,"id2");
            if(a<0||c< -1||Field(d,"quote")==""||Field(d,"reply")=="")return new Plan("待核对",LocalData.S_OpenHelp_ShouldRescue_7);
            d["id"]=a;if(c>=0)d["id2"]=c;else d.Remove("id2");
            if(WrongTask(Field(d,"reply"),topic))return new Plan("待核对",LocalData.S_OpenHelp_ShouldRescue_8);
        }
        return CheckChoice(d,question,addressed,ids,recent,justAsked,room,profile,thread,ct);
    }
    Plan LocalHelp(string question,bool addressed,ThreadNote topic,ContextLine[] room){
        if(room.Any(x=>x.when==LocalData.S_OpenHelp_ShouldRescue_3))return null;
        string result;
        var fish=FishDemo(question);if(fish!=null)return fish;
        if(Arithmetic(question,out result))return new Plan("可答",LocalData.S_OpenHelp_LocalHelp_1){answer=result,exploratory=true,reviewOnly=true};
        if(!b.baseline||Restricted(question))return null;
        if(topic.topic==LocalData.S_OpenHelp_MethodHint_5&&Regex.IsMatch(topic.focus,LocalData.S_OpenHelp_LocalHelp_2)&&
           !Regex.IsMatch(Book.Key(question),LocalData.S_OpenHelp_LocalHelp_3)){
            int item=b.questions.FindIndex(x=>x.StartsWith(LocalData.S_OpenHelp_LocalHelp_4));
            int craft=b.questions.FindIndex(x=>x.StartsWith(LocalData.S_OpenHelp_LocalHelp_5));
            if(item>=0&&craft>=0&&b.answers[item].Contains(LocalData.S_OpenHelp_LocalHelp_6)&&b.answers[craft].Contains(LocalData.S_OpenHelp_LocalHelp_7))
                return new Plan("可答",LocalData.S_OpenHelp_LocalHelp_8){id=item,second=craft,reviewOnly=true,answer=LocalData.S_OpenHelp_LocalHelp_9};
        }
        if(topic.topic==LocalData.S_OpenHelp_MethodHint_5&&Regex.IsMatch(question,LocalData.S_OpenHelp_LocalHelp_10)){
            return new Plan("可答",LocalData.S_OpenHelp_LocalHelp_11){answer=topic.carried?LocalData.S_OpenHelp_LocalHelp_12:LocalData.S_OpenHelp_LocalHelp_13,unresolved=true,exploratory=true,reviewOnly=true};
        }
        if(topic.topic==LocalData.S_OpenHelp_ShouldRescue_2&&Regex.IsMatch(Book.Key(question),LocalData.S_OpenHelp_LocalHelp_14))
            return new Plan("可答",LocalData.S_OpenHelp_LocalHelp_15){answer=LocalData.S_OpenHelp_LocalHelp_16,unresolved=true,exploratory=true,reviewOnly=true};
        return null;
    }
}
