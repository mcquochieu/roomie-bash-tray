using System;
using System.IO;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using System.Diagnostics;
partial class Helper {
    const string OpenName="Local\\RoomieHomeBashHelperOpen";
    EventWaitHandle openRequest;
    Form home;
    Label info,caption;
    Button installButton;
    bool interactive;
    static bool SignalOpen(){
        EventWaitHandle ev;
        if(!EventWaitHandle.TryOpenExisting(OpenName,out ev))return false;
        using(ev)ev.Set();
        return true;
    }
    internal static void Link(string directory,string exe){
        if(String.IsNullOrEmpty(directory))throw new IOException();
        Directory.CreateDirectory(directory);
        string path=Path.Combine(directory,"RMH.lnk");
        dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
        dynamic link=shell.CreateShortcut(path);
        if(File.Exists(path)&&!String.Equals((string)link.TargetPath,exe,StringComparison.OrdinalIgnoreCase)
           &&link.Description!="RMH - RoomieBashTray")throw new IOException();
        link.TargetPath=exe;link.WorkingDirectory=Path.GetDirectoryName(exe);
        link.IconLocation=exe+",0";link.Description="RMH - RoomieBashTray";link.Save();
        if(!File.Exists(path))throw new IOException();
    }
    internal string desktopPath=Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
    internal string programsPath=Environment.GetFolderPath(Environment.SpecialFolder.Programs);
    internal string shortcutMarker=Application.ExecutablePath+".links";
    bool Shortcuts(bool manual){
        int errors=0;
        foreach(var folder in new[]{desktopPath,programsPath}){
            try{Link(folder,Application.ExecutablePath);}
            catch{errors++;}
        }
        if(errors>0)Warn("Không tạo được một số lối tắt. Kiểm tra quyền ghi hoặc lối tắt RMH trùng tên.");
        else if(manual)MessageBox.Show("Đã tạo biểu tượng RMH trên Desktop và trong Start.","RMH");
        return errors==0;
    }
    void InitHome(bool silent){
        openRequest=new EventWaitHandle(false,EventResetMode.AutoReset,OpenName);
        menu.Items.Insert(0,new ToolStripMenuItem("Mở RMH",null,delegate{OpenHome();}));
        menu.Items.Add("Tạo lại biểu tượng Desktop",null,delegate{Shortcuts(true);});
        tray.DoubleClick+=delegate{OpenHome();};
        Application.Idle+=CreateLinks;
        if(!silent)ShowHome();
    }
    void CreateLinks(object sender,EventArgs args){
        Application.Idle-=CreateLinks;
        string marker=shortcutMarker;
        try{
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"/setup")<0 && File.Exists(marker)&&File.ReadAllText(marker)==Application.ExecutablePath &&
               File.Exists(Path.Combine(desktopPath,"RMH.lnk")) &&
               File.Exists(Path.Combine(programsPath,"RMH.lnk")))return;
            if(Shortcuts(false))File.WriteAllText(marker,Application.ExecutablePath);
        }catch{Recovery.Log("Không lưu được trạng thái lối tắt.");}
    }
    async void OpenHome(){
        if(closing)return;
        ShowHome();
        if(!updating&&!checking)await Check(false);
    }
    void ShowHome(){
        interactive=true;
        if(home==null){
            home=new Form{Text="RMH",Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath),StartPosition=FormStartPosition.CenterScreen,
                AutoScaleMode=AutoScaleMode.Dpi,Font=new Font("Segoe UI",10),BackColor=Color.White,ClientSize=new Size(460,292),
                FormBorderStyle=FormBorderStyle.FixedSingle,MaximizeBox=false};
            var title=new Label{Text="RMH    /    v"+ReleaseInfo.Current.ToString(3),Font=new Font("Segoe UI",14,FontStyle.Bold),ForeColor=Color.FromArgb(25,61,123)};
            title.SetBounds(24,16,410,36);
            caption=new Label{Font=new Font("Segoe UI",11,FontStyle.Bold)};
            caption.SetBounds(24,60,416,34);
            info=new Label{ForeColor=Color.DimGray};
            info.SetBounds(24,98,414,60);
            installButton=new Button{BackColor=Color.FromArgb(25,61,123),ForeColor=Color.White,FlatStyle=FlatStyle.Flat};
            installButton.SetBounds(24,169,222,44);
            installButton.Click+=async delegate{if(available!=null)await Install();else await Check(true);};
            var options=new Button{Text="Tùy chọn RMH"};
            options.SetBounds(258,169,178,44);
            options.Click+=delegate{if(!updating)menu.Show(options,new Point(0,options.Height));};
            scheduleButton=new Button{Text="Hẹn bật lại…"};
            scheduleButton.SetBounds(24,225,412,42);
            scheduleButton.Click+=delegate{PickTime();};
            home.Controls.AddRange(new Control[]{title,caption,info,installButton,options,scheduleButton});
            home.FormClosing+=delegate(object s,FormClosingEventArgs e){
                if(e.CloseReason==CloseReason.UserClosing&&!closing){e.Cancel=true;home.Hide();interactive=false;}
            };
        }
        RefreshHome();
        if(!home.Visible)home.Show();
        home.WindowState=FormWindowState.Normal;home.Activate();
    }
    string health="Đang kiểm tra phiên bản…";
    void RefreshHome(){
        if(home==null||home.IsDisposed)return;
        caption.Text=updating?"Đang tải và kiểm tra bản cập nhật…":available!=null?"Có bản mới  •  v"+available.Version.ToString(3):checking?"Đang kiểm tra phiên bản…":health;
        info.Text=available!=null?"RMH sẽ tự mở lại sau khi cập nhật. Các chế độ chỉ bật trong phiên sẽ tắt khi mở lại.":"Đóng cửa sổ này để tiếp tục chạy nền. Mở lại bằng biểu tượng RMH trên Desktop.";
        installButton.Text=updating?"Đang cập nhật…":available!=null?"Cập nhật ngay":"Kiểm tra cập nhật";
        installButton.Enabled=!updating&&!checking;
        scheduleButton.Enabled=!updating;TimerDisplay();
    }
}
