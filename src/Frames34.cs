using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading;
using System.Diagnostics;
#if DESK_AUDIO
using NAudio.MediaFoundation;

// Decode in presentation order. Windows thumbnail seeking can return an earlier keyframe near the end.
static class Frames34 {
    [DllImport("mfreadwrite.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]
    static extern int MFCreateSourceReaderFromURL(string url,IMFAttributes attributes,out IMFSourceReader reader);
    static readonly Guid major=new Guid("48eba18e-f8c9-4687-bf11-0a74c9f96a8f");
    static readonly Guid sub=new Guid("f7e34c9a-42e8-4714-b74b-cb29d72c35e5");
    static readonly Guid size=new Guid("1652c33d-d6b2-4012-b834-72030849a37d");
    static readonly Guid stride=new Guid("644b4e48-1e02-4516-b0eb-c01ca9d49ac6");
    static void Release(object o){if(o!=null&&Marshal.IsComObject(o))Marshal.ReleaseComObject(o);}
    static byte Clamp(int v){return (byte)Math.Max(0,Math.Min(255,v>>8));}
    static byte[] ConvertNV(byte[] src,int pitch,int w,int h){
        double scale=Math.Min(1,640.0/Math.Max(w,h));
        int width=Math.Max(1,(int)(w*scale)),height=Math.Max(1,(int)(h*scale));
        var rgb=new byte[width*height*4];
        for(int j=0;j<height;j++)for(int i=0;i<width;i++){
            int x=i*w/width,y=j*h/height,p=(h+y/2)*pitch+(x&~1),at=(j*width+i)*4;
            int l=298*(src[y*pitch+x]-16)+128,u=src[p]-128,v=src[p+1]-128;
            rgb[at]=Clamp(l+516*u);rgb[at+1]=Clamp(l-100*u-208*v);rgb[at+2]=Clamp(l+409*v);rgb[at+3]=255;
        }
        using(var b=new Bitmap(width,height,PixelFormat.Format32bppRgb)){
            var area=b.LockBits(new Rectangle(0,0,width,height),ImageLockMode.WriteOnly,PixelFormat.Format32bppRgb);
            try{Marshal.Copy(rgb,0,area.Scan0,rgb.Length);}finally{b.UnlockBits(area);}
            return SceneImage.Encode(b,640);
        }
    }
    public static List<byte[]> Decode(string path,double length,int w,int h,double[] wanted,CancellationToken ct){
        var frames=new List<byte[]>();
        IMFSourceReader reader=null;
        IMFMediaType format=null,actual=null;
        IMFAttributes attr=null;
        var clock=Stopwatch.StartNew();
        try{
            MediaFoundationApi.Startup();
            attr=MediaFoundationApi.CreateAttributes(1);
            attr.SetUINT32(new Guid("fbf6f530-07b9-40aa-a734-dd60b2bcbbd0"),1);
            Marshal.ThrowExceptionForHR(MFCreateSourceReaderFromURL(path,attr,out reader));
            reader.SetStreamSelection(-2,false);
            reader.SetStreamSelection(-4,true);
            format=MediaFoundationApi.CreateMediaType();
            format.SetGUID(major,new Guid("73646976-0000-0010-8000-00aa00389b71"));
            format.SetGUID(sub,new Guid("3231564e-0000-0010-8000-00aa00389b71"));
            reader.SetCurrentMediaType(-4,IntPtr.Zero,format);
            reader.GetCurrentMediaType(-4,out actual);
            long dims;actual.GetUINT64(size,out dims);
            if((int)(dims>>32)!=w||(int)dims!=h)return null;
            int pitch=w;
            try{actual.GetUINT32(stride,out pitch);}catch(COMException){}
            if(pitch<w||pitch>w+1024||w%2!=0||h%2!=0)return null;
            for(int j=0;j<4000&&clock.Elapsed.TotalSeconds<13&&frames.Count<wanted.Length;j++){
                ct.ThrowIfCancellationRequested();
                IMFSample sample=null;IMFMediaBuffer buf=null;
                try{
                    MF_SOURCE_READER_FLAG flags;int actualIndex;ulong ts;
                    reader.ReadSample(-4,0,out actualIndex,out flags,out ts,out sample);
                    if(((int)flags&0x33)!=0)break;
                    if(sample==null||ts/10000000.0<wanted[frames.Count]*length)continue;
                    sample.ConvertToContiguousBuffer(out buf);
                    IntPtr data;int max,len;
                    buf.Lock(out data,out max,out len);
                    try{
                        if(len<pitch*h*3/2||max<len)return null;
                        var src=new byte[pitch*h*3/2];Marshal.Copy(data,src,0,src.Length);
                        frames.Add(ConvertNV(src,pitch,w,h));
                    }finally{buf.Unlock();}
                }finally{Release(buf);Release(sample);}
            }
            return frames.Count==wanted.Length?frames:null;
        }catch(OperationCanceledException){throw;}
        catch(Exception ex){
            if(ex is OutOfMemoryException)throw;
#if FIXTURE34
            Console.WriteLine("decoder "+ex.GetType().Name+" "+ex.Message+" "+ex.StackTrace);
#endif
            return null;
        }finally{Release(reader);Release(format);Release(actual);Release(attr);}
    }
}

#else
static class Frames34 {
    // Delegate to the platform thumbnail path in the media reader.
    public static List<byte[]> Decode(string path,double length,int w,int h,double[] wanted,CancellationToken ct) {
        ct.ThrowIfCancellationRequested();
        return null;
    }
}
#endif
