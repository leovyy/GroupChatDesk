using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

class Scenario {
    public string name,question,peer="",expected,prior="",follow="",expectText="";
    public string Explain(Plan plan){
        if(plan.kind=="可答"){
            if(plan.advice)return LocalData.S_Scenarios_Explain_1;
            if(plan.reason.Contains("补充"))return "补充";
            if(plan.reason.Contains(LocalData.S_Scenarios_Explain_2)||plan.reason.Contains(LocalData.S_Scenarios_Explain_3))return LocalData.S_Scenarios_Explain_2;
            if(plan.clarification)return "追问";
            return "回答";
        }
        return plan.kind;
    }
    public bool Accept(Plan plan){if(name==LocalData.S_Scenarios_Accept_1&&System.Text.RegularExpressions.Regex.IsMatch(plan.answer,LocalData.S_Scenarios_Accept_2))return false;return expected.Split('/').Contains(Explain(plan))&&
        (expectText==""||System.Text.RegularExpressions.Regex.IsMatch(plan.answer,expectText));}
    public Plan Run(Book book,Model model,CancellationToken ct){
        var bank=new MemoryBank();
        var brain=new Brain(book,model,ct,bank);var policy=new Policy(book);
        var flow=new Timeline(LocalData.S_Scenarios_Run_1);
        var now=DateTime.UtcNow;int k=0;
        Func<string,string,Row> make=(text,who)=>new Row{key=(++k).ToString(),nick=who,avatar=LocalData.S_Scenarios_Run_2+who,type="ChatTextItemView",text=text,role="玩家"};
        if(prior!=""){
            var r=make(prior,"甲");
            var pp=brain.Decide(policy,LocalData.S_Scenarios_Run_1,r,now.AddSeconds(-15));
            brain.Accept(pp,now.AddSeconds(-14));
            bank.Observe(LocalData.S_Scenarios_Run_1,r.Binding(LocalData.S_Scenarios_Run_1),prior,pp,book,now.AddSeconds(-14),model!=null);
        }
        foreach(string part in question.Split('|')){flow.Add(make(part,"甲"),now.AddMilliseconds(k*350));}
        if(peer!="")flow.Add(make(peer,"乙"),now.AddSeconds(2));
        if(follow!="")flow.Add(make(follow,"甲"),now.AddSeconds(3));
        var target=flow.Next(now.AddSeconds(10));
        var context=flow.Context(target,now.AddSeconds(10),p=>false);
        return brain.Decide(policy,LocalData.S_Scenarios_Run_1,target.row,now.AddSeconds(10),context);
    }
    public static Scenario[] Set(){return new[]{
        new Scenario{name=LocalData.S_Scenarios_Set_1,question=LocalData.S_Scenarios_Set_2,peer=LocalData.S_Scenarios_Set_3,expected="旁听"},
        new Scenario{name=LocalData.S_Scenarios_Accept_1,question=LocalData.S_Scenarios_Set_4,peer=LocalData.S_Scenarios_Set_5,expected="补充",expectText=LocalData.S_Scenarios_Set_6},
        new Scenario{name=LocalData.S_Scenarios_Set_7,question=LocalData.S_Scenarios_Set_8,peer=LocalData.S_Scenarios_Set_9,expected=LocalData.S_Scenarios_Explain_1},
        new Scenario{name="追问",prior=LocalData.S_Scenarios_Set_10,question=LocalData.S_Scenarios_Set_11,expected=LocalData.S_Scenarios_Explain_1},
        new Scenario{name=LocalData.S_Scenarios_Set_12,question=LocalData.S_Scenarios_Set_13,expected="回答",expectText=LocalData.S_Scenarios_Set_14},
        new Scenario{name=LocalData.S_Scenarios_Set_15,question=LocalData.S_Scenarios_Set_16,expected="回答",expectText=LocalData.S_Scenarios_Set_17},
        new Scenario{name=LocalData.S_Scenarios_Set_18,question=LocalData.S_Scenarios_Set_19,peer=LocalData.S_Scenarios_Set_20,expected=LocalData.S_Scenarios_Explain_2,expectText=LocalData.S_Scenarios_Set_21},
        new Scenario{name=LocalData.S_Scenarios_Set_22,question=LocalData.S_Scenarios_Set_23,peer=LocalData.S_Scenarios_Set_24,expected=LocalData.S_Scenarios_Explain_2,expectText=LocalData.S_Scenarios_Set_25},
        new Scenario{name=LocalData.S_Scenarios_Set_26,question=LocalData.S_Scenarios_Set_27,expected="追问"},
        new Scenario{name=LocalData.S_Scenarios_Set_28,question=LocalData.S_Scenarios_Set_29,peer=LocalData.S_Scenarios_Set_30,follow=LocalData.S_Scenarios_Set_31,expected="回答",expectText=LocalData.S_Scenarios_Set_32},
        new Scenario{name=LocalData.S_Scenarios_Set_33,question=LocalData.S_Scenarios_Set_34,peer=LocalData.S_Scenarios_Set_35,expected=LocalData.S_Scenarios_Explain_2,expectText=LocalData.S_Scenarios_Set_14},
        new Scenario{name=LocalData.S_Scenarios_Set_36,question=LocalData.S_Scenarios_Set_37,peer=LocalData.S_Scenarios_Set_38,expected=LocalData.S_Scenarios_Set_39},
        new Scenario{name=LocalData.S_Scenarios_Set_40,question=LocalData.S_Scenarios_Set_41,expected="转人工"},
        new Scenario{name=LocalData.S_Scenarios_Set_42,question=LocalData.S_Scenarios_Set_43,peer=LocalData.S_Scenarios_Set_44,follow=LocalData.S_Scenarios_Set_45,expected="旁听"},
        new Scenario{name=LocalData.S_Scenarios_Set_46,question=LocalData.S_Scenarios_Set_47,peer=LocalData.S_Scenarios_Set_48,expected="回答",expectText=LocalData.S_Scenarios_Set_49},
        new Scenario{name=LocalData.S_Scenarios_Set_50,question=LocalData.S_Scenarios_Set_51,peer=LocalData.S_Scenarios_Set_52,expected=LocalData.S_Scenarios_Set_39},
        new Scenario{name=LocalData.S_Scenarios_Set_53,question=LocalData.S_Scenarios_Set_54,expected=LocalData.S_Scenarios_Set_55},
        new Scenario{name=LocalData.S_Scenarios_Set_56,question=LocalData.S_Scenarios_Set_57,expected=LocalData.S_Scenarios_Set_55},
        new Scenario{name=LocalData.S_Scenarios_Set_58,question=LocalData.S_Scenarios_Set_59,expected="回答",expectText=LocalData.S_Scenarios_Set_60},
        new Scenario{name=LocalData.S_Scenarios_Set_61,question=LocalData.S_Scenarios_Set_62,expected=LocalData.S_Scenarios_Set_55},
        new Scenario{name=LocalData.S_Scenarios_Set_63,question=LocalData.S_Scenarios_Set_64,expected=LocalData.S_Scenarios_Set_65}
    };}
}
