using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Web.Script.Serialization;

class ConversationCases {
    static int n;
    static void Ok(bool v,string s){if(!v)throw new Exception("2.6 "+s);n++;}
    class TestModel:Model {
        public string subject="",action="advice",reply=LocalData.S_ConversationCases_reply_1,relation="continue",payload="",guide="";
        public Dictionary<string,object> data;
        public string Ask(string sys,object value,CancellationToken ct){
            if(sys==Voice.AdviceCheck||sys==Voice.Check)return "{\"ok\":true}";
            payload=DeepSeek.Json(value);guide=sys;
            data=(Dictionary<string,object>)new JavaScriptSerializer().DeserializeObject(payload);
            return DeepSeek.Json(new{action,reply,relation,subject});
        }
        public string Field(string k){return DeepSeek.Json(data[k]);}
    }
    static Row Line(string s,string player="A"){return new Row{key=Guid.NewGuid().ToString(),text=s,nick=player,avatar=player,role=LocalData.S_ConversationCases_Line_1,type="ChatTextItemView"};}
    public static void Run(Book b){
        var demo=new SampleChat(b,null,CancellationToken.None);
        var turns=new List<Plan>();
        foreach(var item in SampleChat.Examples){
            var a=item.Split('|');var p=demo.Say(a[0],a[1]);turns.Add(p);
            Console.WriteLine(item+" -> "+p.kind+" "+p.answer+" / "+p.trace);
        }
        Ok(turns[0].kind==LocalData.S_ConversationCases_Run_1,"do not start");
        Ok(turns[1].answer.Contains(LocalData.S_ConversationCases_Run_2),"pve from memory");
        Ok(turns[2].answer.Contains(LocalData.S_ConversationCases_Run_3),"other question");
        Ok(turns[3].answer.Contains(LocalData.S_ConversationCases_Run_4)&&turns[3].thread.carried,"bottleneck");
        Ok(turns[4].answer.Contains(LocalData.S_ConversationCases_Run_5),"other followup");
        Ok(turns[5].answer.Contains(LocalData.S_ConversationCases_Run_6)&&!turns[5].answer.Contains(LocalData.S_ConversationCases_Run_4),"new goal");
        var m=new MemoryBank();var now=DateTime.UtcNow;
        Action<string> learn=s=>m.Observe(LocalData.S_ConversationCases_Run_7,LocalData.S_ConversationCases_Line_1,s,new Plan(LocalData.S_ConversationCases_Run_1,""),b,now=now.AddSeconds(2),false);
        Func<string> profile=()=>m.Profile(LocalData.S_ConversationCases_Run_7,LocalData.S_ConversationCases_Line_1,LocalData.S_ConversationCases_Run_8,now);
        learn(LocalData.S_ConversationCases_Run_9);
        Ok(profile().Contains(LocalData.S_ConversationCases_Run_10)&&profile().Contains(LocalData.S_ConversationCases_Run_2)&&profile().Contains(LocalData.S_ConversationCases_Run_11),"profile");
        foreach(var x in new[]{LocalData.S_ConversationCases_Run_12,LocalData.S_ConversationCases_Run_13,LocalData.S_ConversationCases_Run_14,LocalData.S_ConversationCases_Run_15,LocalData.S_ConversationCases_Run_16,LocalData.S_ConversationCases_Run_17,LocalData.S_ConversationCases_Run_18,LocalData.S_ConversationCases_Run_19,LocalData.S_ConversationCases_Run_20}){
            learn(x);Ok(!profile().Contains(LocalData.S_ConversationCases_Run_21),x);
        }
        learn(LocalData.S_ConversationCases_Run_22);Ok(profile().Contains(LocalData.S_ConversationCases_Run_10),"retire mismatch");
        learn(LocalData.S_ConversationCases_Run_23);Ok(!profile().Contains(LocalData.S_ConversationCases_Run_10),"retire");
        learn(LocalData.S_ConversationCases_Run_24);
        Ok(profile().Contains(LocalData.S_ConversationCases_Run_25)&&profile().Contains(LocalData.S_ConversationCases_Run_6)&&!profile().Contains(LocalData.S_ConversationCases_Run_2),"revision");
        learn(LocalData.S_ConversationCases_Run_26);Ok(!profile().Contains(LocalData.S_ConversationCases_Run_6),"withdraw mode");
        learn(LocalData.S_ConversationCases_Run_27);Ok(profile().Contains(LocalData.S_ConversationCases_Run_28)&&!profile().Contains(LocalData.S_ConversationCases_Run_11),"priority");
        Ok(MemoryBank.Recall(LocalData.S_ConversationCases_Run_29,profile()).answer.Contains(LocalData.S_ConversationCases_Run_28),"preference recall");
        Ok(m.Profile(LocalData.S_ConversationCases_Run_30,LocalData.S_ConversationCases_Line_1,LocalData.S_ConversationCases_Run_8,now)=="","room");
        var api=new TestModel();demo=new SampleChat(b,api,CancellationToken.None);
        api.action="silent";api.relation="aside";
        demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_32);
        api.action="advice";api.relation="new";
        var start=demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_33);
        Ok(start.answer==api.reply,LocalData.S_ConversationCases_Run_34);
        Ok(api.Field("profile").Contains(LocalData.S_ConversationCases_Run_35)&&api.Field("profile").Contains(LocalData.S_ConversationCases_Run_2),"model profile");
        api.action="silent";api.relation="aside";
        demo.Say(LocalData.S_ConversationCases_Run_36,LocalData.S_ConversationCases_Run_37);
        Ok(!api.Field("profile").Contains(LocalData.S_ConversationCases_Run_35),"no leak");
        api.action="advice";api.relation="continue";api.reply=LocalData.S_ConversationCases_Run_38;
        demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_39);
        Ok(api.Field("thread").Contains(LocalData.S_ConversationCases_Run_40)&&api.Field("thread").Contains(LocalData.S_ConversationCases_Run_41),"followup model");
        Ok(api.guide.Contains(LocalData.S_ConversationCases_Run_42)&&!api.payload.Contains(LocalData.S_ConversationCases_Run_43)&&!api.payload.Contains(LocalData.S_ConversationCases_Run_44),LocalData.S_ConversationCases_Run_45);
        api.action="silent";api.relation="aside";
        demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_46);
        Ok(!api.Field("profile").Contains(LocalData.S_ConversationCases_Run_35)&&!api.Field("profile").Contains(LocalData.S_ConversationCases_Run_2),LocalData.S_ConversationCases_Run_47);
        demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_8);Ok(api.Field("profile").Contains(LocalData.S_ConversationCases_Run_25),LocalData.S_ConversationCases_Run_48);
        demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_49);Ok(!api.Field("profile").Contains(LocalData.S_ConversationCases_Run_25)&&api.Field("recent")=="[]","topic switch");
        demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_50);demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_51);Ok(!api.Field("thread").Contains(LocalData.S_ConversationCases_Run_41)&&api.Field("recent")=="[]","resolved");
        demo=new SampleChat(b,null,CancellationToken.None);
        demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_52);
        var sold=demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_53);Ok(sold.answer.Contains(LocalData.S_ConversationCases_Run_54)&&sold.reviewOnly,"sell after pick");
        demo=new SampleChat(b,null,CancellationToken.None);
        demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_55);Ok(demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_56).answer.Contains(LocalData.S_ConversationCases_Run_57),"at npc");
        demo=new SampleChat(b,null,CancellationToken.None);
        demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_58);Ok(demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_59).clarification,"one attempt");
        Ok(demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_60).kind==LocalData.S_ConversationCases_Run_61,"failed twice");
        demo=new SampleChat(b,null,CancellationToken.None);
        demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_8);demo.now=demo.now.AddMinutes(9);
        Ok(!demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_51).thread.carried,"expiry");
        var timeline=new Timeline("T");timeline.Add(Line(LocalData.S_ConversationCases_Run_62),now);
        for(int j=0;j<8;j++)timeline.Add(Line(LocalData.S_ConversationCases_Run_63,"B"+j),now.AddSeconds(1));
        timeline.Add(Line(LocalData.S_ConversationCases_Run_51),now.AddSeconds(3));
        WindowTurn target=null;for(int j=0;j<10;j++)target=timeline.Next(now.AddSeconds(12));
        var ctx=timeline.Context(target,now.AddSeconds(12),x=>false);
        Ok(ctx.Length<=6&&ctx.Any(x=>x.text==LocalData.S_ConversationCases_Run_62&&x.who==LocalData.S_ConversationCases_Run_64),"keep same person");
        timeline.Add(Line(LocalData.S_ConversationCases_Run_50),now.AddSeconds(13));
        for(int j=0;j<9;j++)timeline.Add(Line(LocalData.S_ConversationCases_Run_63,"C"+j),now.AddSeconds(14));
        Ok(Timeline.Closed(timeline.Context(target,now.AddSeconds(15),x=>false)),"preserve closure");
        demo=new SampleChat(b,api,CancellationToken.None);
        api.action="wait";api.relation="new";api.subject=LocalData.S_ConversationCases_Run_41;
        demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_65);
        api.action="advice";api.relation="continue";api.subject="";
        demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_66);
        Ok(api.Field("thread").Contains(LocalData.S_ConversationCases_Run_41),LocalData.S_ConversationCases_Run_67);
        demo=new SampleChat(b,api,CancellationToken.None);
        api.action="wait";api.relation="new";api.subject=LocalData.S_ConversationCases_Run_68;
        demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_65);
        api.action="silent";api.relation="aside";api.subject="";
        demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_69);
        Ok(!api.payload.Contains(LocalData.S_ConversationCases_Run_70),LocalData.S_ConversationCases_Run_71);
        demo=new SampleChat(b,null,CancellationToken.None);
        demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_72);
        demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_73);
        var choice=demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_74);
        Ok(choice.answer.Contains(LocalData.S_ConversationCases_Run_75)&&!choice.answer.Contains(LocalData.S_ConversationCases_Run_6),LocalData.S_ConversationCases_Run_76);
        demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_23);
        Ok(!demo.Say(LocalData.S_ConversationCases_Run_31,LocalData.S_ConversationCases_Run_77).answer.Contains(LocalData.S_ConversationCases_Run_10),LocalData.S_ConversationCases_Run_78);
        var temp=System.IO.Path.GetTempFileName();
        try{
            System.IO.File.Delete(temp);
            var disk=new MemoryBank(temp);
            var sender=Line(LocalData.S_ConversationCases_Run_79);
            string key=sender.Binding("z");
            disk.Observe("z",key,sender.text,new Plan(LocalData.S_ConversationCases_Run_1,""),b,now,false);
            disk.Observe("z",key,LocalData.S_ConversationCases_Run_80,new Plan(LocalData.S_ConversationCases_Run_1,""),b,now.AddSeconds(1),false);
            disk.Compact(now.AddDays(9),true);
            disk=new MemoryBank(temp);
            string after=disk.Profile("z",key,LocalData.S_ConversationCases_Run_81,now);
            Ok(after.Contains(LocalData.S_ConversationCases_Run_10)&&after.Contains(LocalData.S_ConversationCases_Run_28)&&!after.Contains(LocalData.S_ConversationCases_Run_25),LocalData.S_ConversationCases_Run_82);
            disk.Enabled=false;Ok(disk.Profile("z",key,LocalData.S_ConversationCases_Run_8,now)=="","memory off");
        }finally{System.IO.File.Delete(temp);}
        var others=new MemoryBank();
        foreach(string user in new[]{"a","b"})others.Observe("t",user,LocalData.S_ConversationCases_Run_83,new Plan(LocalData.S_ConversationCases_Run_1,""),b,now,false);
        Ok(others.Profile("t","c",LocalData.S_ConversationCases_Run_8,now).Contains(LocalData.S_ConversationCases_Run_84),"peer suggestions");
        others.Observe("t","b",LocalData.S_ConversationCases_Run_26,new Plan(LocalData.S_ConversationCases_Run_1,""),b,now.AddSeconds(1),false);
        Ok(!others.Profile("t","c",LocalData.S_ConversationCases_Run_8,now).Contains(LocalData.S_ConversationCases_Run_84),"no stale votes");
        Console.WriteLine(LocalData.S_ConversationCases_Run_85+n);
    }
}
