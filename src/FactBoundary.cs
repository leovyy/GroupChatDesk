using System;
using System.Linq;
using System.Text.RegularExpressions;

static class FactBoundary {
    static bool Has(string text,string re){return Regex.IsMatch(text,re);}
    public static bool Assertion(string line){
        if(String.IsNullOrWhiteSpace(line))return true;
        return Has(Book.Key(line),LocalData.S_FactBoundary_Assertion_1);
    }
    public static bool Unsourced(string line){
        if(String.IsNullOrWhiteSpace(line))return true;
        return Assertion(line)||Has(Book.Key(line),LocalData.S_FactBoundary_Unsourced_1);
    }
    public static string CheckYield(string reply,string support){
        if(String.IsNullOrEmpty(reply)||!support.Contains(LocalData.S_FactBoundary_CheckYield_1)||Regex.IsMatch(support,LocalData.S_FactBoundary_CheckYield_2))return reply;


        return Regex.Replace(reply,LocalData.S_FactBoundary_CheckYield_3,"。");
    }
    public static bool Consistent(Book book,int id,int other,string reply,string support){
        string x=Book.Key(reply),source=Book.Key(support);


        var checkedLine=Regex.IsMatch(source,LocalData.S_FactBoundary_Consistent_1)?
            Regex.Replace(x,LocalData.S_FactBoundary_Consistent_2,"100%"):x;
        if(source.Contains(LocalData.S_FactBoundary_CheckYield_1)&&Regex.IsMatch(x,LocalData.S_FactBoundary_Consistent_3)&&!Regex.IsMatch(source,LocalData.S_FactBoundary_Consistent_3))return false;
        if(Assertion(checkedLine)&&!source.Contains(x))return false;
        if(checkedLine!=x&&!Brain.Numbers(checkedLine,support))return false;


        foreach(string clause in Regex.Split(x,LocalData.S_FactBoundary_Consistent_4)){
            const string yes=LocalData.S_FactBoundary_Consistent_5;
            const string same=LocalData.S_FactBoundary_Consistent_6;
            if((source.Contains(LocalData.S_FactBoundary_Consistent_7)||source.Contains(LocalData.S_FactBoundary_Consistent_8))&&
               (Has(clause,same+@".{0,8}"+yes)||Has(clause,yes+LocalData.S_FactBoundary_Consistent_9+same+LocalData.S_FactBoundary_Consistent_10)))return false;
            if(source.Contains(LocalData.S_FactBoundary_Consistent_11)&&
               (Has(clause,LocalData.S_FactBoundary_Consistent_12+yes)||Has(clause,yes+LocalData.S_FactBoundary_Consistent_13)))return false;
            if(source.Contains(LocalData.S_FactBoundary_Consistent_14)&&Has(clause,yes+LocalData.S_FactBoundary_Consistent_15))return false;
        }
        if(Has(x,LocalData.S_FactBoundary_Consistent_16)&&source.Contains(LocalData.S_FactBoundary_Consistent_17))return false;
        if(Has(x,LocalData.S_FactBoundary_Consistent_18)&&(source.Contains(LocalData.S_FactBoundary_Consistent_19)||source.Contains(LocalData.S_FactBoundary_Consistent_20))&&!Has(x,LocalData.S_FactBoundary_Consistent_21))return false;

        x=Regex.Replace(x,LocalData.S_FactBoundary_Consistent_22,m=>{
            string val=(LocalData.S_FactBoundary_Consistent_23.IndexOf(m.Groups[1].Value)+1).ToString()+m.Groups[2].Value;
            return Has(source,@"(?<![\d.])"+val)?val:m.Value;
        });
        foreach(Match m in Regex.Matches(x,LocalData.S_FactBoundary_Consistent_24))
            if(!source.Contains(m.Value)&&!Regex.IsMatch(m.Value,LocalData.S_FactBoundary_Consistent_25))return false;
        return true;
    }
}
