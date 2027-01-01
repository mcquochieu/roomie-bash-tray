using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;
partial class Helper {
 void VerifyTimer(){
    long now=GetTickCount64();
    SetAll(true);routeOn=allowMinimized=true;UpdateUI("test");
    var wanted=CurrentModes();SetAll(false);
    if(remembered!=wanted)throw new Exception("remember");
    SetSchedule(wanted,15,now);
    if(CurrentModes()!=0||IdleForUpdate()||ResumeDue(now+899999))throw new Exception("early");
    locked=true;if(ResumeDue(now+900000))throw new Exception("locked");
    locked=false;if(!ResumeDue(now+900001)||CurrentModes()!=wanted||ResumeDue(now+900002))throw new Exception("resume");
    SetSchedule(ResumeMode.Read,5,now);CancelSchedule();
    if(ResumeDue(now+300000)||CurrentModes()!=0)throw new Exception("cancel");
    SetSchedule(ResumeMode.Read,1,now);SetSchedule(ResumeMode.Codex,2,now);
    if(ResumeDue(now+60000)||!ResumeDue(now+120000)||CurrentModes()!=ResumeMode.Codex)throw new Exception("replace");
    foreach(int n in new[]{90,15000,int.MaxValue}){
       SetSchedule(ResumeMode.Read,n,now);
       if(ResumeDue(now+n*60000L-1)||!ResumeDue(now+n*60000L)||CurrentModes()!=ResumeMode.Read)throw new Exception("long duration");
    }
    SetAll(true);ScheduleStop(90,now);
    if(Duration(5400000)!="01:30:00"||Duration(1)!="00:00:01"||Duration(0)!="00:00:00"||StopDue(now+5399999)||CurrentModes()==0)throw new Exception("early stop");
    CancelSchedule();if(StopDue(now+5400000)||CurrentModes()==0)throw new Exception("cancel stop");
    ScheduleStop(1,now);ScheduleStop(2,now);
    locked=true;busy=true;scheduling=true;
    if(StopDue(now+60000)||!StopDue(now+120000)||StopDue(now+120001)||CurrentModes()!=0)throw new Exception("stop");
    locked=false;busy=false;scheduling=false;
    SetAll(true);ScheduleStop(2,now);SetAll(false);if(StopAt!=0)throw new Exception("manual off");
    SetAll(true);ScheduleStop(5,now,60);
    fetchOn=false;var beforeStop=CurrentModes();
    if(StopDue(now+299999)||!StopDue(now+300000)||CurrentModes()!=0||resumeAt!=now+3900000||scheduled!=beforeStop)throw new Exception("5+60 stop");
    if(ResumeDue(now+3899999)||!ResumeDue(now+3900000)||CurrentModes()!=beforeStop||ResumeDue(now+3900001))throw new Exception("5+60 restart");
    ScheduleStop(5,now,60);CancelSchedule();
    if(StopDue(now+300000)||resumeAt!=0||pauseMinutes!=0||CurrentModes()!=beforeStop)throw new Exception("cancel chain");
    ScheduleStop(5,now,60);SetAll(false);
    if(StopDue(now+300000)||resumeAt!=0||pauseMinutes!=0)throw new Exception("manual cancel chain");
    SetAll(true);ScheduleStop(5,now,60);StopDue(now+360000);
    if(resumeAt!=now+3960000)throw new Exception("late stop");
    CancelSchedule();if(ResumeDue(now+3960000)||CurrentModes()!=0)throw new Exception("cancel in pause");
    Console.WriteLine("PASS 5+60, restore exact modes, late stop, cancel in either phase");
    Console.WriteLine("PASS stop, reschedule, manual off, lock, busy, countdown");
    Console.WriteLine("PASS timer, lock, restore, cancel, reschedule");
 }
 void VerifySelection(){
    Exception failure=null;
    using(var tick=new System.Windows.Forms.Timer{Interval=150}){
       tick.Tick+=delegate{
          tick.Stop();
          var dialog=Application.OpenForms[Application.OpenForms.Count-1];
          try{
             CheckedListBox list=null;Button all=null,ok=null;
             foreach(Control c in dialog.Controls){
                if(c is CheckedListBox)list=(CheckedListBox)c;
                if(c.Text=="Chọn tất cả")all=(Button)c;
                if(c.Text=="Đặt hẹn")ok=(Button)c;
             }
             all.PerformClick();
             if(list.CheckedItems.Count!=11||all.Text!="Bỏ chọn tất cả"||resumeAt!=0||CurrentModes()!=0)throw new Exception("select");
             all.PerformClick();
             if(list.CheckedItems.Count!=0||all.Text!="Chọn tất cả")throw new Exception("clear");
             all.PerformClick();list.SetItemChecked(10,false);
             if(all.Text!="Chọn tất cả"||list.CheckedItems.Count!=10)throw new Exception("partial");
             ok.PerformClick();
          }catch(Exception e){failure=e;dialog.Close();}
       };
       tick.Start();PickTime();
    }
    if(failure!=null)throw failure;
    if((int)scheduled!=1023||resumeAt==0||CurrentModes()!=0)throw new Exception("selection plan");
    CancelSchedule();Console.WriteLine("PASS select all, clear, adjust, confirm");
 }
 void VerifyReleaseNotice(){
    int calls=0;Action<string> show=v=>{calls++;};
    if(daily.Interval!=900000)throw new Exception("period");
    locked=true;autoItem.Checked=true;
    var version=new ReleaseInfo{Version=new Version("9.0.0.0")};
    OfferRelease(version);DeliverNotice(show);
    if(calls!=0||!notifyLater||CanAutoInstall(long.MaxValue))throw new Exception("locked notice");
    locked=false;SetSchedule(ResumeMode.Read,15,GetTickCount64());DeliverNotice(show);
    if(calls!=1||notifyLater||CanAutoInstall(long.MaxValue))throw new Exception("scheduled notice");
    CancelSchedule();
    if(CanAutoInstall(autoAfter-1)||!CanAutoInstall(autoAfter))throw new Exception("grace");
    OfferRelease(version);DeliverNotice(show);
    if(calls!=1)throw new Exception("repeated");
    autoItem.Checked=false;OfferRelease(new ReleaseInfo{Version=new Version("9.0.1.0")});DeliverNotice(show);
    if(calls!=2||!update.Text.Contains("9.0.1")||CanAutoInstall(long.MaxValue))throw new Exception("next version");
    Console.WriteLine("PASS update interval, lock, timer, grace, one notice per version");
 }
 internal void VerifyHome(){
    new Helper().VerifyReleaseNotice();
    new Helper().VerifySelection();
    new Helper().VerifyTimer();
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
    available=new ReleaseInfo{Version=new Version("1.4.18.0")};
    ShowHome();Application.DoEvents();
    if(!home.Visible||!caption.Text.Contains("1.4.18")||!installButton.Enabled||installButton.Text!="Cập nhật ngay")throw new Exception("UI");
    SetAll(true);ScheduleStop(90,GetTickCount64());
    if(!cancelButton.Visible||!actionLabel.Text.Contains("TẮT")||!clockLabel.Text.StartsWith("01:"))throw new Exception("stop UI");
    CancelSchedule();SetSchedule(ResumeMode.Read,15,GetTickCount64());
    if(!actionLabel.Text.Contains("BẬT")||stopButton.Enabled||!dueLabel.Text.Contains("lúc"))throw new Exception("resume UI");
    CancelSchedule();
    home.Close();if(home.Visible)throw new Exception("hide");
    ShowHome();if(!home.Visible)throw new Exception("reopen");
    home.Dispose();
    Console.WriteLine("Shortcut, signal, update prompt, hide and reopen passed");
 }
}
class HomeTests {
 [STAThread]static void Main(){new Helper().VerifyHome();}
}
