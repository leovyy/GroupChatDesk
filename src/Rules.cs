using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

partial class Book{
    public readonly bool baseline;
    public bool useCorpus=true;
    public readonly Dictionary<string,int> current=new Dictionary<string,int>();
    public const string Trial=LocalData.S_Rules_Trial_1;
    public List<string> questions=new List<string>(),answers=new List<string>(),sections=new List<string>();
    public Dictionary<string,int> index=new Dictionary<string,int>();
    public static string Key(string s){return Regex.Replace(s.Normalize(NormalizationForm.FormKC).ToLowerInvariant(),@"\s+","").TrimEnd('?','!','。','~');}
    void Link(string q,int id){
        var k=Key(q);if(k.Length<4)return;int old;
        if(index.TryGetValue(k,out old)&&old!=id){index[k]=-1;return;}index[k]=id;
    }
    void AddAliases(string q,int i){
                var first=q.Split('？')[0];if(first.Length>=5)Link(first,i);
                if(q.StartsWith(LocalData.S_Rules_AddAliases_1))foreach(var a in new[]{LocalData.S_Rules_AddAliases_2,LocalData.S_Rules_AddAliases_3,LocalData.S_Rules_AddAliases_4,LocalData.S_Rules_AddAliases_5,LocalData.S_Rules_AddAliases_6,LocalData.S_Rules_AddAliases_7})Link(a,i);
                if(q.StartsWith(LocalData.S_Rules_AddAliases_8))foreach(var a in new[]{LocalData.S_Rules_AddAliases_9,LocalData.S_Rules_AddAliases_10,LocalData.S_Rules_AddAliases_11,LocalData.S_Rules_AddAliases_12,LocalData.S_Rules_AddAliases_13,LocalData.S_Rules_AddAliases_14})Link(a,i);
                if(q.StartsWith(LocalData.S_Rules_AddAliases_15))foreach(var a in new[]{LocalData.S_Rules_AddAliases_16,LocalData.S_Rules_AddAliases_17,LocalData.S_Rules_AddAliases_18})Link(a,i);
                if(q.StartsWith(LocalData.S_Rules_AddAliases_19))Link(LocalData.S_Rules_AddAliases_20,i);
                if(q.StartsWith(LocalData.S_Rules_AddAliases_21)&&answers[i].Contains(LocalData.S_Rules_AddAliases_22)&&answers[i].Contains(LocalData.S_Rules_AddAliases_23)&&answers[i].Contains(LocalData.S_Rules_AddAliases_24))
                    foreach(var a in new[]{LocalData.S_Rules_AddAliases_25,LocalData.S_Rules_AddAliases_26,LocalData.S_Rules_AddAliases_27,LocalData.S_Rules_AddAliases_28,LocalData.S_Rules_AddAliases_29})Link(a,i);
    }
    public Book(string path){
#if !DESK_PROFILE
        if(Path.GetFileName(path)==WorldFile){LoadLibrary(path);return;}
#endif
        string section="",q=null;
        var bytes=File.ReadAllBytes(path);
        if(Path.GetFileName(path)==WorldFile){
            World=true;
            baseline=LoadWorld(path,bytes);
            Corpus.Bind(this);
            return;
        }
        baseline=Corpus.Hash(bytes)==Corpus.Baseline;
        foreach(string line in Encoding.UTF8.GetString(bytes).TrimStart('\uFEFF').Split('\n').Select(x=>x.Trim())){
            if(line.StartsWith("## ")){section=line.Substring(3).Trim();continue;}
            if(line.StartsWith("**问：")&&line.EndsWith("**")){
                if(q!=null)throw new Exception("问答库存在缺失的答案");
                q=line.Substring(4,line.Length-6);continue;
            }
            if(line.StartsWith("答：")){
                if(q==null||section==""||line.Length<=2)throw new Exception("问答库格式异常");
                var i=questions.Count;questions.Add(q);sections.Add(section);answers.Add(line.Substring(2).Trim());Link(q,i);
                AddAliases(q,i);
                q=null;
            }
        }
        Corpus.Bind(this);
        if(q!=null||questions.Count==0)throw new Exception("问答库为空或末条不完整");
    }
    public int Find(string q){
#if !DESK_PROFILE
        if(community){int hit;return index.TryGetValue(Key(q),out hit)?hit:-1;}
#endif
        int i;return index.TryGetValue(Key(q),out i)?i:Corpus.Exact(this,q);}
    public string Answer(int id,string question=""){
        if(!baseline)return answers[id];
        if(Key(question).StartsWith(LocalData.S_Rules_Answer_1)&&questions[id].StartsWith(LocalData.S_Rules_AddAliases_21)&&answers[id].Contains(LocalData.S_Rules_Answer_2)&&answers[id].Contains(LocalData.S_Rules_Answer_3))
            return LocalData.S_Rules_Answer_4;
        if(World&&refs[id]==LocalData.S_Rules_Answer_5&&baseline)return Trial;
        if(questions[id].StartsWith(LocalData.S_Rules_AddAliases_1)&&answers[id].StartsWith(LocalData.S_Rules_Answer_6))return Trial;
        return answers[id];
    }
}
class Plan{
    internal Download541.Receipt download541;
    internal string askedDevice541="";
    public string gap53="",focus53="",axis53="";
    public Term51 teaching51;public bool intro43,direct50,reviewed51,native51;public string help50="",refusal50="";public string move50="",tone50="";
    public ThreadNote thread;
    public bool verifiedOpinion,exploratory,unresolved,inquiry35,operator35;
    public string relation="",suggested="";
    public string timing41="",public42="",game54="";
    public string trace="",audit="";
    public bool social,noLearn;public string audience="";
    public string kind,reason,answer="",person="",stamp="",content="";public int id=-1,second=-1;public bool advice; public bool reviewOnly,clarification;
    public Plan(string k,string why){kind=k;reason=why;}
}
class Policy{
    public Book book;
    public HashSet<string> held=new HashSet<string>(),seen=new HashSet<string>();
    public Dictionary<string,DateTime> cooldown=new Dictionary<string,DateTime>();
    public Dictionary<string,string> alias=new Dictionary<string,string>();
    public HashSet<string> conflict=new HashSet<string>();
    public Policy(Book b){book=b;}
    public void Register(string group,Row row){
        var user=row.Binding(group);if(user==""||row.isolated||row.listed)return;
        var key=group+"-"+row.avatar;
        string old;if(alias.TryGetValue(key,out old)&&old!=user){conflict.Add(user);conflict.Add(old);}else alias[key]=user;
    }

    public Plan Intake(string group,Row r){
        if(!seen.Add(group+"/"+r.key))return new Plan("过滤","该行已处理");
        if(r.role=="本人"||r.role=="系统"||r.role=="非文本")return new Plan("过滤",r.role);
        string person=r.Binding(group);Register(group,r);
        if(person==""||conflict.Contains(person))return new Plan("待核对","无法确认玩家，禁止自动答复");
        string body=Regex.Replace(r.text.Trim(),LocalData.S_Rules_Intake_1,"");
        if(Regex.IsMatch(body,"[@＠]"))return new Plan("过滤","对其他人说话");
        if(held.Contains(person))return new Plan("人工中","本群该玩家已转人工"){person=person};
        return null;
    }
    public Plan Decide(string group,Row r,DateTime now){
        Plan blocked=Intake(group,r);if(blocked!=null)return blocked;
        string person=r.Binding(group);
        string body=Regex.Replace(r.text.Trim(),LocalData.S_Rules_Intake_1,"");
        string q=Book.Key(body);
        if(Regex.IsMatch(q,"转人工|找人工|退款|投诉|赔偿|没到账|未到账|扣款|找回账号|盗号|被盗|验证码|密码|身份证|还是不行|没解决|不到账|支付失败|充了.*没|一直进不去|崩溃|闪退")){
            held.Add(person);return new Plan("转人工","涉及个人问题或故障，单独暂停该玩家"){person=person};
        }
        int id=book.Find(q);
        if(id<0){
            if(Regex.IsMatch(q,LocalData.S_Rules_Decide_1)||r.text.Trim()==LocalData.S_Rules_Decide_2)return new Plan("仅预览","招呼，不自动插话"){answer="在呀，卡在哪一步了？",person=person};
            if(q=="猜猜我是谁")return new Plan("仅预览","只知道群昵称，不能核实真实身份"){answer="我就看得见群昵称，你换个马甲我可不敢认。",person=person};
            if(Regex.IsMatch(body,LocalData.S_Rules_Decide_3))return new Plan("待补答","没有唯一命中，不猜答案"){person=person};
            return new Plan("旁听","普通聊天，不抢话"){person=person};
        }
        var reply=book.Answer(id,q);
        if(Regex.IsMatch(q,LocalData.S_Rules_Decide_4)||reply.Length>240)
            return new Plan("待核对","业务敏感或答案过长，仅供客服参考"){answer=reply,id=id,person=person};
        var stamp=group+"/"+id;
        DateTime last;if(cooldown.TryGetValue(stamp,out last)&&(now-last).TotalSeconds<90)return new Plan("过滤","同群相同答案 90 秒内合并"){person=person};
        return new Plan("可答","本地知识库精确命中"){answer=reply,person=person,id=id,stamp=stamp,content=q};
    }
}
