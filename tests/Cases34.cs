using System;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

class Cases34 {
    static DateTime start=DateTime.UtcNow;
    static int checks;
    static void Check(bool value,string reason){if(!value)throw new Exception("3.4 "+reason);System.Threading.Interlocked.Increment(ref checks);}
    public static Row R(int n,string player,string text){
        string id="sim-"+n;
        return new Row{listed=true,key=id,handle=id,nick=player,avatar="av"+player,role=LocalData.S_Cases34_R_1,
            type=text=="I"?"Image":text=="V"?"Video":"ChatTextItemView",text=text=="I"?LocalData.S_Cases34_R_2:text=="V"?LocalData.S_Cases34_R_3:text};
    }
    static Frame F(string g,IEnumerable<Row> list){return new Frame{group=g,scale=1,bottom=true,rows=list.ToList()};}
    class Rig {
        public string room;
        public Ledger34 ledger;
        public List<Row> seen=new List<Row>(),fail=new List<Row>();
        public Rig(string g){room=g;ledger=new Ledger34(F(g,new[]{R(-1,"X",LocalData.S_Cases34_Rig_1)}),start);}
        public void Step(IEnumerable<Row> rows,int ms,bool pixels=true,bool resume=false){
            var v=new View34{frame=F(room,rows),at=start.AddMilliseconds(ms),picture=pixels?new Picture():null,resumed=resume};
            ledger.Step(v,x=>{},seen.Add,(x,why)=>fail.Add(x),x=>{});
            Check(ledger.seen==ledger.Pending+ledger.delivered+ledger.missing,"lost state");
        }
    }
    static void Load(int group){
        const int total=3000;
        var rig=new Rig("room"+group);
        var list=new List<Row>{R(-1,"X",LocalData.S_Cases34_Rig_1)};
        var rand=new Random(517+group);

        int at=0;
        for(int n=0;n<total;){
            int burst=Math.Min(total-n,rand.Next(1,5));
            while(burst-->0){
                string p="p"+(n%12);
                var row=R(n,p,n%7==0?"I":n%11==0?"V":n%3==0?LocalData.S_Cases34_Load_1:LocalData.S_Cases34_Load_2+n);
                list.Add(row);n++;
            }
            if(list.Count>7)list.RemoveRange(0,list.Count-7);
            at+=50;
            if(rand.Next(4)==0)rig.Step(list,at-10,false);
            rig.Step(list,at);
            if(rand.Next(4)==0)rig.Step(list,at+8);
        }
        Check(rig.seen.Count==total&&rig.fail.Count==0&&rig.ledger.Pending==0,"load totals");
        Check(rig.seen.Select((x,i)=>x.key=="sim-"+i&&x.nick=="p"+(i%12)).All(x=>x),"order and identity");
        Console.WriteLine("burst room "+group+": "+rig.seen.Count+"/"+total+" once in order, "+rig.seen.Count(x=>x.Media)+LocalData.S_Cases34_Load_3);
    }
    static void Replay(int g){
        var source=new List<string>{"I",LocalData.S_Cases34_Replay_1,"V",LocalData.S_Cases34_Replay_2,LocalData.S_Cases34_Replay_3,"I",LocalData.S_Cases34_Replay_4,LocalData.S_Cases34_Replay_5,LocalData.S_Cases34_Replay_6,LocalData.S_Cases34_Replay_7,LocalData.S_Cases34_Replay_8,LocalData.S_Cases34_Replay_9,LocalData.S_Cases34_Replay_10,LocalData.S_Cases34_Replay_11,LocalData.S_Cases34_Replay_12};
        if(g==2){source[0]=source[1];source[1]="I";source[4]="I";source[5]=LocalData.S_Cases34_Replay_3;source.Add(LocalData.S_Cases34_Replay_13);}
        source.AddRange(new[]{LocalData.S_Cases34_Replay_14,LocalData.S_Cases34_Replay_15,LocalData.S_Cases34_Replay_16});
        string room="sim"+g;
        var rig=new Rig(room);var flow=new Timeline(room,true);
        var all=new List<Row>{R(-1,"X",LocalData.S_Cases34_Rig_1)};
        for(int i=0;i<source.Count;i++){
            all.Add(R(i,i<15?"A":"B",source[i]));
            if(i==2||i==6||i==9||i==14||i==source.Count-1)rig.Step(all.TakeLastCompat(4),100*i,false);
            rig.Step(all.TakeLastCompat(4),100*i+10);
        }
        Check(rig.seen.Count==source.Count,"sample "+g);
        foreach(var x in rig.seen){
            if(x.Media)flow.media.Image(x.Binding(room),x.handle,Task.FromResult(x.Video?LocalData.S_Cases34_Replay_17:x.key=="sim-0"||x.key=="sim-1"?LocalData.S_Cases34_Replay_18:LocalData.S_Cases34_Replay_19),x.arrived);
            else flow.Add(x,x.arrived);
        }
        bool found=false;
        WindowTurn t;while((t=flow.Next(start.AddSeconds(18)))!=null){
            if(t.row.text.Contains(LocalData.S_Cases34_Replay_9)){
                var visual=t.bundle==null?"":t.bundle.ForQuestion(t.row.text);
                Check(visual.Contains(LocalData.S_Cases34_Replay_20)&&!visual.Contains(LocalData.S_Cases34_Replay_21),"coupon and question "+g+" "+t.row.text);found=true;
            }
            if(t.row.nick=="B")Check(t.bundle==null,"B got A");
            t.closed=true;
        }
        Check(found,"sample target");
        Console.WriteLine("sample "+g+": "+rig.seen.Count+"/"+source.Count+LocalData.S_Cases34_Replay_22);
    }
    public static void Run(){
        var sw=Stopwatch.StartNew();
        Parallel.Invoke(()=>Load(1),()=>Load(2));
        Console.WriteLine("elapsed "+sw.ElapsedMilliseconds+LocalData.S_Cases34_Run_1);
        Replay(1);Replay(2);
        var r=new Rig("A");var a=R(0,"A",LocalData.S_Cases34_Run_2);var b=R(1,"B",LocalData.S_Cases34_Run_2);var c=R(2,"A","I");
        r.Step(new[]{a,b},100);Check(r.ledger.Pending==2&&!r.seen.Any(),"gap hold");
        r.Step(new[]{b,c},220);Check(r.seen.SequenceEqual(new[]{a,b,c}),"corroborate gap");
        r.Step(new[]{b,c},300);Check(r.seen.Count==3,"repeat");
        r.Step(new[]{R(3,"A",LocalData.S_Cases34_Rig_1)},400);Check(r.fail.Count==1,"history not replayed");
        r.Step(new[]{R(4,"B",LocalData.S_Cases34_Run_3)},500,true,true);Check(r.fail.Count==2,"resume");
        r.Step(new[]{R(5,"B",LocalData.S_Cases34_Run_4)},600);r.Step(new[]{R(5,"B",LocalData.S_Cases34_Run_4)},6100);
        Check(r.seen.Count==3&&r.fail.Count==3,"uncorroborated");
        r=new Rig("B");r.Step(new[]{R(-1,"X",LocalData.S_Cases34_Rig_1),a},50,false);r.Step(new[]{a,b},100,false);
        r.Step(new[]{b,c},150);Check(r.fail.Count==1&&r.seen.Count==2,LocalData.S_Cases34_Run_5);
        Check(Brain.Numbers(LocalData.S_Cases34_Run_6,LocalData.S_Cases34_Run_7)&&!Brain.Numbers(LocalData.S_Cases34_Run_8,LocalData.S_Cases34_Run_7)&&!Brain.Numbers("8888",LocalData.S_Cases34_Run_9),"number formatting");
        for(int j=0;j<200;j++){
            var room="case"+j;
            var flow=new Timeline(room,true);
            var x=R(1,"A",LocalData.S_Cases34_Run_10);
            var y=R(2,"B",LocalData.S_Cases34_Run_11);
            var z=R(3,"C",LocalData.S_Cases34_Run_12);
            if(j%2==0)flow.Add(x,start);
            else flow.Add(y,start);
            flow.media.Image(y.Binding(room),"V",Task.FromResult(LocalData.S_Cases34_Run_13),start.AddSeconds(1));
            flow.Add(z,start.AddSeconds(2));
            flow.media.Image(x.Binding(room),"I",Task.FromResult(LocalData.S_Cases34_Run_14),start.AddSeconds(3));
            flow.Add(j%2==0?y:x,start.AddSeconds(4));
            for(int k=0;k<3;k++){
                var t=flow.Next(start.AddSeconds(13));
                Check(t!=null,"turn not released");
                var got=t.bundle==null?"":t.bundle.ForQuestion(t.row.text);
                Check(t.row.nick=="C"?got=="":t.row.nick=="A"?got==LocalData.S_Cases34_Run_14:got==LocalData.S_Cases34_Run_13,"crossed speakers");
                t.closed=true;
            }
        }
        var again=new Timeline("sim",true);
        var first=R(10,"A",LocalData.S_Cases34_Run_15);
        again.Add(first,start);
        again.media.Image(first.Binding("sim"),"shot",Task.FromResult(LocalData.S_Cases34_Run_16),start.AddSeconds(1));
        var initial=again.Next(start.AddSeconds(9));initial.closed=true;
        again.Add(R(11,"A",LocalData.S_Cases34_Run_17),start.AddSeconds(13));
        var repeat=again.Next(start.AddSeconds(22));
        Check(repeat.bundle!=null&&repeat.bundle.ForQuestion(repeat.row.text).Contains(LocalData.S_Cases34_Run_18),LocalData.S_Cases34_Run_19);
        again.Add(R(12,"A",LocalData.S_Cases34_Run_20),start.AddSeconds(23));again.media.Drop(first.Binding("sim"));
        again.Add(R(13,"A",LocalData.S_Cases34_Run_17),start.AddSeconds(25));
        Check(again.Next(start.AddSeconds(39)).bundle==null,"cleared media");
        var media=new Bundle33();
        media.Put("unread",Task.FromResult(""),start,"01",LocalData.S_Cases34_R_2);
        media.Put("two",Task.FromResult(LocalData.S_Cases34_Run_21),start,"02",LocalData.S_Cases34_R_2);
        media.Put("clip",Task.FromResult(LocalData.S_Cases34_Replay_21),start,"03",LocalData.S_Cases34_Run_22);
        Check(media.ForQuestion(LocalData.S_Cases34_Run_23)==""&&media.ForQuestion(LocalData.S_Cases34_Run_24)==LocalData.S_Cases34_Run_21&&
            media.ForQuestion(LocalData.S_Cases34_Run_25)==LocalData.S_Cases34_Replay_21&&media.ForQuestion(LocalData.S_Cases34_Load_1)=="",LocalData.S_Cases34_Run_26);
        var split=new Rig("A");var mixed=new[]{R(8,"Y","I"),R(9,"Y",LocalData.S_Cases34_Run_15)};
        split.Step(mixed,55);Check(split.seen.Count==0,"pair tentative");
        split.Step(mixed,1050,false);Check(split.seen.Count==2,"pair stabilized");
        var blind=new Rig("A");var series=new List<Row>{R(-1,"X",LocalData.S_Cases34_Rig_1)};
        for(int i=0;i<500;i++){
            series.Add(R(i,"P"+(i%3),LocalData.S_Cases34_Run_27+i));
            if(i%10==9)blind.Step(series.TakeLastCompat(4),i*10);
        }
        blind.Step(series.TakeLastCompat(4),11000);
        Check(blind.ledger.gaps==50&&blind.seen.Count==0&&blind.fail.Count==200,LocalData.S_Cases34_Run_28);
        Console.WriteLine(LocalData.S_Cases34_Run_29);
        var mana=Brain.SceneFallback(LocalData.S_Cases34_Run_30,LocalData.S_Cases34_Run_31);
        Check(mana!=null&&mana.answer.Contains("25%"),"mana readout");
        Check(Brain.SceneFallback(LocalData.S_Cases34_Run_32,LocalData.S_Cases34_Run_33)==null,"conflicting mana");
        Check(Brain.SceneFallback(LocalData.S_Cases34_Run_32,LocalData.S_Cases34_Run_34)==null,"wrong stat");
        Check(!Bundles33.CanBind(R(4,"L",LocalData.S_Cases34_Run_35)),LocalData.S_Cases34_Run_36);
        Console.WriteLine("3.4: "+checks+" assertions passed");
    }
}
