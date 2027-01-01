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

 Timer timer=new Timer();

 
 bool busy;
 volatile bool closing;
 async void Quit(object sender,EventArgs args){
     if(closing||updating)return;
     closing=true;StopGuard();timer.Stop();Listen(0);
     globOn=fetchOn=readOn=editOn=writeOn=webOn=false;SetCodex(false);active=0;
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
 volatile bool webOn, writeOn, editOn, readOn, fetchOn, globOn;
 ToolStripMenuItem globItem=new ToolStripMenuItem("Glob");
 ToolStripMenuItem fetchItem=new ToolStripMenuItem("WebFetch");
 bool ModeEnabled(string kind){
     if(StopExpired)return false;
     switch(kind){
         case "Glob":return globOn;
         case "WebFetch":return fetchOn;
         case "Read":return readOn;
         case "Edit":return editOn;
         case "Write":return writeOn;
         case "WebSearch":return webOn;
         case "Codex Task":return CodexOn;
         case "Bash":return active!=0;
         default:return false;
     }
 }
 ToolStripMenuItem readItem=new ToolStripMenuItem("Read");
 ToolStripMenuItem editItem=new ToolStripMenuItem("Edit");
 bool sessionBash;
 ToolStripMenuItem allOn=new ToolStripMenuItem("Bật tất cả"), allOff=new ToolStripMenuItem("Tắt tất cả");
 ToolStripMenuItem modes=new ToolStripMenuItem("Tùy chọn"), logMenu=new ToolStripMenuItem("Chi tiết"), writeItem=new ToolStripMenuItem("Write");
 void SetAll(bool enabled){
     if(enabled && active==0)sessionBash=true;
     if(!enabled)sessionBash=false;
     active=enabled?++version:0;
     if(!enabled){routeOn=false;routeItem.Checked=false;allowMinimized=false;minimizedItem.Checked=false;}
     globOn=fetchOn=readOn=editOn=webOn=writeOn=continuous=CodexOn=enabled;
     if(!enabled)pending=null;
     taskNote=TimeNote(enabled?"Bật cả 8 chế độ":"Đã tắt tất cả");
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
 [ThreadStatic] static bool background, minimized;
 volatile bool allowMinimized;
 ToolStripMenuItem minimizedItem=new ToolStripMenuItem("Duyệt cả khi thu nhỏ");
 [ThreadStatic] static System.Windows.Rect bounds;
 static bool Usable(A item){
     if(minimized)return item.Current.IsControlElement;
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
         new PropertyCondition(A.NameProperty,Prefix+"Bash"),new PropertyCondition(A.NameProperty,Prefix+"Write"),new PropertyCondition(A.NameProperty,Prefix+"Edit"),new PropertyCondition(A.NameProperty,Prefix+"Read"),new PropertyCondition(A.NameProperty,Prefix+"WebFetch"),new PropertyCondition(A.NameProperty,Prefix+"Glob"),
         new PropertyCondition(A.NameProperty,Prefix+"Codex Task"),new PropertyCondition(A.NameProperty,Prefix+"WebSearch"))));
 // Keep UIA identities for this helper session. An incomplete scan is not proof of dismissal.
 readonly System.Collections.Concurrent.ConcurrentDictionary<string,byte> sentButtons=new System.Collections.Concurrent.ConcurrentDictionary<string,byte>();
 static string ButtonKey(A node){return node.Current.ProcessId+":"+string.Join(".",node.GetRuntimeId());}
 System.Collections.Generic.List<A> FindButtons(A root,out bool header){
     var nodes=root.FindAll(TreeScope.Descendants,new OrCondition(AllowButton,PendingNode));
     var hits=new System.Collections.Generic.List<A>();
     foreach(A n in nodes){
         if(n.Current.Name!="Cho phép" || n.Current.ControlType!=ControlType.Button)continue;
         if(Usable(n))hits.Add(n);
     }
     header=hits.Count==0 && HeaderPending(root,nodes);
     return hits;
 }
 static bool OwnsButton(A card,A button){
     var local=card.FindAll(TreeScope.Descendants,AllowButton);
     return local.Count==1 && local[0].Equals(button);
 }
 bool AlreadySent(string[] keys){
     foreach(string key in keys)if(sentButtons.ContainsKey(key))return true;
     return false;
 }
 bool ReserveCard(string[] keys){
     lock(sentButtons){
         if(AlreadySent(keys))return false;
         foreach(string key in keys)sentButtons.TryAdd(key,0);
         return true;
     }
 }
 static string CardKind(A card,A button,out string[] keys){
     keys=null;
     A reject=null,title=null;
     int rejects=0, titles=0;
     string label=null;
     foreach(A item in card.FindAll(TreeScope.Descendants,CardFields)){
         if(!Usable(item))continue;
         string name=item.Current.Name;
         if(name=="Từ chối"){rejects++;reject=item;}
         else{titles++;label=name;title=item;}
     }
     if(rejects>1 || titles>1)return "";
     if(rejects!=1 || titles!=1 || label==null || !label.StartsWith(Prefix,StringComparison.Ordinal))return null;
     keys=new[]{ButtonKey(button),"card/"+ButtonKey(card),"title/"+ButtonKey(title),"reject/"+ButtonKey(reject)};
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
 [System.Runtime.InteropServices.DllImport("user32.dll")]
 static extern IntPtr SetThreadDpiAwarenessContext(IntPtr value);
 string Scan(int v){
     IntPtr previous=IntPtr.Zero;
     try{
         try{previous=SetThreadDpiAwarenessContext(new IntPtr(-4));}catch(EntryPointNotFoundException){}
         return ScanCore(v);
     }finally{if(previous!=IntPtr.Zero)SetThreadDpiAwarenessContext(previous);}
 }
 string ScanCore(int v){
 try{
 if(Paused)return "Đang tạm dừng theo phiên Windows.";
 bool tooMany;
 Process p=Resolve(out tooMany);
 if(tooMany)return "Có nhiều cửa sổ RoomieHome. Tạm dừng.";
 if(p!=null){

 watchedPid=p.Id;
 IntPtr hwnd=p.MainWindowHandle;
 minimized=IsIconic(hwnd);
 if(minimized && !allowMinimized && v!=0)return "RoomieHome đang thu nhỏ. Bật Duyệt cả khi thu nhỏ trong Tùy chọn.";
 A root=A.FromHandle(hwnd);
 bounds=root.Current.BoundingRectangle;
 background=GetForegroundWindow()!=hwnd;
 string where=background?"Chạy nền • ":"";
 bool header;
 var buttons=FindButtons(root,out header);
 if(v==0 && buttons.Count==0 && !minimized){
     ReadHeaders(root);int rows=0,blue=0,orange=0,callable=0;
     foreach(A row in root.FindAll(TreeScope.Descendants,new PropertyCondition(A.ControlTypeProperty,ControlType.Button))){
         if(!ChatButton(row))continue;
         rows++;
         if(!background){int color=RowMark(row,hwnd);if(color==1)blue++;if(color==2){orange++;object pat;if(row.TryGetCurrentPattern(InvokePattern.Pattern,out pat))callable++;}}
     }
     return "RMH "+ReleaseInfo.Current.ToString(3)+" • Không thấy nút Cho phép. Hàng chat nhận diện: "+rows+(background?". Đưa RoomieHome lên trước để kiểm tra màu.":". Hàng xanh: "+blue+". Chấm cam: "+orange+". Có thể gọi: "+callable+". Nhóm Chat mới: "+chatHeaders.Count+".");
 }
 if(v!=0 && (routeOn || visit!=null)){
     string nav=Navigate(root,hwnd,buttons.Count,header,v);
     if(nav!=null)return nav;
 }
 if(buttons.Count==0 && pending!=null){
     try{if(pending.Current.IsEnabled && !pending.Current.IsOffscreen)return "Không xác định được một nút duy nhất. Đang chờ.";}
     catch(ElementNotAvailableException){}
     pending=null;
     taskNote=TimeNote("Nút cũ không còn hiển thị");
 }
 if(buttons.Count==0){if(header)return PendingMessage;if(minimized)return "Thu nhỏ • Windows chưa cung cấp nút Cho phép.";return where+"Đang chờ nút Cho phép trong RoomieHome…";}
 string reason="Chưa nhận diện chắc chắn yêu cầu. Bỏ qua.";
 foreach(A yes in buttons){
 string id=ButtonKey(yes);
 if(sentButtons.ContainsKey(id)){reason="Đang chờ yêu cầu mới. Không bấm lặp.";continue;}
 if(!yes.Current.IsEnabled)continue;
 A card=yes;
 for(int i=0;i<16;i++){
 card=TreeWalker.RawViewWalker.GetParent(card);
 if(card==null || card.Equals(root) || card.Current.ControlType==ControlType.Document)break;
 string[] keys;
 string kind=CardKind(card,yes,out keys);
 if(kind==null)continue;
 if(kind=="" || !OwnsButton(card,yes)){reason="Hộp thoại có nhiều yêu cầu. Bỏ qua.";break;}
 
 if(AlreadySent(keys)){reason="Thẻ này đã được gửi. Không bấm lặp.";break;}
 bool read=kind=="Read", edit=kind=="Edit", task=kind=="Codex Task", web=kind=="WebSearch", write=kind=="Write";
 if(!read&&!edit&&!task&&!web&&!write&&kind!="Bash"&&kind!="WebFetch"&&kind!="Glob")return "Loại yêu cầu không hỗ trợ.";
 if(v!=0 && (!ModeEnabled(kind))){reason=kind+" đang tắt. Cần duyệt thủ công.";break;}
 if(v==0){
 object testPattern;
 return (minimized?"Thu nhỏ":background?"Chạy nền":"Đang mở")+" • Nhận diện "+kind+" • "+buttons.Count+" nút Cho phép. "+(yes.TryGetCurrentPattern(InvokePattern.Pattern,out testPattern)?"Có thể gọi trực tiếp qua UI Automation.":"Không có InvokePattern.");
 }


 if(pending!=null){
     pending=null;
     taskNote=TimeNote("Đã chuyển sang yêu cầu khác");
 }
 if(!ModeEnabled(kind))return kind+" đang tắt. Cần duyệt thủ công.";

 if(!UniqueTarget(p.Id))return "Cửa sổ đã thay đổi. Đang kiểm tra lại.";
 discovery.Restart();
 if(!yes.Current.IsEnabled || !Usable(yes) || !RoomieWindow.Valid(p) || p.MainWindowHandle!=hwnd || IsIconic(hwnd)!=minimized)break;
 object pattern;
 if(!yes.TryGetCurrentPattern(InvokePattern.Pattern,out pattern)){reason="Windows không hỗ trợ gọi trực tiếp nút này.";break;}
 

 string[] currentKeys;
 if(CardKind(card,yes,out currentKeys)!=kind || !OwnsButton(card,yes) || keys[0]!=id || !System.Linq.Enumerable.SequenceEqual(keys,currentKeys))return "Yêu cầu vừa thay đổi. Bỏ qua.";
 if(scheduling || (visit!=null && (!routeOn || !StillIdle(hwnd,visit.Input))) || closing || IsIconic(hwnd)!=minimized || (minimized&&!allowMinimized) || Paused || (active==0?-1:active)!=v || (!ModeEnabled(kind)))return "Đã dừng";
 if(!Usable(yes) || yes.Current.Name!="Cho phép" || !yes.Current.IsEnabled)return "Nút đã thay đổi. Bỏ qua.";
 bool wasBack=GetForegroundWindow()!=hwnd;
 // Reserve before Invoke, even if the provider later reports an ambiguous failure.
 if(!ReserveCard(keys))return "Đã gửi yêu cầu này. Không bấm lặp.";
 invoking=true;try{if(closing||scheduling||StopExpired)return "Đã dừng";((InvokePattern)pattern).Invoke();}catch{if(task&&!continuous)CodexOn=false;return "Chưa rõ kết quả. Kiểm tra thủ công, không bấm lại."; }finally{invoking=false;}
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
 }
 return reason;
 }
 watchedPid=0;
 return "Chưa nhận diện RoomieHome. Kiểm tra tên cửa sổ và thư mục cài.";

 }catch(Exception ex){return "Giao diện thay đổi, thử lại • "+ex.HResult.ToString("X8");}
 }
 
 void UpdateUI(string msg){
 var snapshot=CurrentModes();if((snapshot&Tools)!=0)remembered=snapshot;
 bool on=active!=0;
 int enabled=(on?1:0)+(CodexOn?1:0)+(webOn?1:0)+(writeOn?1:0)+(editOn?1:0)+(readOn?1:0)+(fetchOn?1:0)+(globOn?1:0);
 allOn.Visible=!(enabled==8 && continuous);
 if(enabled==0){StopAt=0;pauseMinutes=0;}
 allOff.Visible=enabled>0||routeOn;
 modes.Text="Tùy chọn  ("+enabled+"/8) • Chuyển chat "+(routeOn?"bật":"tắt");
 globItem.Checked=globOn;
 globItem.Text=globOn?"Tắt tự duyệt Glob":"Bật tự duyệt Glob";
 fetchItem.Checked=fetchOn;
 fetchItem.Text=fetchOn?"Tắt tự duyệt WebFetch":"Bật tự duyệt WebFetch";
 readItem.Checked=readOn;
 readItem.Text=readOn?"Tắt tự duyệt Read":"Bật tự duyệt Read";
 editItem.Checked=editOn;
 editItem.Text=editOn?"Tắt tự duyệt Edit":"Bật tự duyệt Edit";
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
 if(StopAt==0&&resumeAt==0)tray.Text="RMH • "+enabled+"/8 bật • "+count+" lần";
 toggle.Text=on?"Tắt tự duyệt Bash":"Bật tự duyệt Bash";
 total.Text="Đã bấm Cho phép "+count+" lần";
 status.Text=msg;TimerDisplay();
 }
 void Save(){
 try{
     string temp=state+"."+Guid.NewGuid().ToString("N")+".tmp";
     try{
         File.WriteAllText(temp,(active!=0&&!sessionBash&&StopAt==0?"1":"0")+"\n"+System.Threading.Interlocked.Read(ref count));
         if(File.Exists(state))File.Replace(temp,state,null);else File.Move(temp,state);
     }finally{if(File.Exists(temp))File.Delete(temp);}
 }
 catch{StopAt=0;resumeAt=0;scheduled=0;globOn=fetchOn=readOn=editOn=writeOn=webOn=false;SetCodex(false);taskNote=TimeNote("Dừng do lỗi ghi tệp trạng thái");active=0;UpdateUI("Không lưu được trạng thái, đã dừng.");if(!closing)Warn("RMH đã dừng tự duyệt. Kiểm tra quyền ghi thư mục và dung lượng ổ đĩa.");}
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
 UpdateUI(active==0&&!globOn&&!fetchOn&&!readOn&&!editOn&&!writeOn&&!webOn&&!CodexOn?"Đã tắt":"Đang kiểm tra…");Save();
 };
 codex.Click+=delegate{
     if(CodexOn||pending!=null)SetCodex(false);
     else {
         if(MessageBox.Show("RMH sẽ chờ và bấm Cho phép một lần cho Codex Task tiếp theo, kể cả khi chuyển cuộc trò chuyện. Tác vụ có thể xóa tệp hoặc gửi dữ liệu. Bật ngay?","Codex Task",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes){taskNote=TimeNote("Chưa xác nhận bật Codex Task");UpdateUI("Đã hủy");return;}
         SetCodex(true);
     }
     UpdateUI(active!=0||globOn||fetchOn||readOn||editOn||writeOn||webOn||CodexOn?"Đang kiểm tra…":"Đã tắt");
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
     if(MessageBox.Show("Tự bấm Cho phép cho Bash, Codex Task liên tục, WebSearch, WebFetch, Glob, Write, Edit và Read đến khi tắt hoặc thoát RMH. Lệnh có thể đọc, ghi đè hoặc xóa tệp và gửi dữ liệu ra ngoài. Bật cả 8?","RMH • Bật tất cả",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
     SetAll(true);Save();
 };
 allOff.Click+=delegate{SetAll(false);Save();};
 routeItem.Click+=delegate{
     if(!routeOn && MessageBox.Show("Khi RoomieHome ở phía trước và không thao tác "+DelayName(delayMs)+", chuyển tới chat có chấm cam, áp dụng các chế độ đã bật rồi quay lại? Chỉ bật khi tin tưởng mọi chat hiển thị.","RMH • Thử nghiệm",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
     routeOn=!routeOn;routeItem.Checked=routeOn;UpdateUI(routeOn?"Đã bật chuyển chat.":"Đã tắt chuyển chat.");
 };
 minimizedItem.Click+=delegate{
     if(!allowMinimized && MessageBox.Show("Thử gọi nút khi thu nhỏ cho các chế độ đã bật? Windows có thể chuyển tiêu điểm khi ứng dụng nhận lệnh. Chỉ dùng trong dự án tin cậy.","RMH",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
     allowMinimized=!allowMinimized;minimizedItem.Checked=allowMinimized;
 };
 globItem.Click+=delegate{
     if(!globOn && MessageBox.Show("Glob cho phép tìm tên và đường dẫn tệp theo mẫu, kể cả tên tệp riêng tư. Bật đến khi tắt hoặc thoát RMH?","Glob",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
     globOn=!globOn;
     UpdateUI(globOn?"Đã bật Glob":"Đã tắt Glob");
 };
 fetchItem.Click+=delegate{
     if(!fetchOn && MessageBox.Show("WebFetch cho phép trợ lý truy cập địa chỉ web, kể cả địa chỉ chứa dữ liệu riêng tư. Bật đến khi tắt hoặc thoát RMH?","WebFetch",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
     fetchOn=!fetchOn;
     UpdateUI(fetchOn?"Đã bật WebFetch":"Đã tắt WebFetch");
 };
 readItem.Click+=delegate{
     if(!readOn && MessageBox.Show("Read cho phép trợ lý đọc cả tệp có thông tin riêng tư. Bật tự duyệt đến khi tắt hoặc thoát RMH?","Read",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
     readOn=!readOn;
     UpdateUI(readOn?"Đã bật Read":"Đã tắt Read");
 };
 editItem.Click+=delegate{
     if(!editOn && MessageBox.Show("Edit có thể sửa nội dung tệp. Bật tự duyệt đến khi tắt hoặc thoát RMH?","Edit",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
     editOn=!editOn;
     UpdateUI(editOn?"Đã bật Edit":"Đã tắt Edit");
 };
 writeItem.Click+=delegate{
     if(!writeOn && MessageBox.Show("Tự duyệt Write có thể ghi đè tệp. Bật đến khi tắt hoặc thoát RMH?","Write",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
     writeOn=!writeOn;
     UpdateUI(writeOn?"Đã bật Write":"Đã tắt Write");
 };
 modes.DropDownItems.AddRange(new ToolStripItem[]{toggle,codex,repeat,webItem,fetchItem,globItem,writeItem,editItem,readItem,minimizedItem,routeItem,DelayMenu(),new ToolStripSeparator(),startup});
 logMenu.DropDownItems.AddRange(new ToolStripItem[]{details,resultLine,status});
 InitSchedule();
 menu.Items.AddRange(new ToolStripItem[]{allOn,allOff,modes,total,logMenu,new ToolStripSeparator()});
 var probe=new ToolStripMenuItem("Kiểm tra nhận diện sau 3 giây (không bấm)");
 probe.Click+=async delegate{
     if(updating||closing)return;
     if(active!=0||CodexOn||webOn||writeOn||editOn||readOn||fetchOn||globOn){MessageBox.Show("Chọn Tắt tất cả trước khi kiểm tra để tránh tự duyệt.","RMH");return;}
     if(busy){MessageBox.Show("Đang quét. Thử lại sau vài giây.","RMH");return;}
     busy=true;sinceScan.Restart();probe.Enabled=false;
     string result="Không đọc được cửa sổ.";
     try{await Task.Delay(3000);if(!closing)result=await Task.Run(()=>Scan(0));}
     finally{busy=false;sinceScan.Restart();if(!closing)probe.Enabled=true;}
     if(!closing)MessageBox.Show(result+"\nKhông gửi thao tác duyệt trong lần kiểm tra này.","RMH • Kiểm tra nhận diện");
 };
 menu.Items.Add(probe);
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
 if(StopAt!=0){if(StopDue(GetTickCount64()))return;TimerDisplay();}
 if(scheduling)return;
 if(openRequest.WaitOne(0))OpenHome();
 if(notifyLater)DeliverNotice(ShowReleaseNotice);
 if(resumeAt!=0&&!ResumeDue(GetTickCount64())){TimerDisplay();return;}

 if(CanAutoInstall(GetTickCount64())){autoPending=false;await Install();return;}
 if(Paused){ObservePending(false);Observe(null,0);status.Text="Tạm dừng khi khóa, ngủ hoặc ngắt phiên.";return;}
 if(busy && !closing && !updating && !invoking && sinceScan.ElapsedMilliseconds>90000 && guard!=null && !guard.HasExited){
     closing=true;timer.Stop();Listen(0);Recovery.Log("Quét kẹt trên 90 giây. Khởi động lại.");tray.Dispose();ExitThread();return;
 }
 if(busy){if(!closing && !updating && sinceScan.ElapsedMilliseconds>30000)Observe("Quét bị kẹt hơn 30 giây. Kiểm tra RoomieHome và mở lại RMH nếu cần.",0);if(sinceScan.ElapsedMilliseconds>8000)status.Text="RoomieHome phản hồi chậm. Không gửi thêm thao tác.";return;}
 if(updating||closing)return;
 if(active==0&&!globOn&&!fetchOn&&!readOn&&!editOn&&!writeOn&&!webOn&&!CodexOn&&visit==null&&pending==null){ObservePending(false);Observe(null,0);Listen(0);return;}
 int interval=changed?850:pendingSeen||pending!=null?1500:3000;
 if(routeOn)interval=Math.Min(interval,Math.Min(1000,delayMs));
 if(sinceScan.ElapsedMilliseconds < interval)return;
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
partial class Helper {
 static volatile int delayMs=1000;
 internal static int ParseDelay(string value){
     switch(value){case "500":return 500;case "3000":return 3000;case "5000":return 5000;default:return 1000;}
 }
 internal static bool WaitOver(uint elapsed,int delay){return elapsed>=(uint)delay;}
 static string DelayName(int n){return (n==500?"0,5":(n/1000).ToString())+" giây";}
 ToolStripMenuItem DelayMenu(){
     string path=Application.ExecutablePath+".delay";
     try{if(File.Exists(path))delayMs=ParseDelay(File.ReadAllText(path).Trim());}catch{delayMs=1000;}
     var group=new ToolStripMenuItem("Thời gian chờ chuyển chat • "+DelayName(delayMs));
     foreach(int n in new[]{500,1000,3000,5000}){
         int value=n;
         var item=new ToolStripMenuItem(DelayName(value)){Checked=value==delayMs};
         item.Click+=delegate{
             delayMs=value;
             foreach(ToolStripMenuItem option in group.DropDownItems)option.Checked=option==item;
             group.Text="Thời gian chờ chuyển chat • "+DelayName(value);
             try{File.WriteAllText(path,value.ToString());}catch{Warn("Chỉ áp dụng thời gian chờ cho phiên này vì không lưu được.");}
         };
         group.DropDownItems.Add(item);
     }
     return group;
 }
 volatile bool routeOn;
 ToolStripMenuItem routeItem=new ToolStripMenuItem("Chuyển chat có chấm cam (thử nghiệm)");
 struct InputStamp { public uint size,tick; }
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool GetLastInputInfo(ref InputStamp i);
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern IntPtr WindowFromPoint(Point p);
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern IntPtr GetAncestor(IntPtr h,uint f);
 static bool IdleInput(out uint tick){
     var i=new InputStamp{size=8};bool ok=GetLastInputInfo(ref i);tick=i.tick;
     return ok && WaitOver(unchecked((uint)Environment.TickCount-tick),delayMs);
 }
 static bool StillIdle(IntPtr h,uint tick){
     uint current;return GetForegroundWindow()==h&&IdleInput(out current)&&current==tick;
 }
 sealed class Visit {internal string From,To;internal uint Input;internal IntPtr Window;internal long Start;internal bool Seen;}
 volatile Visit visit;
 long nextRoute;
 internal static int Mark(Bitmap image){
     int blue=0,run=0,longest=0;
     for(int x=0;x<image.Width;x++){
         var c=image.GetPixel(x,0);
         if(c.B>80&&c.B-c.R>55&&c.B-c.G>25&&c.R<95)blue++;
         if(c.R>=230&&c.G>=123&&c.G<=184&&c.B<66)run++;else run=0;
         longest=Math.Max(longest,run);
     }
     if(blue*2>image.Width)return 1;
     return longest>=4 && longest<=32?2:0;
 }
 [ThreadStatic] static System.Collections.Generic.List<System.Windows.Rect> chatHeaders;
 static void ReadHeaders(A root){
     chatHeaders=new System.Collections.Generic.List<System.Windows.Rect>();
     var anchors=root.FindAll(TreeScope.Descendants,new AndCondition(
         new PropertyCondition(A.ControlTypeProperty,ControlType.Button),
         new OrCondition(new PropertyCondition(A.NameProperty,"Chat mới"),new PropertyCondition(A.NameProperty,"+ Chat mới"),new PropertyCondition(A.NameProperty,"+Chat mới"))));
     foreach(A a in anchors){
         var r=a.Current.BoundingRectangle;
         if(!r.IsEmpty && r.Height>=12 && r.Width>=60 && r.Left<bounds.Left+bounds.Width*.35 && bounds.Contains(r))chatHeaders.Add(r);
     }
 }
 internal static int Band(Bitmap image){
     int orange=0,blue=0;
     for(int y=0;y<image.Height;y++){
         using(var strip=image.Clone(new Rectangle(0,y,image.Width,1),image.PixelFormat)){
             int m=Mark(strip);
             if(m==1)blue++;
             if(m==2)orange++;
         }
     }
     if(blue>image.Height/2)return 1;
     return orange>=3?2:0;
 }
 static int RowMark(A button,IntPtr hwnd){
     var rect=button.Current.BoundingRectangle;
     if(rect.IsEmpty||rect.Height<12||rect.Height>160||rect.Width<48||rect.Width>bounds.Width*.45||
        rect.Left>bounds.Left+bounds.Width*.40||!bounds.Contains(rect)||button.Current.IsOffscreen)return 0;
     int w=(int)Math.Min(rect.Width,Math.Max(40,rect.Height*1.8));
     int x=(int)rect.Right-w,y=(int)(rect.Top+rect.Height/2);
     int half=Math.Min(10,(int)rect.Height/4);
     for(int k=0;k<w;k+=4)if(GetAncestor(WindowFromPoint(new Point(x+k,y)),2)!=hwnd)return 0;
     using(var bitmap=new Bitmap(w,2*half+1)){
         using(var g=Graphics.FromImage(bitmap))g.CopyFromScreen(x,y-half,0,0,bitmap.Size);
         return Band(bitmap);
     }
 }
 static bool ChatButton(A b){
     if(b==null||b.Current.ControlType!=ControlType.Button||!b.Current.IsEnabled)return false;
     var more=TreeWalker.RawViewWalker.GetNextSibling(b);
     if(more!=null&&more.Current.ControlType==ControlType.Button&&
          (more.Current.Name=="Tuỳ chọn cuộc chat"||more.Current.Name=="Tùy chọn cuộc chat"))return true;
     if(chatHeaders==null||b.Current.IsOffscreen||b.Current.Name.TrimStart('+',' ')=="Chat mới")return false;
     var box=b.Current.BoundingRectangle;
     if(box.IsEmpty||!bounds.Contains(box))return false;
     foreach(var anchor in chatHeaders){
         if(box.Top>=anchor.Bottom-1 && box.Top-anchor.Bottom<anchor.Height*18 &&
            Math.Abs(box.Left-anchor.Left)<=anchor.Height*.6 && box.Width>=anchor.Width*.68 &&
            box.Width<=anchor.Width*1.12 && box.Height>=anchor.Height*.55 && box.Height<=anchor.Height*1.6)
             return true;
     }
     return false;
 }
 static bool OpenRow(A row,IntPtr hwnd,uint stamp,int mark){
     object pattern;
     if(!ChatButton(row)||!row.TryGetCurrentPattern(InvokePattern.Pattern,out pattern)||
        RowMark(row,hwnd)!=mark||!StillIdle(hwnd,stamp))return false;
     ((InvokePattern)pattern).Invoke();return true;
 }
 string Navigate(A root,IntPtr hwnd,int buttons,bool header,int v){
     var trip=visit;uint stamp;long now=uptime.ElapsedMilliseconds;
     if(trip==null && (!routeOn||buttons!=0||header||pending!=null||now<nextRoute))return null;
     if(!routeOn||!IdleInput(out stamp)||GetForegroundWindow()!=hwnd||minimized||
         (trip!=null&&(trip.Input!=stamp||trip.Window!=hwnd))){
         visit=null;nextRoute=now;return trip==null?(minimized?"Đang thu nhỏ. Chưa chuyển chat.":GetForegroundWindow()!=hwnd?"Chờ RoomieHome ở phía trước để chuyển chat.":"Chờ ngừng thao tác để chuyển chat."):"Dừng chuyển chat vì cửa sổ hoặc thao tác đã đổi.";
     }
     ReadHeaders(root);
     A selected=null,dest=null,original=null;
     var rows=root.FindAll(TreeScope.Descendants,new PropertyCondition(A.ControlTypeProperty,ControlType.Button));
     foreach(A row in rows){
         var r=row.Current.BoundingRectangle;
         if(r.IsEmpty||r.Left>bounds.Left+bounds.Width*.4||!ChatButton(row))continue;
         string key=ButtonKey(row);
         if(trip!=null&&key==trip.From)original=row;
         int mark=RowMark(row,hwnd);
         if(mark==1){
             if(selected!=null)return "Không xác định được chat đang chọn.";
             selected=row;
         }else if(mark==2&&dest==null)dest=row;
     }
     if(!routeOn||closing||scheduling||StopExpired||Paused||(active==0?-1:active)!=v||!StillIdle(hwnd,stamp))return "Dừng chuyển chat.";
     if(trip==null){
         nextRoute=now+delayMs;
         if(selected==null)return "Không thấy dòng chat đang chọn. Kiểm tra thanh bên.";
         if(dest==null)return "Không thấy chấm cam tại hàng chat đang hiển thị.";
         visit=new Visit{From=ButtonKey(selected),To=ButtonKey(dest),Input=stamp,Window=hwnd,Start=now};
         if(!OpenRow(dest,hwnd,stamp,2)){visit=null;return "Không gọi được nút chat qua Windows.";}
         return "Kiểm tra chat có chấm cam.";
     }
     if(selected==null||ButtonKey(selected)!=trip.To){
         if(now-trip.Start>8000){visit=null;nextRoute=now+30000;}
         return "Chưa xác nhận được chat đích. Không bấm.";
     }
     if(buttons!=0 && now-trip.Start<60000){trip.Seen=true;return null;}
     if(buttons!=0)nextRoute=now+120000;
     if(!trip.Seen&&now-trip.Start<8000)return "Đợi chat mở yêu cầu.";
     visit=null;nextRoute=Math.Max(nextRoute,now+(trip.Seen?delayMs:30000));
     if(original!=null&&OpenRow(original,hwnd,stamp,0))return "Đã gửi thao tác quay lại chat cũ.";
     return "Không xác định được chat cũ. Không chuyển.";
 }
}

partial class Helper {
 [Flags] enum ResumeMode { None=0,Bash=1,Codex=2,Search=4,Fetch=8,Write=16,Edit=32,Read=64,Glob=128,Repeat=256,Route=512,Minimized=1024 }
 const ResumeMode Tools=(ResumeMode)255;
 ResumeMode remembered,scheduled;
 long resumeAt;
 volatile bool scheduling;
 readonly ToolStripMenuItem scheduleItem=new ToolStripMenuItem("Hẹn bật lại…");
 readonly ToolStripMenuItem cancelItem=new ToolStripMenuItem("Hủy hẹn và giữ tắt");
 readonly ToolStripMenuItem resumeItem=new ToolStripMenuItem("Bật lại ngay");
 Button scheduleButton;
 [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern long GetTickCount64();
 ResumeMode CurrentModes(){
     return (active!=0?ResumeMode.Bash:0)|(CodexOn?ResumeMode.Codex:0)|
        (CodexOn&&continuous?ResumeMode.Repeat:0)|(webOn?ResumeMode.Search:0)|
        (globOn?ResumeMode.Glob:0)|(fetchOn?ResumeMode.Fetch:0)|(writeOn?ResumeMode.Write:0)|(editOn?ResumeMode.Edit:0)|
        (readOn?ResumeMode.Read:0)|(routeOn?ResumeMode.Route:0)|(allowMinimized?ResumeMode.Minimized:0);
 }
 long stopAt;
 int pauseMinutes;
 long StopAt {get{return System.Threading.Interlocked.Read(ref stopAt);}set{System.Threading.Interlocked.Exchange(ref stopAt,value);}}
 bool StopExpired {get{long at=StopAt;return at!=0&&GetTickCount64()>=at;}}
 readonly ToolStripMenuItem stopItem=new ToolStripMenuItem("Hẹn tắt…");
 readonly ToolStripMenuItem remainingItem=new ToolStripMenuItem{Enabled=false};
 static string Duration(long ms){
     long seconds=(Math.Max(0,ms)+999)/1000;
     return String.Format("{0:00}:{1:00}:{2:00}",seconds/3600,seconds/60%60,seconds%60);
 }
 void TimerDisplay(){
     bool waiting=resumeAt!=0,stopping=StopAt!=0,running=(CurrentModes()&Tools)!=0;
     bool timed=waiting||stopping;
     long ms=Math.Max(0,(stopping?StopAt:resumeAt)-GetTickCount64());
     string action=stopping?"Tắt":"Bật lại";
     string remaining=action+" sau "+Duration(ms);
     if(waiting&&ms==0)remaining="Chờ phiên Windows sẵn sàng";
     cancelItem.Visible=remainingItem.Visible=timed;resumeItem.Visible=waiting;
     cancelItem.Text=stopping?(pauseMinutes>0?"Hủy cả hai lịch":"Hủy hẹn tắt"):"Hủy hẹn và giữ tắt";
     if(stopping&&pauseMinutes>0)remaining+=" • nghỉ "+pauseMinutes+" phút";
     remainingItem.Text=remaining;
     allOn.Enabled=modes.Enabled=!waiting;
     scheduleItem.Text=waiting?"Đổi giờ bật lại…":"Hẹn bật lại…";
     stopItem.Text=stopping?"Đổi giờ tắt…":"Hẹn tắt…";
     stopItem.Enabled=running&&!updating;
     scheduleItem.Enabled=!stopping&&!updating;
     if(timed && tray.Text!="RMH • "+remaining)tray.Text="RMH • "+remaining;
     if(home==null||home.IsDisposed)return;
     stateLabel.Text=running?"●   Tự duyệt đang bật":"○   Tự duyệt đang tắt";
     stateLabel.ForeColor=running?Color.Teal:Color.SlateGray;
     scheduleButton.Enabled=scheduleItem.Enabled;
     scheduleButton.BackColor=scheduleButton.Enabled?Color.FromArgb(31,83,180):Color.FromArgb(232,239,250);
     scheduleButton.Text=waiting?"Đổi giờ bật lại":"Hẹn bật lại";
     stopButton.Enabled=stopItem.Enabled;
     stopButton.BackColor=stopButton.Enabled?Color.FromArgb(255,235,221):Color.FromArgb(241,243,247);
     stopButton.Text=stopping?"Đổi giờ tắt":"Hẹn tắt";
     cancelButton.Visible=timed;cancelButton.Text=cancelItem.Text;
     actionLabel.ForeColor=stopping?Color.PeachPuff:Color.Aquamarine;
     actionLabel.Text=timed?(stopping?"TẮT TỰ DUYỆT SAU":"BẬT LẠI SAU"):"HẸN GIỜ";
     clockLabel.Text=timed?Duration(ms):"Chưa đặt hẹn";
     string dueText=timed?(ms==0?"Đã đến giờ • Đang chờ xử lý":action+" lúc "+DateTime.Now.AddMilliseconds(ms).ToString("HH:mm:ss  •  dd/MM/yyyy")):
         (running?"Chọn Hẹn tắt để giới hạn thời gian tự duyệt.":"Bật tự duyệt trong Tùy chọn để hẹn tắt.");
     if(stopping&&pauseMinutes>0)dueText+="\nBật lại sau khi nghỉ "+pauseMinutes+" phút.";
     dueLabel.Text=dueText;

 }
 void ScheduleStop(int minutes,long now,int pause=0){
     if(pause<0||minutes<1||resumeAt!=0||(CurrentModes()&Tools)==0)throw new InvalidOperationException();
     pauseMinutes=pause;
     StopAt=now+minutes*60000L;
     Save();RefreshHome();TimerDisplay();
 }
 bool StopDue(long now){
     if(StopAt==0||now<StopAt)return false;
     var modesAtStop=CurrentModes();
     if(pauseMinutes>0&&(modesAtStop&Tools)!=0){
         scheduled=remembered=modesAtStop;
         resumeAt=now+pauseMinutes*60000L;
     }
     visit=null;SetAll(false);Save();
     UpdateUI("Đã tắt tự duyệt theo lịch.");RefreshHome();return true;
 }
 void SetSchedule(ResumeMode plan,int minutes,long now){
     if(StopAt!=0)throw new InvalidOperationException();
     if((plan&Tools)==0 || minutes<1)throw new ArgumentOutOfRangeException();
     scheduled=plan;remembered=plan;resumeAt=now+minutes*60000L;
     visit=null;SetAll(false);Save();
     RefreshHome();TimerDisplay();
 }
 void CancelSchedule(){
     if(StopAt!=0){
         pauseMinutes=0;
         if(StopDue(GetTickCount64()))return;
         StopAt=0;Save();UpdateUI("Đã hủy hẹn tắt.");RefreshHome();return;
     }
     resumeAt=0;scheduled=0;
     SetAll(false);UpdateUI("Đã hủy hẹn, tự duyệt vẫn tắt.");RefreshHome();TimerDisplay();
 }
 bool ResumeDue(long now){
     if(resumeAt==0||now<resumeAt||Paused||busy||scheduling||closing||updating)return false;
     var plan=scheduled;scheduled=0;resumeAt=0;
     sessionBash=plan.HasFlag(ResumeMode.Bash);active=sessionBash?++version:0;
     CodexOn=plan.HasFlag(ResumeMode.Codex);continuous=CodexOn&&plan.HasFlag(ResumeMode.Repeat);
     webOn=plan.HasFlag(ResumeMode.Search);fetchOn=plan.HasFlag(ResumeMode.Fetch);globOn=plan.HasFlag(ResumeMode.Glob);
     writeOn=plan.HasFlag(ResumeMode.Write);editOn=plan.HasFlag(ResumeMode.Edit);readOn=plan.HasFlag(ResumeMode.Read);
     routeItem.Checked=routeOn=plan.HasFlag(ResumeMode.Route);
     minimizedItem.Checked=allowMinimized=plan.HasFlag(ResumeMode.Minimized);
     taskNote=TimeNote("Bật lại theo lịch");UpdateUI(taskNote);RefreshHome();TimerDisplay();
     Recovery.Log("Bật lại theo lịch");return true;
 }
 void InitSchedule(){
     menu.Items.Insert(0,scheduleItem);menu.Items.Insert(1,resumeItem);menu.Items.Insert(2,cancelItem);
     menu.Items.Insert(0,remainingItem);menu.Items.Insert(2,stopItem);
     stopItem.Click+=delegate{PickTime(true);};
     scheduleItem.Click+=delegate{PickTime();};
     cancelItem.Click+=delegate{CancelSchedule();};
     resumeItem.Click+=delegate{if(!ResumeDue(long.MaxValue))MessageBox.Show("Chưa thể bật lại. Hãy thử khi phiên Windows sẵn sàng.","RMH");};
     TimerDisplay();
 }
 void PickTime(bool stop=false){
     if(stop?((CurrentModes()&Tools)==0):StopAt!=0)return;
     if(scheduling||updating||closing)return;
     if(invoking){MessageBox.Show("Đang gửi thao tác. Hãy thử lại sau khi hoàn tất.","RMH");return;}
     scheduling=true;
     try{
         var initial=CurrentModes();
         if(resumeAt!=0)initial=scheduled;
         else if((initial&Tools)==0)initial=remembered&~(ResumeMode.Route|ResumeMode.Minimized);
         using(var f=new Form{Text=stop?"RMH • Hẹn tắt":"RMH • Hẹn bật lại",BackColor=Color.White,StartPosition=FormStartPosition.CenterScreen,ClientSize=new Size(448,stop?325:505),AutoScaleMode=AutoScaleMode.Dpi,Font=new Font("Segoe UI",10),FormBorderStyle=FormBorderStyle.FixedDialog,MinimizeBox=false,MaximizeBox=false}){
             f.SuspendLayout();
             var minutes=new NumericUpDown{Minimum=1,Maximum=int.MaxValue,Value=15};
             long previousDeadline=stop?StopAt:resumeAt;
             if(previousDeadline>0)minutes.Value=Math.Max(1,(previousDeadline-GetTickCount64()+59999)/60000);
             minutes.SetBounds(154,18,175,30);
             f.Controls.Add(new Label{Text=stop?"Tắt sau (phút)":"Bật lại sau (phút)",Left=18,Top=21,Width=134});
             f.Controls.Add(minutes);
             int x=18;
             foreach(int preset in new[]{5,15,30,60}){
                 int n=preset;
                 var b=new Button{Text=n+" phút",Left=x,Top=55,Width=96,Height=34};
                 b.Click+=delegate{minutes.Value=n;};f.Controls.Add(b);x+=104;
             }
             f.Controls.Add(new Label{Text=stop?"Đến giờ, RMH tắt tất cả chế độ tự duyệt và tiếp tục chạy nền. Thoát hẳn RMH sẽ hủy lịch.":"Chế độ sẽ bật lại",Left=18,Top=103,Width=stop?407:240,Height=stop?55:25});
             CheckBox restart=null;
             NumericUpDown pause=null;
             if(stop){
                 restart=new CheckBox{Text="Tự bật lại sau khi tắt (phút)",Checked=pauseMinutes>0,Left=18,Top=159,Width=247,Height=32};
                 pause=new NumericUpDown{Minimum=1,Maximum=int.MaxValue,Value=pauseMinutes>0?pauseMinutes:60,Enabled=restart.Checked};
                 pause.SetBounds(270,161,158,30);
                 restart.CheckedChanged+=delegate{pause.Enabled=restart.Checked;};
                 f.Controls.AddRange(new Control[]{restart,pause,new Label{Text="Thời gian nghỉ tính từ lúc tắt. RMH sẽ bật lại các chế độ đang dùng ngay trước lúc tắt.",Left=18,Top=203,Width=408,Height=56,ForeColor=Color.DimGray}});
             }
             var choices=new CheckedListBox{CheckOnClick=true,Left=18,Top=134,Width=410,Height=230,IntegralHeight=false};
             string[] names={"Bash","Codex Task","WebSearch","WebFetch","Write","Edit","Read","Glob","Codex Task liên tục (cần chọn Codex Task)","Chuyển chat có chấm cam","Duyệt cả khi thu nhỏ"};
             for(int i=0;i<names.Length;i++)choices.Items.Add(names[i],((int)initial&(1<<i))!=0);
             if(!stop){
                 var select=ActionButton("",280,95,148,Color.FromArgb(232,239,250),Color.FromArgb(25,61,123));
                 select.Height=33;
                 Action<int> showSelection=n=>select.Text=n==choices.Items.Count?"Bỏ chọn tất cả":"Chọn tất cả";
                 showSelection(choices.CheckedItems.Count);
                 choices.ItemCheck+=delegate(object sender,ItemCheckEventArgs e){
                     // ItemCheck fires before CheckedItems reflects the change.
                     showSelection(choices.CheckedItems.Count+(e.NewValue==CheckState.Checked?1:0)-(e.CurrentValue==CheckState.Checked?1:0));
                 };
                 select.Click+=delegate{
                     bool check=choices.CheckedItems.Count!=choices.Items.Count;
                     for(int i=0;i<choices.Items.Count;i++)choices.SetItemChecked(i,check);
                 };
                 f.Controls.AddRange(new Control[]{select,choices});
             }else choices.Dispose();
             if(!stop)f.Controls.Add(new Label{Text="Đặt hẹn sẽ tạm dừng tự duyệt ngay. Khi bật lại, lệnh có thể đọc, sửa, xóa hoặc gửi dữ liệu. Chỉ chọn chế độ cho chat tin cậy. Thoát RMH sẽ hủy hẹn.",Left=18,Top=370,Width=410,Height=76});
             var ok=ActionButton(stop?"Hẹn tắt":"Đặt hẹn",287,stop?264:448,140,Color.FromArgb(31,83,180),Color.White);
             var back=new Button{Text="Quay lại",Left=145,Top=stop?264:448,Width=133,Height=38,DialogResult=DialogResult.Cancel};
             f.Controls.AddRange(new Control[]{back,ok});f.CancelButton=back;
             ok.Click+=delegate{
                 if(stop){
                     if(!closing&&!updating&&(CurrentModes()&Tools)!=0)ScheduleStop((int)minutes.Value,GetTickCount64(),restart.Checked?(int)pause.Value:0);
                     f.Close();return;
                 }
                 ResumeMode plan=0;foreach(int i in choices.CheckedIndices)plan|=(ResumeMode)(1<<i);
                 if((plan&Tools)==0 || (plan.HasFlag(ResumeMode.Repeat)&&!plan.HasFlag(ResumeMode.Codex))){
                     MessageBox.Show(f,"Chọn ít nhất một công cụ. Nếu muốn duyệt liên tục, chọn cả Codex Task.","RMH");return;
                 }
                 if(!closing&&!updating)SetSchedule(plan,(int)minutes.Value,GetTickCount64());
                 f.Close();
             };
             f.AutoScaleDimensions=new SizeF(96,96);f.ResumeLayout(true);
             f.ShowDialog();
         }
     }finally{scheduling=false;}
 }
}
