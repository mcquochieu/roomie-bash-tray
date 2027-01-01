using System;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Diagnostics;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Threading;
[assembly:System.Reflection.AssemblyVersion("1.4.17.0")]
[assembly:System.Reflection.AssemblyFileVersion("1.4.17.0")]

internal sealed class ReleaseInfo {
    const string Repo="https://github.com/mcquochieu/roomie-bash-tray/releases/";
    public static readonly Version Current=typeof(ReleaseInfo).Assembly.GetName().Version;
    internal Version Version;
    internal string Hash;
    internal static ReleaseInfo Parse(string text){
        var m=Regex.Match(text.Trim(),@"\A([0-9]{1,4}\.[0-9]{1,4}\.[0-9]{1,4}) ([0-9a-fA-F]{64})\z");
        if(!m.Success)throw new InvalidDataException("Thông tin phiên bản không hợp lệ.");
        return new ReleaseInfo{Version=new Version(m.Groups[1].Value+".0"),Hash=m.Groups[2].Value};
    }
    static byte[] Fetch(string url,int limit){
        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        for(int redirects=0;redirects<6;redirects++){
            var uri=new Uri(url);
            if(uri.Scheme!="https" || !uri.IsDefaultPort || !(uri.Host=="github.com" ||
              uri.Host=="release-assets.githubusercontent.com" || uri.Host=="objects.githubusercontent.com"))
                throw new IOException("Địa chỉ tải không hợp lệ.");
            var req=(HttpWebRequest)WebRequest.Create(uri);
            req.UserAgent="RoomieBashTray/"+Current.ToString(3);
            req.AllowAutoRedirect=false;
            req.Timeout=15000;
            req.ReadWriteTimeout=15000;
            using(var res=(HttpWebResponse)req.GetResponse()){
                if((int)res.StatusCode>=300 && (int)res.StatusCode<=399){
                    url=new Uri(uri,res.Headers["Location"]).AbsoluteUri;continue;
                }
                if(res.StatusCode!=HttpStatusCode.OK || res.ContentLength>limit)throw new IOException("Tệp không hợp lệ.");
                using(var input=res.GetResponseStream())
                using(var output=new MemoryStream()){
                    var buf=new byte[8192];int n;
                    while((n=input.Read(buf,0,buf.Length))>0){
                        if(output.Length+n>limit)throw new IOException("Tệp quá lớn.");
                        output.Write(buf,0,n);
                    }
                    return output.ToArray();
                }
            }
        }
        throw new IOException("Quá nhiều chuyển hướng.");
    }
    internal static ReleaseInfo Latest(){
        return Parse(Encoding.UTF8.GetString(Fetch(Repo+"latest/download/windows-update.txt",512)));
    }
    internal void Verify(string path){
        using(var sha=SHA256.Create())
        using(var input=File.OpenRead(path)){
            string digest=BitConverter.ToString(sha.ComputeHash(input)).Replace("-","");
            if(!String.Equals(digest,Hash,StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("SHA-256 không khớp.");
        }
        if(System.Reflection.AssemblyName.GetAssemblyName(path).Version!=Version)
            throw new InvalidDataException("Phiên bản không khớp.");
    }
    internal void Download(string path){
        if(Version<=Current)throw new InvalidDataException("Không cài bản cũ.");
        byte[] bytes=Fetch(Repo+"download/v"+Version.ToString(3)+"/RoomieBashTray.exe",16777216);
        using(var file=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None))file.Write(bytes,0,bytes.Length);
        Verify(path);
    }
    internal void Swap(string exe,string next,Action start){
        Verify(next);
        string backup=exe+".previous";
        if(File.Exists(backup)){
            var prior=System.Reflection.AssemblyName.GetAssemblyName(backup);
            if(prior.Name!=typeof(ReleaseInfo).Assembly.GetName().Name)
                throw new IOException("Tệp .previous chưa xác định. Hãy đổi tên tệp này.");
            File.Delete(backup);
        }
        File.Move(exe,backup);
        try{
            File.Move(next,exe);
            Verify(exe);
            start();
        }catch{
            if(File.Exists(exe))File.Move(exe,next);
            File.Move(backup,exe);
            throw;
        }
    }
}

partial class Helper {
    static Mutex instance;
    const string InstanceName="RoomieHomeBashHelperLocal";
    ToolStripMenuItem update=new ToolStripMenuItem();
    const int UpdateInterval=15*60*1000;
    System.Windows.Forms.Timer daily=new System.Windows.Forms.Timer{Interval=UpdateInterval};
    Version announced;
    long autoAfter;
    bool CanAutoInstall(long now){return autoPending&&available!=null&&!notifyLater&&now>=autoAfter&&IdleForUpdate();}
    void ShowReleaseNotice(string version){
        tray.ShowBalloonTip(10000,"RMH • Có bản mới v"+version,"Bấm để mở RMH và xem bản cập nhật."+(autoPending?" RMH sẽ tự cài khi đủ điều kiện.":""),ToolTipIcon.Info);
    }
    void DeliverNotice(Action<string> show){
        if(!notifyLater||Paused||closing||updating||scheduling||available==null)return;
        notifyLater=false;
        if(announced==available.Version)return;
        announced=available.Version;
        autoAfter=GetTickCount64()+60000;
        try{show(announced.ToString(3));}
        catch(Exception e){Recovery.Log("Lỗi thông báo cập nhật "+e.GetType().Name);}
    }
    void OfferRelease(ReleaseInfo release){
        available=release;
        autoPending=autoItem.Checked;
        update.Text="Cập nhật ngay • v"+release.Version.ToString(3);
        notifyLater=announced!=release.Version;
    }
    bool checking,updating,notifyLater;
    ReleaseInfo available;
    string CheckTitle { get {return "Kiểm tra cập nhật • v"+ReleaseInfo.Current.ToString(3);} }
    void InitUpdates(){
        update.Text=CheckTitle;
        update.Click+=async delegate{
            if(available!=null)await Install();
            else await Check(true);
        };
        daily.Tick+=async delegate{await Check(false);};
        daily.Start();
        menu.Items.Insert(0,update);
        tray.BalloonTipClicked+=delegate{if(!closing&&!Paused&&!scheduling&&available!=null)ShowHome();};
        Application.Idle+=FirstCheck;
    }
    void FirstCheck(object sender,EventArgs e){
        Application.Idle-=FirstCheck;
        Check(false).ContinueWith(t=>Debug.WriteLine(t.Exception),TaskContinuationOptions.OnlyOnFaulted);
    }
    async Task Check(bool manual){
        if(closing||checking||updating)return;
        checking=true;RefreshHome();update.Enabled=false;update.Text="Đang kiểm tra…";
        try{
            var info=await Task.Run(()=>ReleaseInfo.Latest());
            if(closing)return;
            daily.Interval=UpdateInterval;updateFailures=0;
            if(info.Version>ReleaseInfo.Current){
                OfferRelease(info);
                DeliverNotice(ShowReleaseNotice);
                if(manual&&!interactive&&!Paused)ShowHome();
            }else{
                available=null;autoPending=false;notifyLater=false;update.Text=CheckTitle;
                health="Đang dùng phiên bản mới nhất";if(manual&&!interactive)ShowHome();
            }
        }catch{
            health="Không thể kết nối GitHub. Hãy thử lại.";update.Text=available==null?CheckTitle:"Cập nhật ngay • v"+available.Version.ToString(3);
            if(!manual && !closing)daily.Interval=++updateFailures<3?300000:UpdateInterval;
            if(!manual && !closing && updateFailures==3)Warn("Ba lần kiểm tra cập nhật thất bại. Kiểm tra mạng rồi chọn Kiểm tra cập nhật.");
            if(manual&&!interactive)ShowHome();
        }finally{checking=false;update.Enabled=true;RefreshHome();}
    }
    async Task Install(){
        if(closing || updating || checking || available==null)return;
        if(resumeAt!=0||StopAt!=0||scheduling){MessageBox.Show("Hãy hủy hẹn hoặc chờ hết giờ trước khi cập nhật.","RMH");return;}
        autoPending=false;updating=true;RefreshHome();menu.Enabled=false;update.Enabled=false;update.Text="Đang tải và kiểm tra…";
        string exe=Application.ExecutablePath;
        string next=exe+"."+Guid.NewGuid().ToString("N")+".tmp";
        try{
            await Task.Run(()=>available.Download(next));
            for(int i=0;busy && i<100;i++)await Task.Delay(100);
            if(busy)throw new IOException("Giao diện chưa phản hồi. Hãy thử lại sau.");
            if(closing)return;
            tray.Visible=false;
            await Task.Run(()=>available.Swap(exe,next,delegate{
                string id=Guid.NewGuid().ToString("N");
                using(var ready=new EventWaitHandle(false,EventResetMode.ManualReset,"RMHReady"+id)){
                    instance.Dispose();
                    try{
                        using(var child=Process.Start(new ProcessStartInfo(exe,"/updated "+id){UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(exe)})){
                            var watch=Stopwatch.StartNew();
                            while(!ready.WaitOne(100)){
                                if(child.HasExited)throw new IOException("Bản mới không khởi động được.");
                                if(watch.Elapsed.TotalSeconds>25){
                                    if(!child.HasExited){child.Kill();child.WaitForExit(5000);}
                                    throw new IOException("Bản mới khởi động quá lâu.");
                                }
                            }
                        }
                    }catch{instance=new Mutex(false,InstanceName);throw;}
                }
            }));
            StopGuard();daily.Stop();timer.Stop();tray.Dispose();ExitThread();
        }catch(Exception e){
            tray.Visible=true;
            available=null;autoPending=false;notifyLater=false;update.Text=CheckTitle;
            menu.Enabled=true;update.Enabled=true;updating=false;health="Cập nhật thất bại. Hãy thử lại.";RefreshHome();Recovery.Log("Lỗi cập nhật: "+e.GetType().Name);
            MessageBox.Show("Không cập nhật được. Kiểm tra kết nối và quyền ghi thư mục.\n"+e.Message,"RMH");
        }finally{
            try{if(File.Exists(next))File.Delete(next);}catch(IOException){}catch(UnauthorizedAccessException){}
        }
    }
    static void Ready(string[] args){
        Guid id;
        if(args.Length==2 && args[0]=="/updated" && Guid.TryParseExact(args[1],"N",out id)){
            EventWaitHandle evt;
            if(EventWaitHandle.TryOpenExisting("RMHReady"+id.ToString("N"),out evt))
                using(evt)evt.Set();
        }
    }
}
