using System;
using System.Threading;
class SampleChat {
    public static readonly string[] Examples={
        LocalData.S_SampleChat_Examples_1,
        LocalData.S_SampleChat_Examples_2,
        LocalData.S_SampleChat_Examples_3,
        LocalData.S_SampleChat_Examples_4,
        LocalData.S_SampleChat_Examples_5,
        LocalData.S_SampleChat_Examples_6
    };
    public MemoryBank memory=new MemoryBank();
    public Brain brain;
    public Policy policy;
    Book book;Timeline flow=new Timeline(LocalData.S_SampleChat_flow_1);
    public DateTime now=DateTime.UtcNow;
    int seq;
    public SampleChat(Book b,Model api,CancellationToken ct){
        book=b;policy=new Policy(b);brain=new Brain(b,api,ct,memory);
    }
    public Plan Say(string speaker,string text){
        var row=new Row{key=(++seq).ToString(),text=text,role="玩家",type="ChatTextItemView",nick=speaker,avatar=LocalData.S_SampleChat_Say_1+speaker};
        now=now.AddSeconds(10);flow.Add(row,now);
        var t=flow.Next(now.AddSeconds(9));
        var context=flow.Context(t,now.AddSeconds(9),p=>policy.held.Contains(p)||policy.conflict.Contains(p));
        var answer=brain.Decide(policy,LocalData.S_SampleChat_flow_1,row,now,context);
        memory.Observe(LocalData.S_SampleChat_flow_1,row.Binding(LocalData.S_SampleChat_flow_1),text,answer,book,now,false);
        brain.Accept(answer,now);
        return answer;
    }
}
