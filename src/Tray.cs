using System;
using System.Windows.Forms;
using System.Windows.Automation;
using System.Diagnostics;
using System.IO;
using System.Drawing;
using System.Threading.Tasks;
using A=System.Windows.Automation.AutomationElement;
class Helper:ApplicationContext {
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
 static A Find(A root,string name,ControlType type){
 var cond=new AndCondition(new PropertyCondition(A.NameProperty,name),new PropertyCondition(A.ControlTypeProperty,type));
 var nodes=root.FindAll(TreeScope.Descendants,cond);
 A hit=null;
 foreach(A n in nodes)if(!n.Current.IsOffscreen && !n.Current.BoundingRectangle.IsEmpty){
 if(hit!=null)return null;
 hit=n;
 }
 return hit;
 }
 static bool Valid(Process p){
 p.Refresh();
 return p.MainWindowTitle=="RoomieHome — DOHAGI TECH" && string.Equals(p.MainModule.FileName,Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),@"Programs\dohagi-tech\DOHAGI TECH.exe"),StringComparison.OrdinalIgnoreCase);
 }
 string Scan(int v){
 try{
 if(Paused)return "Đang tạm dừng theo phiên Windows.";
 if(v!=0 && pending!=null){
     A button=pending;
     try{
         if(button!=null && !button.Current.IsOffscreen && button.Current.IsEnabled)
             return "Đã gửi một lần, đang chờ nút biến mất. Không bấm lặp.";
     }catch(ElementNotAvailableException){}
     if(pending==button && button!=null){
         pending=null;
         last="";
         taskNote=TimeNote("Đã gửi một lần, nút không còn khả dụng");
         return continuous?"Đang chờ Codex Task tiếp theo.":"Codex Task • Đã kết thúc lượt.";
     }
 }
 foreach(Process p in Process.GetProcessesByName("DOHAGI TECH")){
 if(p.MainWindowHandle==IntPtr.Zero || !Valid(p))continue;
 A root=A.FromHandle(p.MainWindowHandle);
 A yes=Find(root,"Cho phép",ControlType.Button);
 if(yes==null)last="";
 if(yes==null)return "Đang chờ nút Cho phép trong RoomieHome…";
 A card=yes;
 for(int i=0;i<6;i++){
 card=TreeWalker.RawViewWalker.GetParent(card);
 if(card==null || card.Equals(root) || card.Current.ControlType==ControlType.Document)break;
 if(Find(card,"Từ chối",ControlType.Button)==null)continue;
 bool task=Find(card,"Em xin phép dùng Codex Task",ControlType.Text)!=null;
 bool bash=Find(card,"Em xin phép dùng Bash",ControlType.Text)!=null;
 if(!task && !bash)continue;
 if(task && bash)return "Có nhiều loại yêu cầu. Bỏ qua.";
 string kind=task?"Codex Task":"Bash";
 if(v==0)return "Nhận diện "+kind+" (chỉ kiểm tra).";
 if(task?!CodexOn:active==0)return kind+" đang tắt. Cần duyệt thủ công.";
 if(!yes.Current.IsEnabled || yes.Current.IsOffscreen || !Valid(p))break;
 object pattern;
 if(!yes.TryGetCurrentPattern(InvokePattern.Pattern,out pattern))break;
 
 string id=kind+p.Id+":"+string.Join(".",yes.GetRuntimeId());
 if(last==id)return "Đã bấm, đang chờ yêu cầu đổi.";
 if(Paused || (active==0?-1:active)!=v || (task?!CodexOn:active==0))return "Đã dừng";
 ((InvokePattern)pattern).Invoke();
 if(task){
     if(!continuous)CodexOn=false;
     pending=yes;
     taskNote=TimeNote("Đã gửi một lần, chờ xác nhận từ giao diện");
 }
 last=id;
 System.Threading.Interlocked.Increment(ref count);
 if(task)return "Codex Task • Đã gửi thao tác. Đang kiểm tra nút.";
 return "Đã gửi thao tác Cho phép lúc "+DateTime.Now.ToString("HH:mm:ss");
 }
 return "Chưa nhận diện chắc chắn yêu cầu. Bỏ qua.";
 }
 return "Chưa thấy cửa sổ RoomieHome.";
 }catch{return "Không đọc được giao diện. Sẽ thử lại.";}
 }
 
 void UpdateUI(string msg){
 bool on=active!=0;
 repeat.Checked=continuous;
 repeat.Text=continuous?"Tắt tự duyệt Codex Task liên tục":"Bật tự duyệt Codex Task liên tục";
 codex.Enabled=!continuous;
 details.Text=taskNote;
 codex.Text=continuous?"Codex Task (1 lần)":pending!=null?"Hủy theo dõi thao tác vừa gửi":CodexOn?"Tắt tự duyệt Codex Task":"Bật tự duyệt Codex Task (1 lần)";
 tray.Icon=(on||CodexOn)?SystemIcons.Information:SystemIcons.Application;
 tray.Text="RMH • Bash "+(on?"BẬT":"TẮT")+" • Codex "+(continuous?"LIÊN TỤC":pending!=null?"KIỂM TRA":CodexOn?"CHỜ":"TẮT")+" • "+count+" lần";
 toggle.Text=on?"Tắt tự duyệt Bash":"Bật tự duyệt Bash";
 total.Text="Đã bấm Cho phép "+count+" lần";
 status.Text=msg;
 }
 void Save(){
 try{File.WriteAllText(state,(active!=0?"1":"0")+"\n"+count);}
 catch{SetCodex(false);taskNote=TimeNote("Dừng do lỗi ghi tệp trạng thái");active=0;UpdateUI("Không lưu được trạng thái, đã dừng.");}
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
     idle.Tick+=delegate { idle.Stop(); menu.Close(); };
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
 if(active!=0)active=0;
 else{
 if(MessageBox.Show("Tự bấm Cho phép cho mọi yêu cầu Bash nhận diện được, kể cả lệnh xoá tệp hoặc gửi dữ liệu. Chế độ này được nhớ khi mở lại, cho đến khi anh tắt. Bật ngay?","RoomieBash",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
 active=++version;
 }
 UpdateUI(active==0&&!CodexOn?"Đã tắt":"Đang kiểm tra…");Save();
 };
 codex.Click+=delegate{
     if(CodexOn||pending!=null)SetCodex(false);
     else {
         if(MessageBox.Show("RMH sẽ chờ và bấm Cho phép một lần cho Codex Task tiếp theo, kể cả khi chuyển cuộc trò chuyện. Tác vụ có thể xóa tệp hoặc gửi dữ liệu. Bật ngay?","Codex Task",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes){taskNote=TimeNote("Chưa xác nhận bật Codex Task");UpdateUI("Đã hủy");return;}
         SetCodex(true);
     }
     UpdateUI(active!=0||CodexOn?"Đang kiểm tra…":"Đã tắt");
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
 menu.Items.AddRange(new ToolStripItem[]{toggle,codex,repeat,details,total,status,new ToolStripSeparator(),startup});
 menu.Items.Add("Tắt và thoát",null,delegate{SetCodex(false);active=0;Save();tray.Visible=false;tray.Dispose();ExitThread();});
 ConfigureMenu();
 tray.ContextMenuStrip=menu;
 tray.MouseClick+=delegate(object sender,MouseEventArgs e){if(e.Button==MouseButtons.Left)menu.Show(Cursor.Position);};
 UpdateUI(active==0?"Đã tắt":"Đang kiểm tra…");
 tray.Visible=true;
 if(!silent)menu.Show(Cursor.Position);
 timer.Interval=3000;
 timer.Tick+=async delegate{
 timer.Interval=(CodexOn||pending!=null)?1500:3000;
 if(Paused||busy||(active==0&&!CodexOn&&pending==null))return;
 busy=true;int v=active==0?-1:active;long before=count;
 string msg=await Task.Run(()=>Scan(v));
 if((active==0?-1:active)==v || before!=count){
 UpdateUI(msg);
 }
 if(before!=count)Save();
 busy=false;
 };
 timer.Start();
 }
 static bool created;
 [STAThread]static void Main(string[] args){
 Application.EnableVisualStyles();
 if(args.Length==1 && args[0]=="/test"){using(var output=new StreamWriter(Console.OpenStandardOutput(),new System.Text.UTF8Encoding(false)))output.WriteLine(new Helper().Scan(0));return;}
 using(var m=new System.Threading.Mutex(true,"RoomieHomeBashHelperLocal",out created)){
 if(!created){MessageBox.Show("Công cụ đã chạy. Xem khay hệ thống cạnh đồng hồ. Hãy đóng bản cũ trước.");return;}
 var h=new Helper();h.Setup(args.Length>0);Application.Run(h);
 }
 }
}
