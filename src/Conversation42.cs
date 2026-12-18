using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

static class Talk42 {


    public static string Clean(string q){return Regex.Replace(Book.Key(q??""),LocalData.S_Conversation42_Clean_1,"");}
    public static bool Currency(string question){
        string q=Clean(question);


        if(Regex.IsMatch(q,LocalData.S_Conversation42_Currency_1))return false;
        if(q.Length>44||!q.Contains(LocalData.S_Conversation42_Currency_2)||Brain.Manual(q)||Brain.Untrusted(q)||Brain.Sensitive(q)||
           Regex.IsMatch(q,LocalData.S_Conversation42_Currency_3))return false;
        return Regex.IsMatch(q,LocalData.S_Conversation42_Currency_4);
    }
    public static bool PublicText(string question,string reply){
        if(!Currency(question)||String.IsNullOrWhiteSpace(reply)||reply.Length>65||!reply.Contains(LocalData.S_Conversation42_Currency_2)||
            Brain.Sensitive(reply)||Brain.Manual(reply)||Brain.Untrusted(reply))return false;
        var a=Book.Key(reply);
        if(Regex.IsMatch(a,LocalData.S_Conversation42_PublicText_1))return false;
        bool menu=a.Contains(LocalData.S_Conversation42_PublicText_2)&&a.Contains(LocalData.S_Conversation42_PublicText_3);
        string rate=LocalData.S_Conversation42_PublicText_4;
        bool ratio=Regex.IsMatch(a,rate);
        if(!menu&&!ratio||Regex.IsMatch(Clean(question),LocalData.S_Conversation42_PublicText_5)&&!ratio)return false;

        var rest=Regex.Replace(a,rate,"");
        if(Regex.IsMatch(rest,LocalData.S_Conversation42_PublicText_6))return false;
        return (!a.Contains(LocalData.S_Conversation42_PublicText_7)||menu)&&!Regex.IsMatch(a,LocalData.S_Conversation42_PublicText_8);
    }
    public static void Seal(Plan p,string q){
        p.public42=Row.Hash(LocalData.S_Conversation42_Seal_1+Clean(q)+"|"+p.answer);
    }
    public static bool Allowed(Plan p,string q){
        return p.public42!=""&&p.id==16&&p.second==-1&&!p.reviewOnly&&!p.operator35&&!p.social&&
            p.public42==Row.Hash(LocalData.S_Conversation42_Seal_1+Clean(q)+"|"+p.answer)&&PublicText(q,p.answer);
    }
    public static bool Ring(string q){
        return Regex.IsMatch(Book.Key(q),LocalData.S_Conversation42_Ring_1)&&Regex.IsMatch(q,LocalData.S_Conversation42_Ring_2);
    }
    public static bool Accepted43(string q){
        var x=Book.Key(q);
        return x.Contains(LocalData.S_Conversation42_Accepted43_1)&&!Regex.IsMatch(x,LocalData.S_Conversation42_Accepted43_2)&&
            Regex.IsMatch(x,LocalData.S_Conversation42_Accepted43_3);
    }
    public static bool Partial(string answer,string question=""){
        string a=Book.Key(answer??"");
        return Regex.IsMatch(a,LocalData.S_Conversation42_Partial_1)&&
            Regex.IsMatch(a,LocalData.S_Conversation42_Partial_2)&&
            (Accepted43(question)?!Regex.IsMatch(a,LocalData.S_Conversation42_Partial_3):a.Contains(LocalData.S_Conversation42_Accepted43_1)&&Regex.IsMatch(a,LocalData.S_Conversation42_Partial_4))&&
            !Regex.IsMatch(a,LocalData.S_Conversation42_Partial_5);
    }
    public static string Guide(string q){
        if(Currency(q))return LocalData.S_Conversation42_Guide_1;
        if(Ring(q))return LocalData.S_Conversation42_Guide_2;
        return "";
    }
    public static bool Bar(ContextLine[] room){
        var prior=room.LastOrDefault(x=>x.when==LocalData.S_Conversation42_Bar_1&&x.who==LocalData.S_Conversation42_Bar_2&&x.text!=null&&x.text.Contains(LocalData.S_Conversation42_Bar_3));
        return prior!=null&&!Regex.IsMatch(prior.text,LocalData.S_Conversation42_Bar_4)&&
            Regex.IsMatch(prior.text,LocalData.S_Conversation42_Bar_5);
    }
    public static bool Invented42(string a){
        return Regex.IsMatch(a??"",LocalData.S_Conversation42_Invented42_1);
    }
    public static bool RewriteJoke(string q,string a){
        if(!Regex.IsMatch(q,LocalData.S_Conversation42_RewriteJoke_1)||
            Regex.IsMatch(q,LocalData.S_Conversation42_RewriteJoke_2))return false;
        return Invented42(a)||Regex.IsMatch(a,LocalData.S_Conversation42_RewriteJoke_3);
    }
    public const string Joke42=LocalData.S_Conversation42_Joke42_1;
    public const string Voice42=LocalData.S_Conversation42_Voice42_1;
}
