using System;
using System.Drawing;
using System.Runtime.InteropServices;
using NativeUI;
using System.Threading;
using System.Text;
class Route{
    [DllImport("user32.dll")]static extern bool ScreenToClient(IntPtr h,ref Point p);
    [DllImport("user32.dll")]static extern bool GetClientRect(IntPtr h,out tagRECT r);
    [DllImport("user32.dll")]static extern IntPtr ChildWindowFromPointEx(IntPtr h,Point p,uint flags);
    [DllImport("user32.dll")]static extern IntPtr GetAncestor(IntPtr h,uint flags);
    [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr h,out int pid);
    [DllImport("user32.dll",CharSet=CharSet.Unicode,SetLastError=true)]static extern IntPtr SendMessageTimeout(IntPtr h,uint m,IntPtr w,IntPtr l,uint flags,uint timeout,out IntPtr result);
    static void Emit(IntPtr h,uint m,int w,IntPtr l){
        IntPtr result;
        if(SendMessageTimeout(h,m,(IntPtr)w,l,34,900,out result)==IntPtr.Zero)throw new Exception("按钮响应超时，停止");
    }
    static Point Map(IntPtr h,Point pt){
        tagRECT rc;
        if(!ScreenToClient(h,ref pt)||!GetClientRect(h,out rc)||pt.X<1||pt.Y<1||pt.X>=rc.right||pt.Y>=rc.bottom||pt.X>32767||pt.Y>32767)throw new Exception(LocalData.S_Route35_Map_1);
        return pt;
    }
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern int GetClassName(IntPtr hwnd,StringBuilder name,int n);
    public static string Class(IntPtr w){
        var sb=new StringBuilder(128);GetClassName(w,sb,sb.Capacity);return sb.ToString();
    }
    public static bool Green(Picture p,Rectangle box){
        if(box.Width<15||box.Height<8||box.Width>470||box.Height>170||!new Rectangle(0,0,p.w,p.h).Contains(box))return false;
        int green=0,light=0;
        for(int y=box.Top;y<box.Bottom;y++)for(int x=box.Left;x<box.Right;x++){
            int i=(y*p.w+x)*4;
            int b=p.data[i],g=p.data[i+1],r=p.data[i+2];
            if(g>=110&&g-r>=50&&g-b>=24)green++;
            if(r>170&&g>170&&b>170)light++;
        }
        return green*100>=box.Width*box.Height*34&&light>=5;
    }
    public static bool Visible(Group t){
        using(var cap=new Capture(t.h)){
            Picture p=null;
            for(int j=0;j<48&&p==null;j++){Thread.Sleep(10);p=cap.Read();}
            if(p==null)return false;
            var bounds=p.Bounds(t);
            var box=Picture.Box(t.send.CurrentBoundingRectangle);
            box.Offset(-bounds.X,-bounds.Y);
            return Green(p,box);
        }
    }
    public static void Submit(Group t,Guard g,string expected,Action authorize,Action<string> report){
        var a=t.send.CurrentBoundingRectangle;
        if(a.right-a.left<15||a.bottom-a.top<8||a.right-a.left>470||a.bottom-a.top>170)throw new Exception("发送区域无效");
        var screen=new Point((a.left+a.right)/2,(a.top+a.bottom)/2);
        var w=t.h;
        for(int i=0;i<6;i++){
            var child=ChildWindowFromPointEx(w,Map(w,screen),7);
            if(child==IntPtr.Zero||child==w)break;
            w=child;
        }
        int p,q;GetWindowThreadProcessId(w,out p); // verify process before deciding where to dispatch
        GetWindowThreadProcessId(t.h,out q);
        var b=t.send.CurrentBoundingRectangle;
        if(p!=q||GetAncestor(w,2)!=t.h||a.left!=b.left||a.top!=b.top||a.right!=b.right||a.bottom!=b.bottom||t.send.CurrentName!="发送"||t.send.CurrentIsEnabled==0||Session.Value(t.edit).CurrentValue!=expected)throw new Exception("按钮状态或草稿变化");
        // The MMUI render surface is not the Qt widget that handles the chat action.
        var childClass=Class(w);
        if(w!=t.h&&childClass=="MMUIRenderSubWindowHW")w=t.h;
        var client=Map(w,screen);var l=(IntPtr)((client.Y<<16)|client.X);
        string route=(w==t.h?"群窗口":"子控件")+" "+Class(w)+" / "+childClass;
        report(route+" · 核对绿色发送按钮");
        t.s.Check();g.Check();
        if(Roster.PanelOpen(t)||!Visible(t))throw new Exception("侧栏遮挡或按钮画面不可见");
        var c=t.send.CurrentBoundingRectangle;
        if(c.left!=a.left||c.top!=a.top||c.bottom!=a.bottom||c.right!=a.right||
            t.send.CurrentIsEnabled==0||Session.Value(t.edit).CurrentValue!=expected)throw new InvalidOperationException("控件有变");
        g.Check();authorize();
        report(route+" · 按下");
        Emit(w,0x201,1,l);
        Emit(w,0x202,0,l);
        report(route+" · 按钮事件已返回");
    }
}
