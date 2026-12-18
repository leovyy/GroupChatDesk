using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

partial class Desk {
    bool Held(string p){lock(sync)return hands.Contains(p);}
    void Hold(string p){lock(sync){hands.Add(p);inbox.Hold(p,true);}}
    void Worker(int j){
        var link=new LinkState();var bridge=new Bridge52();
        var courtesy=new Courtesy41();
        var identity=new Policy(book);
        Room50 publicRoom=null;
        var ct=cancel.Token;
        int count=0,epoch=0;
        string previousError="";
        while(!ct.IsCancellationRequested){
            using(var generation=CancellationTokenSource.CreateLinkedTokenSource(ct)){
                try{
                    var s=new Session();
                    var group=new Group(s,rooms[j]);
                    string roomKey=Row.Hash(group.id);
                    if(!Session35.Allowed(j,group.name,roomKey)||!link.Accept(group.id)){
                        Entry(j,null,"暂停","群标识已改变，请核对窗口后重新开启");
                        if(live35!=null)live35.PauseRoom(j,"群标识变化");Health(j,"已暂停 · 群标识变化");return;
                    }
                    group.roster=Roster.Read(group);
                    var prev=Frame.Take(group);
                    if(!prev.bottom)throw new Exception("等待回到聊天底部");
                    if(ct.WaitHandle.WaitOne(130))break;
                    var check=group.Snap();
                    if(!check.bottom||prev.Signature!=check.Signature&&Frame.Offset(prev,check)<2)throw new ChangingFrame();
                    prev=check;
                    View34 recovered=null;
                    if(epoch>0&&bridge.CanResume(prev,group.h,DateTime.UtcNow)){
                        recovered=prev.Freeze(group);recovered.at=DateTime.UtcNow;recovered.resumed=true;
                        if(!bridge.CanResume(prev,group.h,recovered.at))recovered=null;
                    }
                    if(recovered==null)prev.Inspect(group,Math.Max(0,prev.rows.Count-12),vision);
                    if(recovered==null&&vision)foreach(var clip in prev.rows.Skip(Math.Max(0,prev.rows.Count-12)).Where(x=>x.Media)){
                        if(epoch==0&&clip.role!="本人")Entry(j,clip,"历史基线",clip.picture!=null?"画面定位成功 · 历史未上传":"历史画面未上传 · "+(clip.match==""?clip.trace:clip.match));
                        clip.picture=null;
                    }
                    string room=group.id;
                    var known=prev.rows.Where(x=>x.Plain).TakeLastCompat(8).ToArray();
                    foreach(var x in known)identity.Register(room,x);
                    if(publicRoom==null||!publicRoom.Matches(room)){
                        publicRoom=new Room50(room);
                        publicRoom.Seed(known.Where(x=>!identity.conflict.Contains(x.Binding(room))&&!Held(x.Binding(room))&&!Isolated(x.Binding(room))),DateTime.UtcNow);
                    }
                    if(epoch==0){ // Only baseline; nothing here is a new request.
                        foreach(var r in known){
                            string p=r.Binding(room);
                            Entry(j,r,"历史基线",p==""?"跳过，未进入新对话":"仅供手动回放，不会主动处理","",p);
                        }
                    }
                    if(epoch>0||link.failures>0){
                        if(epoch==0||bridge.pending>0)Entry(j,null,"缺口","中断期间可能有未采消息，请核对微信。未按历史自动补发");
                        Entry(j,null,"已恢复",recovered!=null?"同一窗口连续位置已匹配，仅补采新尾行":"已核对群标识和底部，从新消息开始");
                    }
                    epochs52[j]=epoch+1;
                    epoch++;previousError="";link.Ready();
                    int players=known.Count(x=>x.listed);
                    using(var feed=new Feed34(group,prev,generation.Token))
                    using(var ocr=new Capture())Watch(j,group,prev,identity,feed,ocr,courtesy,publicRoom,ref count,generation.Token,bridge,recovered);
                }catch(Exception e){
                    if(ct.IsCancellationRequested)break;
                    string why=e is ChangingFrame?"列表正在变化":Err(e);
                    int pause=link.Retry();
                    if(epoch>0&&previousError=="")Entry(j,null,"缺口","监听连接断开，请核对中断期间的发言");
                    if(why!=previousError){Entry(j,null,"等待恢复",why+" · 自动重连，不追溯不确定历史");previousError=why;}
                    Health(j,Short(why,18)+"  ·  自动重试 "+link.failures);
                    generation.Cancel();
                    if(ct.WaitHandle.WaitOne(pause))break;
                }finally{
                    generation.Cancel();
                    if(bridge.pending>0&&ct.IsCancellationRequested)Entry(j,null,"缺口","停止时仍有未核实的气泡，请在群中核对");
                    inbox.Flag(DateTime.UtcNow,Prefix52(j),true);
                }
            }
        }
        Health(j,"已停止");
    }
    void Watch(int j,Group group,Frame prev,Policy identity,Feed34 feed,Capture ocr,Courtesy41 courtesy,Room50 publicRoom,ref int count,CancellationToken ct,Bridge52 bridge,View34 recovered){
        string room=group.id;
        var api=mode==3?new DeepSeek(token):null;
        var brain=new Brain(book,api,ct,memory);brain.Bind50(publicRoom);
        var cache=memo;
        var cursor=new Cursor33();
        var run=live35;
        var initial52=recovered;
        var ledger=new Ledger34(recovered==null?prev:bridge.last,recovered==null?DateTime.UtcNow:bridge.at);
        bridge.handle=group.h;bridge.at=DateTime.UtcNow;bridge.last=prev;bridge.pending=0;
        bool rosterAlert=false;
        DateTime lastView=DateTime.UtcNow,rescanAt=DateTime.MinValue;
        var clips=new Dictionary<string,Row>();
        var refreshAt=DateTime.MinValue;
        bool interrupted=false;
        var flow=new Timeline(room,vision){Prioritize54=book.mind50,Adaptive541=book.mind50&&!vision,Brief541=book.mind50&&!vision};
        var paired53=new ReplyLink53();var owed53=new Owed53();
        flow.OnBarrier+=owed53.Clear;
        DateTime nextStudy53=DateTime.UtcNow.AddSeconds(15);
        // Separate ownership: the capture thread never mutates a policy being used for inference.
        var modelRule=new Policy(book);
        DateTime beat=DateTime.MinValue;
        Task<Plan> reasoning=null;
        WindowTurn target=null;

        int revision=0,visualRevision=0;
        DateTime settle51=DateTime.MinValue,echoDue51=DateTime.MinValue;
        ContextLine[] context=null;

        var activeReads=new List<Task<string>>();
        Pending54 pending54=null;
        Func<WindowTurn,Plan,Result35,string,string> commit54=(turn54,plan54,result54,extra)=>{
            var person54=turn54.person;
            owed53.Close(person54);paired53.Clear();
            flow.Sent51(result54.echo51,person54,plan54.answer,DateTime.UtcNow);
            echoDue51=DateTime.UtcNow.AddSeconds(4);
            courtesy.Echo(person54,plan54,DateTime.UtcNow);
            if(plan54.teaching51!=null&&turn54.bundle==null&&!Held(person54)&&!Isolated(person54)&&!identity.conflict.Contains(person54)){
                var learned=memory.Learn51(book,plan54.teaching51);
                if(learned!="")extra=learned+" · "+extra;
            }
            if(turn54.bundle==null&&!Held(person54)&&!Isolated(person54)&&!identity.conflict.Contains(person54))
                if(memory.Commit41(room,turn54.row,plan54,result54,DateTime.UtcNow)&&plan54.native51&&plan54.teaching51==null&&plan54.refusal50=="")paired53.Sent(person54,result54.echo51,DateTime.UtcNow);
            memory.Observe(room,person54,turn54.row.text,plan54,book,DateTime.UtcNow,true);
            brain.Accept(plan54,DateTime.UtcNow);
            brain.Echo43(plan54,DateTime.UtcNow);
            return extra;
        };
        Action<string> abandon54=why=>{
            if(pending54==null)return;
            var ticket=pending54;pending54=null;
            run.Expire54(j,ticket.pause,why);
            Entry(j,ticket.turn.row,"待核对",why+" · 本人气泡未能核实，仅本群停发，不重发","",ticket.turn.person);
        };
        try{
        while(!ct.IsCancellationRequested){
            var at=DateTime.UtcNow;
            if(pending54!=null&&!pending54.pause.proof.Within(at))abandon54("回显超时");
            if(at-lastView>TimeSpan.FromSeconds(18))throw new Exception("采集心跳超时");
            if((at-beat).TotalSeconds>=2){
                if(target!=null||reasoning!=null||pending54!=null||flow.Pending>0||ledger.Pending>0)
                    Interlocked.Exchange(ref priorityUntil54,at.AddSeconds(22).Ticks);
                bool missingRoster=!group.roster.Complete;
                if(missingRoster&&!rosterAlert)Entry(j,null,"需核名单","请展开群资料，核对完整名单。未核实身份不实回");
                rosterAlert=missingRoster;
                string stateText=interrupted?"重新校准":reasoning!=null?"分析中":flow.Pending>0?"等玩家说完":"在线";
                if(run!=null&&run.LocalReason(j)!="")stateText=run.LocalReason(j)=="等待本人回显"?"核对中":"仅预览 · "+run.LocalReason(j);
                Health(j,stateText+" · 待答 "+(flow.Outstanding51+(target==null?0:1))+" · "+group.roster.Status+"  /  已见 "+ledger.seen+"  入队 "+ledger.delivered+"  未决 "+ledger.Pending+"  缺口 "+ledger.gaps+"  ·  "+DateTime.Now.ToString("HH:mm:ss"));
                beat=at;
            }
            View34 view=recovered;recovered=null;
            var batch=new List<Row>();
            var upgrade=new List<Row>();
            if(view!=null||feed.Take(out view,65,ct)){
                lastView=DateTime.UtcNow;
                if(view.error!=null){
                    abandon54("回显期间窗口中断");
                    if(view.reset)throw new Exception(view.error);
                    interrupted=true;Entry(j,null,"等待恢复",Short(view.error,40));continue;
                }
                if(view.resumed&&view!=initial52){
                    abandon54("回显期间监听重连");
                    paired53.Clear();interrupted=false;flow.Barrier();clips.Clear();
                    if(flow.media!=null)flow.media.Clear();
                    Entry(j,null,"已恢复","同一群已回到底部，断开中断前的素材关联");
                }
                if(view.roster!=null)group.roster=view.roster;
                ledger.Step(view,rows=>view.Identify(rows,vision,ocr),row=>batch.Add(row),
                    (row,reason)=>{paired53.Clear();Entry(j,row,"待核对",reason);},
                    reason=>{paired53.Clear();flow.Barrier();Entry(j,null,"缺口",reason);},vision);
                if(pending54!=null&&ledger.gaps!=pending54.gaps)abandon54("回显期间采集缺口");
                if(ledger.NeedsPixels&&at>=rescanAt){feed.RequestPixels();rescanAt=at.AddMilliseconds(550);}
                bridge.last=view.frame;bridge.at=view.at;bridge.pending=ledger.Pending;
                foreach(var row in batch){
                    if(row.Video&&clips.ContainsKey(row.handle)){
                        var original=clips[row.handle];
                        if(row.Binding(room)==original.Binding(room)&&row.ClipSeconds==original.ClipSeconds)upgrade.Add(row);
                    }
                }
                if(batch.Count>0)beat=DateTime.MinValue;
            }
            if(feed.paused||interrupted){ // Never infer while the window is stale.
                abandon54("回显期间采集中断");
                foreach(var dropped in batch){dropped.picture=null;Entry(j,dropped,"待核对","采集已中断，保留本地，不上传");}
                continue;
            }
            var now=DateTime.UtcNow;
            if(vision&&clips.Count!=0&&batch.Count==0&&now>=refreshAt){
                refreshAt=now.AddSeconds(3);
                foreach(var key in clips.Where(x=>now-x.Value.arrived>TimeSpan.FromSeconds(30)).Select(x=>x.Key).ToArray())clips.Remove(key);
                try{
                    var f=group.Snap();
                    var eligible=f.rows.Where(x=>x.ClipAllowed&&clips.ContainsKey(x.handle)&&clips[x.handle].ClipSeconds==x.ClipSeconds).ToList();
                    if(f.bottom&&eligible.Count!=0){
                        var v=f.Freeze(group);v.Identify(eligible,true,ocr);
                        foreach(var row in eligible){
                            var original=clips[row.handle];
                            if(row.Binding(room)!=original.Binding(room)||row.picture==null)continue;
                            row.arrived=original.arrived;row.receipt=original.receipt;
                            upgrade.Add(row);batch.Add(row);
                        }
                    }
                }catch(Exception){/* only a best-effort upgrade; the verified cover is retained */}
            }
            if(batch.Count>0){
                foreach(var row in batch)identity.Register(room,row);
                foreach(var row in batch){
                    if(ct.IsCancellationRequested)return;
                    bool updated=upgrade.Contains(row);
                    // Read receipts before handling the rest of this burst. Never call Submit here.
                    if(!updated&&pending54!=null&&row.role=="本人"&&row.Plain){
                        var ticket=pending54;
                        if(run==live35&&!inbox.failed&&!Held(ticket.turn.person)&&!Isolated(ticket.turn.person)&&
                           !identity.conflict.Contains(ticket.turn.person)&&ticket.TryConfirm(run,j,group,row)){
                            pending54=null;
                            var late=new Result35("本人回显","延迟核实成功 · 同窗新增本人气泡，已恢复本群"){echo51=row};
                            string why=commit54(ticket.turn,ticket.plan,late,late.detail);
                            Entry(j,ticket.turn.row,late.status,why,ticket.plan.answer,ticket.turn.person,ticket.plan.audit);
                        }else abandon54("回显与原提交不一致");
                    }
                    bool reaction53=!updated&&paired53.Next(row,row.Binding(room),DateTime.UtcNow);
                    if(!updated&&row.role!="本人")courtesy.Activity(row.arrived);
                    if(!updated)Entry(j,row,"已采集",row.Media?"已定位素材，等待身份与画面核对":"进入本群时间线前复核", "",row.Binding(room));
                    if(Pilot52.Current.Single&&row.role=="玩家"&&(!row.listed||row.isolated)){
                        row.picture=null;flow.Barrier();Entry(j,row,"待核对","试运营群身份未核实，未上传");continue;
                    }
                    if(!row.Plain){
                        if(row.Media&&vision){
                            var image=row.picture;
                            string sender=row.Binding(room);
                            activeReads.RemoveAll(x=>x.IsCompleted);
                            if(image==null||sender==""||Held(sender)||Isolated(sender)||identity.conflict.Contains(sender)||activeReads.Count>=24){
                                row.picture=null;
                                if(row.role!="本人"&&!updated)Entry(j,row,"待核对",row.trace=="超出画面"?"素材已超出窗口，可见身份不足":"画面或身份未核实、已接管或队列忙，未上传");
                                continue;
                            }
                            if(row.ClipAllowed)row.localClip=Video33.ResolveCurrent(group,row);
                            bool upgradeFile=cursor.Upgrade(row,DateTime.UtcNow);
                            if(upgradeFile)clips.Remove(row.handle);
                            if(updated&&!upgradeFile){row.picture=null;continue;}
                            if(!updated)count++;
                            if(row.Video&&row.localClip==""){
                                clips[row.handle]=row;
                                if(autoClip&&Volatile.Read(ref downloads)<6&&Interlocked.Increment(ref downloads)<=6){
                                    if(Video33.Request(group,row))Entry(j,row,"获取短视频","已请求下载，等待本条消息原片","",sender);
                                    else Interlocked.Decrement(ref downloads);
                                }
                            }
                            row.picture=null;
                            var read=Analyze33(j,row,image,sender,api,cache,ct);
                            activeReads.Add(read);
                            bool linked=flow.media.Image(sender,row.handle,read,upgradeFile?DateTime.UtcNow:row.arrived,upgradeFile,row.receipt,row.Video?"视频":"图片");
                            if(!linked&&!updated&&!row.Video&&!courtesy.Quiet(sender,now)&&flow.Attach51(row,row.arrived)){
                                Entry(j,row,"截图接续",LocalData.S_RoomWorker_Watch_1,"",sender);continue;
                            }
                            Entry(j,row,"素材入队",(row.Video?(row.localClip==""?"仅封面，暂无音轨":"原片待验证"):"图片缩略图")+(linked?" · 已有同人问题":" · 等同人提问"),"",sender);
                            continue;
                        }
                        if(row.role=="非文本"){flow.Barrier();Entry(j,row,"待核对","非文字消息，请人工查看");}continue;
                    }
                    count++;
                    if(row.role=="本人"){
                        var knownEcho=flow.Own51(row);
                        Entry(j,row,"忽略",knownEcho?LocalData.S_RoomWorker_Watch_2:"本人发言，不进入模型");continue;
                    }
                    string person=row.Binding(room);
                    if(person==""){flow.Barrier();Entry(j,row,"待核对","昵称或头像看不清，无法区分发言人");continue;}
                    row.isolated=row.isolated||Isolated(person)||identity.conflict.Contains(person);
                    if(vision&&(row.isolated||Held(person)||!Rhythm.SafeContext(row)))flow.media.Drop(person);
                    if(Held(person)){flow.Barrier();Entry(j,row,"人工中","该玩家已由人工接管","",person);continue;}
                    if(Rhythm.Solved(row.text)||Brain.Manual(row.text))owed53.Close(person);
                    if(Brain.Manual(row.text)){
                        flow.Barrier();if(!row.isolated)Hold(person);
                        Entry(j,row,"转人工","涉及账号、隐私或订单，留在本机","",person);continue;
                    }
                    if(reaction53&&run!=null&&run.Ready54(j,DateTime.UtcNow)&&!row.isolated&&memory.React53(room,row,DateTime.UtcNow))
                        Entry(j,row,"相处复盘","同人紧接本人回显的反应，仅调整交流提示","",person);
                    if(courtesy.Stop(row,person,DateTime.UtcNow)){
                        owed53.Close(person);
                        foreach(var waiting in flow.Queued52(person))Entry(j,waiting,"旁听","不打扰，已撤下排队问题","",person);
                        if(target!=null&&target.person==person)Entry(j,target.row,"旁听","不打扰，停止当前处理","",person);
                        flow.Withdraw41(person);
                        if(target!=null&&target.person==person)target.closed=true;
                        Entry(j,row,"旁听","不打扰，撤下这位玩家待回的内容","",person);continue;
                    }
                    if(courtesy.Quiet(person,DateTime.UtcNow)&&!Courtesy41.Called(row.text)){
                        flow.Barrier();Entry(j,row,"旁听","对方刚表示不想被打扰，等他明确叫我","",person);continue;
                    }
                    flow.Add(row,row.arrived);
                }
                beat=DateTime.MinValue;
            }

            if(ct.IsCancellationRequested)return;
            if(pending54!=null)continue; // keep consuming the ledger without starting a new answer
            if(flow.AwaitEcho51){
                if(DateTime.UtcNow<echoDue51)continue;
                flow.Barrier();Entry(j,null,"待核对","发送后采集未衔接，暂停沿用原位置");
            }
            if(reasoning!=null){
                if(!reasoning.IsCompleted)continue;
                Plan plan;
                try{plan=reasoning.GetAwaiter().GetResult();}
                catch(Exception){
                    if(ct.IsCancellationRequested)return;
                    Entry(j,target.row,"待核对","本题处理异常，保留其他玩家队列","",target.person);
                    brain.Forget(target.person);reasoning=null;target.closed=true;target=null;continue;
                }
                var instant=DateTime.UtcNow;
                if(instant<settle51||ledger.Pending!=0&&instant-target.first<TimeSpan.FromSeconds(20))continue;
                if(book.mind50&&!target.closed&&plan.kind!="转人工"&&!Held(target.person)&&!Isolated(target.person)&&
                   !identity.conflict.Contains(target.person)&&flow.Fold51(target)){
                    Entry(j,target.row,"接续","同一玩家补了一句，合起来重新理解","",target.person);
                    reasoning=null;target=null;beat=DateTime.MinValue;continue;
                }
                if(target.retry42.Pending&&revision!=flow.Revision&&!target.closed&&run!=null&&run.Ready54(j,instant)&&flow.Retain51(target,instant)){
                    Entry(j,target.row,"排队中","尚未写入，保留原问题和最新讨论","",target.person);
                    reasoning=null;target=null;beat=DateTime.MinValue;continue;
                }
                if(target.retry42.Cancelled(target.closed||ct.IsCancellationRequested||run==null||run!=live35||!run.Ready54(j,instant)||
                    feed.paused||ledger.Pending!=0||Held(target.person)||Isolated(target.person)||identity.conflict.Contains(target.person),
                    revision,flow.Revision,target.MediaVersion!=visualRevision)){
                    Entry(j,target.row,"旁听","等待空闲时状态或消息变化，已放弃旧答复","",target.person);
                    reasoning=null;target.closed=true;target=null;beat=DateTime.MinValue;continue;
                }
                if(target.retry42.Pending&&instant<target.retry42.due)continue;
                if(!target.closed&&!interrupted&&revision==flow.Revision&&!courtesy.Interrupted(target,plan)&&courtesy.Waiting(target,plan,instant))continue;
                reasoning=null;
                if(target.closed){brain.Forget(target.person);  target=null;beat=DateTime.MinValue;continue;}
                if(!book.mind50&&plan.timing41=="retreat"&&plan.kind=="旁听"&&!target.row.isolated&&target.row.listed){
                    if(revision==flow.Revision&&!Isolated(target.person)&&!identity.conflict.Contains(target.person))courtesy.Back(target.person,instant,false);
                    brain.Forget(target.person);
                }
                string hold=courtesy.Hold(target,plan,flow.Busy41(target),instant);
                if(hold==""&&courtesy.Voluntary(target,plan)&&(revision!=flow.Revision||ledger.Pending!=0||courtesy.Interrupted(target,plan)))
                    hold="等候时群友已接话，撤下拟答";
                if(hold!=""){
                    Entry(j,target.row,"旁听",hold,"",target.person,plan.audit);
                    target.closed=true;target=null;beat=DateTime.MinValue;continue;
                }
                bool newScene=target.MediaVersion!=visualRevision;
                bool newer=newScene||flow.ChangedSince(target,revision)||
                    book.mind50&&revision!=flow.Revision&&target.bundle==null;
                if(newer&&Timeline.Closed(flow.Context(target,DateTime.UtcNow,x=>identity.conflict.Contains(x)||Isolated(x)||Held(x)))){
                    brain.Forget(target.person);
                    Entry(j,target.row,"旁听","等待期间本人已表示解决，丢弃旧拟答","",target.person);
                    target.closed=true;target=null;beat=DateTime.MinValue;continue;
                }
                bool passive54=newer&&!newScene&&book.mind50&&flow.KeepPassive54(target,plan,revision);
                if(newer&&!passive54&&(newScene||plan.kind=="可答"||book.mind50&&plan.kind=="旁听")){
                    if(flow.Retain51(target,instant)){
                        Entry(j,target.row,"排队中","后面有新发言，保留原问题","",target.person);
                        target=null;beat=DateTime.MinValue;continue;
                    }
                    if(target.bundle!=null&&target.attempts==1&&(instant-target.first).TotalSeconds<45){beat=DateTime.MinValue;continue;}
                    if(run!=null&&plan.kind=="可答"&&run.Ready54(j,instant)&&!ct.IsCancellationRequested&&
                       memory.Enabled&&memory.Learning&&!Held(target.person)&&!Isolated(target.person)&&!identity.conflict.Contains(target.person))
                        owed53.Interrupted541(room,flow,target,instant);
                    Entry(j,target.row,"待核对","对话持续变化，保留未答问题","",target.person);
                    target.closed=true;target=null;beat=DateTime.MinValue;continue;
                }
                flow.RememberAnswer51(target,plan,revision,context);
                string p=target.person;
                string extra=(target.bundle==null?"":"已读 "+target.bundle.ReadCount+"/"+target.bundle.jobs.Count+" 份同人素材 #"+String.Join("/#",target.bundle.receipts)+" · ")+(target.count>1?"合并 "+target.count+" 条 · ":"")+(context.Length>0?"群聊 "+context.Length+" 条 · ":"");
                if(plan.kind=="转人工"){if(!target.row.isolated)Hold(p);brain.Forget(p);}
                if(!target.row.isolated&&(identity.conflict.Contains(p)||Isolated(p))||Held(p)&&plan.kind!="转人工"){
                    plan=new Plan("待核对","身份或接管状态变化，忽略旧答复");brain.Forget(p);
                }
                bool stale=newer||(DateTime.UtcNow-target.first).TotalSeconds>(target.bundle==null?55:65);
                if(!stale&&!ct.IsCancellationRequested&&!identity.conflict.Contains(p)&&!Isolated(p)&&!target.row.isolated){
                    if(plan.kind!="可答"||run==null){
                        memory.Observe(room,p,target.row.text,plan,book,DateTime.UtcNow,mode==3);
                        brain.Accept(plan,DateTime.UtcNow);
                    }
                }
                if(target.row.isolated)extra+="身份有歧义，单句无记忆 · ";
                if(plan.trace!=""&&!target.retry42.Pending)plan.reason+=" · "+plan.trace;
                if(stale&&plan.kind=="可答"){
                    Entry(j,target.row,"待核对",extra+"上下文已变化或等待过久，过时拟答已隐藏","",p);
                }else if(plan.kind=="可答"){
                    string draft=plan.answer+Coach.Sources(plan,book);
                    string kind=plan.reviewOnly&&(!plan.exploratory||plan.unresolved)?"参考预览":"答复预览";
                    if(run!=null&&!run.Ready54(j,DateTime.UtcNow)){kind="仅预览";extra="实回已暂停，未提交 · "+(run.LocalReason(j)!=""?run.LocalReason(j):run.halted!=""?run.halted:"已到达本次限额")+" · "+extra;}
                    else if(run!=null){
                        var frame=ledger.Latest;
                        target.checked51=plan.native51?flow.Tail51(target,revision,context):null;
                        var result=run.Try(j,rooms[j],Row.Hash(room),target,plan,
                            ()=>ct.IsCancellationRequested||inbox.failed||run!=live35||feed.paused||ledger.Pending!=0||
                                Held(p)||Isolated(p)||identity.conflict.Contains(p)||target.MediaVersion!=visualRevision||
                                target.checked51!=null&&target.checked51.Any(z=>Held(z.Binding(room))||Isolated(z.Binding(room))||identity.conflict.Contains(z.Binding(room)))||
                                !book.baseline||mode!=3,
                            ()=>new Native35(j,group,frame,target));
                        if(result.deferred){
                            if(result.status=="等待间隔"||result.status=="等待通道"){
                                settle51=DateTime.UtcNow.AddMilliseconds(240);
                            }else if(result.status=="重看新消息"){
                                settle51=DateTime.UtcNow.AddMilliseconds(650);
                                Entry(j,target.row,result.status,result.detail,"",p);
                            }else if(target.retry42.count==1)Entry(j,target.row,result.status,result.detail,"",p);
                            reasoning=Task.FromResult(plan);continue;
                        }
                        if(target.retry42.Pending)extra+="写入前等待 "+target.retry42.count+" 次 · ";
                        kind=result.status;
                        extra=result.detail+" · "+extra;
                        if(result.pending54!=null){
                            pending54=new Pending54{turn=target,plan=plan,pause=result.pending54,gaps=ledger.gaps};
                            feed.RequestPixels();beat=DateTime.MinValue;
                        }
                        if(result.sent)extra=commit54(target,plan,result,extra);
                    }
                    Entry(j,target.row,kind,extra+plan.reason+(plan.id<0?"":" / "+book.Title(plan.id)),draft,p,plan.audit);
                }else{
                    if(run!=null&&run.Ready54(j,DateTime.UtcNow)&&target.bundle==null&&memory.Enabled&&memory.Learning&&
                       !Held(p)&&!Isolated(p)&&!identity.conflict.Contains(p)&&(!flow.Brief541||flow.MayRecall541(target)))
                        owed53.Note(room,target.row,plan.kind,plan.reason,DateTime.UtcNow,target.first);
                    Entry(j,target.row,plan.kind,extra+plan.reason,plan.answer,p,plan.audit);
                }
                target.closed=true;target=null;beat=DateTime.MinValue;
            }
            if(target==null){
                target=flow.Next(DateTime.UtcNow);
                if(target!=null)target.queue51=true;
            }
            if(target==null){
                if(run!=null&&run.Ready54(j,now)&&now>=nextStudy53&&flow.Pending==0&&ledger.Pending==0&&batch.Count==0){
                    nextStudy53=now.AddSeconds(45);
                    try{if(memory.Study53(room,book,now))Entry(j,null,"自主查阅","已核对一项待查问题，结果见成长与复盘。未调用模型");}
                    catch(Exception){Entry(j,null,"待核对","本轮本地查阅异常，未更改设定");}
                }
                continue;
            }
            if(target.closed||courtesy.Quiet(target.person,DateTime.UtcNow)&&!Courtesy41.Called(target.row.text)){
                Entry(j,target.row,"旁听","不打扰，已撤下待回内容","",target.person);
                target.closed=true;target=null;continue;
            }
            if(target.attempts!=0&&(DateTime.UtcNow-flow.Latest).TotalMilliseconds<1100&&(DateTime.UtcNow-target.first).TotalSeconds<18)continue;
            if(target.bundle!=null&&!Bundles33.Settled(target,DateTime.UtcNow))continue;
            string owner=target.person;
            if(Held(owner)||!target.row.isolated&&(identity.conflict.Contains(owner)||Isolated(owner))||(DateTime.UtcNow-target.first).TotalSeconds>(target.bundle==null?52:50)){
                Entry(j,target.row,"待核对","接管、身份变化或等待超时，不追答","",owner);target.closed=true;target=null;continue;
            }
            context=flow.Context(target,DateTime.UtcNow,x=>identity.conflict.Contains(x)||Isolated(x)||Held(x));
            if(Timeline.Closed(context)){
                brain.Forget(owner);
                memory.Observe(room,owner,"解决了",new Plan("旁听","玩家已表示解决"),book,DateTime.UtcNow,false);
                Entry(j,target.row,"旁听","玩家已表示解决，不重复回复","",owner);target.closed=true;target=null;continue;
            }
            var input=Rhythm.Copy(target.row,target.row.text);var snapshot=context;
            input.request51=target.image51!="";
            if(!input.isolated&&target.bundle==null&&run!=null&&run.Ready54(j,DateTime.UtcNow)&&memory.Enabled&&memory.Learning)
                input.owed53=owed53.For(room,input,DateTime.UtcNow);
            input.floor41=courtesy.Snapshot(owner,DateTime.UtcNow,flow.Busy41(target));
            visualRevision=target.MediaVersion;
            if(target.bundle!=null){
                input.visual=target.bundle.ForQuestion(input.text);
                if(input.visual==""){
                    Entry(j,target.row,"待核对","没有可确认的对应画面，不猜内容","你说的是哪张图或哪段视频呀？",owner);
                    target.closed=true;target=null;continue;
                }
            }
            target.attempts++;revision=flow.Revision;
            if(target.attempts==1)Entry(j,target.row,"待答","已按玩家和提问排队","",owner);
            modelRule.held.Remove(owner);
            if(modelRule.seen.Count>800)modelRule.seen.Clear();
            if(target.attempts>1)modelRule.seen.Remove(room+"/"+input.key);
            if(input.isolated){
                brain.Forget(owner);
                reasoning=Task.Run(()=>new Brain(book,mode==3?new DeepSeek(token):null,ct).Decide(new Policy(book),room,input,DateTime.UtcNow));
            }else reasoning=Task.Run(()=>{
                return brain.Decide(modelRule,room,input,DateTime.UtcNow,snapshot);
            });
            beat=DateTime.MinValue;
        }
        }finally{abandon54("监听结束时回显待核实");}
    }
}
