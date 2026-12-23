using System;
using System.Windows.Forms;
using System.Windows.Automation;
using System.Drawing;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Collections.Generic;
using A=System.Windows.Automation.AutomationElement;
class MonitorRMH:ApplicationContext{
 NotifyIcon icon=new NotifyIcon();
 Timer timer=new Timer();
 bool busy;
 string previous="";
 ToolStripMenuItem status=new ToolStripMenuItem();
 static string Scan(){
 foreach(var p in Process.GetProcessesByName("DOHAGI TECH")){
 if(p.MainWindowTitle!="RoomieHome — DOHAGI TECH" || !string.Equals(p.MainModule.FileName,System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),@"Programs\dohagi-tech\DOHAGI TECH.exe"),StringComparison.OrdinalIgnoreCase))continue;
 var root=A.FromHandle(p.MainWindowHandle);
 var side=root.FindFirst(TreeScope.Descendants,new PropertyCondition(A.NameProperty,"Dự án và cuộc chat"));
 if(side==null)return null;
 var rows=side.FindAll(TreeScope.Descendants,new PropertyCondition(A.ControlTypeProperty,ControlType.Button));
 var found=new List<string>();
 string project="";
 for(int i=0;i<rows.Count;i++){
 var row=rows[i].Current;
 if(row.Name=="Tuỳ chọn dự án"){project=row.HelpText;continue;}
 if(row.Name.Contains("Chat mới") && i>0 && rows[i-1].Current.Name!="Tuỳ chọn dự án")project=rows[i-1].Current.Name;
 if(i+1>=rows.Count|| rows[i+1].Current.Name!="Tuỳ chọn cuộc chat")continue;
 string label=row.HelpText;
 string state=(row.Name.StartsWith(label)&&label.Length>0?row.Name.Substring(label.Length):"")+" "+row.ItemStatus;
 foreach(A n in rows[i].FindAll(TreeScope.Descendants,Condition.TrueCondition))state+=" "+n.Current.HelpText+" "+n.Current.ItemStatus;
 if(System.Text.RegularExpressions.Regex.IsMatch(state,@"\b(chờ duyệt|chờ phê duyệt|chờ cấp quyền|cần phê duyệt|chờ cho phép)\b",System.Text.RegularExpressions.RegexOptions.IgnoreCase))
 found.Add(project+" / "+(label.Length>0?label:row.Name));
 }
 return string.Join("\n",found);
 }
 return null;
 }
 MonitorRMH(){
 var menu=new ContextMenuStrip();
 menu.Items.Add(status);
 menu.Items.Add("Thoát theo dõi",null,delegate{icon.Dispose();ExitThread();});
 icon.ContextMenuStrip=menu;icon.Icon=SystemIcons.Warning;icon.Text="RMH • Theo dõi dự án";icon.Visible=true;
 status.Text="Đang kiểm tra…";
 timer.Interval=3000;
 timer.Tick+=async delegate{
 if(busy)return;busy=true;
 try{
 var msg=await Task.Run(()=>Scan());
 status.Text=msg==null?"Không đọc được danh sách":msg==""?"Chưa thấy nhãn chờ duyệt":msg;
 if(!string.IsNullOrEmpty(msg)&&msg!=previous)icon.ShowBalloonTip(10000,"RMH • Có yêu cầu chờ duyệt",msg.Substring(0,Math.Min(220,msg.Length)),ToolTipIcon.Warning);
 if(msg!=null)previous=msg;
 }catch{status.Text="Đang thử lại…";}finally{busy=false;}
 };
 timer.Start();
 }
 [STAThread]static void Main(string[] args){
 if(args.Length>0){Console.WriteLine("Scan="+(Scan()??"unavailable"));return;}
 bool created;using(var m=new System.Threading.Mutex(true,"RMHNotifyOnly",out created)){if(created)Application.Run(new MonitorRMH());}
 }
}
