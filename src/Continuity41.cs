using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;

partial class Brain {
    static string[] Past41(object thread){
        var current=thread as CurrentTurn;
        if(current==null)return new string[0];
        return current.barDiscussed42?current.sharedHistory.Concat(new[]{LocalData.S_Continuity41_Past41_1}).ToArray():current.sharedHistory;
    }

    static bool Covered41(string q,string[] past){
        if(!Regex.IsMatch(q,LocalData.S_Continuity41_Covered41_1)||!Regex.IsMatch(q,LocalData.S_Continuity41_Covered41_2))return false;
        if(Regex.IsMatch(q,LocalData.S_Continuity41_Covered41_3))return true;
        return Regex.IsMatch(q,LocalData.S_Continuity41_Covered41_4)&&!Regex.IsMatch(q,LocalData.S_Continuity41_Covered41_5)&&past.Any(x=>x.Contains(LocalData.S_Continuity41_Covered41_6)||x==LocalData.S_Continuity41_Past41_1);
    }
    static bool Repeated41(string q,string answer,object thread){
        return Covered41(q,Past41(thread))&&Regex.IsMatch(answer??"",LocalData.S_Continuity41_Repeated41_1);
    }
    const string Next41=LocalData.S_Continuity41_Next41_1;
    const string Comfort41=LocalData.S_Continuity41_Comfort41_1;
    static bool Vent41(string q){
        return Regex.IsMatch(q,LocalData.S_Continuity41_Vent41_1)&&Regex.IsMatch(q,LocalData.S_Continuity41_Vent41_2)&&
            Regex.IsMatch(q,LocalData.S_Continuity41_Vent41_3)&&
            !Regex.IsMatch(q,LocalData.S_Continuity41_Vent41_4);
    }
    Plan ComfortDraft41(string question,string draft,object recent,ContextLine[] room,object thread,ThreadNote topic,CancellationToken ct){
        if(!b.World||!b.baseline||!AtMe(question)||!Vent41(question)||!MayHold(question)||
            room.Any(x=>x.when==LocalData.S_Continuity41_ComfortDraft41_1||x.who!=LocalData.S_Continuity41_ComfortDraft41_2)||Manual(question)||Restricted(question)||Untrusted(question))return null;
        var d=Parse(model.Ask(Comfort41,new{question,draft},ct));
        string line=Field(d,"reply");
        if(Field(d,"action")!="chat"||Audience(d)!="bot"||Number(d,"id")!=-1||Number(d,"id2")!=-1||
            !SafeReply(line)||line.Length>38||Regex.IsMatch(line,LocalData.S_Continuity41_ComfortDraft41_3)||FalseHistory(line))return null;
        var p=Explore(d,question,new List<int>(),recent,room,thread,topic,ct);
        if(p.kind!="可答"||!p.social||p.unresolved)return null;
        p.reason=LocalData.S_Continuity41_ComfortDraft41_4;return p;
    }
    public Plan Review41(string q,string old,string[] past,CancellationToken ct){
        var t=new CurrentTurn{sharedHistory=past};
        var topic=ThreadNote.Read(null,Book.Key(q),"",DateTime.UtcNow);
        if(Vent41(q))return ComfortDraft41(q,old,new string[0],new ContextLine[0],t,topic,ct);
        return Revise40("assist",q,old,Coverage40(q),new List<int>(),new string[0],new ContextLine[0],t,topic,"",ct);
    }
}
