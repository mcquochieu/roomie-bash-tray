using System;
using System.Diagnostics;
using System.Windows.Forms;
internal class WarningGate {
    string current;
    long start;
    bool sent;
    internal bool Due(string issue,long ms,int delay){
        if(issue!=current){ current=issue; start=ms; sent=false; }
        if(issue==null || sent || ms-start<delay)return false;
        sent=true;return true;
    }
}
partial class Helper {
    readonly WarningGate gate=new WarningGate();
    readonly Stopwatch uptime=Stopwatch.StartNew();
    ToolStripMenuItem lastAlert=new ToolStripMenuItem("Chưa có cảnh báo trong phiên này");
    int updateFailures;
    void InitAlerts(){
        var group=new ToolStripMenuItem("Cảnh báo");
        group.DropDownItems.Add(lastAlert);
        lastAlert.Click+=delegate{MessageBox.Show(lastAlert.Text,"RMH");};
        group.DropDownItems.Add("Thử thông báo",null,delegate{
            tray.ShowBalloonTip(8000,"RMH • Thử thông báo","Nếu thấy dòng này, Windows đã hiển thị thông báo RMH.",ToolTipIcon.Info);
        });
        menu.Items.Add(group);
    }
    void Warn(string text){
        Recovery.Log(text);
        lastAlert.Text=DateTime.Now.ToString("HH:mm:ss")+" • "+text;
        tray.ShowBalloonTip(10000,"RMH • Cần kiểm tra",text,ToolTipIcon.Warning);
    }
    internal static string Issue(string msg){
        if(msg.StartsWith("RoomieHome đang thu nhỏ"))return "Hãy mở lại RoomieHome. Sau đó có thể chuyển sang ứng dụng khác.";
        if(msg.StartsWith("Giao diện thay đổi"))return "RMH không đọc được giao diện. Hãy kiểm tra cửa sổ RoomieHome.";
        if(msg.StartsWith("Có nhiều cửa sổ")||msg.StartsWith("Có nhiều nút")||msg.StartsWith("Hộp thoại có nhiều")||msg.StartsWith("Chưa nhận diện chắc chắn")||msg.StartsWith("Không xác định được"))return "Không xác định được yêu cầu duy nhất. Hãy kiểm tra trong RoomieHome.";
        if(msg.StartsWith("Chưa rõ kết quả"))return "Chưa rõ kết quả. Kiểm tra RoomieHome trước khi thao tác lại.";
        return null;
    }
    void Observe(string issue,int delay){
        if(gate.Due(issue,uptime.ElapsedMilliseconds,delay))Warn(issue);
    }
}
