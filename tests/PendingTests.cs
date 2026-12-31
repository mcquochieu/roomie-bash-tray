using System;
using System.Windows.Forms;
using System.Threading.Tasks;
using A=System.Windows.Automation.AutomationElement;
partial class Helper {
 internal static bool Probe(A root){bool dup,header;var hit=FindButton(root,out dup,out header);if(hit!=null||dup)throw new Exception("unexpected button");return header;}
}
class PendingTests {
 [STAThread]static void Main(){
  var f=new Form{Width=680,Height=460,ShowInTaskbar=false,Text="RMH fixture"};
  var cover=new Form{Width=760,Height=540,ShowInTaskbar=false,Text="RMH cover"};
  var label=new Label{Text="Chờ duyệt",Left=480,Top=20,Width=120,Height=30};
  f.Controls.Add(label);
  int pass=0;
  f.Shown+=async delegate{
   try{
    cover.StartPosition=FormStartPosition.Manual;cover.Location=f.Location;cover.Show();cover.Activate();
    var hwnd=f.Handle;
    for(int i=0;i<5;i++){
     label.Top=i==1?270:20;label.Left=i==2?25:480;
     label.Text=i==3?"Đang chạy":i==4?"CHỜ DUYỆT":"Chờ duyệt";
     await Task.Delay(150);
     bool got=await Task.Run(()=>Helper.Probe(A.FromHandle(hwnd)));
     if(got!=(i==0||i==4)||f.ContainsFocus)throw new Exception("case "+i+" detected="+got);
     pass++;
    }
    Console.WriteLine(pass+" covered window checks passed");
   }catch(Exception e){Console.WriteLine(e.Message);Environment.ExitCode=1;}
   finally{cover.Close();f.Close();}
  };Application.Run(f);
 }
}
