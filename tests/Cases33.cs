using System;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class Cases33 {
    static int n,number;
    static DateTime at=DateTime.UtcNow;
    const string Q=LocalData.S_Cases33_Q_1;
    static Row R(string s,string player="A"){
        string id=(++number).ToString();
        return new Row{type=s=="I"?"ChatImageItemView":s=="V"?"ChatVideoItemView":"ChatTextItemView",
            text=s=="I"?LocalData.S_Cases33_R_1:s=="V"?LocalData.S_Cases33_R_2:s=="Q"?Q:s,role=LocalData.S_Cases33_R_3,avatar=player,nick=player,key=id,handle=id,listed=true};
    }
    static Frame F(params Row[] list){return new Frame{bottom=true,list=new Rectangle(0,0,500,400),group="A",rows=list.ToList(),scale=1};}
    static void Check(bool ok,string why){if(!ok)throw new Exception("3.3 "+why);n++;}
    public static void Run(){
        var a=R(LocalData.S_Cases33_Run_1);var b=R(LocalData.S_Cases33_Run_2);var old=F(a,b);
        var cur=new Cursor33();cur.Seed(old);
        string method;
        Check(cur.Recover(old,F(b,R("I"),R("Q")),at,at,true,out method)==1&&method==LocalData.S_Cases33_Run_3,"single");
        Check(cur.Recover(old,F(R(a.text),R(b.text),R("I")),at,at,true,out method)==2&&method==LocalData.S_Cases33_Run_4,"rebuilt");
        var burst=F(R("Q"),R("I"),R("V"));
        Check(cur.Recover(old,burst,at,at,true,out method)==0&&method==LocalData.S_Cases33_Run_5,"burst");
        var old2=F(R("I"),R(LocalData.S_Cases33_Run_6),R("Q"));
        Check(cur.Recover(old2,burst,at,at,true,out method)==0,LocalData.S_Cases33_Run_7);
        Check(cur.Recover(old,burst,at,at,false,out method)==-1,"no blind replay");
        Check(cur.Recover(old,burst,at,at.AddSeconds(7),true,out method)==-1,"long interruption");
        Check(cur.Recover(old,F(R("Q")),at,at,true,out method)==-1,"old question");
        burst.bottom=false;Check(cur.Recover(old,burst,at,at,true,out method)<0,"scrolled");
        burst.bottom=true;burst.group="B";Check(cur.Recover(old,burst,at,at,true,out method)<0,"room isolation");burst.group="A";
        burst.list=new Rectangle(0,0,400,400);Check(cur.Recover(old,burst,at,at,true,out method)<0,"resized");
        Check(old.StillInPlace(F(a,b,R("I")),0),LocalData.S_Cases33_Run_8);
        var changed=R("shifted");changed.key=b.key;changed.area=new Rectangle(12,12,90,90);
        Check(!old.StillInPlace(F(a,changed,R("V")),0),"shifted row rejected");
        Check(cur.Mark("fresh")&&!cur.Mark("fresh")&&!cur.Mark(a.key),"once");
        var download=R("V");Check(!cur.Upgrade(download,at),"new cover");download.localClip="test";
        Check(cur.Upgrade(download,at.AddSeconds(4))&&!cur.Upgrade(download,at.AddSeconds(5)),"upgrade once");
        foreach(string order in new[]{"IQV","QIV","IVQ","VIQ","VQI","QVI"}){
            foreach(int gap in new[]{0,1,2,3}){
                var flow=new Timeline("A",true);
                var q=R("Q");int j=0;
                foreach(char c in order){
                    var time=at.AddSeconds(gap*j++);
                    if(c=='Q')flow.Add(q,time);
                    else flow.media.Image(q.Binding("A"),""+c,Task.FromResult(c=='I'?"settings":"fire"),time);
                    flow.media.Image("other","extra",Task.FromResult("other player"),time);
                }
                var t=flow.Next(at.AddSeconds(13));
                Check(t!=null&&t.bundle!=null&&t.bundle.jobs.Count==2,"missing "+order);
                var snap=t.bundle.Snapshot();
                Check(snap.Contains("settings")&&snap.Contains("fire")&&!snap.Contains("other"),"wrong person");
                t.closed=true;
                flow.Add(R(LocalData.S_Cases33_Run_9),at.AddSeconds(14));
                Check(flow.Next(at.AddSeconds(20)).bundle==null,"no carry "+order);
            }
        }
        var queue=new Timeline("A",true);var question=R("Q");
        queue.Add(question,at);
        var job=new TaskCompletionSource<string>();
        queue.media.Image(question.Binding("A"),"1",job.Task,at.AddSeconds(2));
        queue.Add(R(LocalData.S_Cases33_Run_9,"B"),at.AddSeconds(2));
        Check(queue.Next(at.AddSeconds(7)).row.nick=="B","other player blocked");
        Check(queue.Next(at.AddSeconds(8))==null,"wait for media");
        job.SetResult("cover");var active=queue.Next(at.AddSeconds(9));
        int rev=active.MediaVersion;
        Check(queue.media.Image(question.Binding("A"),"1",Task.FromResult("full"),at.AddSeconds(10),true),"inference upgrade");
        Check(active.MediaVersion!=rev&&active.bundle.jobs.Count==1&&active.bundle.Snapshot()=="full","replace cover");
        var f2=new Timeline("B",true);f2.Add(question,at);Check(f2.Next(at.AddSeconds(8)).bundle==null,"no cross-room data");
        var isol=new Timeline("g",true);
        var row=R("Q");row.isolated=true;
        isol.media.Image(row.Binding("g"),"key",job.Task,at);isol.Add(row,at);
        Check(isol.Next(at.AddSeconds(9)).bundle==null,"ambiguous owner");
        row=R("Q");isol.media.Image(row.Binding("g"),"k",job.Task,at);isol.Add(row,at.AddSeconds(46));
        Check(isol.Next(at.AddSeconds(56)).bundle==null,"expired");
        var memo=new Memo33();int calls=0;
        Func<string> fn=()=>{Interlocked.Increment(ref calls);return "description";};
        var tasks=Enumerable.Range(0,32).Select(i=>Task.Run(()=>{bool hit;return memo.Fetch("photo",fn,at,out hit).Result;})).ToArray();
        Task.WaitAll(tasks);Check(calls==1&&tasks.All(t=>t.Result=="description"),"shared call once");
        bool reused;memo.Fetch("photo",fn,at.AddMinutes(11),out reused).Wait();
        Check(!reused&&calls==2,"expiry");
        var img=new SceneImage{frames=new[]{new byte[]{1}},kind=LocalData.S_Cases33_Run_10};
        string first=Memo33.Key(img);img.kind=LocalData.S_Cases33_Run_11;
        Check(first!=Memo33.Key(img),"media domains");
        Check(Video33.KnownSize(LocalData.S_Cases33_Run_12,60)&&!Video33.KnownSize("99 MB",10)&&!Video33.KnownSize(LocalData.S_Cases33_Run_13,30)&&!Video33.KnownSize("1024 B",61),"preflight");
        Check(Video33.FileOf(LocalData.S_Cases33_Run_14,10)=="","outside path");
        Check(Brain.UnsafeScene(LocalData.S_Cases33_Run_15,LocalData.S_Cases33_Run_16),"consumption");
        Check(Brain.UnsafeScene(LocalData.S_Cases33_Run_17,LocalData.S_Cases33_Run_11),"imagined audio");
        var plan=Brain.SceneFallback(Q,LocalData.S_Cases33_Run_18);
        Check(plan!=null&&plan.noLearn&&plan.answer.Contains("75%")&&plan.answer.Contains(LocalData.S_Cases33_Run_19),"bounded help");
        Check(Brain.SceneFallback(Q,LocalData.S_Cases33_Run_20)==null,"no inferred value");
        Check(Brain.UnsafeScene(LocalData.S_Cases33_Run_21,LocalData.S_Cases33_Run_22),LocalData.S_Cases33_Run_23);
        Check(Brain.UnsafeScene(LocalData.S_Cases33_Run_24,LocalData.S_Cases33_Run_25),"no save rule");
        Check(Brain.UnsafeScene(LocalData.S_Cases33_Run_26,LocalData.S_Cases33_Run_27),"frame is silent");
        Check(!Brain.UnsafeScene(LocalData.S_Cases33_Run_28,LocalData.S_Cases33_Run_22),"safe observation");
        var value=Brain.SceneFallback(LocalData.S_Cases33_Run_29,LocalData.S_Cases33_Run_30);
        Check(value!=null&&value.answer.Contains("75%")&&!value.answer.Contains(LocalData.S_Cases33_Run_31)&&!value.answer.Contains(LocalData.S_Cases33_Run_32),"short value");
        Check(Brain.UnsafeScene(LocalData.S_Cases33_Run_33,LocalData.S_Cases33_Run_34),LocalData.S_Cases33_Run_35);
        Check(Brain.Mechanism(Q)&&!Brain.Mechanism(LocalData.S_Cases33_Run_29),"question type");
        string path=System.IO.Path.Combine(System.IO.Path.GetTempPath(),"xm-test-"+Guid.NewGuid().ToString("N")+".dpapi");
        var vault=new KeyStore(path);var dummy=Guid.NewGuid().ToString("N");
        try{
            Check(!vault.Exists&&vault.Read()=="","vault absent");
            vault.Save(dummy);
            Check(new KeyStore(path).Read()==dummy,"vault restart");
            Check(!System.Text.Encoding.UTF8.GetString(System.IO.File.ReadAllBytes(path)).Contains(dummy),"protected bytes");
            try{vault.Save("short");}catch(ModelIssue){}
            Check(vault.Read()==dummy,LocalData.S_Cases33_Run_36);
            vault.Save(dummy+"b");Check(vault.Read()==dummy+"b","key rotation");
            var binary=System.IO.File.ReadAllBytes(path);binary[binary.Length-1]^=1;System.IO.File.WriteAllBytes(path,binary);
            bool broken=false;try{vault.Read();}catch{broken=true;}
            Check(broken,"tampering");
        }finally{vault.Forget();}
        Check(!vault.Exists,"forget");
        Console.WriteLine(LocalData.S_Cases33_Run_37+n+" passed");
    }
}
