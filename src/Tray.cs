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
 Timer expiry=new Timer{Interval=5000};
 
 bool busy;
 ToolStripMenuItem codex=new ToolStripMenuItem();
 long codexUntil;
 bool CodexOn { get { return Stopwatch.GetTimestamp()<System.Threading.Interlocked.Read(ref codexUntil); } }
 void SetCodex(bool enable){
     expiry.Stop();
     if(enable)expiry.Start();
     System.Threading.Interlocked.Exchange(ref codexUntil,enable?Stopwatch.GetTimestamp()+5L*Stopwatch.Frequency:0);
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
 if((active==0?-1:active)!=v || (task?!CodexOn:active==0))return "Đã dừng";
 ((InvokePattern)pattern).Invoke();
 last=id;
 System.Threading.Interlocked.Increment(ref count);
 return "Đã gửi thao tác Cho phép lúc "+DateTime.Now.ToString("HH:mm:ss");
 }
 return "Chưa nhận diện chắc chắn yêu cầu. Bỏ qua.";
 }
 return "Chưa thấy cửa sổ RoomieHome.";
 }catch{return "Không đọc được giao diện. Sẽ thử lại.";}
 }
 
 void UpdateUI(string msg){
 bool on=active!=0;
 codex.Text=CodexOn?"Tắt tự duyệt Codex Task":"Bật tự duyệt Codex Task (5 giây)";
 tray.Icon=(on||CodexOn)?SystemIcons.Information:SystemIcons.Application;
 tray.Text="RMH • Bash "+(on?"BẬT":"TẮT")+" • Codex "+(CodexOn?"BẬT":"TẮT")+" • "+count+" lần";
 toggle.Text=on?"Tắt tự duyệt Bash":"Bật tự duyệt Bash";
 total.Text="Đã bấm Cho phép "+count+" lần";
 status.Text=msg;
 }
 void Save(){
 try{File.WriteAllText(state,(active!=0?"1":"0")+"\n"+count);}
 catch{SetCodex(false);active=0;UpdateUI("Không lưu được trạng thái, đã dừng.");}
 }
 void Setup(bool silent){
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
     if(CodexOn)SetCodex(false);
     else {
         if(MessageBox.Show("Trong 5 giây, RMH sẽ tự bấm Cho phép mọi Codex Task hiển thị, kể cả khi chuyển cuộc trò chuyện. Tác vụ có thể xóa tệp hoặc gửi dữ liệu. Bật ngay?","Codex Task",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
         SetCodex(true);
     }
     UpdateUI(active!=0||CodexOn?"Đang kiểm tra…":"Đã tắt");
 };
 menu.Items.AddRange(new ToolStripItem[]{toggle,codex,total,status,new ToolStripSeparator(),startup});
 menu.Items.Add("Tắt và thoát",null,delegate{SetCodex(false);active=0;Save();tray.Visible=false;tray.Dispose();ExitThread();});
 tray.ContextMenuStrip=menu;
 tray.MouseClick+=delegate(object sender,MouseEventArgs e){if(e.Button==MouseButtons.Left)menu.Show(Cursor.Position);};
 UpdateUI(active==0?"Đã tắt":"Đang kiểm tra…");
 tray.Visible=true;
 if(!silent)menu.Show(Cursor.Position);
 expiry.Tick+=delegate{
     if(!CodexOn){
         SetCodex(false);
         UpdateUI("Đã hết 5 giây tự duyệt Codex Task.");
     }
 };
 timer.Interval=1500;
 timer.Tick+=async delegate{
 if(!CodexOn && System.Threading.Interlocked.Read(ref codexUntil)!=0){
     SetCodex(false);
     UpdateUI("Đã hết 5 giây tự duyệt Codex Task.");
 }
 if(busy||(active==0&&!CodexOn))return;
 busy=true;int v=active==0?-1:active;long before=count;
 string msg=await Task.Run(()=>Scan(v));
 if((active==0?-1:active)==v){
 if(msg.StartsWith("Codex Task") && status.Text!=msg)
 tray.ShowBalloonTip(7000,"RoomieHome",msg,ToolTipIcon.Info);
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
