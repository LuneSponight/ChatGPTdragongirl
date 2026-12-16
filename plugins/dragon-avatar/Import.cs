using System;
using System.Runtime.InteropServices;
using System.Reflection;
public class Import : ITypeLibImporterNotifySink{
 [DllImport("oleaut32.dll",CharSet=CharSet.Unicode,PreserveSig=false)] static extern void LoadTypeLibEx(string s,int mode,[MarshalAs(UnmanagedType.Interface)]out object lib);
 public Assembly ResolveRef(object o){return null;}
 public void ReportEvent(ImporterEventKind k, int i,string m){}
 public static void Main(){
 object lib; LoadTypeLibEx(System.IO.Path.Combine(Environment.SystemDirectory,"UIAutomationCore.dll"),2,out lib);
 var ab=new TypeLibConverter().ConvertTypeLibToAssembly(lib,"UIAutomationClientInterop.dll",TypeLibImporterFlags.None,new Import(),null,null,"UA",null);
 ab.Save("UIAutomationClientInterop.dll");
 foreach(var t in ab.GetTypes())if(t.Name=="IUIAutomationElement"||t.Name=="CUIAutomation"||t.Name=="IUIAutomation"){Console.WriteLine(t.FullName);foreach(var m in t.GetMethods())if(System.Text.RegularExpressions.Regex.IsMatch(m.Name,"ElementFromHandle$|CurrentBoundingRectangle|CurrentAriaRole|CachedBoundingRectangle|CurrentName|CurrentIsOffscreen|BuildCache$|CreatePropertyCondition$|SetFocus$|CreateOrConditionFromArray$"))Console.WriteLine(m);}
 }
}
