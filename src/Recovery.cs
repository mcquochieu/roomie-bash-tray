using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Windows.Forms;

internal static class Recovery {
    internal static string PathBase=Application.ExecutablePath;
    internal static string LogFile {get{return PathBase+".health.log";}}
    internal static void Log(string message){
        try{
            if(File.Exists(LogFile)&&new FileInfo(LogFile).Length>65536){
                File.Copy(LogFile,LogFile+".old",true);
                File.WriteAllText(LogFile,"");
            }
            File.AppendAllText(LogFile,DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")+"  "+message+Environment.NewLine);
        }catch(IOException){}catch(UnauthorizedAccessException){}
    }
    internal static bool Enabled(string key){return File.Exists(PathBase+"."+key);}
    internal static void Set(string key,bool on){
        string file=PathBase+"."+key;
        if(on)File.WriteAllText(file,"1");else File.Delete(file);
    }
    internal static int Next(int count,double seconds){return seconds>=600?1:count+1;}
    internal static Process Launch(string args){
        return Process.Start(new ProcessStartInfo(PathBase,args){UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(PathBase),CreateNoWindow=true});
    }
    internal static void Watch(string[] args){
        int pid,count;
        Guid id;
        if(args.Length!=4||!int.TryParse(args[1],out pid)||!Guid.TryParseExact(args[2],"N",out id)||!int.TryParse(args[3],out count)||count<0||count>3)return;
        try{
            using(var stop=EventWaitHandle.OpenExisting("RMHStop"+args[2]))
            using(var parent=Process.GetProcessById(pid)){
                if(!String.Equals(parent.MainModule.FileName,PathBase,StringComparison.OrdinalIgnoreCase))return;
                var elapsed=Stopwatch.StartNew();
                while(!parent.WaitForExit(1000))if(stop.WaitOne(0))return;
                if(stop.WaitOne(1500)||!Enabled("recover"))return;
                int next=Next(count,elapsed.Elapsed.TotalSeconds);
                if(next>3){
                    Log("Dừng phục hồi sau 3 lần.");
                    MessageBox.Show("RMH dừng sau 3 lần phục hồi liên tiếp. Kiểm tra nhật ký cạnh tệp EXE.","RMH");
                    return;
                }
                if(stop.WaitOne(next*1000)||!Enabled("recover"))return;
                Log("Mở lại sau sự cố, lần "+next);
                using(Launch("/recovered "+next)){}
            }
        }catch(WaitHandleCannotBeOpenedException){/* Already stopped before the child opened the event. */}
        catch(Exception e){Log("Lỗi giám sát: "+e.GetType().Name);}
    }
}
partial class Helper {
    EventWaitHandle stopGuard;
    Process guard;
    int recoveryCount;
    volatile bool invoking;
    bool autoPending;
    ToolStripMenuItem recoverItem=new ToolStripMenuItem("Tự phục hồi sau sự cố");
    ToolStripMenuItem autoItem=new ToolStripMenuItem("Tự cài bản mới khi các chế độ đã tắt");
    void StopGuard(){
        if(stopGuard!=null){stopGuard.Set();stopGuard.Dispose();stopGuard=null;}
        if(guard!=null){guard.Dispose();guard=null;}
    }
    void StartGuard(){
        StopGuard();
        if(!recoverItem.Checked)return;
        try{
            string id=Guid.NewGuid().ToString("N");
            stopGuard=new EventWaitHandle(false,EventResetMode.ManualReset,"RMHStop"+id);
            using(var p=Process.GetCurrentProcess())guard=Recovery.Launch("/watch "+p.Id+" "+id+" "+recoveryCount);
        }catch{StopGuard();Warn("Không mở được bộ giám sát. Kiểm tra thư mục RMH.");}
    }
    void InitHealth(){
        var group=new ToolStripMenuItem("Vận hành tự động");
        recoverItem.Checked=Recovery.Enabled("recover");
        autoItem.Checked=Recovery.Enabled("autoinstall");
        group.DropDownItems.Add(recoverItem);
        group.DropDownItems.Add(autoItem);
        recoverItem.Click+=delegate{
            try{Recovery.Set("recover",!recoverItem.Checked);recoverItem.Checked=!recoverItem.Checked;StartGuard();}
            catch{Warn("Không lưu được tùy chọn phục hồi.");}
        };
        autoItem.Click+=delegate{
            if(!autoItem.Checked && MessageBox.Show("Tự tải và chạy bản mới từ GitHub khi các chế độ đã tắt? Tệp được kiểm tra SHA-256 nhưng chưa có chữ ký nhà phát hành.","RMH",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
            try{Recovery.Set("autoinstall",!autoItem.Checked);autoItem.Checked=!autoItem.Checked;autoPending=autoItem.Checked&&available!=null;}
            catch{Warn("Không lưu được tùy chọn cập nhật.");}
        };
        group.DropDownItems.Add("Xem nhật ký",null,delegate{
            try{MessageBox.Show(File.Exists(Recovery.LogFile)?String.Join(Environment.NewLine,System.Linq.Enumerable.Reverse(System.Linq.Enumerable.Take(System.Linq.Enumerable.Reverse(File.ReadAllLines(Recovery.LogFile)),12))):"Chưa có sự cố.","RMH • 12 dòng gần nhất");}
            catch{MessageBox.Show("Không đọc được nhật ký.","RMH");}
        });
        menu.Items.Add(group);
    }
    void BeginHealth(string[] args){
        if(args.Length==2&&args[0]=="/recovered"){
            if(!int.TryParse(args[1],out recoveryCount)||recoveryCount<1||recoveryCount>3)recoveryCount=3;
            active=0;Save();UpdateUI("Đã phục hồi. Tự duyệt đang tắt.");
            Warn("Đã mở lại RMH sau sự cố. Kiểm tra yêu cầu trước khi bật lại tự duyệt.");
        }
        Microsoft.Win32.SystemEvents.SessionEnding+=delegate{if(stopGuard!=null)try{stopGuard.Set();}catch{}};
        StartGuard();
        if(args.Length>0&&args[0]=="/updated")Recovery.Log("Đã cập nhật "+ReleaseInfo.Current.ToString(3));
    }
    bool IdleForUpdate(){return resumeAt==0&&StopAt==0&&!scheduling&&!busy&&!Paused&&!closing&&!updating&&!checking&&!menu.Visible&&active==0&&!CodexOn&&!webOn&&!writeOn&&!editOn&&!readOn&&!fetchOn&&!globOn&&pending==null;}
}
