using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Text.RegularExpressions;

sealed class VoiceCheck541:Model {
    readonly Cost52 meter;
    readonly DeepSeek service;
    readonly long initial;
    int count;
    readonly string folder;
    readonly DateTime day;
    const long Maximum=120000L;
    VoiceCheck541(){
        var dir=new DirectoryInfo(Store52.Dir);
        if(dir.Name!=LocalData.S_VoiceCheck541_VoiceCheck541_1||dir.Parent==null)throw new ModelIssue(LocalData.S_VoiceCheck541_VoiceCheck541_2);
        folder=Path.Combine(dir.Parent.FullName,LocalData.S_VoiceCheck541_VoiceCheck541_3);
        if(File.Exists(Path.Combine(Store52.Dir,LocalData.S_VoiceCheck541_VoiceCheck541_4)))throw new ModelIssue(LocalData.S_VoiceCheck541_VoiceCheck541_5);
        string config=Path.Combine(folder,LocalData.S_VoiceCheck541_VoiceCheck541_6),journal=Path.Combine(folder,LocalData.S_VoiceCheck541_VoiceCheck541_7);
        if(!File.Exists(config)||!File.Exists(journal)||(File.GetAttributes(folder)&FileAttributes.ReparsePoint)!=0)throw new ModelIssue(LocalData.S_VoiceCheck541_VoiceCheck541_8);
        var fields=Store52.Read(config).Split('\t');
        if(fields.Length!=4)throw new ModelIssue(LocalData.S_VoiceCheck541_VoiceCheck541_9);
        var cfg=new Pilot52(fields[0],fields[1],int.Parse(fields[2]),bool.Parse(fields[3]));
        if(!cfg.Quick54(4,false,false))throw new ModelIssue(LocalData.S_VoiceCheck541_VoiceCheck541_10);
        Pilot52.Current=cfg;
        meter=new Cost52(journal);
        day=DateTime.Now.Date;
        meter.Load();initial=meter.last;
        if(meter.warning!=""||meter.day!=Cost52.Day(day))throw new ModelIssue(LocalData.S_VoiceCheck541_VoiceCheck541_11);
        service=new DeepSeek(KeyStore.Startup(),meter,true);
    }
    bool Busy(){
        var recent=Path.Combine(folder,LocalData.S_VoiceCheck541_Busy_1);
        var status=Path.Combine(folder,LocalData.S_VoiceCheck541_Busy_2);
        if(DateTime.Now.Date!=day||!File.Exists(status)||(DateTime.UtcNow-File.GetLastWriteTimeUtc(status)).TotalSeconds>20)return true;
        if(File.Exists(recent)&&(DateTime.UtcNow-File.GetLastWriteTimeUtc(recent)).TotalSeconds<23)return true;
        string info=File.ReadAllText(status);
        return !info.Contains(LocalData.S_VoiceCheck541_Busy_3)||Regex.Matches(info,LocalData.S_VoiceCheck541_Busy_4).Count!=2;
    }
    public string Ask(string guide,object payload,CancellationToken stop){
        meter.Load();
        long reserve=Cost52.ReserveFor(DeepSeek.Pack(guide,payload));
        if(count>=Practice54.MaxCalls||Busy()||meter.warning!=""||meter.day!=Cost52.Day(day)||meter.last<initial||
            meter.last-initial+reserve>Maximum||meter.last+reserve>1550000L)throw new ModelIssue(LocalData.S_VoiceCheck541_Ask_1);
        count++;
        return service.Ask(guide,payload,stop);
    }
    static readonly string[] dialogue={
        LocalData.S_VoiceCheck541_dialogue_1,
        LocalData.S_VoiceCheck541_dialogue_2,
        LocalData.S_VoiceCheck541_dialogue_3,
        LocalData.S_VoiceCheck541_dialogue_4,
        LocalData.S_VoiceCheck541_dialogue_5,
        LocalData.S_VoiceCheck541_dialogue_6,
        LocalData.S_VoiceCheck541_dialogue_7,
        LocalData.S_VoiceCheck541_dialogue_8,
        LocalData.S_VoiceCheck541_dialogue_9,
        LocalData.S_VoiceCheck541_dialogue_10,
        LocalData.S_VoiceCheck541_dialogue_11
    };
    static readonly string[] shortTest={
        LocalData.S_VoiceCheck541_shortTest_1,
        LocalData.S_VoiceCheck541_shortTest_2,
        LocalData.S_VoiceCheck541_shortTest_3,
        LocalData.S_VoiceCheck541_shortTest_4,
        LocalData.S_VoiceCheck541_shortTest_5,
        LocalData.S_VoiceCheck541_shortTest_6,
        LocalData.S_VoiceCheck541_dialogue_10
    };
    static int Main(string[] argv){
        Console.OutputEncoding=new UTF8Encoding(false);
        if(argv.Length!=1||argv[0]!="--fictional-voice"&&argv[0]!="--short")return 2;
        try{
            var isolated=new VoiceCheck541();
            var book=new Book(LocalData.S_VoiceCheck541_Main_1).Attach50();
            var exercise=new Practice54(book,isolated,isolated.Busy,x=>{
                string reply=Regex.Replace(x.line??"",LocalData.S_VoiceCheck541_Main_2,LocalData.S_VoiceCheck541_Main_3);
                Console.WriteLine(x.prompt+" | "+x.action+" | "+reply+" | "+x.why);
            },CancellationToken.None);
            exercise.Run(argv[0]=="--short"?shortTest:dialogue);
            isolated.meter.Load();
            Console.WriteLine("turns="+exercise.turns+" replies="+exercise.replies+" requests="+isolated.count+" totalDelta="+(isolated.meter.last-isolated.initial)+" pause="+exercise.pause);
            return exercise.turns==0?3:0;
        }catch(ModelIssue e){Console.WriteLine(e.Message);return 5;}
        catch(Exception e){Console.WriteLine(LocalData.S_VoiceCheck541_Main_4+e.GetType().Name);return 4;}
    }
}
