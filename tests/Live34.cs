using System;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Imaging;
using System.Collections.Generic;
using Windows.Media.Editing;
using Windows.Media.MediaProperties;
using Windows.Media.Transcoding;
using Windows.Storage;
using Windows.Foundation;


class Live34 {
    static string dir=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"fixtures34");
    static string Card(string file,string title,string data,int level,Color color){
        string path=Path.Combine(dir,file+".png");
        using(var bmp=new Bitmap(640,360))
        using(var g=Graphics.FromImage(bmp))
        using(var font=new Font("Microsoft YaHei UI",25))
        using(var label=new Font("Microsoft YaHei UI",16))
        using(var brush=new SolidBrush(color)){
            g.Clear(Color.FromArgb(18,29,46));
            g.DrawString(LocalData.S_Live34_Card_1,label,Brushes.LightBlue,36,22);
            g.DrawString(title,font,Brushes.Wheat,36,80);
            g.FillRectangle(Brushes.DimGray,40,160,550,24);
            g.FillRectangle(brush,40,160,level*550/100,24);
            g.DrawString(data,font,Brushes.White,36,220);
            bmp.Save(path,ImageFormat.Png);
        }
        return path;
    }
    static StorageFile FileAt(string s){return Capture.Wait<StorageFile>(StorageFile.GetFileFromPathAsync(s));}
    static void Make(){
        Directory.CreateDirectory(dir);
        Card("life",LocalData.S_Live34_Make_1,LocalData.S_Live34_Make_2,75,Color.IndianRed);
        Card("mana",LocalData.S_Live34_Make_3,LocalData.S_Live34_Make_4,25,Color.SkyBlue);
        var comp=new MediaComposition();
        foreach(var v in new[]{90,60,35,80}){
            string p=Card("hp"+v,LocalData.S_Live34_Make_5,LocalData.S_Live34_Make_6+v+"%",v,Color.IndianRed);
            comp.Clips.Add(Capture.Wait<MediaClip>(MediaClip.CreateFromImageFileAsync(FileAt(p),TimeSpan.FromSeconds(1))));
        }
        string wav=Path.Combine(dir,"tones.wav");
        using(var ww=new NAudio.Wave.WaveFileWriter(wav,new NAudio.Wave.WaveFormat(44100,16,1))){
            for(int i=0;i<4*44100;i++){
                double time=i/44100.0,part=time%0.5;
                double note=new int[]{440,554,659,880,659,554,440,330}[(int)(time*2)];
                ww.WriteSample((float)(0.27*Math.Sin(2*Math.PI*note*time)*Math.Exp(-part*5)));
            }
        }
        comp.BackgroundAudioTracks.Add(Capture.Wait<BackgroundAudioTrack>(BackgroundAudioTrack.CreateFromFileAsync(FileAt(wav))));
        var folder=Capture.Wait<StorageFolder>(StorageFolder.GetFolderFromPathAsync(dir));
        var file=Capture.Wait<StorageFile>(folder.CreateFileAsync("battle.mp4",CreationCollisionOption.ReplaceExisting));
        var op=comp.RenderToFileAsync(file,MediaTrimmingPreference.Fast,MediaEncodingProfile.CreateMp4(VideoEncodingQuality.Wvga));
        var bridge=typeof(WindowsRuntimeSystemExtensions).GetMethods().Single(x=>x.Name=="AsTask"&&x.GetParameters().Length==1&&x.IsGenericMethod&&x.GetGenericArguments().Length==2);
        var result=((Task<TranscodeFailureReason>)bridge.MakeGenericMethod(typeof(TranscodeFailureReason),typeof(double)).Invoke(null,new object[]{op})).GetAwaiter().GetResult();
        if(result!=TranscodeFailureReason.None)throw new Exception(result.ToString());
    }
    static CancellationToken ct=CancellationToken.None;
    static DeepSeek api;
    static Book book;
    static string Read(SceneImage m){
        string v=m.Read(api,ct);
        Console.WriteLine(v);
        if(v=="")throw new InvalidDataException("unrecognized fixture");
        return v;
    }
    static string Fixture(string label,SceneImage m){
        string p=Path.Combine(dir,label+".txt");
        if(File.Exists(p))return File.ReadAllText(p);
        string s=Read(m);File.WriteAllText(p,s);return s;
    }
    static void Run(string a,string b,string v){
        var at=DateTime.UtcNow;
        var g=LocalData.S_Live34_Run_1;var f=new Timeline(g,true);var g2=LocalData.S_Live34_Run_2;var h=new Timeline(g2,true);
        var qa=Cases34.R(1,"A",LocalData.S_Live34_Run_3);
        var qb=Cases34.R(2,"B",LocalData.S_Live34_Run_4);
        var other=Cases34.R(3,"A",LocalData.S_Live34_Run_5);
        var qc=Cases34.R(4,"C",LocalData.S_Live34_Run_6);
        f.Add(qa,at);
        h.media.Image(other.Binding(g2),"other",Task.FromResult(b),at);
        f.media.Image(qb.Binding(g),"battle",Task.FromResult(v),at.AddSeconds(1));
        f.Add(qc,at.AddSeconds(2));
        h.Add(other,at.AddSeconds(2));
        f.media.Image(qa.Binding(g),"life",Task.FromResult(a),at.AddSeconds(3));
        f.Add(qb,at.AddSeconds(4));
        var cover=Cases34.R(5,"D",LocalData.S_Live34_Run_7);
        h.media.Image(cover.Binding(g2),"cover",Task.FromResult(LocalData.S_Live34_Run_8),at.AddSeconds(3));
        h.Add(cover,at.AddSeconds(5));
        foreach(var flow in new[]{f,h}){
            var room=flow==f?g:g2;
            var brain=new Brain(book,api,ct);var rule=new Policy(book);
            WindowTurn t;
            while((t=flow.Next(at.AddSeconds(14)))!=null){
                var row=t.row;
                row.visual=t.bundle==null?"":t.bundle.ForQuestion(row.text);
                if(row.key==qa.key&&row.visual!=a||row.key==qb.key&&row.visual!=v||row.key==other.key&&row.visual!=b||
                    row.key==qc.key&&row.visual!=""||row.key==cover.key&&!row.visual.StartsWith(LocalData.S_Live34_Run_9))throw new Exception("crossed media");
                var p=brain.Decide(rule,room,row,DateTime.UtcNow,flow.Context(t,at.AddSeconds(14),x=>false));
                Console.WriteLine(room+" "+row.nick+" "+row.text+" => "+p.kind+" "+p.answer+" / "+p.reason);
                if(p.answer=="")Console.WriteLine(p.audit);
                t.closed=true;
            }
        }
    }
    static int Main(string[] args){
        try{
            Console.OutputEncoding=Encoding.UTF8;
            if(args.Contains("--prepare"))Make();
            var m=SceneImage.Load(Path.Combine(dir,"battle.mp4"),ct,true,4);
            Console.WriteLine(m.kind+" synthetic 4s: "+m.frames.Length+" frames; "+m.audio);
            for(int j=0;j<m.frames.Length;j++){
                Console.WriteLine("frame "+j+" "+m.time[j]);
                File.WriteAllBytes(Path.Combine(dir,"frame"+j+".jpg"),m.frames[j]);
            }
            if(!args.Contains("--online"))return 0;
            book=new Book(Book.WorldFile){useCorpus=false};
            api=new DeepSeek(KeyStore.Startup());
            string p=Path.Combine(dir,"synthetic-ends.txt");
            if(!File.Exists(p)){
                var a=Fixture("life",SceneImage.Load(Path.Combine(dir,"life.png"),ct));
                var b=Fixture("mana",SceneImage.Load(Path.Combine(dir,"mana.png"),ct));
                string v=Fixture("ends",m);
                File.WriteAllLines(p,new[]{a,b,v},Encoding.UTF8);
            }
            var d=File.ReadAllLines(p);
            Run(d[0],d[1],d[2]);return 0;
        }catch(Exception ex){Console.WriteLine(ex.GetType().Name+" "+(ex is ModelIssue||ex is InvalidDataException?ex.Message:ex.GetBaseException().GetType().Name)+" "+ex.StackTrace);return 1;}
    }
}
