using System;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using System.Threading;
class SetupRMH {
 [STAThread]static void Main(){
  try{
   Mutex running;
   if(Mutex.TryOpenExisting("RoomieHomeBashHelperLocal",out running)){
    running.Dispose();
    MessageBox.Show("RMH đang chạy. Hãy dùng Kiểm tra cập nhật trong RMH để giữ cài đặt, hoặc chọn Tắt và thoát trước khi cài mới.","RMH");return;
   }
   var folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Programs","RMH");
   Directory.CreateDirectory(folder);
   var target=Path.Combine(folder,"RoomieBashTray.exe");
   if(!File.Exists(target)){
    string tmp=target+"."+Guid.NewGuid().ToString("N")+".tmp";
    try{
     using(var src=typeof(SetupRMH).Assembly.GetManifestResourceStream("RMH"))
     using(var dst=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write))src.CopyTo(dst);
     File.Move(tmp,target);
    }finally{if(File.Exists(tmp))File.Delete(tmp);}
   }
   if(System.Reflection.AssemblyName.GetAssemblyName(target).Name!="RoomieBashTray")throw new IOException("Tệp đích không đúng tên ứng dụng.");
   Process.Start(new ProcessStartInfo(target,"/setup"){UseShellExecute=false,WorkingDirectory=folder});
  }catch(Exception ex){MessageBox.Show(ex.Message,"Không cài được RMH");}
 }
}
