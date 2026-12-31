using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
partial class Helper {
 internal static IntPtr fixtureHandle;
 internal static bool switched;
 internal static uint sequence=7;
 internal string Drive(){routeOn=true;active=7;return Scan(7);}
}
class SidebarTests {
 [STAThread]static void Main(){
  using(var strip=new Bitmap(60,1)){
   using(var g=Graphics.FromImage(strip)){
    g.Clear(Color.Green);if(Helper.Mark(strip)!=0)throw new Exception("green");
    g.Clear(Color.FromArgb(25,61,123));if(Helper.Mark(strip)!=1)throw new Exception("blue");
    g.Clear(Color.White);g.FillRectangle(Brushes.Orange,40,0,8,1);
    if(Helper.Mark(strip)!=2)throw new Exception("orange");
   }
  }
  var f=new Form{Width=650,Height=420,ShowInTaskbar=false};
  var card=new Panel{Left=260,Width=350,Height=160,Visible=false};
  string trace="";
  f.Controls.Add(new Button{Width=130,Text="+ Chat mới"});
  foreach(string chat in new[]{"First","Second"}){
   var p=new Panel{Top=f.Controls.Count*60,Width=245,Height=55};
   var row=new Button{Width=130,Text=chat};
   row.Click+=delegate{Helper.switched=chat=="Second";card.Visible=Helper.switched;trace+=chat;};
   p.Controls.Add(row);f.Controls.Add(p);
  }
  var yes=new Button{Text="Cho phép",Top=42,Left=125};
  yes.Click+=delegate{trace+="Yes";card.Visible=false;};
  card.Controls.AddRange(new Control[]{new Label{Text="Em xin phép dùng Bash",Width=210},new Button{Text="Từ chối",Top=42},yes});f.Controls.Add(card);
  f.Shown+=async delegate{
   try{
    Helper.fixtureHandle=f.Handle;var h=new Helper();
    foreach(var expected in new[]{"Second","SecondYes","SecondYesFirst"}){
     await Task.Delay(250);var msg=await Task.Run(()=>h.Drive());await Task.Delay(180);
     Console.WriteLine(msg+" "+trace);
     if(trace!=expected)throw new Exception("route mismatch");
    }
    h=new Helper();trace="";
    await Task.Run(()=>h.Drive());await Task.Delay(220);Helper.sequence++;
    await Task.Run(()=>h.Drive());await Task.Delay(220);
    if(trace!="Second")throw new Exception("did not stop");
    Console.WriteLine("PASS no options button, simulated rows, invoke, return, input interruption, color samples");
   }catch(Exception e){Console.WriteLine(e.Message);Environment.ExitCode=1;}finally{f.Close();}
  };Application.Run(f);
 }
}
