using System;
using System.Text;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

partial class MemoryBank {
    public static void Seed(string input,string target=LocalData.S_ArchiveCases_Seed_1,bool piped=false,bool aggregate=false){
        if(File.Exists(target))throw new IOException(LocalData.S_ArchiveCases_Seed_2);
        var m=new MemoryBank(target);
        var data=m.codec.Deserialize<List<Memo>>((piped||aggregate)?input:File.ReadAllText(input,Encoding.UTF8));
        long epoch=new DateTime(1970,1,1,0,0,0,DateTimeKind.Utc).Ticks;
        if(piped&&(!data.Any()||data.Any(x=>x.field==LocalData.S_ArchiveCases_Seed_3||x.start<LocalData.N_ArchiveCases_Seed_1||x.latest>LocalData.N_ArchiveCases_Seed_2)||
           data.Where(x=>x.field==LocalData.S_ArchiveCases_Seed_4).Sum(x=>x.count)!=LocalData.N_ArchiveCases_Seed_3||data.Where(x=>x.field==LocalData.S_ArchiveCases_Seed_4).Select(x=>x.person).Distinct().Count()!=LocalData.N_ArchiveCases_Seed_4))
            throw new InvalidDataException(LocalData.S_ArchiveCases_Seed_5);
        foreach(var x in data){
            if(!Regex.IsMatch(x.person,"^[0-9A-F]{24}$")||!Regex.IsMatch(x.field,LocalData.S_ArchiveCases_Seed_6)||
               !Regex.IsMatch(x.value,LocalData.S_ArchiveCases_Seed_7)||x.count<1||x.start>x.latest)throw new InvalidDataException();
            x.group=Hash(ArchiveRoom);x.person=Hash(ArchiveRoom+"|"+x.person);
            x.start=epoch+TimeSpan.FromSeconds(x.start).Ticks;x.latest=epoch+TimeSpan.FromSeconds(x.latest).Ticks;
            m.db.notes.Add(x);
        }
        m.Compact(DateTime.UtcNow,true);
        var reloaded=new MemoryBank(target);
        if(m.Warning!=""||reloaded.Warning!=""||m.History()!=reloaded.History()||reloaded.db.notes.Count!=data.Count)throw new InvalidDataException();
        Console.WriteLine(LocalData.S_ArchiveCases_Seed_8+data.Count);
    }
}
static class ArchiveCases {
    static int n=0;
    static void Check(bool value,string message){if(!value)throw new Exception("Corpus: "+message);n++;}
    public static void Check(Book b){
        Check(b.baseline,"file hash");
        var s=new Search(b);
        foreach(var a in Corpus.forms){
            int i=b.Find(a.word);Check(i>=0&&Corpus.Source(b,i)==a.id&&s.Rank(a.word,-1,"").First()==i,a.word);
        }
        foreach(var pair in new[]{LocalData.S_ArchiveCases_Check_1,LocalData.S_ArchiveCases_Check_2,LocalData.S_ArchiveCases_Check_3,LocalData.S_ArchiveCases_Check_4,LocalData.S_ArchiveCases_Check_5,LocalData.S_ArchiveCases_Check_6,LocalData.S_ArchiveCases_Check_7}){
            var p=pair.Split('|');Check(s.Rank(p[0],-1,"").Any(i=>b.questions[i].StartsWith(p[1])),pair);
        }
        Check(Corpus.Guide(b,LocalData.S_ArchiveCases_Check_8).Contains(LocalData.S_ArchiveCases_Check_9),"experience");
        Check(Corpus.Guide(b,LocalData.S_ArchiveCases_Check_10).Contains(LocalData.S_ArchiveCases_Check_11),"culture");
        Check(Corpus.Guide(b,LocalData.S_ArchiveCases_Check_12).Contains(LocalData.S_ArchiveCases_Check_13),"support");
        var path=Path.GetTempFileName();
        try{
            const string q=LocalData.S_ArchiveCases_Check_14;
            int i=b.Find(q);
            var plan=Coach.Offline(b,s.Rank(q,-1,""),Book.Key(q),-1,"",new ContextLine[0],"");
            Check(plan.answer==b.answers[i],"current source");
            Check(Coach.Offline(b,s.Rank(LocalData.S_ArchiveCases_Check_10,-1,""),LocalData.S_ArchiveCases_Check_10,-1,"",new ContextLine[0],"").answer.Contains(LocalData.S_ArchiveCases_Check_15)||Rehearsal.Run(b,s.Rank(LocalData.S_ArchiveCases_Check_10,-1,""),LocalData.S_ArchiveCases_Check_10,-1).answer.Contains(LocalData.S_ArchiveCases_Check_16),"short name");
            for(int j=0;j<b.questions.Count;j++){
                var live=File.ReadAllText(LocalData.S_ArchiveCases_Check_17).Replace(LocalData.S_ArchiveCases_Check_18+b.answers[j],LocalData.S_ArchiveCases_Check_19);
                File.WriteAllText(path,live,Encoding.UTF8);
                var test=new Book(path);
                Check(test.answers[j]==LocalData.S_ArchiveCases_Check_20&&!test.current.ContainsKey(Corpus.Source(b,j))&&
                    Corpus.forms.Where(x=>x.id==Corpus.Source(b,j)).All(x=>Corpus.Exact(test,x.word)<0)&&
                    test.Answer(j)==LocalData.S_ArchiveCases_Check_20,"revise "+j);
            }
            b.useCorpus=false;
            Check(b.Find(q)<0&&!Corpus.Guide(b,LocalData.S_ArchiveCases_Check_8).Contains(LocalData.S_ArchiveCases_Check_9)&&Corpus.Hints(b,LocalData.S_ArchiveCases_Check_21).Count==0,"disabled");b.useCorpus=true;
            File.WriteAllText(path,File.ReadAllText(LocalData.S_ArchiveCases_Check_17).Replace(b.answers[i],LocalData.S_ArchiveCases_Check_22),Encoding.UTF8);
            var changed=new Book(path);
            Check(!changed.baseline&&changed.Find(q)<0&&!Corpus.Hints(changed,LocalData.S_ArchiveCases_Check_21).Contains(i),"changed source");
            Check(changed.Find(LocalData.S_ArchiveCases_Check_23)>=0,"unmodified source");
            var updated=Coach.Offline(changed,new List<int>{i},Book.Key(b.questions[i]),-1,"",new ContextLine[0],"");
            Check(updated.answer==LocalData.S_ArchiveCases_Check_22,"answer refresh");
            Check(changed.Find(LocalData.S_ArchiveCases_Check_24)<0,"no rumor");
            if(File.Exists(LocalData.S_ArchiveCases_Seed_1)){
                File.Copy(LocalData.S_ArchiveCases_Seed_1,path,true);
                var m=new MemoryBank(path);string report=m.History();
                Check(report.Contains(LocalData.S_ArchiveCases_Check_25)&&report.Contains(LocalData.S_ArchiveCases_Check_26)&&report.Contains(LocalData.S_ArchiveCases_Check_27),"archive");
                m.Compact(DateTime.UtcNow,true);
                Check(new MemoryBank(path).History()==report,"compaction");
                Check(!m.Describe(b).Contains(LocalData.S_ArchiveCases_Seed_3)&&m.Profile(LocalData.S_ArchiveCases_Check_28,LocalData.S_ArchiveCases_Check_29,LocalData.S_ArchiveCases_Check_30,DateTime.UtcNow)==""&&m.Profile(LocalData.S_ArchiveCases_Check_31,LocalData.S_ArchiveCases_Check_29,LocalData.S_ArchiveCases_Check_32,DateTime.UtcNow)=="","isolated");
            }
        }finally{File.Delete(path);}
        Console.WriteLine(LocalData.S_ArchiveCases_Check_33+n);
    }
}
