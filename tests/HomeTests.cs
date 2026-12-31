using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;
partial class Helper {
 internal void VerifyHome(){
    string pref=Application.ExecutablePath+".delay";
    if(File.Exists(pref))File.Delete(pref);
    var g=DelayMenu();
    if(delayMs!=1000||ParseDelay("invalid")!=1000)throw new Exception("default");
    int j=0;
    foreach(int n in new[]{500,1000,3000,5000}){
       g.DropDownItems[j++].PerformClick();
       if(delayMs!=n || ParseDelay(File.ReadAllText(pref))!=n || WaitOver((uint)n-1,n)||!WaitOver((uint)n,n))throw new Exception("delay");
    }
    File.Delete(pref);delayMs=1000;
    Console.WriteLine("PASS default, persisted 500/1000/3000/5000 ms and thresholds");
    var path=Path.GetFullPath("bin/RoomieBashTray.exe");
    var dir=Path.GetFullPath("bin/test-links");
    Link(dir,path);Link(dir,path);
    dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
    if(shell.CreateShortcut(Path.Combine(dir,"RMH.lnk")).TargetPath!=path)throw new Exception("link");
    var sandbox=Path.Combine(dir,Guid.NewGuid().ToString("N"));
    desktopPath=Path.Combine(sandbox,"Desktop");
    programsPath=Path.Combine(sandbox,"Start");
    shortcutMarker=Path.Combine(sandbox,"marker");
    CreateLinks(null,EventArgs.Empty);
    var shortcut=Path.Combine(desktopPath,"RMH.lnk");
    if(!File.Exists(shortcutMarker)||!File.Exists(Path.Combine(programsPath,"RMH.lnk")))throw new Exception("initial shortcut creation");
    File.Delete(shortcut);
    CreateLinks(null,EventArgs.Empty);
    if(!File.Exists(shortcut))throw new Exception("missing desktop link not restored");
    Console.WriteLine("PASS shortcut recovery");
    using(openRequest=new EventWaitHandle(false,EventResetMode.AutoReset,OpenName)){
       if(!SignalOpen()||!openRequest.WaitOne(500))throw new Exception("open");
    }
    available=new ReleaseInfo{Version=new Version("1.4.10.0")};
    ShowHome();Application.DoEvents();
    if(!home.Visible||!caption.Text.Contains("1.4.10")||!installButton.Enabled||installButton.Text!="Cập nhật ngay")throw new Exception("UI");
    home.Close();if(home.Visible)throw new Exception("hide");
    ShowHome();if(!home.Visible)throw new Exception("reopen");
    home.Dispose();
    Console.WriteLine("Shortcut, signal, update prompt, hide and reopen passed");
 }
}
class HomeTests {
 [STAThread]static void Main(){new Helper().VerifyHome();}
}
