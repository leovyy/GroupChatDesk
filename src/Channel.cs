using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using NativeUI;
using El=NativeUI.IUIAutomationElement;
using V=NativeUI.IUIAutomationValuePattern;
class Guard : IDisposable {
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool GetGUIThreadInfo(uint thread,ref Info i);
    [StructLayout(LayoutKind.Sequential)]struct Info {public int size,flags;public IntPtr active,focus,cap,menu,move,caret;public int a,b,c,d;}
    static IntPtr Focus(){Info i=new Info();i.size=Marshal.SizeOf(i);if(!GetGUIThreadInfo(0,ref i))return IntPtr.Zero;return i.focus;}
    readonly IntPtr start,focus;
    volatile bool stop,changed,field;
    int samples;Thread monitor;
    public Guard(IntPtr h){
        start=GetForegroundWindow();focus=Focus();
        if(start==IntPtr.Zero||start==h||focus==IntPtr.Zero)throw new FocusBusy42(start==h?"微信已经在前台，暂停":focus==IntPtr.Zero?"当前程序未持有键盘焦点":"缺少前台窗口");
        monitor=new Thread(()=>{while(!stop){Sample();Thread.Sleep(6);}});
        monitor.IsBackground=true;monitor.Start();
    }
    void Sample(){var w=GetForegroundWindow();var f=Focus();if(start!=w)changed=true;if(focus!=f)field=true;Interlocked.Increment(ref samples);}
    public static bool IsFront(IntPtr h){return GetForegroundWindow()==h;} public void Check(){Sample();if(changed||field)throw new FocusBusy42("前台或键盘焦点变化");}
    public string Summary(){return "焦点检查 "+samples+" 次    前台变化 "+(changed?"是":"否")+"    键盘焦点变化 "+(field?"是":"否");}
    public void Dispose(){stop=true;monitor.Join(200);}
}

class Session{
    public IUIAutomation2 ui;
    public Session(){
        ui=(IUIAutomation2)new CUIAutomation8Class();
        ui.AutoSetFocus=0;ui.ConnectionTimeout=2400;ui.TransactionTimeout=2800;
        Check();
    }
    public static V Value(El e){
        var v=(V)e.GetCurrentPattern(10002);
        if(v==null||v.CurrentIsReadOnly!=0||e.CurrentIsEnabled==0||e.CurrentIsOffscreen!=0)throw new InvalidOperationException("输入框不可用");
        return v;
    }
    public void Check(){if(ui.AutoSetFocus!=0)throw new Exception("自动聚焦未关闭");}
    public El Unique(El root,int id,object val){
        var a=root.FindAll(TreeScope.TreeScope_Descendants,ui.CreatePropertyCondition(id,val));
        if(a.Length!=1)throw new Exception("未唯一匹配控件 "+id+" / "+a.Length);
        return a.GetElement(0);
    }
}
class Group {
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    delegate bool EnumProc(IntPtr h,IntPtr l);
    [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc p,IntPtr x);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern int GetWindowText(IntPtr h,StringBuilder b,int n);
    [DllImport("user32.dll")] static extern int GetWindowThreadProcessId(IntPtr h,out int pid);
    public Roster roster=new Roster();
    public readonly string name;public readonly Session s;public IntPtr h;public string id;int pid;
    public El root,list;public List<El> items;public List<string> rows;
    public Group(Session c,string nm){
        name=nm;s=c;var matches=new List<IntPtr>();
        EnumWindows((w,x)=>{
            if(!IsWindowVisible(w))return true;
            var sb=new StringBuilder(240);GetWindowText(w,sb,240);if(sb.ToString()!=name)return true;
            int p;GetWindowThreadProcessId(w,out p);
            try{using(var proc=System.Diagnostics.Process.GetProcessById(p)){
                if(proc.ProcessName.ToLowerInvariant()=="weixin")matches.Add(w);
            }}catch{}
            return true;
        },IntPtr.Zero);
        if(matches.Count!=1)throw new Exception("请确认本群只开了一个独立窗口");
        h=matches[0];GetWindowThreadProcessId(h,out pid);Read();
    }
    public void Read(){
        int p;GetWindowThreadProcessId(h,out p);
        if(p!=pid||IsIconic(h)||!IsWindowVisible(h))throw new Exception("群窗口状态变化或已最小化");
        root=s.ui.ElementFromHandle(h);
        if(root.CurrentProcessId!=pid||root.CurrentName!=name||!root.CurrentAutomationId.StartsWith("ChatSingleWindow")||!root.CurrentAutomationId.EndsWith("@chatroom"))throw new Exception("群聊身份未通过");
        if(id==null)id=root.CurrentAutomationId;else if(root.CurrentAutomationId!=id)throw new Exception("群标识变化");
        var label=root.FindFirst(TreeScope.TreeScope_Descendants,s.ui.CreateAndCondition(s.ui.CreatePropertyCondition(30005,name),s.ui.CreatePropertyCondition(30003,50020)));
        if(label==null)throw new Exception("无法复核群名");
        list=s.Unique(root,30011,"chat_message_list");
        var els=list.FindAll(TreeScope.TreeScope_Descendants,s.ui.CreatePropertyCondition(30003,50007));
        items=new List<El>();rows=new List<string>();for(int j=Math.Max(0,els.Length-45);j<els.Length;j++){var e=els.GetElement(j);items.Add(e);rows.Add(e.CurrentName??"");}

    }
    public El edit,send;
    public string Controls35(){
        s.Check();
        edit=s.Unique(root,30011,"chat_input_field");
        var b=root.FindAll(TreeScope.TreeScope_Descendants,s.ui.CreateAndCondition(s.ui.CreatePropertyCondition(30005,"发送"),s.ui.CreatePropertyCondition(30003,50000)));
        if(b.Length!=1)throw new InvalidOperationException("发送按钮不唯一");
        send=b.GetElement(0);
        if(edit.CurrentProcessId!=pid||send.CurrentProcessId!=pid||send.CurrentIsOffscreen!=0)throw new InvalidOperationException("群窗口控件无法确认");
        return Session.Value(edit).CurrentValue;
    }
    public Frame Snap(){Read();return Frame.Take(this);}
}
