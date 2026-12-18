using System;
using System.IO;
using System.Threading;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

class Playback{
    public class Seen{public string prompt,action,line,why,trace;public int id;}
    public class Test{public string group,name,expect,include,exclude;public bool ok;public List<Seen> turns=new List<Seen>();}
    readonly Book b;
    readonly Policy rule;
    readonly MemoryBank memory=new MemoryBank();
    readonly Brain brain;
    readonly Dictionary<string,Timeline> groups=new Dictionary<string,Timeline>();
    DateTime now=new DateTime(2026,12,17,0,0,0,DateTimeKind.Utc);
    int serial;
    public Playback(Book book){b=book;brain=new Brain(b,null,CancellationToken.None,memory);rule=new Policy(b);}
    public void NextDay(){now=now.AddDays(1);}
    public string Reflection(){return memory.Diary(now.AddMinutes(1));}
    public Seen Say(string prompt){
        var lines=Regex.Split(prompt,@"[+＋](?=\s*(?:另群)?[甲乙丙丁][:：])").Select(v=>v.Trim()).ToArray();
        string room=lines[0].StartsWith("另群")?"b":"a";
        Timeline flow;if(!groups.TryGetValue(room,out flow))groups[room]=flow=new Timeline(room);
        now=now.AddSeconds(12);int k=0;
        foreach(var line in lines){
            var parts=line.Split(new[]{':','：'},2);
            if(k>0&&parts[0].StartsWith("另群"))throw new FormatException("抢答与原问题必须在同一群，同一行只在最前面标记另群。");
            if(parts.Length!=2||!Regex.IsMatch(parts[0],"^(另群)?[甲乙丙丁]$")||parts[1].Trim()==""||parts[1].Length>180||k>=5)
                throw new FormatException("每行以甲、乙、丙、丁或另群甲等代号加冒号开头，每句不超过 180 字。");
            string id=parts[0].Replace("另群","");
            flow.Add(new Row{key=(++serial).ToString(),text=parts[1].Trim(),role="玩家",type="ChatTextItemView",nick=id,avatar="样例"+id},now.AddSeconds(k++));
        }
        var at=now.AddSeconds(10);var first=flow.Next(at);
        var ctx=flow.Context(first,at,p=>rule.held.Contains(p)||rule.conflict.Contains(p));
        var plan=brain.Decide(rule,room,first.row,at,ctx);
        memory.Observe(room,first.person,first.row.text,plan,b,at,false);
        brain.Accept(plan,at);

        while(flow.Next(at)!=null){}
        return new Seen{prompt=prompt,action=plan.kind,line=plan.kind=="可答"?plan.answer:"",why=plan.reason,trace=plan.trace,id=plan.id};
    }
    public static List<Test> Run(Book book){
        var result=new List<Test>();
        foreach(var line in File.ReadAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"回放场景.txt"),Encoding.UTF8)){
            if(String.IsNullOrWhiteSpace(line))continue;
            var f=line.Split('|');if(f.Length!=6)throw new InvalidDataException(line);
            var t=new Test{group=f[0],name=f[1],expect=f[3],include=f[4],exclude=f[5]};
            var sim=new Playback(book);
            foreach(var s in f[2].Split('/'))t.turns.Add(sim.Say(s));
            var last=t.turns.Last();
            t.ok=t.expect.Split('%').Contains(last.action)&&Regex.IsMatch(last.line,t.include.Replace('%','|'))&&
                (t.exclude==""||!Regex.IsMatch(last.line,t.exclude.Replace('%','|')));
            result.Add(t);
        }
        return result;
    }
    public static int Main(){
        var b=new Book(Book.WorldFile);
        var all=Run(b);
        File.WriteAllText("回放结果.json",new JavaScriptSerializer().Serialize(all),Encoding.UTF8);
        foreach(var t in all.Where(x=>!x.ok))Console.WriteLine(t.name+" => "+t.turns.Last().action+" "+t.turns.Last().line);
        Console.WriteLine("Playbacks: "+all.Count(x=>x.ok)+" / "+all.Count);return all.All(t=>t.ok)?0:1;
    }
}

sealed class Practice54:Model {
    readonly Model infer;
    readonly Func<bool> busy;
    readonly Action<Playback.Seen> report;
    readonly CancellationToken ct;
    readonly Book book;
    public int calls,turns,replies;
    public string pause="";
    public const int MaxCalls=12;
    public Practice54(Book isolated,Model api,Func<bool> priority,Action<Playback.Seen> output,CancellationToken token){
        book=isolated;infer=api;busy=priority;report=output;ct=token;
    }
    public string Ask(string guide,object payload,CancellationToken limit){
        ct.ThrowIfCancellationRequested();
        limit.ThrowIfCancellationRequested();
        if(busy())pause="真实群有消息，已让出后续请求";
        if(calls>=MaxCalls)pause="模拟已到 12 次请求上限";
        if(pause!="")throw new ModelIssue(pause);
        calls++;
        try{return infer.Ask(guide,payload,limit);}
        catch(ModelIssue ex){
            if(Regex.IsMatch(ex.Message,"预算|密钥|余额|上限|限流|离线|让出|暂停|用量|已停止"))pause=ex.Message;
            throw;
        }
    }
    sealed class Room {
        public readonly string label;
        public readonly Brain brain;
        public readonly Policy policy;
        public readonly Timeline flow;
        public readonly Courtesy41 courtesy=new Courtesy41();
        public readonly Demo53 sim;
        public readonly Frame view;
        public int echoNo;
        public Room(Practice54 f,MemoryBank m,string name){
            label=name;
            sim=new Demo53(f.book,m,label);flow=new Timeline(label);
            brain=new Brain(f.book,f,f.ct,m);policy=new Policy(f.book);
            brain.Bind50(new Room50(label));view=new Frame{group=label,bottom=true};
        }
    }
    public static readonly string[] Script={
        LocalData.S_Playback_Script_1,
        LocalData.S_Playback_Script_2,
        LocalData.S_Playback_Script_3,
        "乙：刚刚说的那把，给一个怪就行。",
        LocalData.S_Playback_Script_4,
        LocalData.S_Playback_Script_5,
        LocalData.S_Playback_Script_6,
        LocalData.S_Playback_Script_7
    };
    public void Run(){
        Run(Script);
    }
    internal void Run(IEnumerable<string> prompts){
        var m=new MemoryBank();
        var a=new Room(this,m,"练习甲群");var b=new Room(this,m,"练习乙群");
        var now=DateTime.UtcNow.AddDays(-4);
        a.sim.now=now;
        a.sim.Sent("甲",LocalData.S_Playback_Run_1,"米还没来，我先敲上碗了。","joke","","哈哈哈");
        now=now.AddDays(4);
        foreach(var prompt in prompts){
            ct.ThrowIfCancellationRequested();if(pause!="")break;
            if(busy()){pause="真实群有消息，已让出后续请求";break;}
            var parts=prompt.Split('：');var room=parts[0].StartsWith("另群")?b:a;
            now=now.AddSeconds(10);room.sim.now=now;
            var r=room.sim.Say(parts[0].Replace("另群",""),parts[1]);
            room.view.rows.Add(r);room.flow.Add(r,now);
            var at=now.AddSeconds(5);var turn=room.flow.Next(at);
            if(turn==null)throw new InvalidOperationException("模拟时间线未就绪");
            turn.queue51=true;
            var ctx=room.flow.Context(turn,at,x=>room.policy.held.Contains(x)||room.policy.conflict.Contains(x));
            var q=Rhythm.Copy(turn.row,turn.row.text);
            q.floor41=room.courtesy.Snapshot(turn.person,at,room.flow.Busy41(turn));
            var p=room.brain.Decide(room.policy,room.label,q,at,ctx);
            ct.ThrowIfCancellationRequested();if(pause!="")break;
            string state=p.kind,why=p.reason;
            if(p.kind=="可答"){
                var hold=room.courtesy.Hold(turn,p,room.flow.Busy41(turn),at);
                if(hold=="")hold=Session35.Block(turn,p,at);
                if(hold==""&&!Session35.Match(room.view,turn))hold="模拟身份或位置变化";
                if(hold==""){
                    var stamp=at.AddSeconds(1);var echo=new Row{key="e"+(++room.echoNo),type="ChatTextItemView",role="本人",text=p.answer,arrived=stamp};
                    room.view.rows.Add(echo);
                    room.flow.Sent51(echo,turn.person,p.answer,stamp);
                    if(!room.flow.Own51(echo))throw new InvalidOperationException("模拟回显不匹配");
                    room.brain.Accept(p,stamp);room.brain.Echo43(p,stamp);room.courtesy.Echo(turn.person,p,stamp);
                    m.Commit41(room.label,r,p,new Result35("本人回显","隔离演练"){echo51=echo},stamp);
                    replies++;
                }else{state="不会发送";why=hold;}
            }
            turn.closed=true;
            turns++;
            report(new Playback.Seen{prompt=prompt,action=state,line=state=="可答"?p.answer:"",why=why,trace="",id=p.id});
        }
    }
}
