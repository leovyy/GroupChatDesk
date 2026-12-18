using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

// Pixel buffer exists only in a short bounded producer/consumer queue. No UI handles cross threads.
sealed class View34 {
    public Frame frame;
    public DateTime at;
    public Picture picture;
    public Rectangle bounds;
    public Roster roster;
    public bool resumed,reset;
    public string error;
    public void Identify(IEnumerable<Row> rows,bool images,Capture ocr){
        if(picture==null)return;
        var clip=frame.list;clip.Offset(-bounds.Left,-bounds.Top);
        try{
            foreach(var r in rows.Where(x=>x.Plain||images&&x.Media)){
                var box=r.area;box.Offset(-bounds.Left,-bounds.Top);
                if(box.Top<clip.Top-1||box.Bottom>clip.Bottom+2||!new Rectangle(0,0,picture.w,picture.h).Contains(box)){r.trace="超出画面";continue;}
                frame.Measure(r,picture,box,ocr);
                roster.Match(r,picture,bounds,frame.scale);
                if(images&&r.Media)r.picture=SceneImage.Crop(picture,box,r,frame.scale);
            }
        }finally{picture=null;}
    }
}
sealed class Feed34:IDisposable {
    readonly BlockingCollection<View34> q=new BlockingCollection<View34>(6);
    readonly CancellationTokenSource stop;
    readonly Task producer;
    public volatile bool paused;
    int rescan;
    public void RequestPixels(){Interlocked.Exchange(ref rescan,1);}
    public Feed34(Group start,Frame initial,CancellationToken ct){
        stop=CancellationTokenSource.CreateLinkedTokenSource(ct);
        string room=start.id,name=start.name;var hwnd=start.h;string signature=initial.Signature;
        producer=Task.Factory.StartNew(()=>Run(name,room,hwnd,signature,stop.Token),CancellationToken.None,TaskCreationOptions.LongRunning,TaskScheduler.Default);
    }
    public bool Take(out View34 next,int ms,CancellationToken ct){
        if(q.TryTake(out next,ms,ct))return true;
        if(q.IsCompleted)throw new Exception("采集任务已结束");
        return false;
    }
    void Run(string name,string room,IntPtr hwnd,string last,CancellationToken ct){
        int failures=0;
        DateTime busy=DateTime.UtcNow,check=busy;
        DateTime rosterAt=DateTime.MinValue;
        bool retry=false;
        Group live=null;
        try{
            while(!ct.IsCancellationRequested){
                try{
                    if(live==null)live=new Group(new Session(),name);
                    if(live.id!=room||live.h!=hwnd)throw new Exception("群窗口已重建");
                    var f=live.Snap();
                    var now=DateTime.UtcNow;
                    if(!f.bottom)throw new Exception("等待回到聊天底部");
                    bool resume=failures>0;
                    if(Interlocked.Exchange(ref rescan,0)!=0)retry=true;
                    // Heartbeats maintain continuity even during a long quiet period.
                    if(f.Signature!=last||resume||retry||now-check>=TimeSpan.FromSeconds(1)){
                        var v=new View34{frame=f};
                        bool need=f.Signature!=last||retry||resume;
                        retry=false;
                        if(need){
                            busy=now;
                            try{v=f.Freeze(live);}
                            catch(ChangingFrame){retry=true;} // save the observed IDs, never attach unverified pixels
                        }
                        if(v.roster==null&&now-rosterAt>TimeSpan.FromSeconds(15))v.roster=Roster.Read(live);
                        if(v.roster!=null)rosterAt=now;
                        v.resumed=resume;v.at=now;
                        q.Add(v,ct);
                        last=f.Signature;check=now;
                    }
                    paused=false;failures=0;
                    if(ct.WaitHandle.WaitOne(retry?1:(now-busy).TotalSeconds<3?32:115))break;
                }catch(OperationCanceledException){break;}
                catch(Exception ex){
                    paused=true;live=null;
                    if(++failures==1||failures>=6)q.Add(new View34{error=ex is System.Runtime.InteropServices.COMException?"微信控件暂时不可读":ex.Message,reset=failures>=6},ct);
                    if(failures>=6||ct.WaitHandle.WaitOne(Rhythm.Backoff(failures)))break;
                }
            }
        }catch(OperationCanceledException){}finally{q.CompleteAdding();}
    }
    public void Dispose(){
        stop.Cancel();producer.GetAwaiter().GetResult();q.Dispose();stop.Dispose();
    }
}

// Observation, source verification and final delivery are separate states.
// Pending entries survive a moving frame. Unknown history is never promoted by a timer.
sealed class Ledger34 {
    sealed class Slot {public Row row; public DateTime first; public bool tentative,verified,recovered;}
    readonly List<Slot> pending=new List<Slot>();
    readonly Cursor33 ids=new Cursor33();
    readonly HashSet<string> baseline=new HashSet<string>();
    Frame prev;
    DateTime last;
    int serial;
    bool paired;
    public int gaps,delivered,seen,missing;
    public Frame Latest{get{return prev;}}
    public int Pending{get{return pending.Count;}}
    public bool NeedsPixels{get{return pending.Any(t=>!t.verified);}}
    public Ledger34(Frame f,DateTime now){
        prev=f;last=now;ids.Seed(f);
        foreach(var r in f.rows)baseline.Add(Cursor33.Shape(r));
    }
    public void Step(View34 view,Action<List<Row>> identify,Action<Row> deliver,Action<Row,string> miss,Action<string> gap,bool readMedia=true){
        Frame f=view.frame;DateTime now=view.at;
        if(f==null||!f.bottom||f.group!=prev.group)throw new InvalidOperationException("群或底部状态变化");
        string mode="";
        bool continuous=!view.resumed&&Cursor33.SameView(prev,f)&&now>=last&&(now-last).TotalSeconds<2.5;
        bool same=f.Signature==prev.Signature;
        int off=same?f.rows.Count:ids.Recover(prev,f,last,now,false,out mode);
        bool lost=off<0;
        bool confirmedPair=paired&&continuous&&same&&now-last<TimeSpan.FromSeconds(2);
        string pairMode;
        paired=lost&&continuous&&ids.Recover(prev,f,last,now,true,out pairMode)==0&&pairMode=="连续素材补采"&&
            !f.rows.Any(x=>x.Plain&&baseline.Contains(Cursor33.Shape(x)));
        bool advance=continuous&&off>0&&off<f.rows.Count&&mode!="文字衔接"&&
            f.rows.Skip(off).Any(x=>(x.Plain||x.Media)&&!ids.Known(x.key)&&!baseline.Contains(Cursor33.Shape(x)));
        if(lost||view.resumed||!continuous){
            foreach(var s in pending.Where(x=>x.tentative||view.resumed||!continuous).ToArray()){
                Fail(s,"无法用连续位置确认新旧，未上传",miss);
            }
        }
        if(lost){gaps++;gap(LocalData.S_Intake34_Step_1);off=0;}
        if(advance||confirmedPair){
            // A uniquely retained item and a new suffix corroborate the previous bottom view.
            foreach(var s in pending.Where(x=>x.tentative&&now-x.first<=TimeSpan.FromSeconds(4))){
                if(prev.rows.Any(x=>x.key==s.row.key)&&(!s.row.Plain||!baseline.Contains(Cursor33.Shape(s.row))))s.tentative=false;
            }
        }
        foreach(var row in f.rows.Skip(off).Where(x=>x.Plain||x.Media)){
            if(ids.Known(row.key)||pending.Any(s=>s.row.key==row.key))continue;
            row.arrived=now;row.receipt=(++serial).ToString("D4");seen++;
            var slot=new Slot{row=row,first=now,tentative=lost,recovered=lost};
            if(!readMedia&&row.Media){Fail(slot,"画面功能未开启，已跳过素材，不阻塞文字",miss);continue;}
            if(lost&&(!continuous||(row.Plain&&baseline.Contains(Cursor33.Shape(row)))||f.rows.Count>12)){
                Fail(slot,"断点与历史无法区分，未上传",miss);continue;
            }
            pending.Add(slot);
        }
        bool pixels=view.picture!=null;
        if(pixels)identify(f.rows.Where(x=>pending.Any(s=>!s.verified&&s.row.key==x.key)).ToList());
        foreach(var s in pending.ToArray()){
            var row=f.rows.FirstOrDefault(x=>x.key==s.row.key);
            if(!s.verified&&row!=null&&pixels){
                row.arrived=s.first;row.receipt=s.row.receipt;
                s.row=row;
                s.verified=row.role=="本人"||row.Binding(f.group)!="";
            }
            if((!s.verified&&row==null)||now-s.first>TimeSpan.FromSeconds(5)&&(!s.verified||s.tentative)){
                Fail(s,s.tentative?"未确认连续衔接，未上传":"已见消息，未取得可核对的身份画面",miss);
            }
        }
        while(pending.Count>48)Fail(pending[0],"未决队列已满，留在本机",miss);
        // Preserve per-burst order if OCR or the next verified viewport is still outstanding.
        while(pending.Count>0){
            var s=pending[0];if(!s.verified||s.tentative)break;
            pending.RemoveAt(0);
            if(s.recovered&&s.row.role!="本人"&&(!s.row.listed||s.row.isolated)){
                Fail(s,"补采时无法核实唯一发言人，未上传",miss);continue;
            }
            if(ids.Mark(s.row.key)){delivered++;deliver(s.row);}
        }
        prev=f;last=now;
    }
    void Fail(Slot s,string reason,Action<Row,string> report){
        pending.Remove(s);s.row.picture=null;missing++;ids.Mark(s.row.key);report(s.row,reason);
    }
}
