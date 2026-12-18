using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using NativeUI;

// A complete visible roster is a cross-check, not an account credential.
// Geometry belongs to one frame. Reuse only the normalized names, never avatar coordinates.
class Roster {
    public class Card {public string label;public Rectangle box;}
    public readonly List<Card> cards=new List<Card>();
    public int expected;
    public bool Complete {get{return expected>0&&expected==cards.Count&&cards.All(c=>c.label!="");}}
    public bool cached;
    public string Status {get{return Complete?(cached?"名单已缓存 ":"请收起侧栏 ")+cards.Count+" 人":"请展开群名单";}}
    sealed class Saved {
        public IntPtr window;
        public DateTime when;
        public string[] labels;
    }
    static readonly Dictionary<string,Saved> saved=new Dictionary<string,Saved>();
    // Extend a cached list only on a successful same-window title/count check.
    // A discontinuity, reopening the panel, or a change of member count invalidates it.
    public static Roster Snapshot(string id,IntPtr window,DateTime now,int n,Roster open,bool renew=false){
        lock(saved){
            Saved last;
            if(open!=null){
                if(open.Complete&&open.expected==n)
                    saved[id]=new Saved{window=window,when=now,labels=open.cards.Select(x=>x.label).ToArray()};
                else saved.Remove(id);
                return open;
            }
            if(!saved.TryGetValue(id,out last))return new Roster();
            if(window!=last.window||n!=last.labels.Length||now<last.when||(now-last.when).TotalMinutes>65){
                saved.Remove(id);return new Roster();
            }
            if(renew&&now-last.when<=TimeSpan.FromMinutes(2))last.when=now;
            var snapshot=new Roster{expected=n,cached=true};
            foreach(var label in last.labels)snapshot.cards.Add(new Card{label=label,box=Rectangle.Empty});
            return snapshot;
        }
    }
    public static bool PanelOpen(Group g){
        var u=g.s.ui;
        var list=g.root.FindFirst(TreeScope.TreeScope_Descendants,u.CreatePropertyCondition(30011,"chat_member_list"));
        return list!=null&&list.CurrentIsOffscreen==0;
    }
    public static string Key(string raw){
        return Regex.Replace((raw??"").Normalize(NormalizationForm.FormKC),@"\s+","").ToLowerInvariant();
    }
    public static Roster Read(Group g){
        var ro=new Roster();
        try{
            var u=g.s.ui;
            var list=g.root.FindFirst(TreeScope.TreeScope_Descendants,u.CreatePropertyCondition(30011,"chat_member_list"));
            var title=g.root.FindFirst(TreeScope.TreeScope_Descendants,u.CreatePropertyCondition(30011,"content_view.top_content_view.title_h_view.left_v_view.left_content_v_view.left_ui_.big_title_line_h_view"));
            if(title==null)return ro;
            var m=Regex.Match(Key(title.CurrentName),"^"+Regex.Escape(Key(g.name))+@"\((\d+)\)$");
            if(!m.Success||!int.TryParse(m.Groups[1].Value,out ro.expected))return ro;
            if(list==null||list.CurrentIsOffscreen!=0)return Snapshot(g.id,g.h,DateTime.UtcNow,ro.expected,null,true);
            var rows=list.FindAll(TreeScope.TreeScope_Descendants,u.CreatePropertyCondition(30003,50007));
            var clip=Picture.Box(list.CurrentBoundingRectangle);
            for(int i=0;i<rows.Length;i++){
                var el=rows.GetElement(i);var box=Picture.Box(el.CurrentBoundingRectangle);
                ro.cards.Add(new Card{label=Key(el.CurrentName),box=el.CurrentIsOffscreen==0&&clip.Contains(box)?box:Rectangle.Empty});
            }
            return Snapshot(g.id,g.h,DateTime.UtcNow,ro.expected,ro);
        }catch{return new Roster();}
    }
    public static bool Unique(double[] scores){
        var a=scores.OrderBy(x=>x).ToArray();
        return a.Length>=2&&a.All(x=>x>=0&&x<255)&&a[0]<18&&a[1]-a[0]>=12;
    }
    // For duplicated names compare the visible avatar with every candidate card.
    // Search within each card instead of assuming the layout or the exact icon scale.
    static double Distance(Picture p,Rectangle box,Rectangle from,double scale){
        if(box.Width<24*scale||box.Height<24*scale||box.Width>260*scale||box.Height>120*scale||
           !new Rectangle(0,0,p.w,p.h).Contains(box))return 255;
        var sample=new int[64];
        for(int j=0;j<8;j++)for(int i=0;i<8;i++)sample[j*8+i]=p.Gray(from.X+(i+1)*from.Width/9,from.Y+(j+1)*from.Height/9);
        double best=255;
        for(int d=24;d<=52;d+=2){
            int sz=(int)Math.Round(scale*d);
            for(int y=box.Top;y<=box.Bottom-sz;y+=2)for(int x=box.Left;x<=box.Right-sz;x+=2){
                int sum=0,lo=255,hi=0;
                for(int j=0;j<8;j++)for(int i=0;i<8;i++){
                    int v=p.Gray(x+(i+1)*sz/9,y+(j+1)*sz/9);
                    sum+=Math.Abs(v-sample[j*8+i]);lo=Math.Min(lo,v);hi=Math.Max(hi,v);
                }
                if(hi-lo>=26)best=Math.Min(best,sum/64.0);
            }
        }
        return best;
    }
    public void Match(Row r,Func<Card,double> score){
        if(r.role!="玩家")return;
        var found=cards.Where(c=>c.label==Key(r.nick)).ToList();
        if(!Complete||found.Count==0){r.isolated=true;r.match=Complete?"名单未匹配":"名单不全";return;}
        if(found.Count==1){r.listed=true;r.match="名单唯一昵称";return;}
        // If even one duplicate is offscreen we cannot rule out another visual match.
        if(found.Count<=6&&found.All(c=>!c.box.IsEmpty)&&Unique(found.Select(score).ToArray())){
            r.listed=true;r.match="重名 · 头像唯一匹配";return;
        }
        r.isolated=true;r.match="重名 · 头像无法唯一匹配";
    }
    public void Match(Row r,Picture p,Rectangle bounds,double scale){
        Match(r,c=>{var b=c.box;b.Offset(-bounds.X,-bounds.Y);return Distance(p,b,r.icon,scale);});
    }
}
