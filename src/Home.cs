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
    Label clockLabel,actionLabel,dueLabel,stateLabel;
    Button stopButton,cancelButton;
    static Button ActionButton(string text,int x,int y,int w,Color bg,Color fg){
        var b=new Button{Text=text,FlatStyle=FlatStyle.Flat,BackColor=bg,ForeColor=fg,Cursor=Cursors.Hand,Font=new Font("Segoe UI",10,FontStyle.Bold)};
        b.FlatAppearance.BorderSize=0;b.SetBounds(x,y,w,42);return b;
    }
    static Label Line(string text,int x,int y,int w,int h,float size,Color color){
        var l=new Label{Text=text,Font=new Font("Segoe UI",size,FontStyle.Bold),ForeColor=color,TextAlign=ContentAlignment.MiddleLeft};
        l.SetBounds(x,y,w,h);return l;
    }
    void ShowHome(){
        interactive=true;
        if(home==null){
            Color navy=Color.FromArgb(21,40,73),blue=Color.FromArgb(31,83,180),pale=Color.FromArgb(232,239,250);
            home=new Form{Text="RMH  •  Tự duyệt",Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath),StartPosition=FormStartPosition.CenterScreen,
                AutoScaleMode=AutoScaleMode.Dpi,Font=new Font("Segoe UI",10),BackColor=Color.White,ClientSize=new Size(484,472),
                FormBorderStyle=FormBorderStyle.FixedSingle,MaximizeBox=false};
            home.SuspendLayout();
            var title=Line("RMH   /   v"+ReleaseInfo.Current.ToString(3),22,12,202,38,14,navy);
            stateLabel=Line("",225,14,234,34,10,blue);stateLabel.TextAlign=ContentAlignment.MiddleRight;
            var card=new Panel{BackColor=navy};card.SetBounds(24,60,436,162);
            actionLabel=Line("",18,10,397,28,10,Color.White);
            clockLabel=Line("",16,35,404,70,32,Color.White);
            dueLabel=Line("",18,108,400,40,10,Color.FromArgb(208,222,245));
            card.Controls.AddRange(new Control[]{actionLabel,clockLabel,dueLabel});
            scheduleButton=ActionButton("Hẹn bật lại",24,236,212,blue,Color.White);
            stopButton=ActionButton("Hẹn tắt",248,236,212,Color.FromArgb(255,235,221),Color.FromArgb(151,59,13));
            cancelButton=ActionButton("Hủy hẹn",24,286,436,pale,navy);
            scheduleButton.Click+=delegate{PickTime();};
            stopButton.Click+=delegate{PickTime(true);};
            cancelButton.Click+=delegate{CancelSchedule();};
            caption=Line("",22,340,440,28,10,navy);
            info=new Label{ForeColor=Color.DimGray,Font=new Font("Segoe UI",9)};
            info.SetBounds(24,370,436,40);
            installButton=ActionButton("Kiểm tra cập nhật",24,414,212,pale,navy);
            installButton.Click+=async delegate{if(available!=null)await Install();else await Check(true);};
            var options=ActionButton("Tùy chọn RMH",248,414,212,pale,navy);
            options.Click+=delegate{if(!updating)menu.Show(options,new Point(0,options.Height));};
            home.Controls.AddRange(new Control[]{title,stateLabel,card,scheduleButton,stopButton,cancelButton,caption,info,installButton,options});
            home.AutoScaleDimensions=new SizeF(96,96);home.ResumeLayout(true);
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
        bool offered=available!=null&&!updating;
        caption.ForeColor=offered?Color.FromArgb(17,103,83):Color.FromArgb(21,40,73);
        installButton.BackColor=offered?Color.FromArgb(31,83,180):Color.FromArgb(232,239,250);
        installButton.ForeColor=offered?Color.White:Color.FromArgb(21,40,73);
        if(offered&&(resumeAt!=0||StopAt!=0))info.Text="Hãy chờ hết giờ hoặc hủy hẹn trước khi cập nhật.";
        installButton.Enabled=!updating&&!checking;
        TimerDisplay();
    }
}
