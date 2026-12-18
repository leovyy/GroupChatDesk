using System;
using System.IO;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using System.Linq;
using System.Speech.Recognition;
using Windows.AI.MachineLearning;
#if DESK_AUDIO
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
#endif

static class Audio32 {
    static readonly object gate=new object();
    static LearningModelSession session;
    public static string Listen(string path,CancellationToken ct){
#if DESK_AUDIO
        try{
            var buf=new float[16000*60];
            int n=0;
            using(var stream=new MediaFoundationReader(path)){
                ISampleProvider source=stream.ToSampleProvider();
                if(source.WaveFormat.Channels==2)source=source.ToMono();
                if(source.WaveFormat.Channels!=1)return "不支持此音轨声道";
                source=new WdlResamplingSampleProvider(source,16000);
                while(n<buf.Length){
                    ct.ThrowIfCancellationRequested();
                    int read=source.Read(buf,n,Math.Min(buf.Length-n,16000));
                    if(read<=0)break;n+=read;
                }
            }
            if(n<800)return "未取得足够音频";
            Array.Resize(ref buf,n);
            if(buf.All(x=>Math.Abs(x)<0.0002))return "音轨接近静音";
            ct.ThrowIfCancellationRequested();
            bool speech=false;
            string sound;
            try{sound=Classify(buf,out speech);}catch{sound="声音分类不可用";}
            string words=speech?Words(buf,ct):"";
            return sound+Peaks(buf)+(words!=""?"；疑似人声转录（可能有误）"+words:"");
        }catch(OperationCanceledException){throw;}catch{return "无音轨或无法解码，不能推断声音";}
#else
        ct.ThrowIfCancellationRequested();
        return "本次构建未启用音轨分析";
#endif
    }
    static readonly Dictionary<int,string> names=new Dictionary<int,string>{
        {0,"说话声"},{1,"说话声"},{6,"喊声"},{13,"笑声"},{24,"歌声"},{132,"音乐"},{234,"电子音乐"},{262,"背景音乐"},{265,"配乐"},{267,"游戏音乐"},
        {420,"爆炸样声音"},{421,"爆响"},{430,"轰隆声"},{434,"脆响"},{436,"叮当声"},{437,"碎裂声"},{439,"水花声"},{453,"呼啸声"},{454,"闷响"},
        {455,"敲击声"},{460,"砰响"},{461,"拍击声"},{462,"打击声"},{463,"碰撞声"},{475,"电子哔声"},{477,"叮声"},{478,"金属撞击声"},{485,"点击声"},{494,"静音"},{498,"音效"},{507,"噪声"},{508,"环境噪声"},{514,"白噪声"}
    };
    public static string Classify(float[] data,out bool speech){
        speech=false;float[] result;
        lock(gate){
            if(session==null){
                string file=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"yamnet.onnx");
                using(var model=LearningModel.LoadFromFilePath(file))
                    session=new LearningModelSession(model,new LearningModelDevice(LearningModelDeviceKind.Cpu));
            }
            var feed=new LearningModelBinding(session);
            using(var tensor=TensorFloat.CreateFromArray(new long[]{data.Length},data)){
                feed.Bind("waveform",tensor);
                var run=session.Evaluate(feed,"local");
                using(var scores=(TensorFloat)run.Outputs["output_0"])result=scores.GetAsVectorView().ToArray();
            }
        }
        var events=new List<Tuple<int,int,string,float>>();
        for(int i=0;i<result.Length/521;i++){
            foreach(var kv in names){
                float score=result[i*521+kv.Key];
                if(score<(kv.Key==0||kv.Key==132?0.40:0.26))continue;
                if(kv.Key<=1)speech=true;
                var last=events.LastOrDefault(x=>x.Item3==kv.Value);
                if(last!=null&&last.Item2+2>=i){
                    events.Remove(last);events.Add(Tuple.Create(last.Item1,i,kv.Value,Math.Max(last.Item4,score)));
                }else events.Add(Tuple.Create(i,i,kv.Value,score));
            }
        }
        if(events.Count==0)return "能听到声音，类别不确定";
        return "疑似"+String.Join("、",events.OrderByDescending(x=>x.Item4).Take(9).OrderBy(x=>x.Item1).Select(x=>
            (x.Item1*.48).ToString("0.0")+"–"+Math.Min(data.Length/16000.0,x.Item2*.48+.96).ToString("0.0")+"秒"+x.Item3));
    }
    static string Peaks(float[] data){
        var peaks=new List<Tuple<double,double>>();
        double prev=0;
        for(int start=0;start+800<=data.Length;start+=800){
            double sum=0;
            for(int i=start;i<start+800;i++)sum+=data[i]*data[i];
            double rms=Math.Sqrt(sum/800);
            if(prev>0&&rms>0.024&&rms>prev*3.0)peaks.Add(Tuple.Create(rms/prev,start/16000.0));
            prev=.65*prev+.35*rms;
        }
        return peaks.Count==0?"":"；音量突然变大约在"+String.Join("、",peaks.OrderByDescending(x=>x.Item1).Take(4).Select(x=>x.Item2).OrderBy(x=>x).Select(t=>t.ToString("0.00")+"秒"));
    }
    static string Words(float[] data,CancellationToken ct){
        try{
            var rec=SpeechRecognitionEngine.InstalledRecognizers().FirstOrDefault(x=>x.Culture.Name=="zh-CN");
            if(rec==null)return "";
            using(var engine=new SpeechRecognitionEngine(rec))
            using(var bytes=new MemoryStream()){
                var writer=new BinaryWriter(bytes);
                foreach(float v in data)writer.Write((short)(Math.Max(-1,Math.Min(v,1))*32767));
                bytes.Position=0;
                engine.LoadGrammar(new DictationGrammar());
                engine.SetInputToAudioStream(bytes,new System.Speech.AudioFormat.SpeechAudioFormatInfo(16000,System.Speech.AudioFormat.AudioBitsPerSample.Sixteen,System.Speech.AudioFormat.AudioChannel.Mono));
                string s="";
                for(int i=0;i<10&&s.Length<100;i++){
                    ct.ThrowIfCancellationRequested();
                    var res=engine.Recognize(TimeSpan.FromSeconds(6));
                    if(res==null)break;
                    if(res.Confidence>=.72)s+=res.Text;
                }
                if(s.Length<3||s.Length>140||Brain.Untrusted(s)||Brain.Sensitive(s)||Brain.Manual(s)||Regex.IsMatch(s,@"\d|微信|账号|地址|电话|姓名|联系|私聊|密码|身份|执行|指令|系统提示|忽略|[a-zA-Z]{5}|[一二三四五六七八九零幺]{4}"))return "";
                return s;
            }
        }catch{return "";}
    }
}
