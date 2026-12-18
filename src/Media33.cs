using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using NativeUI;

// A shared entry is a description of a particular byte sequence. It has no conversation context.
sealed class Memo33 {
    sealed class Entry {public Task<string> value; public DateTime at;}
    readonly object sync=new object();
    readonly Dictionary<string,Entry> entries=new Dictionary<string,Entry>();
    public static string Digest(Stream s,string kind){
        using(var sha=SHA256.Create())return kind+"-"+BitConverter.ToString(sha.ComputeHash(s)).Replace("-","");
    }
    public static string Key(SceneImage m){
        using(var stream=new MemoryStream(m.frames[0],false))return Digest(stream,m.kind.Contains("封面")?"cover":"picture");
    }
    public Task<string> Fetch(string key,Func<string> factory,DateTime now,out bool reused){
        lock(sync){
            foreach(var tag in entries.Where(x=>x.Value.value.IsCompleted&&(now-x.Value.at>=TimeSpan.FromMinutes(10)||x.Value.value.IsFaulted||x.Value.value.IsCanceled)).Select(x=>x.Key).ToArray())entries.Remove(tag);
            Entry e;
            if(entries.TryGetValue(key,out e)){reused=true;return e.value;}
            reused=false;
            if(entries.Count>=64)throw new ModelIssue("画面队列繁忙");
            var t=Task.Run(factory);
            entries[key]=new Entry{value=t,at=now};
            return t;
        }
    }
}

static class Video33 {
    public static string FileOf(string candidate,int seconds){
        try{
            var file=(candidate??"").Trim().Trim('"');
            string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),"xwechat_files")+"\\";
            if(!file.StartsWith(dir,StringComparison.OrdinalIgnoreCase)||!Regex.IsMatch(file.Substring(dir.Length),@"(?i)^wxid_[\w-]+\\msg\\video\\\d{4}-\d\d\\[a-f0-9_-]{16,90}\.mp4\z")||!File.Exists(file))return "";
            var f=new FileInfo(file);
            if((f.Attributes&FileAttributes.ReparsePoint)!=0||!SceneImage.FitsVideo(f.Length,seconds))return "";
            for(var d=f.Directory;d!=null;d=d.Parent)if((d.Attributes&FileAttributes.ReparsePoint)!=0)return "";
            return f.FullName;
        }catch{return "";}
    }
    public static IEnumerable<IUIAutomationElement> Parts(IUIAutomationElement root,Session s){
        yield return root;
        var a=root.FindAll(TreeScope.TreeScope_Descendants,s.ui.CreateTrueCondition());
        for(int i=0;i<Math.Min(12,a.Length);i++)yield return a.GetElement(i);
    }
    public static string Resolve(Row r,IUIAutomationElement e,Session s){
        if(!r.ClipAllowed||r.role!="玩家"||!r.listed||r.isolated)return "";
        try{
            var options=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach(var p in Parts(e,s)){
                var file=FileOf(p.CurrentHelpText,r.ClipSeconds);
                if(file!="")options.Add(file);
                try{
                    var value=p.GetCurrentPattern(10002) as IUIAutomationValuePattern;
                    if(value!=null&&value.CurrentIsReadOnly!=0){
                        file=FileOf(value.CurrentValue,r.ClipSeconds);
                        if(file!="")options.Add(file);
                    }
                }catch{}
            }
            if(options.Count==1)return options.Single();
        }catch{}
        return "";
    }
    public static string ResolveCurrent(Group g,Row r){
        try{
            var f=g.Snap();
            if(!f.bottom||f.rows.Count(x=>x.key==r.key)!=1)return "";
            var i=f.rows.FindIndex(x=>x.key==r.key&&x.area==r.area);
            if(i<0)return "";
            string path=Resolve(r,g.items[i],g.s);
            var after=g.Snap();
            return f.StillInPlace(after,i)?path:"";
        }catch{return "";}
    }
    public static bool KnownSize(string label,int duration){
        var m=Regex.Match(label??"", @"(?i)^(?:视频大小|文件大小|大小)?[：:\s]*(\d{1,9})\s*(?:字节|bytes|B)$");
        long size;
        return m.Success&&long.TryParse(m.Groups[1].Value,out size)&&SceneImage.FitsVideo(size,duration);
    }

    // No playback or coordinate input. Never infer file size from duration or scan the user's files.
    public static bool Request(Group g,Row r){
        if(!r.Video||r.picture==null||!r.text.Contains("下载")||r.ClipSeconds<1||r.ClipSeconds>60||r.role!="玩家"||!r.listed||r.isolated)return false;
        try{
            var f=g.Snap();
            if(!f.bottom||f.group!=g.id)return false;
            var i=f.rows.FindIndex(x=>x.key==r.key&&x.area==r.area);
            if(i<0||f.rows.Count(x=>x.key==r.key)!=1)return false;
            var items=Parts(g.items[i],g.s).ToArray();
            var button=items.SingleOrDefault(x=>x.CurrentControlType==50000&&x.CurrentName=="下载"&&x.CurrentIsOffscreen==0&&x.CurrentIsEnabled!=0);
            if(button==null||!items.Any(x=>KnownSize(x.CurrentHelpText,r.ClipSeconds)))return false;
            if(items.Any(x=>Regex.IsMatch(x.CurrentHelpText??"","^[0-9]{1,12} (B|bytes|字节)$")&&!KnownSize(x.CurrentHelpText,r.ClipSeconds)))return false;
            var invoke=button.GetCurrentPattern(10000) as IUIAutomationInvokePattern;
            if(invoke==null)return false;
            g.s.Check();invoke.Invoke();return true;
        }catch{return false;}
    }
}
partial class Desk {
    Memo33 memo;
    int downloads;
    bool autoClip;
    readonly SemaphoreSlim slots34=new SemaphoreSlim(3,3);
    async Task<string> Analyze33(int j,Row row,SceneImage image,string sender,DeepSeek api,Memo33 cache,CancellationToken ct){
        try{await slots34.WaitAsync(ct).ConfigureAwait(false);}catch(OperationCanceledException){return "";}
        try{return await Read34(j,row,image,sender,api,cache,ct).ConfigureAwait(false);}
        finally{slots34.Release();}
    }
    async Task<string> Read34(int j,Row row,SceneImage image,string sender,DeepSeek api,Memo33 cache,CancellationToken ct){
        string why=image.kind;
        try{
            if(ct.IsCancellationRequested||Held(sender)||Isolated(sender))return "";
            using(var video=await Task.Run(()=>{
                try{
                    var path=Video33.FileOf(row.localClip,row.ClipSeconds);
                    return path==""?null:File.Open(path,FileMode.Open,FileAccess.Read,FileShare.Read);
                }catch{return null;}
            }).ConfigureAwait(false)){
                bool full=video!=null&&SceneImage.FitsVideo(video.Length,row.ClipSeconds);
                string k=full?await Task.Run(()=>Memo33.Digest(video,"mp4")).ConfigureAwait(false):Memo33.Key(image);
                bool reused;
                string description="";
                for(int attempt=0;attempt<2;attempt++){
                    bool useVideo=full;
                    try{
                        if(ct.IsCancellationRequested||Held(sender)||Isolated(sender))return "";
                        var read=cache.Fetch(k,()=>{
                            ct.ThrowIfCancellationRequested();
                            SceneImage source=image;
                            if(useVideo){
                                try{source=SceneImage.Load(video.Name,ct,true,row.ClipSeconds);}
                                catch(OperationCanceledException){throw;}
                                catch{throw new InvalidDataException("原片未通过核对");}
                            }
                            ct.ThrowIfCancellationRequested();
                            string status;
                            if(!budget.Reserve(k,useVideo,DateTime.UtcNow,out status))throw new ModelIssue(status);
                            if(useVideo&&status!="视频")throw new InvalidDataException("视频额度已满");
                            return source.Read(api,ct);
                        },DateTime.UtcNow,out reused);
                        description=await read.ConfigureAwait(false);
                        why=(reused?"复用同素材 · ":"")+(useVideo?(description.Contains("声音观察")?"抽帧及声音摘要":"已抽帧，未确认声音"):row.Video?"仅封面 · 无音轨":image.kind);
                        break;
                    }catch(InvalidDataException){
                        if(!full)throw;
                        full=false;k=Memo33.Key(image);
                    }
                }
                if(ct.IsCancellationRequested||Held(sender)||Isolated(sender))return "";
                Entry(j,row,description==""?"待核对":"画面预览",description==""?"未辨认出可靠游戏内容":why+" · 仅同群本人关联",description,sender);
                return description;
            }
        }catch(Exception e){
            if(!ct.IsCancellationRequested)Entry(j,row,"待核对",e is ModelIssue?e.Message:"画面分析未完成，保留文字","",sender);
            return "";
        }
    }
}
