using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

class Search {
    readonly Book b;
    readonly List<HashSet<string>> titles=new List<HashSet<string>>(),body=new List<HashSet<string>>();
    readonly Dictionary<string,int> df=new Dictionary<string,int>();
    static string Normal(string s){
        s=Book.Key(s).Replace(LocalData.S_Search_Normal_1,LocalData.S_Search_Normal_2).Replace(LocalData.S_Search_Normal_3,LocalData.S_Search_Normal_2).Replace("pc",LocalData.S_Search_Normal_4).Replace(LocalData.S_Search_Normal_5,LocalData.S_Search_Normal_6).Replace(LocalData.S_Search_Normal_7,LocalData.S_Search_Normal_6).Replace(LocalData.S_Search_Normal_8,LocalData.S_Search_Normal_6).Replace(LocalData.S_Search_Normal_9,LocalData.S_Search_Normal_10).Replace(LocalData.S_Search_Normal_11,LocalData.S_Search_Normal_12)
          .Replace(LocalData.S_Search_Normal_13,LocalData.S_Search_Normal_14).Replace(LocalData.S_Search_Normal_15,LocalData.S_Search_Normal_14).Replace(LocalData.S_Search_Normal_16,LocalData.S_Search_Normal_14)
          .Replace(LocalData.S_Search_Normal_17,LocalData.S_Search_Normal_14).Replace(LocalData.S_Search_Normal_18,LocalData.S_Search_Normal_14).Replace(LocalData.S_Search_Normal_19,LocalData.S_Search_Normal_14).Replace(LocalData.S_Search_Normal_20,LocalData.S_Search_Normal_14)
          .Replace(LocalData.S_Search_Normal_21,LocalData.S_Search_Normal_22).Replace(LocalData.S_Search_Normal_23,LocalData.S_Search_Normal_24).Replace(LocalData.S_Search_Normal_25,LocalData.S_Search_Normal_26)
          .Replace(LocalData.S_Search_Normal_27,LocalData.S_Search_Normal_28).Replace(LocalData.S_Search_Normal_29,LocalData.S_Search_Normal_30).Replace(LocalData.S_Search_Normal_31,LocalData.S_Search_Normal_30).Replace(LocalData.S_Search_Normal_32,LocalData.S_Search_Normal_33).Replace(LocalData.S_Search_Normal_34,LocalData.S_Search_Normal_35)
          .Replace(LocalData.S_Search_Normal_36,LocalData.S_Search_Normal_37).Replace(LocalData.S_Search_Normal_38,LocalData.S_Search_Normal_39).Replace(LocalData.S_Search_Normal_40,LocalData.S_Search_Normal_41).Replace(LocalData.S_Search_Normal_42,LocalData.S_Search_Normal_43);
        return Regex.Replace(s,LocalData.S_Search_Normal_44," ");
    }
    static HashSet<string> Terms(string s){
        var r=new HashSet<string>();
        foreach(Match m in Regex.Matches(Normal(s),@"[\p{L}\d]+"))
            for(int n=2;n<=4;n++)for(int i=0;i+n<=m.Length;i++)r.Add(m.Value.Substring(i,n));
        return r;
    }
    public Search(Book book){
        b=book;
        for(int i=0;i<b.Core43;i++){
            titles.Add(Terms(b.Title(i)+" "+b.questions[i]+" "+String.Join(" ",b.index.Where(x=>x.Value==i).Select(x=>x.Key))));
            body.Add(Terms(b.answers[i]));
            foreach(var t in titles[i].Union(body[i])){if(!df.ContainsKey(t))df[t]=0;df[t]++;}
        }
    }
    double Score(HashSet<string> words,int i){
        double score=0;
        foreach(string word in words){
            int n;if(!df.TryGetValue(word,out n))continue;
            score+=(titles[i].Contains(word)?1:body[i].Contains(word)?.27:0)*(word.Length-1)*Math.Log(1.0+b.Core43/(double)n);
        }
        return score;
    }
    public List<int> Rank(string query,int last,string prior){
        var terms=Terms(query);var old=Terms(prior);
        var ask=Book.Key(query);
        var exact=b.Find(query);var hints=Corpus.Hints(b,ask);
        var payment=Regex.IsMatch(Book.Key(query),LocalData.S_Search_Rank_1);
        var scores=new Dictionary<int,double>();
        for(int i=0;i<b.Core43;i++){
            double current=Score(terms,i)+(hints.Contains(i)?27:0);
            if(Regex.IsMatch(ask,LocalData.S_Search_Rank_2)&&Regex.IsMatch(ask,LocalData.S_Search_Rank_3)&&
                (b.questions[i].StartsWith(LocalData.S_Search_Rank_4)||b.questions[i].StartsWith(LocalData.S_Search_Rank_5)))current+=75;
            if(Regex.IsMatch(ask,LocalData.S_Search_Rank_6)&&Regex.IsMatch(ask,LocalData.S_Search_Rank_7)&&b.questions[i].StartsWith(LocalData.S_Search_Rank_8))current+=70;
            if(Regex.IsMatch(ask,LocalData.S_Search_Rank_9)&&b.questions[i].StartsWith(LocalData.S_Search_Rank_10))current+=55;
            if(Regex.IsMatch(ask,LocalData.S_Search_Rank_11)&&b.questions[i].StartsWith(LocalData.S_Search_Rank_12))current+=55;
            if(Regex.IsMatch(ask,LocalData.S_Search_Rank_13)&&b.questions[i].StartsWith(LocalData.S_Search_Rank_14))current+=70;
            if(payment&&b.questions[i].StartsWith(LocalData.S_Search_Rank_15))current+=30;
            if(current>0||i==last||i==exact||last<0&&prior!=""&&Score(old,i)>0)
                scores[i]=(i==exact?10000:0)+current+(i==last?7:0)+Math.Min(3,Score(old,i)*.16);
        }
        var result=scores.OrderByDescending(x=>x.Value).Take(5).Select(x=>x.Key).ToList();
        if(last>=0&&!result.Contains(last)&&exact<0){if(result.Count==5)result.RemoveAt(4);result.Add(last);}
        return Study43.Rank(b,query,prior,result);
    }
}


class Rehearsal {
    public static Plan Run(Book b,List<int> ids,string q,int last){
        int id=b.Find(q);
        if(!b.baseline)return id<0?new Plan("待补答",LocalData.S_Search_Run_1):new Plan("可答",LocalData.S_Search_Run_2){id=id,answer=b.answers[id],reviewOnly=true};
        string answer=null;
        foreach(int i in ids){
            string a=b.answers[i],title=b.questions[i];
            if(id>=0&&id!=i)continue;
            if(title.StartsWith(LocalData.S_Search_Run_3)&&b.Answer(i)==Book.Trial){
                if(Regex.IsMatch(q,LocalData.S_Search_Run_4))answer=LocalData.S_Search_Run_5;
                else if(Regex.IsMatch(q,LocalData.S_Search_Run_6)&&a.Contains(LocalData.S_Search_Run_7))answer=LocalData.S_Search_Run_8;
                else if(Regex.IsMatch(q,LocalData.S_Search_Run_9)&&Regex.IsMatch(q,LocalData.S_Search_Run_10))answer=LocalData.S_Search_Run_11;
            }else if(title.StartsWith(LocalData.S_Search_Rank_14)&&a.Contains(LocalData.S_Search_Run_12)&&a.Contains(LocalData.S_Search_Run_13)&&a.Contains(LocalData.S_Search_Run_14)&&(a.Contains(LocalData.S_Search_Run_15)||a.Contains(LocalData.S_Search_Run_16))){
                if(q.Contains(LocalData.S_Search_Run_17)&&(last==i||q.Contains(LocalData.S_Search_Run_18)))answer=LocalData.S_Search_Run_19;
                else if(last==i&&Regex.IsMatch(q,LocalData.S_Search_Run_20))answer=LocalData.S_Search_Run_21;
                else if(last==i&&Regex.IsMatch(q,LocalData.S_Search_Run_22)&&a.Contains(LocalData.S_Search_Run_23))answer=LocalData.S_Search_Run_24;
                else if(id==i||Regex.IsMatch(q,LocalData.S_Search_Run_25))answer=LocalData.S_Search_Run_26;
            }else if(title.StartsWith(LocalData.S_Search_Run_27)&&a.Contains(LocalData.S_Search_Run_28)&&a.Contains(LocalData.S_Search_Run_29)){
                if(Regex.IsMatch(q,LocalData.S_Search_Run_30))answer=LocalData.S_Search_Run_31;
                else if(id==i||Regex.IsMatch(q,LocalData.S_Search_Run_32))answer=LocalData.S_Search_Run_33;
            }
            if(answer!=null){id=i;break;}
        }
        if(id<0)return new Plan("待补答",LocalData.S_Search_Run_34);
        return new Plan("可答",LocalData.S_Search_Run_35){id=id,answer=answer??b.Answer(id,q)};
    }
}
