using System;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;
using NativeUI;

class Row{
    public string key="",type="",text="",role="不确定",nick="",avatar="",trace="";
    public Rectangle area;
    public string[] bubbles;
    public bool isolated,listed,request51;
    public DateTime arrived;
    public string receipt="";
    public Rectangle icon;
    public string floor41="",owed53="";
    public string match="";
    public string visual="";
    public SceneImage picture;
    public string localClip="",handle="";
    public int ClipSeconds {
        get{
            var m=Regex.Match(text,@"(\d{1,3}):([0-5]\d)\s*$");
            return m.Success?int.Parse(m.Groups[1].Value)*60+int.Parse(m.Groups[2].Value):0;
        }
    }
    public bool ClipAllowed{get{return Video&&!text.Contains("下载")&&ClipSeconds>0&&ClipSeconds<=60;}}
    public System.Threading.Tasks.Task<string> visionRead;
    public bool Video {get{return !Plain&&Regex.IsMatch(text,@"^视频\s*(?:下载\s*)?\d+:\d\d")&&role!="系统";}}
    public bool Media {get{return Video||(!Plain&&text.Trim()=="图片"&&role!="系统");}}
    public bool Plain {get{return type=="ChatTextItemView";}}
    public string Binding(string group){return role=="玩家"&&nick!=""&&avatar!=""?Hash(group+"\0"+nick+"\0"+avatar):"";}
    public static string Hash(string x){using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(Encoding.UTF8.GetBytes(x))).Replace("-","").Substring(0,20);}
}
class ChangingFrame:Exception{public ChangingFrame():base("采集期间列表变化"){} }
class Frame{
    public List<Row> rows=new List<Row>();public Rectangle list;public bool bottom;public string group; public double scale;
    public string Signature{get{return String.Join(";",rows.Select(r=>r.key));}}
    public string Place{get{return list.ToString()+String.Join(";",rows.Select(r=>r.area.ToString()));}}
    public static Frame Take(Group t){
        var f=new Frame{group=t.id,list=Picture.Box(t.list.CurrentBoundingRectangle),scale=Picture.GetDpiForWindow(t.h)/96.0};
        if(f.scale<0.85||f.scale>3||f.list.Width<260*f.scale)throw new Exception("群窗口过窄或缩放异常");
        for(int i=0;i<t.items.Count;i++){
            var e=t.items[i];var r=new Row{area=Picture.Box(e.CurrentBoundingRectangle),text=t.rows[i],type=(e.CurrentClassName??"").Replace("mmui::","")};
            r.handle=Row.Hash(String.Join(".",e.GetRuntimeId())+"|"+r.type);
            r.key=Row.Hash(r.handle+"|"+r.text);
            if(!r.Plain)r.role=r.type=="ChatItemView"||r.type=="ChatSystemInfoItemView"?"系统":"非文本";
            f.rows.Add(r);
        }
        f.bottom=f.rows.Count==0||f.rows.Last().area.Bottom<=f.list.Bottom+4*f.scale;
        try{
            var sc=(IUIAutomationScrollPattern)t.list.GetCurrentPattern(10004);
            if(sc!=null&&sc.CurrentVerticallyScrollable!=0&&sc.CurrentVerticalScrollPercent>=0&&sc.CurrentVerticalScrollPercent<99.8)f.bottom=false;
        }catch(COMException){}
        return f;
    }
    public static int Offset(Frame old,Frame now){
        if(old==null||old.group!=now.group||!old.bottom||!now.bottom)return -1;
        if(old.rows.Count==0)return 0;
        int n=Math.Min(old.rows.Count,now.rows.Count);
        for(;n>0;n--){
            if(old.rows.Skip(old.rows.Count-n).Select(r=>r.key).SequenceEqual(now.rows.Take(n).Select(r=>r.key))){
                if(n<old.rows.Count&&n==now.rows.Count)return -1;
                if(n<old.rows.Count&&n<2)return -1;
                return n;
            }
        }
        return -1;
    }
    // Preserve incoming messages that arrived while an outgoing bubble was being confirmed.
    public static Frame ResumeAt(Frame before,Frame echo){
        int overlap=Offset(before,echo);
        if(overlap<0)return before;
        return echo.rows.Skip(overlap).Any(r=>r.Plain&&r.role!="本人")?before:echo;
    }
    public bool StillInPlace(Frame after,int start){
        if(!Cursor33.SameView(this,after)||list!=after.list||after.rows.Count<rows.Count)return false;
        for(int i=0;i<rows.Count;i++){
            if(after.rows[i].key!=rows[i].key||i>=start&&rows[i].area!=after.rows[i].area)return false;
        }
        return true;
    }
    // Validate pixel ownership before OCR. Nothing below the second snapshot relies on live coordinates.
    public View34 Freeze(Group t){
        var roster=Roster.Read(t);
        using(var c=new Capture(t.h)){
            Picture p=null;
            for(int j=0;j<48&&p==null;j++){Thread.Sleep(10);p=c.Read();}
            if(p==null)throw new Exception("无可用画面");
            var bounds=p.Bounds(t);
            var after=t.Snap();
            if(!StillInPlace(after,0))throw new ChangingFrame();
            return new View34{frame=this,roster=roster,bounds=bounds,picture=p};
        }
    }
    public void Inspect(Group t,int start,bool includeImages=false){
        if(!rows.Skip(start).Any(x=>x.Plain||includeImages&&x.Media))return;
        var v=Freeze(t);t.roster=v.roster;
        using(var ocr=new Capture())v.Identify(rows.Skip(start),includeImages,ocr);
    }
    int Px(double x){return (int)Math.Round(x*scale);}
    public void Measure(Row r,Picture p,Rectangle b,Capture cap){
        int size=Px(36),x1=b.Left+Px(20),x2=b.Right-Px(22)-size;
        Func<int,int> avatarTop=x=>{
            for(int y=b.Top;y<=b.Top+Px(19)&&y+size<b.Bottom;y++){
                int count=0,bg=p.Gray(b.Left+Px(5),y);
                for(int i=2;i<size-2;i++)if(Math.Abs(p.Gray(x+i,y)-bg)>22)count++;
                if(count>size*0.40)return y;
            }
            return -1;
        };
        int a=avatarTop(x1),z=avatarTop(x2);
        r.trace="L"+(a<0?-1:a-b.Top)+" R"+(z<0?-1:z-b.Top);
        if(a>=0&&z>=0||a<0&&z<0)return;
        if(z>=0){r.role="本人";return;}
        if(b.Height<Px(65))return;
        int y0=a;r.icon=new Rectangle(x1,y0,size,size);
        var raw=new StringBuilder();int min=255,max=0;
        for(int j=0;j<8;j++)for(int i=0;i<8;i++){
            int v=0;int x=x1+Px(3+4*i),y=y0+Px(3+4*j);
            for(int dx=-1;dx<=1;dx++)for(int dy=-1;dy<=1;dy++)v+=p.Gray(x+dx,y+dy);
            v/=9;min=Math.Min(min,v);max=Math.Max(max,v);raw.Append((char)(65+v/16));
        }
        if(max-min<26){r.trace+=" 头像不清";return;}
        r.avatar=Row.Hash(raw.ToString());
        var nr=new Rectangle(b.Left+Px(66),y0-Px(2),Math.Min(b.Width-Px(140),Px(180)),Px(18));
        var nick=cap.Text(p,nr);r.trace+=" y"+(nr.Y-b.Top)+"-"+(nr.Bottom-b.Top);
        if(nick.Length==0||nick.Length>32||!Regex.IsMatch(nick,@"[\p{L}\d]")||nick==r.text.Trim())return;
        r.nick=nick;r.role="玩家";
    }
}
