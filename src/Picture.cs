using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using NativeUI;
using System.Windows.Forms;
using Windows.Graphics.Capture;
using Windows.Graphics.DirectX;
using Windows.Graphics.DirectX.Direct3D11;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;

[ComImport,Guid("3628E81B-3CAC-4C60-B7F4-23CE0E0C3356"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface ICaptureItem {
    IntPtr CreateForWindow(IntPtr hwnd,ref Guid iid);
}
class Capture:IDisposable{
    [DllImport("d3d11.dll")]static extern int D3D11CreateDevice(IntPtr adapter,int driver,IntPtr dll,uint flags,IntPtr levels,uint count,uint version,out IntPtr dev,out int level,out IntPtr context);
    [DllImport("d3d11.dll")]static extern int CreateDirect3D11DeviceFromDXGIDevice(IntPtr dxgi,out IntPtr result);
    static IDirect3DDevice Device(){
        IntPtr raw=IntPtr.Zero,ctx=IntPtr.Zero,dxgi=IntPtr.Zero,ptr=IntPtr.Zero;int level;
        try{
            Marshal.ThrowExceptionForHR(D3D11CreateDevice(IntPtr.Zero,1,IntPtr.Zero,32,IntPtr.Zero,0,7,out raw,out level,out ctx));
            var iid=new Guid("54ec77fa-1377-44e6-8c32-88fd5f44c84c");
            Marshal.ThrowExceptionForHR(Marshal.QueryInterface(raw,ref iid,out dxgi));
            Marshal.ThrowExceptionForHR(CreateDirect3D11DeviceFromDXGIDevice(dxgi,out ptr));
            return (IDirect3DDevice)Marshal.GetObjectForIUnknown(ptr);
        }finally{foreach(var p in new[]{ptr,dxgi,ctx,raw})if(p!=IntPtr.Zero)Marshal.Release(p);}
    }
    Direct3D11CaptureFramePool pool; GraphicsCaptureSession session; IDirect3DDevice dev; GraphicsCaptureItem item;OcrEngine ocr;
    public Capture(){
        ocr=OcrEngine.TryCreateFromLanguage(new Windows.Globalization.Language("zh-Hans-CN"));
        if(ocr==null)throw new Exception("缺少中文 OCR");
    }
    public Capture(IntPtr h){
        try{
            if(!GraphicsCaptureSession.IsSupported())throw new Exception("WGC 不可用");
            var factory=(ICaptureItem)WindowsRuntimeMarshal.GetActivationFactory(typeof(GraphicsCaptureItem));
            var iid=new Guid("79C3F95B-31F7-4EC2-A464-632EF5D30760");
            var p=factory.CreateForWindow(h,ref iid);
            try{item=(GraphicsCaptureItem)Marshal.GetObjectForIUnknown(p);}finally{Marshal.Release(p);}
            dev=Device();
            pool=Direct3D11CaptureFramePool.CreateFreeThreaded(dev,DirectXPixelFormat.B8G8R8A8UIntNormalized,2,item.Size);
            session=pool.CreateCaptureSession(item);
            session.IsCursorCaptureEnabled=false;
            ocr=OcrEngine.TryCreateFromLanguage(new Windows.Globalization.Language("zh-Hans-CN"));
            if(ocr==null)throw new Exception("缺少中文 OCR");
            session.StartCapture();
        }catch{Dispose();throw;}
    }
    public static T Wait<T>(object o){
        var m=typeof(WindowsRuntimeSystemExtensions).GetMethods().Single(x=>x.Name=="AsTask"&&x.GetParameters().Length==1&&x.IsGenericMethod&&x.GetGenericArguments().Length==1&&x.GetParameters()[0].ParameterType.Name=="IAsyncOperation`1");
        var t=(Task<T>)m.MakeGenericMethod(typeof(T)).Invoke(null,new[]{o});
        if(!t.Wait(4000))throw new TimeoutException();return t.Result;
    }

    static Windows.Storage.Streams.IBuffer Buf(byte[] bytes){
        return (Windows.Storage.Streams.IBuffer)typeof(WindowsRuntimeBufferExtensions).GetMethod("AsBuffer",new Type[]{typeof(byte[])}).Invoke(null,new object[]{bytes});
    }
    public Picture Read(){
        using(var f=pool.TryGetNextFrame()){
            if(f==null)return null;
            if(f.ContentSize.Width!=item.Size.Width||f.ContentSize.Height!=item.Size.Height)throw new Exception("窗口尺寸变化");
            using(var b=Wait<SoftwareBitmap>(SoftwareBitmap.CreateCopyFromSurfaceAsync(f.Surface,BitmapAlphaMode.Ignore))){
                byte[] data=new byte[b.PixelWidth*b.PixelHeight*4];b.CopyToBuffer(Buf(data));
                return new Picture{data=data,w=b.PixelWidth,h=b.PixelHeight};
            }
        }
    }
    public string Text(Picture im,Rectangle r){
        if(!new Rectangle(0,0,im.w,im.h).Contains(r)||r.Width<8||r.Height<4)return "";
        int mag=3,w=r.Width*mag+60,h=r.Height*mag+40;if(w>3000||h>1500)return "";
        byte[] buff=new byte[w*h*4];for(int j=0;j<buff.Length;j++)buff[j]=255;
        for(int y=0;y<r.Height*mag;y++)for(int x=0;x<r.Width*mag;x++){
            int k=((y+20)*w+x+30)*4, p=((r.Y+y/mag)*im.w+r.X+x/mag)*4;
            int v=Math.Abs(im.Gray(r.Left+x/mag,r.Top+y/mag)-im.Gray(r.X-6,r.Y));buff[k]=buff[k+1]=buff[k+2]=(byte)Math.Max(0,255-v*4);
        }
        using(var b=SoftwareBitmap.CreateCopyFromBuffer(Buf(buff),BitmapPixelFormat.Bgra8,w,h)){
            var txt=Wait<OcrResult>(ocr.RecognizeAsync(b)).Text;
            return String.Concat(txt.Where(c=>!Char.IsWhiteSpace(c)));
        }
    }
    public void Dispose(){
        if(session!=null)session.Dispose();if(pool!=null)pool.Dispose();if(dev!=null)dev.Dispose();
    }
}
class Picture{
    public int w,h;public byte[] data;
    public int Gray(int x,int y){if(x<0||y<0||x>=w||y>=h)return 0;int i=(y*w+x)*4;return (data[i]+data[i+1]*2+data[i+2])/4;}
    public static Rectangle Box(tagRECT r){return Rectangle.FromLTRB(r.left,r.top,r.right,r.bottom);}
    [DllImport("dwmapi.dll")]static extern int DwmGetWindowAttribute(IntPtr h,int attr,out tagRECT rect,int size);
    [DllImport("user32.dll")]public static extern uint GetDpiForWindow(IntPtr h);
    public Rectangle Bounds(Group t){
        tagRECT raw;Rectangle b;
        if(DwmGetWindowAttribute(t.h,9,out raw,16)==0){b=Box(raw);if(b.Width==w&&b.Height==h)return b;}
        b=Box(t.root.CurrentBoundingRectangle);if(b.Width==w&&b.Height==h)return b;
        throw new Exception("窗口几何未对齐 "+w+"x"+h+" / "+b.Width+"x"+b.Height);
    }
}
