using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Script.Serialization;
using System.Threading;
using System.Text;
using System.Collections.Generic;

interface Model {
    string Ask(string system,object data,CancellationToken stop);
}
class ModelIssue:Exception{public ModelIssue(string message):base(message){}}
class DeepSeek:Model {
    const string Endpoint="https://api.deepseek.com/chat/completions";
    public const string Name="deepseek-flash";
    readonly string key;
    static readonly HttpClient client=new HttpClient(new HttpClientHandler{AllowAutoRedirect=false,UseCookies=false}){
        MaxResponseContentBufferSize=65536,Timeout=TimeSpan.FromSeconds(12)};
    static readonly object gate=new object();
    static Queue<DateTime> calls=new Queue<DateTime>();
    readonly Cost52 meter;
    readonly bool practice54;
    public DeepSeek(string token):this(token,Cost52.Local){}
    internal DeepSeek(string token,Cost52 costs,bool training=false){
        meter=costs;practice54=training;
        key=(token??"").Trim();
        if(key.Length<12||key.Length>240||key.Any(c=>c<33||c>126))throw new ModelIssue("请在「设置与试聊」输入有效的 DeepSeek API Key");
    }
    public static string Json(object o){return new JavaScriptSerializer().Serialize(o);}
    public static string Pack(string instruction,object data){
        return Json(new {model=Name,thinking=new {type="disabled"},stream=false,max_tokens=620,
            response_format=new {type="json_object"},messages=new[]{
            new {role="system",content=instruction},new {role="user",content=Json(data)}}});
    }
    public static string Unpack(string raw){
        try{
            var root=new JavaScriptSerializer().DeserializeObject(raw) as Dictionary<string,object>;
            var item=(Dictionary<string,object>)((object[])root["choices"])[0];
            if((string)item["finish_reason"]=="stop"){
                string value=(string)((Dictionary<string,object>)item["message"])["content"];
                if(!String.IsNullOrWhiteSpace(value))return value;
            }
        }catch(Exception){}
        throw new ModelIssue("模型响应不完整，已拦截");
    }
    public static string PackImages(string system,object[] blocks){
        return new JavaScriptSerializer{MaxJsonLength=16000000}.Serialize(new {model=Name,thinking=new{type="disabled"},stream=false,max_tokens=390,
            response_format=new{type="json_object"},messages=new object[]{new{role="system",content=system},new{role="user",content=blocks}}});
    }
    public string Ask(string system,object data,CancellationToken stop){return Send(Pack(system,data),stop);}
    public string Send(string packet,CancellationToken stop){
        stop.ThrowIfCancellationRequested();
        int daily=Pilot52.Current.yuan;
        if(daily<=0)throw new ModelIssue("本机离线，未连接 DeepSeek");
        lock(gate){
            var now=DateTime.UtcNow;
            while(calls.Count>0&&(now-calls.Peek()).TotalSeconds>=60)calls.Dequeue();
            if(practice54&&calls.Count>=12)throw new ModelIssue("为真实群保留调用额度，演练暂停");
            if(calls.Count>=24)throw new ModelIssue("达到本机每分钟 24 次调用上限");
            calls.Enqueue(now);
        }
        try{
            int date=Cost52.Day(DateTime.Now);
            long amount=Cost52.ReserveFor(packet);
            if(practice54){
                meter.Load();
                if(meter.warning!=""||Interlocked.Read(ref meter.last)+amount+200000L>1000000L*daily)
                    throw new ModelIssue("为真实群保留预算，演练暂停");
            }
            meter.Debit(date,amount,daily);
#if DESK_OFFLINE
            throw new ModelIssue("Offline test build");
#else
            using(var req=new HttpRequestMessage(HttpMethod.Post,Endpoint)){
                req.Headers.Authorization=new AuthenticationHeaderValue("Bearer",key);
                req.Content=new StringContent(packet,Encoding.UTF8,"application/json");
                using(var res=client.SendAsync(req,stop).GetAwaiter().GetResult()){
                    int code=(int)res.StatusCode;
                    if(code!=200)throw new ModelIssue(code==401?"密钥未通过验证":code==402?"DeepSeek 余额不足":code==429?"DeepSeek 限流，请稍后再试":"DeepSeek 返回 HTTP "+code);
                    string body=res.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    meter.Finish(date,amount,body);
                    return Unpack(body);
                }
            }
#endif
        }catch(ModelIssue){throw;}
        catch(OperationCanceledException){throw new ModelIssue(stop.IsCancellationRequested?"已停止":"模型处理超时");}
        catch(Exception){throw new ModelIssue("连接 DeepSeek 失败，请检查网络或系统 TLS 设置");}
    }
}
static class Voice {
    public const string Decide=LocalData.S_DeepSeek_Decide_1+ThreadNote.Labels+LocalData.S_DeepSeek_Decide_2;
    public const string AdviceCheck=LocalData.S_DeepSeek_AdviceCheck_1;
    public const string Check=LocalData.S_DeepSeek_Check_1;
}
