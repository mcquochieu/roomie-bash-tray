using System;
using System.Windows.Forms;
using System.Windows.Automation;
using System.Diagnostics;
using System.IO;
using System.Drawing;
using System.Threading.Tasks;
using A=System.Windows.Automation.AutomationElement;
partial class Helper:ApplicationContext {
 NotifyIcon tray=new NotifyIcon();
 ContextMenuStrip menu=new ContextMenuStrip();
 ToolStripMenuItem toggle=new ToolStripMenuItem(),status=new ToolStripMenuItem(),total=new ToolStripMenuItem(),startup=new ToolStripMenuItem("Khởi động cùng Windows");
 string state=Application.ExecutablePath+".state";
 const string key=@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run";
 string command="\""+Application.ExecutablePath+"\" /tray";
 long count;
 string last="";
 Timer timer=new Timer();

 
 bool busy;
 volatile bool closing;
 async void Quit(object sender,EventArgs args){
     if(closing||updating)return;
     closing=true;StopGuard();timer.Stop();Listen(0);
     writeOn=webOn=false;SetCodex(false);active=0;
     tray.Visible=false;
     for(int attempts=0;busy&&attempts<40;attempts++)await Task.Delay(50);
     Save();tray.Dispose();ExitThread();
 }
 volatile int watchedPid;
 volatile string lastResult="Chưa gửi thao tác trong phiên này";
 ToolStripMenuItem resultLine=new ToolStripMenuItem();
 delegate void WinEvent(IntPtr hook,uint ev,IntPtr window,int obj,int child,uint thread,uint time);
 [System.Runtime.InteropServices.DllImport("user32.dll")]
 static extern IntPtr SetWinEventHook(uint first,uint last,IntPtr module,WinEvent callback,uint pid,uint tid,uint flags);
 [System.Runtime.InteropServices.DllImport("user32.dll")]
 static extern bool UnhookWinEvent(IntPtr handle);
 WinEvent listener;
 IntPtr hook;
 bool changed;
 int currentPid;
 Stopwatch sinceScan=Stopwatch.StartNew();
 void Listen(int pid){
     if(currentPid==pid && (pid==0 || hook!=IntPtr.Zero))return;
     if(hook!=IntPtr.Zero)UnhookWinEvent(hook);
     currentPid=pid;
     hook=IntPtr.Zero;
     if(pid==0)return;
     listener=delegate(IntPtr h,uint e,IntPtr w,int o,int c,uint t,uint ms){
         if(!Paused && (e==0x8002 || e==0x8004 || e==0x800C))changed=true;
     };
     hook=SetWinEventHook(0x8002,0x800C,IntPtr.Zero,listener,(uint)pid,0,0);
 }
 volatile bool locked;
 volatile bool disconnected;
 volatile bool asleep;
 bool Paused { get { return locked || disconnected || asleep; } }
 void SessionChanged(object sender, Microsoft.Win32.SessionSwitchEventArgs e){
     switch(e.Reason){
         case Microsoft.Win32.SessionSwitchReason.SessionLock: locked=true; break;
         case Microsoft.Win32.SessionSwitchReason.SessionUnlock: locked=false; break;
         case Microsoft.Win32.SessionSwitchReason.ConsoleDisconnect:
         case Microsoft.Win32.SessionSwitchReason.RemoteDisconnect: disconnected=true; break;
         case Microsoft.Win32.SessionSwitchReason.ConsoleConnect:
         case Microsoft.Win32.SessionSwitchReason.RemoteConnect: disconnected=false; break;
     }
 }
 void PowerChanged(object sender, Microsoft.Win32.PowerModeChangedEventArgs e){
     if(e.Mode==Microsoft.Win32.PowerModes.Suspend)asleep=true;
     if(e.Mode==Microsoft.Win32.PowerModes.Resume)asleep=false;
 }
 ToolStripMenuItem codex=new ToolStripMenuItem();
 volatile bool CodexOn;
 volatile bool webOn, writeOn;
 bool sessionBash;
 ToolStripMenuItem allOn=new ToolStripMenuItem("Bật tất cả"), allOff=new ToolStripMenuItem("Tắt tất cả");
 ToolStripMenuItem modes=new ToolStripMenuItem("Tùy chọn"), logMenu=new ToolStripMenuItem("Chi tiết"), writeItem=new ToolStripMenuItem("Write");
 void SetAll(bool enabled){
     if(enabled && active==0)sessionBash=true;
     if(!enabled)sessionBash=false;
     active=enabled?++version:0;
     webOn=writeOn=continuous=CodexOn=enabled;
     if(!enabled)pending=null;
     taskNote=TimeNote(enabled?"Bật cả 4 chế độ":"Đã tắt tất cả");
     UpdateUI(enabled?"Đang kiểm tra…":"Đã tắt");
 }
 ToolStripMenuItem webItem=new ToolStripMenuItem();
 volatile bool continuous;
 ToolStripMenuItem repeat=new ToolStripMenuItem();
 volatile string taskNote="Codex Task • Chưa bật từ khi mở RMH";
 ToolStripMenuItem details=new ToolStripMenuItem();
 volatile A pending;
 string TimeNote(string text){return DateTime.Now.ToString("HH:mm:ss")+" • "+text;}
 void SetCodex(bool enable){
     continuous=false;
     CodexOn=enable;
     pending=null;
     taskNote=TimeNote(enable?"Chờ một Codex Task":"Đã hủy lượt chờ");
 }
 int version;
 volatile int active;
 [System.Runtime.InteropServices.DllImport("user32.dll")]
 static extern bool IsIconic(IntPtr h);
 [System.Runtime.InteropServices.DllImport("user32.dll")]
 static extern IntPtr GetForegroundWindow();
 [ThreadStatic] static bool background;
 [ThreadStatic] static System.Windows.Rect bounds;
 static bool Usable(A item){
     var r=item.Current.BoundingRectangle;
     if(r.IsEmpty || r.Width<=0 || r.Height<=0)return false;
     if(!item.Current.IsOffscreen)return true;
     return background && bounds.Contains(r);
 }
 static readonly Condition AllowButton=new AndCondition(
     new PropertyCondition(A.ControlTypeProperty,ControlType.Button),
     new PropertyCondition(A.NameProperty,"Cho phép"));
 const string Prefix="Em xin phép dùng ";
 static readonly Condition CardFields=new OrCondition(
     new AndCondition(new PropertyCondition(A.NameProperty,"Từ chối"),new PropertyCondition(A.ControlTypeProperty,ControlType.Button)),
     new AndCondition(new PropertyCondition(A.ControlTypeProperty,ControlType.Text),new OrCondition(
         new PropertyCondition(A.NameProperty,Prefix+"Bash"),new PropertyCondition(A.NameProperty,Prefix+"Write"),
         new PropertyCondition(A.NameProperty,Prefix+"Codex Task"),new PropertyCondition(A.NameProperty,Prefix+"WebSearch"))));
 static A FindButton(A root,out bool duplicate,out bool header){
     header=false;
     duplicate=false;
     A hit=null;
     var nodes=root.FindAll(TreeScope.Descendants,new OrCondition(AllowButton,PendingNode));
     foreach(A n in nodes)if(n.Current.Name=="Cho phép" && n.Current.ControlType==ControlType.Button && Usable(n)){
         if(hit!=null){duplicate=true;return null;}
         hit=n;
     }
     if(hit==null)header=HeaderPending(root,nodes);
     return hit;
 }
 static string CardKind(A card){
     int rejects=0, titles=0;
     string label=null;
     foreach(A item in card.FindAll(TreeScope.Descendants,CardFields)){
         if(!Usable(item))continue;
         string name=item.Current.Name;
         if(name=="Từ chối")rejects++;
         else{titles++;label=name;}
     }
     if(rejects>1 || titles>1)return "";
     if(rejects!=1 || titles!=1 || label==null || !label.StartsWith(Prefix,StringComparison.Ordinal))return null;
     return label.Substring(Prefix.Length);
 }
 static bool UniqueTarget(int expected){
     var candidates=Process.GetProcessesByName("DOHAGI TECH");
     try{
         foreach(Process candidate in candidates)
             if(candidate.Id!=expected && candidate.MainWindowHandle!=IntPtr.Zero && RoomieWindow.Valid(candidate))return false;
         return true;
     }finally{foreach(var candidate in candidates)candidate.Dispose();}
 }
 Process known;
 Stopwatch discovery = new Stopwatch();
 Process Resolve(out bool duplicate){
     duplicate=false;
     if(known!=null && discovery.ElapsedMilliseconds<20000 && RoomieWindow.Valid(known))return known;
     if(known!=null){ known.Dispose(); known=null; }
     var candidates=Process.GetProcessesByName("DOHAGI TECH");
     Process match=null;
     try{
         foreach(Process candidate in candidates){
             if(candidate.MainWindowHandle==IntPtr.Zero || !RoomieWindow.Valid(candidate))continue;
             if(match!=null){duplicate=true;return null;}
             match=candidate;
         }
         known=match;
         discovery.Restart();
         return known;
     }finally{
         foreach(var candidate in candidates)if(!Object.ReferenceEquals(candidate,known))candidate.Dispose();
     }
 }
 string Scan(int v){
 try{
 if(Paused)return "Đang tạm dừng theo phiên Windows.";
 bool tooMany;
 Process p=Resolve(out tooMany);
 if(tooMany)return "Có nhiều cửa sổ RoomieHome. Tạm dừng.";
 if(p!=null){

 watchedPid=p.Id;
 IntPtr hwnd=p.MainWindowHandle;
 if(IsIconic(hwnd))return "RoomieHome đang thu nhỏ. Hãy mở cửa sổ rồi chuyển ứng dụng.";
 A root=A.FromHandle(hwnd);
 bounds=root.Current.BoundingRectangle;
 background=GetForegroundWindow()!=hwnd && !root.Current.IsOffscreen;
 string where=background?"Chạy nền • ":"";
 bool duplicate;
 bool header;
 A yes=FindButton(root,out duplicate,out header);
 if(duplicate)return "Có nhiều nút Cho phép. Chỉ để một yêu cầu hiển thị.";

 if(yes==null && pending!=null){
     try{if(pending.Current.IsEnabled && !pending.Current.IsOffscreen)return "Không xác định được một nút duy nhất. Đang chờ.";}
     catch(ElementNotAvailableException){}
     pending=null;
     taskNote=TimeNote("Nút cũ không còn hiển thị");
 }
 if(yes==null){last="";if(header)return PendingMessage;return where+"Đang chờ nút Cho phép trong RoomieHome…";}
 A card=yes;
 for(int i=0;i<6;i++){
 card=TreeWalker.RawViewWalker.GetParent(card);
 if(card==null || card.Equals(root) || card.Current.ControlType==ControlType.Document)break;
 string kind=CardKind(card);
 if(kind==null)continue;
 if(kind=="")return "Hộp thoại có nhiều yêu cầu. Bỏ qua.";
 bool task=kind=="Codex Task", web=kind=="WebSearch", write=kind=="Write";
 if(!task&&!web&&!write&&kind!="Bash")return "Loại yêu cầu không hỗ trợ.";
 if(v==0)return "Nhận diện "+kind+" (chỉ kiểm tra).";
 string id=kind+p.Id+":"+string.Join(".",yes.GetRuntimeId());
 if(last==id)return "Đang chờ yêu cầu mới. Không bấm lặp.";
 if(pending!=null){
     pending=null;
     taskNote=TimeNote("Đã chuyển sang yêu cầu khác");
 }
 if(write?!writeOn:web?!webOn:task?!CodexOn:active==0)return kind+" đang tắt. Cần duyệt thủ công.";

 if(!UniqueTarget(p.Id))return "Cửa sổ đã thay đổi. Đang kiểm tra lại.";
 discovery.Restart();
 if(!yes.Current.IsEnabled || !Usable(yes) || !RoomieWindow.Valid(p) || p.MainWindowHandle!=hwnd || IsIconic(hwnd))break;
 object pattern;
 if(!yes.TryGetCurrentPattern(InvokePattern.Pattern,out pattern))break;
 

 if(CardKind(card)!=kind)return "Yêu cầu vừa thay đổi. Bỏ qua.";
 if(closing || IsIconic(hwnd) || Paused || (active==0?-1:active)!=v || (write?!writeOn:web?!webOn:task?!CodexOn:active==0))return "Đã dừng";
 if(!Usable(yes) || yes.Current.Name!="Cho phép" || !yes.Current.IsEnabled)return "Nút đã thay đổi. Bỏ qua.";
 bool wasBack=GetForegroundWindow()!=hwnd;
 last=id; // Do not repeat a request when the provider returns an ambiguous failure.
 invoking=true;try{if(closing)return "Đã dừng";((InvokePattern)pattern).Invoke();}catch{if(task&&!continuous)CodexOn=false;return "Chưa rõ kết quả. Kiểm tra thủ công, không bấm lại."; }finally{invoking=false;}
 lastResult=TimeNote(kind+(wasBack?" • Gửi khi chạy nền":" • Gửi khi mở phía trước"));
 if(task){
     if(!continuous)CodexOn=false;
     pending=yes;
     taskNote=TimeNote("Đã gửi một lần, chờ xác nhận từ giao diện");
 }
 System.Threading.Interlocked.Increment(ref count);
 if(task)return "Codex Task • Đã gửi thao tác. Đang kiểm tra nút.";
 return "Đã gửi thao tác Cho phép lúc "+DateTime.Now.ToString("HH:mm:ss");
 }
 return "Chưa nhận diện chắc chắn yêu cầu. Bỏ qua.";
 }
 watchedPid=0;
 return "Chưa nhận diện RoomieHome. Kiểm tra tên cửa sổ và thư mục cài.";

 }catch(Exception ex){return "Giao diện thay đổi, thử lại • "+ex.HResult.ToString("X8");}
 }
 
 void UpdateUI(string msg){
 bool on=active!=0;
 int enabled=(on?1:0)+(CodexOn?1:0)+(webOn?1:0)+(writeOn?1:0);
 allOn.Visible=!(enabled==4 && continuous);
 allOff.Visible=enabled>0;
 modes.Text="Tùy chọn  ("+enabled+"/4)";
 writeItem.Checked=writeOn;
 toggle.Checked=on;
 codex.Checked=CodexOn&&!continuous;
 webItem.Checked=webOn;
 webItem.Text=webOn?"Tắt tự duyệt WebSearch":"Bật tự duyệt WebSearch";
 repeat.Checked=continuous;
 repeat.Text=continuous?"Tắt tự duyệt Codex Task liên tục":"Bật tự duyệt Codex Task liên tục";
 codex.Enabled=!continuous;
 details.Text=taskNote;
 resultLine.Text=lastResult;
 codex.Text=continuous?"Codex Task (1 lần)":pending!=null?"Hủy theo dõi thao tác vừa gửi":CodexOn?"Tắt tự duyệt Codex Task":"Bật tự duyệt Codex Task (1 lần)";
 var icon=enabled>0?SystemIcons.Information:SystemIcons.Application;
 if(tray.Icon!=icon)tray.Icon=icon;
 tray.Text="RMH • "+enabled+"/4 bật • "+count+" lần";
 toggle.Text=on?"Tắt tự duyệt Bash":"Bật tự duyệt Bash";
 total.Text="Đã bấm Cho phép "+count+" lần";
 status.Text=msg;
 }
 void Save(){
 try{
     string temp=state+"."+Guid.NewGuid().ToString("N")+".tmp";
     try{
         File.WriteAllText(temp,(active!=0&&!sessionBash?"1":"0")+"\n"+System.Threading.Interlocked.Read(ref count));
         if(File.Exists(state))File.Replace(temp,state,null);else File.Move(temp,state);
     }finally{if(File.Exists(temp))File.Delete(temp);}
 }
 catch{writeOn=webOn=false;SetCodex(false);taskNote=TimeNote("Dừng do lỗi ghi tệp trạng thái");active=0;UpdateUI("Không lưu được trạng thái, đã dừng.");if(!closing)Warn("RMH đã dừng tự duyệt. Kiểm tra quyền ghi thư mục và dung lượng ổ đĩa.");}
 }
 void ConfigureMenu(){
     var idle=new Timer{Interval=8000};
     EventHandler restart=delegate { idle.Stop(); if(menu.Visible)idle.Start(); };
     menu.Opened+=restart;
     menu.Closed+=delegate {idle.Stop();};
     menu.KeyDown+=delegate {restart(null,EventArgs.Empty);};
     Point previous=Cursor.Position;
     MouseEventHandler moved=delegate {
         Point now=Cursor.Position;
         if(now==previous)return;
         previous=now;
         restart(null,EventArgs.Empty);
     };
     menu.MouseMove+=moved;
     foreach(ToolStripItem item in menu.Items)item.MouseMove+=moved;
     idle.Tick+=delegate { if(modes.DropDown.Visible || logMenu.DropDown.Visible)return; idle.Stop(); menu.Close(); };
 }
 void Setup(bool silent){
 Microsoft.Win32.SystemEvents.SessionSwitch+=SessionChanged;
 Microsoft.Win32.SystemEvents.PowerModeChanged+=PowerChanged;
 Application.ApplicationExit+=delegate{
     Microsoft.Win32.SystemEvents.SessionSwitch-=SessionChanged;
     Microsoft.Win32.SystemEvents.PowerModeChanged-=PowerChanged;
 };
 if(File.Exists(state))try{
 var lines=File.ReadAllLines(state);
 if(long.TryParse(lines[1],out count)&&lines[0]=="1")active=++version;
 }catch{}
 startup.Checked=Equals(Microsoft.Win32.Registry.GetValue(key,"RoomieBashTray",null),command);
 startup.Click+=delegate{
 try{
 if(!startup.Checked)Microsoft.Win32.Registry.SetValue(key,"RoomieBashTray",command);
 else using(var k=Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run",true))k.DeleteValue("RoomieBashTray",false);
 startup.Checked=!startup.Checked;
 }catch(Exception e){MessageBox.Show(e.Message);}
 };
 toggle.Click+=delegate{
 sessionBash=false;
 if(active!=0)active=0;
 else{
 if(MessageBox.Show("Tự bấm Cho phép cho mọi yêu cầu Bash nhận diện được, kể cả lệnh xoá tệp hoặc gửi dữ liệu. Chế độ này được nhớ khi mở lại, cho đến khi anh tắt. Bật ngay?","RoomieBash",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
 active=++version;
 }
 UpdateUI(active==0&&!writeOn&&!webOn&&!CodexOn?"Đã tắt":"Đang kiểm tra…");Save();
 };
 codex.Click+=delegate{
     if(CodexOn||pending!=null)SetCodex(false);
     else {
         if(MessageBox.Show("RMH sẽ chờ và bấm Cho phép một lần cho Codex Task tiếp theo, kể cả khi chuyển cuộc trò chuyện. Tác vụ có thể xóa tệp hoặc gửi dữ liệu. Bật ngay?","Codex Task",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes){taskNote=TimeNote("Chưa xác nhận bật Codex Task");UpdateUI("Đã hủy");return;}
         SetCodex(true);
     }
     UpdateUI(active!=0||writeOn||webOn||CodexOn?"Đang kiểm tra…":"Đã tắt");
 };
 repeat.Click+=delegate{
     if(continuous)SetCodex(false);
     else {
         if(MessageBox.Show("Tự bấm Cho phép cho mọi Codex Task hiện ra trên RoomieHome đến khi tắt hoặc thoát RMH, kể cả khi chuyển dự án. Các tác vụ có thể xóa tệp, chạy chương trình hoặc gửi dữ liệu ra ngoài. Chỉ bật khi anh tin tưởng các tác vụ. Bật liên tục?","Codex Task",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
         continuous=true;
         CodexOn=true;
         taskNote=TimeNote("Codex Task liên tục đang bật");
     }
     UpdateUI(continuous?"Đang chờ Codex Task":"Đã tắt Codex Task liên tục");
 };
 webItem.Click+=delegate{
     if(webOn)webOn=false;
     else{
         if(MessageBox.Show("RMH sẽ bấm Cho phép cho từng yêu cầu WebSearch đến khi tắt hoặc thoát. Nội dung tìm kiếm có thể được gửi ra ngoài. Chỉ bật khi tin tưởng cuộc trò chuyện.","WebSearch",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
         webOn=true;
     }
     UpdateUI(webOn?"Đang chờ WebSearch":"WebSearch đã tắt");
 };
 allOn.Click+=delegate{
     if(MessageBox.Show("Tự bấm Cho phép cho Bash, Codex Task liên tục, WebSearch và Write đến khi tắt hoặc thoát RMH. Lệnh có thể ghi đè hoặc xóa tệp và gửi dữ liệu ra ngoài. Bật cả 4?","RMH • Bật tất cả",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
     SetAll(true);Save();
 };
 allOff.Click+=delegate{SetAll(false);Save();};
 writeItem.Click+=delegate{
     if(!writeOn && MessageBox.Show("Tự duyệt Write có thể ghi đè tệp. Bật đến khi tắt hoặc thoát RMH?","Write",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
     writeOn=!writeOn;
     UpdateUI(writeOn?"Đã bật Write":"Đã tắt Write");
 };
 modes.DropDownItems.AddRange(new ToolStripItem[]{toggle,codex,repeat,webItem,writeItem,new ToolStripSeparator(),startup});
 logMenu.DropDownItems.AddRange(new ToolStripItem[]{details,resultLine,status});
 menu.Items.AddRange(new ToolStripItem[]{allOn,allOff,modes,total,logMenu,new ToolStripSeparator()});
 InitHealth(); InitAlerts(); InitUpdates();
 menu.Items.Add("Tắt và thoát",null,Quit);
 ConfigureMenu();
 tray.ContextMenuStrip=menu;
 tray.MouseClick+=delegate(object sender,MouseEventArgs e){if(e.Button==MouseButtons.Left)menu.Show(Cursor.Position);};
 UpdateUI(active==0?"Đã tắt":"Đang kiểm tra…");
 tray.Visible=true;
 InitHome(silent);
 Application.ApplicationExit+=delegate{Listen(0);};
 timer.Interval=250;
 timer.Tick+=async delegate{
 if(openRequest.WaitOne(0))OpenHome();
 if(notifyLater&&!Paused&&!closing){notifyLater=false;ShowHome();}
 if(autoPending && available!=null && IdleForUpdate()){autoPending=false;await Install();return;}
 if(Paused){ObservePending(false);Observe(null,0);status.Text="Tạm dừng khi khóa, ngủ hoặc ngắt phiên.";return;}
 if(busy && !closing && !updating && !invoking && sinceScan.ElapsedMilliseconds>90000 && guard!=null && !guard.HasExited){
     closing=true;timer.Stop();Listen(0);Recovery.Log("Quét kẹt trên 90 giây. Khởi động lại.");tray.Dispose();ExitThread();return;
 }
 if(busy){if(!closing && !updating && sinceScan.ElapsedMilliseconds>30000)Observe("Quét bị kẹt hơn 30 giây. Kiểm tra RoomieHome và mở lại RMH nếu cần.",0);if(sinceScan.ElapsedMilliseconds>8000)status.Text="RoomieHome phản hồi chậm. Không gửi thêm thao tác.";return;}
 if(updating||closing)return;
 if(active==0&&!writeOn&&!webOn&&!CodexOn&&pending==null){ObservePending(false);Observe(null,0);Listen(0);return;}
 if(sinceScan.ElapsedMilliseconds < (changed?850:pendingSeen||pending!=null?1500:3000))return;
 sinceScan.Restart();
 changed=false;
 busy=true;int v=active==0?-1:active;long before=count;
 try{
 string msg=await Task.Run(()=>Scan(v));
 if(!closing && ((active==0?-1:active)==v || before!=count)){
 if(!Paused && !updating)ObservePending(msg==PendingMessage);
 if(!Paused && !updating)Observe(Issue(msg),msg.StartsWith("Chưa rõ kết quả")?0:30000);
 UpdateUI(DateTime.Now.ToString("HH:mm:ss")+" • "+msg);
 }
 if(!closing && before!=count)Save();
 }finally{sinceScan.Restart();busy=false;if(!closing)Listen(watchedPid);}
 };
 timer.Start();
 }
 static bool created;
 [STAThread]static void Main(string[] args){
 if(args.Length>0&&args[0]=="/watch"){Recovery.Watch(args);return;}
 Application.EnableVisualStyles();
 if(args.Length==1 && args[0]=="/test"){using(var output=new StreamWriter(Console.OpenStandardOutput(),new System.Text.UTF8Encoding(false)))output.WriteLine(new Helper().Scan(0));return;}
 using(instance=new System.Threading.Mutex(false,InstanceName,out created)){
 if(!created){if(SignalOpen())return;MessageBox.Show("Công cụ đã chạy. Xem khay hệ thống cạnh đồng hồ. Hãy đóng bản cũ trước.");return;}
 var h=new Helper();h.Setup(args.Length>0 && args[0]!="/setup");Ready(args);h.BeginHealth(args);Application.Run(h);
 }
 }
}