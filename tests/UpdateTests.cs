using System;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Reflection;
using System.Threading;

class UpdateTests {
    static void Assert(bool passed) { if(!passed)throw new Exception("Updater test failed"); }
    static string Hash(string path){
        using(var sha=SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-","");
    }
    static void Main(string[] args){
        if(args.Length==1 && args[0]=="--child"){ Console.WriteLine("child started");return; }
        if(args.Length==1 && args[0]=="--online"){
            var latest=ReleaseInfo.Latest();
            Console.WriteLine(latest.Version);
            latest.Verify("RoomieBashTray.exe");return;
        }
        string exe=Assembly.GetExecutingAssembly().Location;
        string dir=Path.GetDirectoryName(exe);
        string next=exe+".tmp";
        string state=exe+".state";
        File.WriteAllText(state,"0\n136");
        var release=ReleaseInfo.Parse(ReleaseInfo.Current.ToString(3)+" "+Hash(exe));
        Assert(release.Version==ReleaseInfo.Current);
        try{ReleaseInfo.Parse("../bad "+Hash(exe));throw new Exception("Bad tag accepted");}catch(InvalidDataException){}
        try{release.Download(next);throw new Exception("Same version accepted");}catch(InvalidDataException){}
        File.WriteAllText(next,"modified");
        try{release.Swap(exe,next,delegate{});throw new Exception("Bad hash accepted");}catch(InvalidDataException){}
        File.Copy(exe,next,true);
        try{release.Swap(exe,next,delegate{throw new InvalidOperationException("failed startup");});throw new Exception("No rollback");}catch(InvalidOperationException){}
        Assert(File.Exists(exe) && !File.Exists(exe+".previous") && Hash(exe)==release.Hash);
        release.Swap(exe,next,delegate{
            using(var child=Process.Start(new ProcessStartInfo(exe,"--child"){UseShellExecute=false,WorkingDirectory=dir})){
                Assert(child.WaitForExit(10000) && child.ExitCode==0);
            }
        });
        Assert(File.Exists(exe+".previous") && File.ReadAllText(state)=="0\n136");
        Console.WriteLine("version, hash, rollback, replace, restart and state tests passed");
    }
}