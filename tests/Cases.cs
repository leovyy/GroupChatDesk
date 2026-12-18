using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Text;
class Cases{
    static int count=0;
    static void Ok(bool good,string test){if(!good)throw new Exception(test);count++;}
    static Row R(string id,string text=LocalData.S_Cases_R_1,string nick=LocalData.S_Cases_R_2,string av="avatar1",string role=LocalData.S_Cases_R_3){
        return new Row{key=id,text=text,nick=nick,avatar=av,role=role,type="ChatTextItemView"};
    }
    static Frame F(string group,params string[] keys){return new Frame{group=group,rows=keys.Select(k=>R(k)).ToList(),bottom=true,scale=1.5};}
    static void Identity31(){
        var list=new Roster{expected=2};
        var a=new Roster.Card{label=LocalData.S_Cases_Identity31_1,box=new Rectangle(1,1,48,48)};
        var b=new Roster.Card{label=LocalData.S_Cases_Identity31_2,box=new Rectangle(50,1,48,48)};
        list.cards.Add(a);list.cards.Add(b);
        var one=R("first",nick:a.label);var two=R("second",nick:b.label);
        list.Match(one,c=>5);list.Match(two,c=>5);
        var pol=new Policy(null);pol.Register("g",one);pol.Register("g",two);
        Ok(one.listed&&two.listed&&pol.conflict.Count==0&&one.Binding("g")!=two.Binding("g"),LocalData.S_Cases_Identity31_3);
        b.label=a.label;
        var third=R("third",nick:a.label,av:"av3");var fourth=R("fourth",nick:a.label,av:"av4");
        list.Match(third,c=>c==a?4:58);list.Match(fourth,c=>c==b?4:58);
        Ok(third.listed&&fourth.listed&&third.Binding("g")!=fourth.Binding("g"),LocalData.S_Cases_Identity31_4);
        var eq=R("eq",nick:a.label);list.Match(eq,c=>4);
        Ok(eq.isolated&&!eq.listed,LocalData.S_Cases_Identity31_5);
        var fuzzy=R("fuzzy",nick:a.label);list.Match(fuzzy,c=>c==a?8:11);
        Ok(fuzzy.isolated,"competing avatar");

        var im=new Picture{w=180,h=80,data=new byte[4*180*80]};
        Action<int,int,bool> paint=(left,top,flip)=>{
            for(int y=0;y<36;y++)for(int x=0;x<36;x++){
                int off=4*((top+y)*180+left+x);
                int g=(x*7+y*13+(x*y)%23)%256;
                for(int z=0;z<3;z++)im.data[off+z]=(byte)(flip?255-g:g);
            }
        };
        paint(7,7,false);paint(56,7,true);paint(120,7,false);
        var visual=R("v1",nick:a.label);visual.icon=new Rectangle(120,7,36,36);
        list.Match(visual,im,new Rectangle(0,0,180,80),1.0);
        Ok(visual.listed&&!visual.isolated,LocalData.S_Cases_Identity31_6);
        paint(56,7,false);
        var twins=R("v2",nick:a.label);twins.icon=visual.icon;
        list.Match(twins,im,new Rectangle(0,0,180,80),1.0);
        Ok(!twins.listed&&twins.isolated,LocalData.S_Cases_Identity31_7);
        b.box=Rectangle.Empty;
        var hidden=R("hidden",nick:a.label);list.Match(hidden,c=>c==a?6:42);
        Ok(hidden.isolated,"unseen duplicate");
        list.expected=3;
        var incomplete=R("incomplete",nick:a.label);list.Match(incomplete,c=>8);
        Ok(incomplete.isolated,"partial roster");
        var flow=new Timeline("g");var now=DateTime.UtcNow;
        flow.Add(one,now);flow.Add(eq,now.AddSeconds(1));flow.Add(fuzzy,now.AddSeconds(2));
        Ok(flow.Pending==3,LocalData.S_Cases_Identity31_8);
        var t=flow.Next(now.AddSeconds(12));Ok(!flow.Context(t,now,x=>false).Any(),LocalData.S_Cases_Identity31_9);
        t=flow.Next(now.AddSeconds(12));Ok(!flow.Context(t,now,x=>false).Any(),LocalData.S_Cases_Identity31_10);
    }
    static void AvatarTest(){
        var f=F("a");var im=new Picture{w=901,h=115,data=new byte[901*115*4]};
        Func<int,int,int,int> pixel=(x,y,v)=>{int p=(901*y+x)*4;im.data[p]=im.data[p+1]=im.data[p+2]=(byte)v;return 0;};
        var box=new Rectangle(2,0,897,115);
        Row self=R("test");self.role=LocalData.S_Cases_AvatarTest_1;
        f.Measure(self,im,box,null);Ok(self.role==LocalData.S_Cases_AvatarTest_1,"no visible avatar");
        for(int x=812;x<866;x++)for(int y=13;y<67;y++)pixel(x,y,200);
        f.Measure(self,im,box,null);Ok(self.role==LocalData.S_Cases_AvatarTest_2,"own avatar on right");
        for(int x=32;x<86;x++)for(int y=13;y<67;y++)pixel(x,y,230);
        self.role=LocalData.S_Cases_AvatarTest_1;f.Measure(self,im,box,null);Ok(self.role==LocalData.S_Cases_AvatarTest_1,"ambiguous direction");
    }
    static int Main(string[] args){
        try{
            var book=new Book(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,LocalData.S_Cases_Main_1));
            if(args.Length==2&&args[0]=="--seed"){MemoryBank.Seed(args[1]);return 0;}
            Cases35.Run();Cases34.Run();Cases33.Run();OpenCases.Run(book);GrowthCases.Run(book);ResilienceCases.Run(book);ArchiveCases.Check(book);ConversationCases.Run(book);
            Ok(book.questions.Count==96&&book.sections.Distinct().Count()==10,"book totals");
            for(int j=0;j<book.questions.Count;j++)Ok(book.Find(book.questions[j])==j&&!string.IsNullOrWhiteSpace(book.answers[j]),"question "+j);
            Console.WriteLine(LocalData.S_Cases_Main_2+book.index.Count+" lookup keys");
            var p=new Policy(book);var now=DateTime.UtcNow;var r=R("1");
            var a=p.Decide("a",r,now);
            Ok(a.answer==Book.Trial&&a.kind==LocalData.S_Cases_Main_3,"no mention");
            Ok(p.Decide("a",r,now).kind==LocalData.S_Cases_Main_4,"duplicate id");
            Ok(p.Decide("b",r,now).kind==LocalData.S_Cases_Main_3,"different group");
            Ok(p.Decide("a",R("2",LocalData.S_Cases_Main_5),now).kind==LocalData.S_Cases_Main_3,"mention");
            Ok(p.Decide("a",R("3",LocalData.S_Cases_Main_6),now).kind==LocalData.S_Cases_Main_4,"other at");
            Ok(p.Decide("a",R("4",LocalData.S_Cases_Main_7),now).kind==LocalData.S_Cases_Main_8,"greeting");
            Ok(p.Decide("a",R("5",LocalData.S_Cases_Main_9),now).kind==LocalData.S_Cases_Main_8,"social");
            Ok(p.Decide("a",R("6",LocalData.S_Cases_Main_10),now).kind==LocalData.S_Cases_Main_11,"idle");
            Ok(p.Decide("a",R("7",LocalData.S_Cases_Main_12),now).kind==LocalData.S_Cases_Main_13,"missing");
            Ok(p.Decide("a",R("8",LocalData.S_Cases_Main_14,"", "",LocalData.S_Cases_AvatarTest_1),now).kind==LocalData.S_Cases_Main_15,"unknown");
            Ok(p.Decide("a",R("9",role:LocalData.S_Cases_AvatarTest_2),now).kind==LocalData.S_Cases_Main_4,"echo");
            Ok(p.Decide("a",R("10",role:LocalData.S_Cases_Main_16),now).kind==LocalData.S_Cases_Main_4,"system");
            Ok(p.Decide("a",R("11",role:LocalData.S_Cases_Main_17),now).kind==LocalData.S_Cases_Main_4,"file");
            Ok(p.Decide("a",R("12",LocalData.S_Cases_Main_18),now).kind==LocalData.S_Cases_Main_3,"FAQ");
            Ok(p.Decide("a",R("13",LocalData.S_Cases_Main_19),now).kind==LocalData.S_Cases_Main_3,"split");
            Ok(p.Decide("a",R("14",LocalData.S_Cases_Main_20),now).kind==LocalData.S_Cases_Main_15,"restricted");
            Ok(p.Decide("a",R("15",LocalData.S_Cases_Main_21),now).kind==LocalData.S_Cases_Main_22,"transfer");
            Ok(p.Decide("a",R("16"),now).kind==LocalData.S_Cases_Main_23,"hold");
            Ok(p.Decide("a",R("17",av:"avatar2"),now).kind==LocalData.S_Cases_Main_3,"same nick");
            Ok(p.Decide("b",R("16"),now).kind==LocalData.S_Cases_Main_3,"isolation");
            p.held.Clear();Ok(p.Decide("a",R("18"),now).kind==LocalData.S_Cases_Main_3,"resume");
            p.cooldown[a.stamp]=now;
            Ok(p.Decide("a",R("19"),now.AddSeconds(30)).kind==LocalData.S_Cases_Main_4,"cooldown");
            Ok(p.Decide("a",R("20"),now.AddSeconds(91)).kind==LocalData.S_Cases_Main_3,"after cool");
            Ok(p.Decide("a",R("21",nick:LocalData.S_Cases_Main_24),now).kind==LocalData.S_Cases_Main_15,"conflict");
            Ok(p.Decide("a",R("22"),now).kind==LocalData.S_Cases_Main_15,"conflict old");
            Ok(Frame.Offset(F("x","a","b"),F("x","a","b","c","d"))==2,"burst");
            Ok(Frame.Offset(F("x","a","b","c"),F("x","b","c","d"))==2,"shift");
            Ok(Frame.Offset(F("x"),F("x","a"))==0,"first");
            Ok(Frame.Offset(F("x","a"),F("x","b"))<0,"gap");
            Ok(Frame.Offset(F("x","a"),F("y","a"))<0,"identity changed");
            Ok(Frame.Offset(F("x","a","b"),F("x","b"))<0,"removal");
            var f=F("x","a","b");f.bottom=false;Ok(Frame.Offset(f,F("x","a","b","c"))<0,"not bottom");
            var before=F("x","aa","bb");var outbox=F("x","aa","bb","cc");
            outbox.rows.Last().role=LocalData.S_Cases_AvatarTest_2;
            Ok(Frame.ResumeAt(before,outbox)==outbox,"own echo only");
            outbox.rows.Add(R("dd"));Ok(Frame.ResumeAt(before,outbox)==before,LocalData.S_Cases_Main_25);
            Ok(Frame.Offset(Frame.ResumeAt(before,outbox),outbox)==2,"replay unseen tail");
            Ok(R("t").Binding("a")!=R("t").Binding("b"),"per room player ids");
            Ok(R("t").Binding("a")!=R("t",av:"second").Binding("a"),"distinct avatars");
            Ok(R("t",nick:"").Binding("a")=="","no nick");
            Ok(R("t",av:"").Binding("a")=="","no avatar");
            Ok(R("a").Binding("a")==R("b").Binding("a"),LocalData.S_Cases_Main_26);
            Ok(book.Find(LocalData.S_Cases_Main_27)<0,"mixed question");
            var custom=new Policy(book);
            var drop=custom.Decide("a",R("item",LocalData.S_Cases_Main_28),now);
            Ok(drop.kind==LocalData.S_Cases_Main_3&&drop.answer.Contains(LocalData.S_Cases_Main_29)&&drop.answer.Contains(LocalData.S_Cases_Main_30),"materials grounded");
            Ok(book.Find(LocalData.S_Cases_Main_31)!=drop.id&&book.Find(LocalData.S_Cases_Main_32)!=drop.id,LocalData.S_Cases_Main_33);
            Ok(book.Find(LocalData.S_Cases_Main_34)!=-1,"short alias");
            AvatarTest();
            Identity31();
            new DialogueCases().Test(book);new TimingCases().Test(book);new MemoryCases().Verify(book);
            Console.WriteLine("Passed "+count+LocalData.S_Cases_Main_35);return 0;
        }catch(Exception e){Console.WriteLine("Failure "+count+" "+e.Message);return 1;}
    }
}
