using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
class RecoveryTests {
 static void Assert(bool ok){if(!ok)throw new Exception("recovery assertion");}
 static void Main(string[] a){
 string f=Recovery.PathBase+".result";
 if(a.Length>0){
  if(a[0]=="/watch"){Recovery.Watch(a);return;}
  if(a[0]=="/recovered"){File.AppendAllText(f,a[1]);return;}
  string id=Guid.NewGuid().ToString("N");
  using(var stop=new EventWaitHandle(false,EventResetMode.ManualReset,"RMHStop"+id)){
   using(var child=Recovery.Launch("/watch "+Process.GetCurrentProcess().Id+" "+id+" 0")){
    File.WriteAllText(f+".pid",child.Id.ToString());
    Thread.Sleep(1200);
    if(a[0]=="quit")stop.Set();
    else if(a[0]=="disabled")Recovery.Set("recover",false);
    else if(a[0]=="stuck")Recovery.Log("simulated scan timeout");
    else Environment.Exit(7);
   }
  }
  return;
 }
 Assert(Recovery.Next(3,599)==4 && Recovery.Next(3,600)==1);
 foreach(var mode in new[]{"quit","disabled","crash","stuck"}){
  File.WriteAllText(f,"");Recovery.Set("recover",true);
  using(var p=Recovery.Launch(mode)){Assert(p.WaitForExit(7000));}
  try{using(var watcher=Process.GetProcessById(int.Parse(File.ReadAllText(f+".pid"))))Assert(watcher.WaitForExit(8000));}catch(ArgumentException){}
  Thread.Sleep(600);
  Assert(File.ReadAllText(f)==((mode=="quit"||mode=="disabled")?"":"1"));
  Console.WriteLine(mode+" passed");
 }
 Recovery.Set("recover",false);
 File.WriteAllText(Recovery.LogFile,new string('x',66000));Recovery.Log("ok");
 Assert(File.Exists(Recovery.LogFile+".old")&&File.ReadAllText(Recovery.LogFile).Contains("ok"));
 Console.WriteLine("rotation and retry limits passed");
 }
}
