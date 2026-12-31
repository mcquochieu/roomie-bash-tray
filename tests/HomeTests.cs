using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;
partial class Helper {
 internal void VerifyHome(){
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
    available=new ReleaseInfo{Version=new Version("1.4.6.0")};
    ShowHome();Application.DoEvents();
    if(!home.Visible||!caption.Text.Contains("1.4.6")||!installButton.Enabled||installButton.Text!="Cập nhật ngay")throw new Exception("UI");
    home.Close();if(home.Visible)throw new Exception("hide");
    ShowHome();if(!home.Visible)throw new Exception("reopen");
    home.Dispose();
    Console.WriteLine("Shortcut, signal, update prompt, hide and reopen passed");
 }
}
class HomeTests {
 [STAThread]static void Main(){new Helper().VerifyHome();}
}
