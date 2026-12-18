using System;
using System.Runtime.InteropServices;
using System.Reflection;
using System.Reflection.Emit;
class MakeInterop:ITypeLibImporterNotifySink {
  [DllImport("oleaut32.dll",CharSet=CharSet.Unicode, PreserveSig=false)]
  static extern void LoadTypeLibEx(string p,int reg,[MarshalAs(UnmanagedType.Interface)]out object lib);
  public Assembly ResolveRef(object x){throw new NotSupportedException();}
  public void ReportEvent(ImporterEventKind k,int e,string s){}
  static void Main(){
    object lib;LoadTypeLibEx(Environment.SystemDirectory+@"\UIAutomationCore.dll",2,out lib);
    var b=new TypeLibConverter().ConvertTypeLibToAssembly(lib,"NativeUI.dll",TypeLibImporterFlags.None,new MakeInterop(),null,null,"NativeUI",null);
    b.Save("NativeUI.dll");
    foreach(var t in b.GetTypes())if(t.Name=="IUIAutomation2"||t.Name=="IUIAutomationElement"||t.Name=="IUIAutomationValuePattern"||t.Name=="CUIAutomation8")
    {
      Console.WriteLine(t.Name);
      foreach(var m in t.GetMethods()) if(m.Name.Contains("AutoSetFocus")||m.Name=="CreatePropertyCondition"||m.Name=="FindAll"||m.Name=="GetCurrentPattern"||m.Name=="ElementFromHandle"||m.Name=="SetValue") Console.WriteLine(m);
    }
  }
}
