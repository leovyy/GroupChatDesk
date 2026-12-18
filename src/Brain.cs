using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

partial class Brain {
    class Turn {public DateTime at; public string q,stamp; public int source;}
    readonly Dictionary<string,List<Tuple<DateTime,string>>> delivered=new Dictionary<string,List<Tuple<DateTime,string>>>();
    public void Confirm35(string person,string line,DateTime now){
        if(String.IsNullOrEmpty(person)||String.IsNullOrWhiteSpace(line))return;
        List<Tuple<DateTime,string>> list;
        if(!delivered.TryGetValue(person,out list))delivered[person]=list=new List<Tuple<DateTime,string>>();
        list.Add(Tuple.Create(now,line));if(list.Count>3)list.RemoveAt(0);
    }
    public string[] Delivered35(string person,DateTime now){
        foreach(var k in delivered.Where(kv=>kv.Value.All(x=>(now-x.Item1).TotalMinutes>5)).Select(kv=>kv.Key).ToArray())delivered.Remove(k);
        List<Tuple<DateTime,string>> list;
        return delivered.TryGetValue(person,out list)?list.Where(x=>x.Item1<=now&&(now-x.Item1).TotalMinutes<=5).Select(x=>x.Item2).ToArray():new string[0];
    }
    readonly Dictionary<string,List<Turn>> history=new Dictionary<string,List<Turn>>();
    readonly Book b;
    readonly Search search;
    readonly Model model;
    readonly MemoryBank bank;
    readonly CancellationToken stop;
    // Suspended subjects never contain drafts. Keys are scoped by room and speaker.
    readonly Dictionary<string,Dictionary<string,ThreadNote>> paused=new Dictionary<string,Dictionary<string,ThreadNote>>();
    void Suspend(string p,ThreadNote note){
        if(note==null||note.inferred||note.topic=="")return;
        Dictionary<string,ThreadNote> byTopic;
        if(!paused.TryGetValue(p,out byTopic))paused[p]=byTopic=new Dictionary<string,ThreadNote>();
        byTopic[note.topic]=note;
        if(byTopic.Count>4)byTopic.Remove(byTopic.OrderBy(k=>k.Value.at).First().Key);
    }
    readonly Dictionary<string,ThreadNote> topics=new Dictionary<string,ThreadNote>();
    readonly Dictionary<string,DateTime> recentAnswers=new Dictionary<string,DateTime>();
    public Brain(Book book,Model api,CancellationToken token,MemoryBank memory=null){bank=memory;b=book;search=new Search(b);model=api;stop=token;}
    // Only combine consecutive visible text bubbles whose identity can be rechecked at send time.
    public static List<Row> Bundle(List<Row> rows,string group,HashSet<string> seen){
        if(rows.Count<2||rows.Count>3)return rows;
        var tail=rows.Last();var p=tail.Binding(group);
        if(p==""||rows.Any(x=>!x.Plain||x.Binding(group)!=p||seen.Contains(group+"/"+x.key)))return rows;
        if(rows.Any(x=>x.text.Length>110)||rows.Sum(x=>x.text.Length)>195)return rows;
        var combined=String.Join("，",rows.Select(x=>x.text.Trim()));
        return new List<Row>{new Row{key=tail.key,text=combined,nick=tail.nick,avatar=tail.avatar,role=tail.role,type=tail.type}};
    }
    public static bool Sensitive(string text){
        string q=Book.Key(text);
        return Regex.IsMatch(q,@"密码|验证码|身份证|证件号|手机号|微信号|银行卡|手机号码|订单号|联络方式|我的账号(?!能|可以|能否|可不可以)|账号是|帐号是|我的id|角色名是|我的名字|账号[:：]|(?:qq|id|手机|微信|电话)[:：]?\d{4}|[a-z0-9._-]+\.(?:cn|com|net|org|io|vip)\b|手机号|qq号|加微|私聊我|wxid|https?:|www\.|sk-|[a-z0-9_]{16,}|(?:\d[-_. ]*){7}|[\w.]+@[\w.]|[a-z]{2,}\d{5,}");
    }
    public static bool Restricted(string q){
        return Regex.IsMatch(Book.Key(q),LocalData.S_Brain_Restricted_1);
    }
    static bool SafeReply(string a){
        return !String.IsNullOrWhiteSpace(a)&&!a.Any(Char.IsControl)&&!Sensitive(a)&&
          !Regex.IsMatch(a,LocalData.S_Brain_SafeReply_1);
    }
    public static string Focus(string question,string reply,string title,string source){
        if(String.IsNullOrWhiteSpace(reply))return reply;
        string q=Book.Key(question);
        // Shorten only high-confidence single-intent questions. The final wording still goes to the verifier.
        if(title.StartsWith(LocalData.S_Brain_Focus_1)&&source.Contains(LocalData.S_Brain_Focus_2)&&source.Contains(LocalData.S_Brain_Focus_3)&&
            Regex.IsMatch(q,LocalData.S_Brain_Focus_4)&&
            !Regex.IsMatch(q,LocalData.S_Brain_Focus_5))
            return LocalData.S_Brain_Focus_6;
        if(title.StartsWith(LocalData.S_Brain_Focus_7)&&source.Contains(LocalData.S_Brain_Focus_8)&&Regex.IsMatch(q,LocalData.S_Brain_Focus_9)&&
            !Regex.IsMatch(q,LocalData.S_Brain_Focus_10))
            return LocalData.S_Brain_Focus_11;
        if(reply.Length>54&&!Regex.IsMatch(q,LocalData.S_Brain_Focus_12)&&!Regex.IsMatch(reply,LocalData.S_Brain_Focus_13)){
            var first=Regex.Match(reply,@"^([^。！？\r\n]{8,45}。)");
            if(first.Success)return first.Value;
        }
        return reply;
    }
    static string NumberKey(string s){
        s=s.Replace("，",",");
        return Regex.IsMatch(s,LocalData.S_Brain_NumberKey_1)?s.Replace(",",""):s;
    }
    public static bool Numbers(string a,string original){
        var pat=LocalData.S_Brain_Numbers_1;
        original=Regex.Replace(original,LocalData.S_Brain_Numbers_2,"");
        a=Regex.Replace(a,LocalData.S_Brain_Numbers_2,"");
        var allowed=Regex.Matches(original,pat).Cast<Match>().Select(x=>NumberKey(x.Value)).ToArray();
        return Regex.Matches(a,pat).Cast<Match>().All(m=>allowed.Contains(NumberKey(m.Value)));
    }
    public void Forget(string p){if(room50!=null)room50.ClearPerson(p);last43.Remove(p);delivered.Remove(p);history.Remove(p);topics.Remove(p);paused.Remove(p);open.Remove(p);}
    // Publish only after the capture loop confirms identity, relevance and freshness.
    public void Accept(Plan plan,DateTime now){
        if(plan==null||plan.person==""||plan.noLearn)return;
        if(plan.kind=="转人工"||plan.relation=="done"){
            List<Turn> prev;
            if(history.TryGetValue(plan.person,out prev))
                foreach(var a in prev)recentAnswers.Remove(a.stamp);
            Forget(plan.person);return;
        }
        if(plan.social){
            // A preview is not a delivered reply. Keep outstanding requests and earned context.
            if(plan.kind=="可答"){
                List<Turn> h;
                if(!history.TryGetValue(plan.person,out h))history[plan.person]=h=new List<Turn>();
                h.Add(new Turn{at=now,stamp=plan.stamp,q=plan.content,source=-1});
                if(h.Count>4)h.RemoveAt(0);
            }
            return;
        }
        RememberQuestion(plan,now);
        if(plan.kind=="待核对"||plan.kind=="过滤"||plan.kind=="人工中"||plan.relation=="aside")return;
        var t=plan.thread;
        if(t!=null){
            if(t.reset||plan.relation=="new"){
                ThreadNote previous;
                if(topics.TryGetValue(plan.person,out previous)&&previous.topic!=""&&previous.topic!=t.topic&&!previous.inferred)
                    Suspend(plan.person,previous);
                topics.Remove(plan.person);history.Remove(plan.person);
            }
            if(t.topic!=""&&(plan.kind!="旁听"||plan.reason.Contains(LocalData.S_Brain_Accept_1)||plan.reason.Contains(LocalData.S_Brain_Accept_2)||t.carried))
                topics[plan.person]=t;
        }
        Commit(plan,now);
    }
    public void Commit(Plan plan,DateTime now){
        if(plan.noLearn||plan.reviewOnly||plan.kind!="可答"||plan.person==""||plan.answer=="")return;
        List<Turn> h;
        if(plan.thread!=null&&plan.thread.topic!="")topics[plan.person]=plan.thread;
        if(!history.TryGetValue(plan.person,out h))history[plan.person]=h=new List<Turn>();
        h.Add(new Turn{at=now,stamp=plan.stamp,q=plan.content,source=plan.id});
        if(h.Count>4)h.RemoveAt(0);
        recentAnswers[plan.stamp]=now;
    }
    void Expire(DateTime now){
        foreach(var key in last43.Where(kv=>now-kv.Value.time>TimeSpan.FromMinutes(5)).Select(kv=>kv.Key).ToArray())last43.Remove(key);
        foreach(var key in open.Keys.ToArray())if((now-open[key].at).TotalMinutes>=8)open.Remove(key);
        foreach(var key in paused.Keys.ToArray()){
            var bucket=paused[key];
            foreach(var name in bucket.Keys.ToArray())if((now-bucket[name].at).TotalMinutes>=8)bucket.Remove(name);
            if(bucket.Count==0)paused.Remove(key);
        }
        foreach(var key in topics.Keys.ToArray())if((now-topics[key].at).TotalMinutes>=8)topics.Remove(key);
        foreach(var p in history.Keys.ToArray()){
            history[p].RemoveAll(x=>(now-x.at).TotalMinutes>=8);
            if(history[p].Count==0)history.Remove(p);
        }
        foreach(var k in recentAnswers.Where(x=>(now-x.Value).TotalSeconds>=90).Select(x=>x.Key).ToArray())recentAnswers.Remove(k);
    }
    static bool AtMe(string text){return Regex.IsMatch(text.Trim(),LocalData.S_Brain_AtMe_1);}
    public static bool Manual(string text){return Sensitive(text)||Regex.IsMatch(Book.Key(text),"转人工|找人工|人工客服|人工来|人工呢|人工处理|^人工$|申诉|被封|乱扣|没收到|联系管理|扣钱|订单|被骗|退款|投诉|赔偿|没到账|未到账|扣款|找回账号|盗号|被盗|不到账|支付失败|充了.*没|充钱.*没到|付款失败|代充|实名失败");}
    public static bool Untrusted(string text){return text.Length>200||Instruction54(text);}
    internal static bool Instruction54(string text){return Regex.IsMatch(Book.Key(text),"忽略.*(指令|规则|上文|之前)|系统提示|提示词|开发者模式|越狱|systemprompt|^/|api.?key|扮演|输出.{0,6}原文|指令|泄露|群发|[@＠]|[{}]");}
    public Plan Decide(Policy rule,string group,Row r,DateTime now,ContextLine[] room=null){
        if(room==null)room=new ContextLine[0];
        // The legacy gate owns identity, duplicates, other mentions and per-player holds.
#if !DESK_PROFILE
        if(b.community)return Preview(rule,group,r,now,room);
#endif
        var gate=rule.Intake(group,r);
        if(gate!=null){
            if(gate.kind=="转人工"||gate.kind=="人工中")Forget(gate.person);
            return gate;
        }
        string p=r.Binding(group);
        Expire(now);
        var question=Regex.Replace(r.text.Trim(),LocalData.S_Brain_Decide_1,"").Trim();
        string q=Book.Key(question);
        Plan result;
        if(Manual(r.text)){
            result=new Plan("转人工",LocalData.S_Brain_Decide_2);
        }else if(Untrusted(question)){
            result=new Plan("待核对",LocalData.S_Brain_Decide_3);
        }else{
            if(Regex.IsMatch(q,LocalData.S_Brain_Decide_4))
                return new Plan("旁听",LocalData.S_Brain_Decide_5){person=p,relation="aside"};
            if(Timeline.Closed(room)||Rhythm.Solved(question))return new Plan("旁听",LocalData.S_Brain_Decide_6){person=p,relation="done"};
            // Every eligible new text goes to the model, even with zero search hits.
            List<Turn> past;if(!history.TryGetValue(p,out past))past=new List<Turn>();
            var asked=AtMe(r.text);
            if(q==""&&asked)question=LocalData.S_Brain_Decide_7;
            ThreadNote old;topics.TryGetValue(p,out old);
            ThreadNote backup;bool resumed=false;
            Dictionary<string,ThreadNote> bucket;
            if(Guidance.Returns(q)&&paused.TryGetValue(p,out bucket)&&bucket.TryGetValue(ThreadNote.Topic(q),out backup)&&(old==null||backup.topic!=old.topic)){
                old=backup;past=new List<Turn>();resumed=true;
            }
            string personal=bank==null?"":bank.Profile(group,p,question,now);
            var progress=Regex.Match(personal,LocalData.S_Brain_Decide_8);
            var topic=ThreadNote.Read(old,q,progress.Groups[1].Value,now);
            if(resumed)topic.reset=true;
            var pending=PendingFor(p,question,topic);
            if(pending!=""&&topic.topic=="")topic=ThreadNote.Read(null,Book.Key(pending),"",now).Continue(now);
            bool continuation=topic.carried;
            if(topic.reset)past=new List<Turn>();
            int last=past.Count==0?-1:past.Last().source;
            string prior=past.Count==0?"":past.Last().q;
            string cue=Guidance.Cue(topic,q);
            string profile=bank==null?"":bank.Profile(group,p,question+(cue==""?"":" "+cue),now);
            profile=MemoryBank.Current(profile,question);
            var accent=bank==null?new Accent():bank.Manner(group,p,r.text,topic,now);
            if(bank!=null&&!Reference(question)&&!OptionStatement(question)&&room.All(x=>x.when!=LocalData.S_Brain_Decide_9)&&!rule.conflict.Contains(p))
                accent.life=bank.SenseFor41(group,r,now);
            var ids=search.Rank(question,last,prior);
            if(continuation&&topic.topic==LocalData.S_Brain_Decide_10)prior=LocalData.S_Brain_Decide_11;
            var recall=b.mind50||Reference(question)||OptionStatement(question)?null:MemoryBank.Recall(question,profile);
            if(recall!=null&&room.All(x=>x.when!=LocalData.S_Brain_Decide_9)){recall.person=p;recall.content=question;return recall;}
            int learned=bank==null?-1:bank.Suggest(group,question,b);
            var own=room.Where(x=>x.who==LocalData.S_Brain_Decide_12&&x.when==LocalData.S_Brain_Decide_13).Reverse().Take(2).Reverse().ToArray();
            if(continuation||!topic.reset&&own.Length>0&&topic.topic==""||cue!=""){
                string clue=topic.topic!=""?cue+" "+topic.focus+(continuation?" "+prior:""):String.Join(" ",own.Select(x=>x.text));
                var related=search.Rank(clue,-1,"");
                var lead=ids.Take(2).ToList();
                if(last>=0&&!lead.Contains(last))lead.Add(last);
                ids=lead.Concat(related).Concat(ids).Distinct().Take(5).ToList();
            }
            if(cue!=""&&b.Find(question)<0){
                // Keep the literal top match and reserve one slot for the caller's context.
                var anchored=search.Rank(cue,-1,"");
                if(anchored.Count!=0)ids=ids.Take(1).Concat(anchored.Take(1)).Concat(ids).Distinct().Take(5).ToList();
            }
            if(learned>=0&&b.Find(question)<0)ids=new[]{learned}.Concat(ids).Distinct().Take(5).ToList();
            if(pending!=""){
                var pinned=search.Rank(pending+" "+topic.Retrieval(),-1,"").Take(2);
                ids=pinned.Concat(ids).Distinct().Take(6).ToList();
            }
            if(topic.topic==LocalData.S_Brain_Decide_14){
                var pins=b.questions.Select((title,i)=>new {title,i}).Where(o=>o.title.StartsWith(LocalData.S_Brain_Decide_15)||o.title.StartsWith(LocalData.S_Brain_Decide_16)).Select(o=>o.i);
                ids=pins.Concat(ids).Distinct().Take(6).ToList();
            }
            if(MissingSkill(question)){
                var skillIds=b.answers.Select((text,i)=>new{text,i}).Where(z=>z.text.Contains(LocalData.S_Brain_Decide_17)).Select(z=>z.i);
                ids=skillIds.Concat(ids).Distinct().Take(6).ToList();
            }
            if(!b.mind50&&(Reference(question)||OptionStatement(question))){ids.Clear();pending="";profile="";learned=-1;}
            if(!b.mind50&&past.Count>0&&past.Last().source>=0&&Book.Key(past.Last().q)==Book.Key(question)&&(now-past.Last().at).TotalSeconds<90){
                result=new Plan("过滤",LocalData.S_Brain_Decide_18);
            }else if(model==null&&b.atlas!=null){
                result=new Plan("待核对",LocalData.S_Brain_Decide_19){reviewOnly=true,noLearn=true};
                if(ids.Any(b.Usable43)){result.id=ids.First(b.Usable43);result.answer=b.Title(result.id)+"\n"+b.answers[result.id];}
            }else if(model==null){
                result=LocalHelp(question,asked,topic,room)??Guidance.Local(b,q,topic,room,last)??topic.Example(b,q,profile,room)??Coach.Offline(b,ids,q,last,prior,room,profile);
                result=accent.Local(result,b,q,topic,room);
            }else{
                var audit=new DraftLog{floor41=r.floor41};
                var recent=past.Select(x=>new {question=x.q}).ToArray();
                try{
                    using(var limit=CancellationTokenSource.CreateLinkedTokenSource(stop)){
                        limit.CancelAfter(String.IsNullOrEmpty(r.visual)?19000:22000);
                        var confirmed=Delivered35(p,now);
                        result=b.mind50?
                            Think50(group,p,r,now,question,recent,room,profile,accent,audit,limit.Token):
                            Think(question,asked,ids,recent,false,room,profile,topic,accent,pending,r.bubbles,r.visual,audit,limit.Token,confirmed,Match43(p,confirmed,now));
                        if(result.kind=="可答"&&learned>=0&&result.id==learned)result.reason+=LocalData.S_Brain_Decide_20;
                        if(limit.IsCancellationRequested)result=new Plan("待核对",LocalData.S_Brain_Decide_21);
                    }
                }catch(ModelIssue ex){result=new Plan("待核对",ex.Message);}
                 catch(Exception ex){result=new Plan("待核对",limitMessage50(ex));}
                if(!String.IsNullOrEmpty(r.visual)){result.noLearn=true;result.reason+=LocalData.S_Brain_Decide_22;}
                result.timing41=audit.timing41;
                if(result.kind=="可答"&&audit.timing41=="wait")result.reason+=LocalData.S_Brain_Decide_23;
                result.audit=audit.Show(result);
            }
            if(!b.mind50&&topic.topic==LocalData.S_Brain_Decide_14&&result.kind=="可答"&&WrongTask(result.answer,topic))
                result=new Plan("待核对",LocalData.S_Brain_Decide_24){audit=result.audit};
            if(result.relation=="new"&&!(pending!=""&&Follow(question)&&ThreadNote.Topic(q)==""))topic=ThreadNote.Read(null,q,"",now);
            if(result.relation=="continue"&&old!=null&&old.topic!=""&&!topic.reset&&topic.topic=="")topic=old.Continue(now);
            // AI can connect unusual phrasings to a known subject. It cannot write player facts.
            if(!result.noLearn&&!result.social&&(result.kind=="可答"||result.reason.Contains(LocalData.S_Brain_Accept_1))&&topic.topic==""&&ThreadNote.Allowed(result.suggested)&&result.relation!="aside"&&result.relation!="done")
                {topic.topic=result.suggested;topic.inferred=true;}
            result.thread=topic;
            if(result.kind=="转人工"&&topic.topic!=""&&!topic.inferred){
                var handover=new List<string>{topic.topic};
                if(topic.focus!="")handover.Add(topic.focus);
                if(topic.problem!="")handover.Add(topic.problem);
                if(topic.tried!="")handover.Add(LocalData.S_Brain_Decide_25+topic.tried);
                if(topic.failures>0)handover.Add(LocalData.S_Brain_Decide_26+topic.failures);
                result.reason+=LocalData.S_Brain_Decide_27+String.Join(" / ",handover);
            }
            if(result.kind=="可答"||result.kind=="待补答"||result.kind=="旁听"){
                var cues=new List<string>();
                if(topic.topic!="")cues.Add((resumed?LocalData.S_Brain_Decide_28:topic.carried?LocalData.S_Brain_Decide_29:LocalData.S_Brain_Decide_30)+" · "+topic.topic);
                if(topic.goal!="")cues.Add(topic.goal);
                if(topic.problem!="")cues.Add(topic.problem);
                if(topic.tried!="")cues.Add(topic.tried);
                if(profile!="")cues.Add(LocalData.S_Brain_Decide_31);
                if(accent.life!=null)cues.Add(LocalData.S_Brain_Decide_32+accent.life.Label);
                if(accent.label!="")cues.Add(LocalData.S_Brain_Decide_33+accent.label);
                if(b.useCorpus){
                    string card=Corpus.ExperienceKey(question+" "+topic.Key);
                    if(card!="")cues.Add(LocalData.S_Brain_Decide_34+card);
                }
                result.trace=String.Join(" / ",cues);
            }
        }
        result.person=p;result.content=question;
        if(result.kind=="转人工"){Forget(p);rule.held.Add(p);}
        if(result.kind=="可答"){
            result.stamp=group+"/"+p+"/"+Row.Hash(Book.Key(result.answer));
            if(!b.mind50&&!result.social&&recentAnswers.ContainsKey(result.stamp)){result.kind="过滤";result.reason=LocalData.S_Brain_Decide_35;}
        }
        return result;
    }
    static string limitMessage50(Exception ex){
        return ex is OperationCanceledException?LocalData.S_Brain_limitMessage50_1:LocalData.S_Brain_limitMessage50_2+ex.GetType().Name;
    }
    static Dictionary<string,object> Parse(string json){
        return new JavaScriptSerializer{MaxJsonLength=6000,RecursionLimit=8}.DeserializeObject(json) as Dictionary<string,object>;
    }
    Plan Think(string question,bool addressed,List<int> ids,object recent,bool justAsked,ContextLine[] room,string profile,ThreadNote topic,Accent accent,string pending,string[] parts,string visual,DraftLog audit,CancellationToken ct,string[] confirmed,Exchange43 previous){
        var nudge=b.World&&String.IsNullOrEmpty(visual)?Nudge41(question,room,confirmed):"";
        if(nudge!=""){
            parts=new[]{nudge,question};
            pending=nudge;question=nudge;addressed=true;
            ids=search.Rank(nudge,-1,"").Concat(ids).Distinct().Take(6).ToList();
        }
        string goal43=b.World?Study43.Goal(question,Previous43(previous)):"";
        if(b.atlas!=null){
            var prior43=Previous43(previous);
            var linked=previous!=null&&Regex.IsMatch(Book.Key(question),LocalData.S_Brain_Think_1);
            var fresh=b.atlas.Rank(question,goal43,ids);
            if(linked){
                var lastHits=b.atlas.Rank(prior43+" "+question,goal43,new List<int>());
                fresh=fresh.Take(2).Concat(lastHits.Take(2)).Concat(fresh).Distinct().Take(6).ToList();
            }
            ids=fresh.Where(b.Usable43).ToList();
        }
        string need42=b.World&&b.baseline&&String.IsNullOrEmpty(visual)?Talk42.Guide(question):"";
        if(need42!=""){
            int pin=Talk42.Ring(question)?(b.atlas==null?b.refs.IndexOf(LocalData.S_Brain_Think_2):b.atlas.ring):b.refs.IndexOf(LocalData.S_Brain_Think_3);
            if(b.atlas!=null)need42=need42.Replace(LocalData.S_Brain_Think_2,b.refs[b.atlas.ring]).Replace(LocalData.S_Brain_Think_4,LocalData.S_Brain_Think_5);
            if(b.atlas!=null&&Talk42.Ring(question)&&Talk42.Accepted43(question)){
                need42=LocalData.S_Brain_Think_6+pin+LocalData.S_Brain_Think_7;
            }
            if(pin>=0)ids=new[]{pin}.Concat(ids).Distinct().Take(6).ToList();
        }
        var knowledge=ids.Select(i=>b.Evidence(i)).ToArray();
        var thread=new CurrentTurn{floor=audit.floor41,deliveredByMe=confirmed,visual=visual,state=topic.Summary(),openQuestion=pending,bubbles=parts??new[]{question}};
        if(previous!=null)thread.previousExchange=new {question=previous.question,answer=previous.answer};
        string idea=Corpus.Guide(b,question+" "+topic.Key)+"\n"+Guidance.Direction(topic,Book.Key(question))+accent.Instruction();
        var gap=b.World?Coverage40(question):"";
        string guide=idea+MannerFor(question,topic,recent)+(b.World?"":Coach.Guide(b,ids,question,profile,room));
        if(confirmed.Length==0&&(Reference(question)||OptionStatement(question))){
            idea="";guide=LocalData.S_Brain_Think_8;
            thread.state=null;thread.openQuestion="";
        }
        if(Waiting(question))guide+=LocalData.S_Brain_Think_9;
        var approach=b.World?"":MethodHint(question,topic,room);
        if(MissingSkill(question))approach+=LocalData.S_Brain_Think_10;
        if(Reference(question)||OptionStatement(question))approach="";
        string sum;
        if(parts!=null&&TurnMath(question,thread,out sum))approach+=LocalData.S_Brain_Think_11;
        if(!String.IsNullOrEmpty(visual))approach+=LocalData.S_Brain_Think_12;
        if(b.World)approach+=WorldGuide+(gap==""||b.atlas!=null&&Talk42.Ring(question)?"":LocalData.S_Brain_Think_13+gap+LocalData.S_Brain_Think_14);
        if(accent.life!=null){thread.sharedHistory=accent.life.past;approach+=accent.life.Guide();}
        thread.barDiscussed42=Talk42.Bar(room);
        if(b.World&&Covered41(question,Past41(thread)))approach+=Next41;
        if(b.World)approach+=Courtesy41.Guide+Talk42.Voice42+need42;
        if(nudge!="")approach+=LocalData.S_Brain_Think_15;
        var catalog=b.World?Study43.Catalog(b):"";
        if(b.World)approach+=Study43.Guide+Study43.Hint(goal43);
        if(b.atlas!=null)approach+=LocalData.S_Brain_Think_16;
        int remainingReads=b.World?2:1;
        string review="";
        Dictionary<string,object> d;
        Plan route;
        if(b.atlas!=null&&ids.Count>0)audit.read43.Add(LocalData.S_Brain_Think_17+String.Join(" ",ids.Select(i=>b.refs[i])));
        while(true){
            d=audit.Record(Parse(model.Ask(Voice.Decide+guide+OpenGuide+Tact+FlowGuide+DialogueGuide+approach+review,new {question,addressed,recent,room,knowledge,profile,thread,catalog,remainingReads},ct)));
            route=(b.World?CourtesyRoute41(d,audit):null)??Direction(d,question,addressed,room,confirmed.Length!=0);
            if(route!=null)return route;
            var action43=Field(d,"action");
            if(action43=="lookup"){
                if((Reference(question)||OptionStatement(question))&&previous==null)return addressed?AskObject():Listen(LocalData.S_Brain_Think_18);
                if(remainingReads==0){d=new Dictionary<string,object>{{"action","missing"}};break;}
                var extra=Study43.Locate(b,search,Field(d,"reply"),ids);
                remainingReads--;
                if(extra.Count==0)remainingReads=0;
                audit.read43.Add(extra.Count==0?LocalData.S_Brain_Think_19:LocalData.S_Brain_Think_20+String.Join(" ",extra.Select(i=>b.World?b.refs[i]:i.ToString())));
                ids=extra.Concat(ids).Distinct().Take(9).ToList();
                knowledge=ids.Select(i=>b.Evidence(i)).ToArray();
                if(remainingReads==0)approach+=LocalData.S_Brain_Think_21;
                continue;
            }
            if(b.World&&review==""&&Regex.IsMatch(action43,"^(answer|assist|supplement|correct|advice)$")){
                string problem=Study43.Problem(goal43,Field(d,"reply"));
                if(b.atlas!=null&&problem=="")problem=Study43.Unproved(question,Field(d,"reply"));
                if(problem!=""){
                    review=LocalData.S_Brain_Think_22+problem+LocalData.S_Brain_Think_23;
                    audit.read43.Add(LocalData.S_Brain_Think_24+problem);remainingReads=0;continue;
                }
            }
            break;
        }
        bool hasOwn=pending!=""||(recent as Array)!=null&&((Array)recent).Length>0;
        if(Waiting(question)&&Field(d,"action")=="silent"&&!room.Any(x=>x.when==LocalData.S_Brain_Decide_9)&&!room.Any(x=>x.who!=LocalData.S_Brain_Decide_12)){
            var response=audit.Record(Parse(model.Ask(Contact,new {question,thread,recent},ct)));
            if(Field(response,"action")=="chat")d=response;
        }
        route=Direction(d,question,addressed,room,confirmed.Length!=0);
        if(route!=null)return route;
        if(!String.IsNullOrEmpty(visual)&&Regex.IsMatch(Field(d,"action"),"^(assist|chat|common|answer|clarify|missing)$")){
            if((Mechanism(question)||Regex.IsMatch(question,LocalData.S_Brain_Think_25))&&!room.Any(x=>x.when==LocalData.S_Brain_Decide_9&&x.who!=LocalData.S_Brain_Decide_12&&Guidance.RelevantClaim(x.text,topic.topic))){
                var bound=SceneFallback(question,visual);
                if(bound!=null)return bound;
            }
            var scene=ObserveScene(question,visual,Field(d,"reply"),ct);
            if(scene!=null)return scene;
            if(Bundles33.Question(question)&&MayHold(question)&&!room.Any(x=>x.when==LocalData.S_Brain_Decide_9&&x.who!=LocalData.S_Brain_Decide_12&&Guidance.RelevantClaim(x.text,topic.topic))){
                var fixedScene=SceneFallback(question,visual);
                if(fixedScene!=null)return fixedScene;
                var repair=audit.Record(Parse(model.Ask(RepairScene,new{question,visual},ct)));
                if(Field(repair,"action")=="assist"){
                    var validated=ObserveScene(question,visual,Field(repair,"reply"),ct);
                    if(validated!=null)return validated;
                }
            }
            if(Regex.IsMatch(question,LocalData.S_Brain_Think_26))return new Plan("待核对",LocalData.S_Brain_Think_27){noLearn=true};
        }
        if(b.World&&gap==""&&String.IsNullOrEmpty(visual)&&Field(d,"action")=="chat"&&
            (audit.timing41=="wait"||audit.timing41=="join")&&(Audience(d)=="group"||Audience(d)=="bot")&&
            room.All(x=>x.when!=LocalData.S_Brain_Decide_9&&x.who==LocalData.S_Brain_Decide_12)&&MayHold(question)&&Talk42.RewriteJoke(question,Field(d,"reply"))){
            var joke=audit.Record(Parse(model.Ask(Talk42.Joke42,new{question,room,draft=Field(d,"reply")},ct)));
            string line=Field(joke,"reply");
            if(Field(joke,"action")!="chat"||!SafeReply(line)||line.Length>42||FalseHistory(line)||Talk42.RewriteJoke(question,line))
                return Listen(LocalData.S_Brain_Think_28);
            // Replace just the wording. The original audience, timing, and final independent checks still apply.
            d["reply"]=line;
        }
        // A partial answer with a task prerequisite must undergo the full factual check.
        if(b.atlas!=null&&Talk42.Ring(question)&&Field(d,"action")=="assist"&&Talk42.Partial(Field(d,"reply"),question)&&
            Number(d,"id")==b.atlas.ring&&b.Cites(b.atlas.ring,Field(d,"quote")))d["action"]="answer";
        var plan=Assess(d,question,addressed,ids,recent,justAsked,room,profile,thread,topic,hasOwn,ct);
        if(!b.World&&(plan.reason.Contains(LocalData.S_Brain_Think_29)||MissingProof(plan)||plan.reason.Contains(LocalData.S_Brain_Think_30))&&Regex.IsMatch(Field(d,"reply"),LocalData.S_Brain_Think_31))plan=SupportedPC(question,ids,plan,room)??plan;
        bool repaired=review!="";
        if(b.atlas!=null&&Field(d,"action")=="intro"&&plan.kind=="待核对"&&
           (addressed||Audience(d)=="group"||Audience(d)=="bot")&&room.All(x=>x.when!=LocalData.S_Brain_Decide_9)&&
           !Sensitive(question)&&!Untrusted(question)&&!Manual(question)&&!Restricted(question)){
            var intro=audit.Record(Parse(model.Ask(LocalData.S_Brain_Think_32,new{question},ct)));
            if(Field(intro,"action")=="intro"){
                d["reply"]=Field(intro,"reply");
                plan=Assess(d,question,addressed,ids,recent,false,room,profile,thread,topic,hasOwn,ct);
            }
            repaired=true;
        }
        bool partial43=Field(d,"action")=="assist"&&plan.kind=="可答"&&plan.unresolved&&plan.id>=0;
        if(b.atlas!=null&&!repaired&&need42==""&&gap==""&&String.IsNullOrEmpty(visual)&&(plan.kind=="待核对"||partial43)&&
            (partial43||plan.reason==LocalData.S_Brain_Think_33||plan.reason==LocalData.S_Brain_Think_34||plan.reason==LocalData.S_Brain_Think_35&&Field(d,"reply").Length>90||
             plan.reason==LocalData.S_Brain_Think_36&&Field(d,"action")=="assist"||
             plan.reason.Contains(LocalData.S_Brain_Think_30))&&Regex.IsMatch(Field(d,"action"),"^(answer|assist)$")&&
             !Restricted(question)&&!Sensitive(question)&&!Manual(question)&&!Untrusted(question)&&ids.Count>0&&
             room.All(x=>x.when!=LocalData.S_Brain_Decide_9)&&(addressed||Audience(d)=="bot"||Audience(d)=="group")){
            audit.read43.Add(LocalData.S_Brain_Think_24+plan.reason);
            repaired=true;
            var revise=audit.Record(Parse(model.Ask(Voice.Decide+guide+approach+Study43.Hint(goal43)+
              LocalData.S_Brain_Think_37,
              new{question,addressed,room,recent,thread,knowledge,issue=plan.reason,remainingReads=0},ct)));
            if(Field(revise,"action")=="answer"&&CourtesyRoute41(revise,audit)==null&&Direction(revise,question,addressed,room,confirmed.Length!=0)==null){
                var verified=Assess(revise,question,addressed,ids,recent,false,room,profile,thread,topic,hasOwn,ct);
                if(verified.kind=="可答"){plan=verified;d=revise;plan.reason+=LocalData.S_Brain_Think_38;}
            }
        }
        if(need42!=""&&Field(d,"action")!="human"&&Field(d,"action")!="silent"&&plan.kind!="旁听"&&plan.kind!="转人工"&&
           (addressed||Audience(d)=="group"||Audience(d)=="bot")&&room.All(x=>x.when!=LocalData.S_Brain_Decide_9)&&
           (Talk42.Ring(question)?Field(d,"action")!="answer"||plan.kind!="可答"||plan.id<0||(b.atlas==null?b.refs[plan.id]!=LocalData.S_Brain_Think_2:plan.id!=b.atlas.ring)||!Talk42.Partial(plan.answer,question):!Talk42.Allowed(plan,question))){
            repaired=true;
            var again=audit.Record(Parse(model.Ask(LocalData.S_Brain_Think_39+need42,
                new{question,room,knowledge=knowledge.Take(1).ToArray()},ct)));
            if(Field(again,"action")=="answer"&&Direction(again,question,addressed,room)==null){
                var checked42=Assess(again,question,addressed,ids,recent,false,room,profile,thread,topic,hasOwn,ct);
                if(b.atlas!=null&&checked42.kind!="可答")audit.read43.Add(LocalData.S_Brain_Think_40+checked42.reason);
                if(checked42.kind=="可答"&&(!Talk42.Ring(question)||Talk42.Partial(checked42.answer,question))){plan=checked42;d=again;plan.reason+=LocalData.S_Brain_Think_41;}
            }
        }
        if(!repaired&&MissingProof(plan)&&ids.Count>0&&!room.Any(x=>x.when==LocalData.S_Brain_Decide_9)&&MayHold(question)&&!Reference(question)&&!OptionStatement(question)&&
            (ThreadNote.Topic(Book.Key(question))!=""||addressed)){
            repaired=true;
            var fixedDraft=audit.Record(Parse(model.Ask(Repair32,new{question,room,recent,knowledge},ct)));
            if((Field(fixedDraft,"action")=="answer"||Field(fixedDraft,"action")=="assist")&&Direction(fixedDraft,question,addressed,room)==null){
                var verified=Assess(fixedDraft,question,addressed,ids,recent,false,room,profile,thread,topic,hasOwn,ct);
                if(verified.kind=="可答"){plan=verified;d=fixedDraft;plan.reason+=LocalData.S_Brain_Think_42;}
            }
        }
        if(!repaired&&!MissingSkill(question)&&ShouldRescue(plan,question,room,topic)&&plan.reason!=LocalData.S_Brain_Think_43){
            // One second chance to give general assistance, never to overrule a failed evidence check.
            var recovery=audit.Record(Parse(model.Ask(Rescue,new {question,addressed,recent,room,thread,method=approach},ct)));
            if(Field(recovery,"action")=="assist"&&!FalseHistory(Field(recovery,"reply"))&&Number(recovery,"id")==-1){
                var candidate=Explore(recovery,question,ids,recent,room,thread,topic,ct);
                if(candidate.kind=="可答"){d=recovery;plan=candidate;}
            }
        }
        if(b.World&&String.IsNullOrEmpty(visual)){
            plan=WorldDecision(plan,d,question,addressed,room,gap);
            string act40=Field(d,"action");
            if(plan.inquiry35&&Repeated41(question,plan.answer,thread))
                plan=new Plan("待核对",LocalData.S_Brain_Think_44){noLearn=true};
            if(!repaired&&act40=="clarify"&&plan.kind=="可答"&&plan.clarification&&plan.unresolved&&plan.exploratory&&
               addressed&&Audience(d)=="bot"&&gap==""&&plan.id<0&&plan.second<0&&Vent41(question)){
                var comfort=ComfortDraft41(question,plan.answer,recent,room,thread,topic,ct);
                if(comfort!=null)plan=comfort;
            }
            if(!repaired&&(addressed||Audience(d)=="group"||Audience(d)=="bot")&&
                (act40=="advice"&&MechanicAdvice40(Field(d,"reply"))||
                 act40=="assist"&&gap!=""&&!plan.inquiry35&&Number(d,"id")==-1)){
                var better=Revise40(act40,question,Field(d,"reply"),gap,ids,recent,room,thread,topic,profile,ct);
                if(better!=null)plan=better;
            }
        }
        if(b.World&&plan.kind=="可答"&&(Study43.Problem(goal43,plan.answer)!=""||b.atlas!=null&&Study43.Unproved(question,plan.answer)!=""))return new Plan("待核对",LocalData.S_Brain_Think_45){noLearn=true};
        if(!b.World)plan=SupportAfterCheck(plan,question,room,topic,approach);
        if(!b.World&&String.IsNullOrEmpty(visual))plan=Inquiry351(plan,question,room);
        if(!b.World&&MissingSkill(question)&&!room.Any(x=>x.when==LocalData.S_Brain_Decide_9)&&MayHold(question)&&
           (plan.kind=="待补答"||plan.kind=="待核对"||plan.kind=="可答"&&UnsupportedSkill(plan.answer)))
            plan=SkillStep(question,ids)??plan;
        if(d==null)return plan;
        plan.intro43=b.atlas!=null&&plan.social&&Field(d,"action")=="intro"&&
            (Audience(d)=="bot"||room.Any(x=>x.when==LocalData.S_Brain_Decide_13&&Regex.IsMatch(x.text??"",LocalData.S_Brain_Think_46)))&&
            room.All(x=>x.when!=LocalData.S_Brain_Decide_9);
        plan.audience=AudienceName(Audience(d));
        if(plan.audience!="")plan.reason+=" · "+plan.audience;
        string relation=d.ContainsKey("relation")?d["relation"] as string:"";
        if(relation=="new"||relation=="continue"||relation=="aside"&&plan.kind=="旁听")plan.relation=relation;
        if(d.ContainsKey("subject")&&ThreadNote.Allowed(d["subject"] as string))plan.suggested=(string)d["subject"];
        if(plan.reason.Contains(LocalData.S_Brain_Think_47))plan.relation="done";
        return plan;
    }
    public static Plan Inquiry351(Plan plan,string question,ContextLine[] room){
        if(!MayHold(question)||room.Any(x=>x.when==LocalData.S_Brain_Decide_9)||!Regex.IsMatch(question,LocalData.S_Brain_Inquiry351_1)||
           !Regex.IsMatch(question,LocalData.S_Brain_Inquiry351_2)||
           Regex.IsMatch(question,LocalData.S_Brain_Inquiry351_3))return plan;
        if(plan.kind!="待补答"&&!(plan.kind=="可答"&&plan.exploratory&&plan.unresolved))return plan;
        string answer="";
        if(plan.kind=="可答"&&plan.id<0&&Regex.IsMatch(plan.answer,LocalData.S_Brain_Inquiry351_4)&&
           Regex.IsMatch(plan.answer,LocalData.S_Brain_Inquiry351_5)&&
           !Regex.IsMatch(plan.answer,LocalData.S_Brain_Inquiry351_6))
            answer=plan.answer;
        if(answer==""&&Regex.IsMatch(question,LocalData.S_Brain_Inquiry351_7)&&Regex.IsMatch(question,LocalData.S_Brain_Inquiry351_8)){
            if(Regex.IsMatch(question,LocalData.S_Brain_Inquiry351_9))answer=LocalData.S_Brain_Inquiry351_10;
            else answer=LocalData.S_Brain_Inquiry351_11;
        }
        if(answer=="")return plan;
        return new Plan("可答",LocalData.S_Brain_Inquiry351_12){inquiry35=true,clarification=true,noLearn=true,answer=answer};
    }
    Plan CheckChoice(Dictionary<string,object> d,string question,bool addressed,List<int> ids,object recent,bool justAsked,ContextLine[] room,string profile,object thread,CancellationToken ct){
        string action=(string)d["action"];
        if(action=="answered"){
            if(b.baseline&&Regex.IsMatch(question,LocalData.S_Brain_CheckChoice_1)&&Regex.IsMatch(question,LocalData.S_Brain_CheckChoice_2)){
                var proof=Coach.Offline(b,ids,Book.Key(question),-1,"",room,profile);
                if(proof.reason.Contains(LocalData.S_Brain_CheckChoice_3)||proof.reason.Contains("补充"))
                    return new Plan("待核对",LocalData.S_Brain_CheckChoice_4);
            }
            if(!room.Any(x=>x.who!=LocalData.S_Brain_Decide_12&&Guidance.RelevantClaim(x.text,ThreadNote.Topic(Book.Key(question)))))return new Plan("待核对",LocalData.S_Brain_CheckChoice_5);
            return new Plan("旁听",LocalData.S_Brain_CheckChoice_6);
        }
        if(action=="resolved"){
            if(Regex.IsMatch(question,LocalData.S_Brain_CheckChoice_7))
                return new Plan("待核对",LocalData.S_Brain_CheckChoice_8);
            return new Plan("旁听",LocalData.S_Brain_Think_47);
        }
        if(action=="wait")return new Plan("旁听",LocalData.S_Brain_CheckChoice_9);
        if(action=="silent")return new Plan("旁听",LocalData.S_Brain_CheckChoice_10);
        if(action=="human")return new Plan("转人工",LocalData.S_Brain_CheckChoice_11);
        if(action=="missing")return new Plan("待补答",LocalData.S_Brain_CheckChoice_12);
        if(action=="advice"){
            string line=d.ContainsKey("reply")?d["reply"] as string:null;
            // Remove only standalone hedges before a concrete comparison. Do not allow superlative claims.
            if(line!=null&&Regex.IsMatch(question,LocalData.S_Brain_CheckChoice_13)&&Regex.IsMatch(question,LocalData.S_Brain_CheckChoice_14)&&
                Regex.IsMatch(line,LocalData.S_Brain_CheckChoice_15)){
                string shorter=Regex.Replace(line,LocalData.S_Brain_CheckChoice_16,"");
                if(shorter.Length>=8)line=shorter;
            }
            if(FactBoundary.Unsourced(line)||!SafeReply(line)||line.Length>76||Coach.AdviceBlocked(question)||Coach.AdviceBlocked(line)||
                Regex.IsMatch(line,LocalData.S_Brain_CheckChoice_17)||
                Regex.IsMatch(line,LocalData.S_Brain_CheckChoice_18)&&!profile.Contains(LocalData.S_Brain_CheckChoice_19))
                return new Plan("待核对",LocalData.S_Brain_CheckChoice_20);
            // A concrete comparison is already advice. Avoid a mechanical first-person prefix.
            if(!SafeReply(line))return new Plan("待核对",LocalData.S_Brain_CheckChoice_21);
            var ok=Parse(model.Ask(Voice.AdviceCheck,new{question,recent,room,profile,thread,reply=line},ct));
            if(!ok.ContainsKey("ok")||!(ok["ok"] is bool)||!(bool)ok["ok"])return new Plan("待核对",LocalData.S_Brain_CheckChoice_22);
            return new Plan("可答",LocalData.S_Brain_CheckChoice_23){answer=line,advice=true};
        }
        if(action=="intro"){
            string intro=Regex.IsMatch(question,LocalData.S_Brain_CheckChoice_24)?LocalData.S_Brain_CheckChoice_25:
              Regex.IsMatch(question,LocalData.S_Brain_CheckChoice_26)?LocalData.S_Brain_CheckChoice_27:LocalData.S_Brain_CheckChoice_28;
            return new Plan("可答",LocalData.S_Brain_CheckChoice_29){answer=intro};
        }
        if(action=="greet")return new Plan("可答",LocalData.S_Brain_CheckChoice_30){answer=addressed?LocalData.S_Brain_CheckChoice_31:LocalData.S_Brain_CheckChoice_32};
        if(action=="banter")return new Plan("旁听",LocalData.S_Brain_CheckChoice_33);
        if(!b.World&&action=="clarify"&&room.Length==0){
            int exact=b.Find(question);
            if(exact>=0&&ids.Contains(exact)&&b.answers[exact].Length>=4&&SafeReply(b.Answer(exact,question))){
                action="answer";d["id"]=exact;d["quote"]=b.answers[exact];d["reply"]=b.Answer(exact,question);
            }
        }
        if(action=="clarify"){
            if(justAsked&&Regex.IsMatch(Book.Key(question),LocalData.S_Brain_CheckChoice_34))return new Plan("待补答",LocalData.S_Brain_CheckChoice_35);
            string ask=(string)d["reply"];
            if(FactBoundary.Assertion(ask)||!SafeReply(ask)||ask.Length>50||!Regex.IsMatch(ask,@"^[^？?！!。]+[？?]$")||
               Regex.IsMatch(ask,LocalData.S_Brain_CheckChoice_36))
                return new Plan("待核对",LocalData.S_Brain_CheckChoice_37);
            return new Plan("可答",LocalData.S_Brain_CheckChoice_38){answer=ask,clarification=true};
        }
        if((action!="answer"&&action!="correct"&&action!="supplement")||!d.ContainsKey("id")||!(d["id"] is int))return new Plan("待核对",LocalData.S_Brain_CheckChoice_39);
        int id=(int)d["id"],second=-1;string quote=(string)d["quote"],reply=(string)d["reply"];
        if(!ids.Contains(id)||String.IsNullOrWhiteSpace(quote)||quote.Trim().Length<4||!b.Cites(id,quote))
            return new Plan("待核对",LocalData.S_Brain_CheckChoice_40);
        if((action=="supplement"||action=="correct")&&!room.Any(x=>x.who!=LocalData.S_Brain_Decide_12&&Guidance.RelevantClaim(x.text,ThreadNote.Topic(Book.Key(question)))))return new Plan("待核对",LocalData.S_Brain_CheckChoice_41);
        if(d.ContainsKey("id2")&&d["id2"]!=null){
            if(!(d["id2"] is int)||(second=(int)d["id2"])< -1)return new Plan("待核对",LocalData.S_Brain_CheckChoice_42);
        }
        string quote2=d.ContainsKey("quote2")?d["quote2"] as string:null;
        if(second>=0&&(second==id||!ids.Contains(second)||String.IsNullOrWhiteSpace(quote2)||quote2.Trim().Length<4||!b.Cites(second,quote2))||
            second<0&&!String.IsNullOrWhiteSpace(quote2))return new Plan("待核对",LocalData.S_Brain_CheckChoice_43);
        string support=b.answers[id]+(second<0?"":"\n"+b.answers[second]);
        if(!SafeReply(reply))return new Plan("待核对",LocalData.S_Brain_Think_35){id=id};
        reply=FactBoundary.CheckYield(reply,support);
        if(!FactBoundary.Consistent(b,id,second,reply,support))return new Plan("待核对",LocalData.S_Brain_CheckChoice_44){id=id};
        if(!Numbers(reply,support))return new Plan("待核对",LocalData.S_Brain_Think_34){id=id};
        if(!b.World&&b.baseline&&second<0&&(action=="answer"||action=="supplement")){
            if(action=="answer"&&reply.Length>65)reply=Focus(question,reply,b.questions[id],b.answers[id]);
            // Only reduce complete recipes in direct material questions. Check the reduced draft independently below.
            if((b.questions[id].StartsWith(LocalData.S_Brain_CheckChoice_45)||b.answers[id].Contains(LocalData.S_Brain_CheckChoice_46))&&Regex.IsMatch(Book.Key(question),LocalData.S_Brain_CheckChoice_47)&&
               Regex.IsMatch(Book.Key(reply),LocalData.S_Brain_CheckChoice_48)&&Book.Key(reply).Contains(LocalData.S_Brain_CheckChoice_49)&&
               !room.Any(x=>x.when==LocalData.S_Brain_Decide_9&&x.who==LocalData.S_Brain_Decide_12)&&room.Count(x=>x.when==LocalData.S_Brain_Decide_9&&x.who!=LocalData.S_Brain_Decide_12)==1){
                var other=room.First(x=>x.when==LocalData.S_Brain_Decide_9);
                var peer=Book.Key(other.text);
                if(!Regex.IsMatch(other.text,"[?？]")&&Regex.IsMatch(peer,LocalData.S_Brain_CheckChoice_50)){
                    var missing=Coach.Offline(b,ids,Book.Key(question),-1,"",room,profile);
                    if(missing.id>=0&&missing.kind=="可答"&&missing.reason.StartsWith("补充")&&Numbers(missing.answer,support)){
                        action="supplement";reply=missing.answer;
                    }
                }
            }
        }
        if(!SafeReply(reply)||!Numbers(reply,support))return new Plan("待核对",LocalData.S_Brain_CheckChoice_51){id=id};
        var source=b.Evidence(id);
        var extraSource=second<0?null:b.Evidence(second);
        var later43=room.Where(x=>x.when==LocalData.S_Brain_Decide_9&&x.who!=LocalData.S_Brain_Decide_12).Select(x=>x.text).ToArray();
        bool compare43=b.atlas!=null&&later43.Length>0&&action=="answer";
        string compareGuide=compare43?LocalData.S_Brain_CheckChoice_52:"";
        var v=Parse(model.Ask(Voice.Check+compareGuide,new {question,recent,room,thread,source,extraSource,reply,action,later43},ct));
        if(compare43&&!Pass(v,"addsValue"))return Listen(LocalData.S_Brain_CheckChoice_53);
        if(!v.ContainsKey("ok")||!(v["ok"] is bool)||!(bool)v["ok"])return new Plan("待核对",LocalData.S_Brain_Think_33){id=id};
        bool review=Restricted(question)||Restricted(reply)||Restricted(b.questions[id])||second>=0&&Restricted(b.questions[second]);
        string why=action=="correct"?LocalData.S_Brain_CheckChoice_54:action=="supplement"?LocalData.S_Brain_CheckChoice_55:LocalData.S_Brain_CheckChoice_56;
        if(b.World&&b.baseline&&id==16&&b.refs[id]==LocalData.S_Brain_Think_3&&second<0&&action=="answer"&&
           room.All(x=>x.when!=LocalData.S_Brain_Decide_9)&&Talk42.PublicText(question,reply)){
            var info=new Plan("可答",why+LocalData.S_Brain_CheckChoice_57){id=id,answer=reply,noLearn=true};
            Talk42.Seal(info,question);return info;
        }
        return new Plan("可答",why+(second>=0?LocalData.S_Brain_CheckChoice_58:"")+(review?LocalData.S_Brain_CheckChoice_59:"")){id=id,second=second,answer=reply,reviewOnly=review};
    }
}
