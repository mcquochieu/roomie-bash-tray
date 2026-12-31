using System;
using System.Windows.Forms;
using System.Threading.Tasks;
partial class Helper {
 internal static IntPtr fixtureHandle; internal string FixtureScan(int mode){active=7;return Scan(mode);}
}
class BatchTests {
 [STAThread]static void Main(){
  Button original=null;
  int bad=0;string hits="";
  var main=new FixtureForm{Width=630,Height=640,ShowInTaskbar=false,Text="RMH test"};
  var cover=new Form{Width=700,Height=700,ShowInTaskbar=false};
  foreach(string key in new[]{"E","X","A","B","C","W"}){
   var card=new Panel{Width=580,Height=90,Top=main.Controls.Count*94};
   main.Controls.Add(card);
   card.Controls.Add(new Label{Text="Em xin phép dùng "+(key=="W"?"Write":key=="E"?"Edit":"Bash"),Width=300});
   var reject=new Button{Text="Từ chối",Top=35};
   var always=new Button{Text="Cho phép luôn",Top=35,Left=90,Width=135};
   var allow=new Button{Text="Cho phép",Left=250,Top=35,Width=120};
   reject.Click+=delegate{bad++;};always.Click+=delegate{bad++;};
   if(key=="A")original=allow;
   allow.Click+=delegate{hits+=key;};
   card.Controls.AddRange(new Control[]{reject,always,allow});
   if(key=="X"){
    var extra=new Button{Text="Cho phép",Top=35,Left=390};
    extra.Click+=delegate{bad++;};card.Controls.Add(extra);
   }
  }
  main.Shown+=async delegate{
   try{
    cover.StartPosition=FormStartPosition.Manual;cover.Location=main.Location;cover.Show();cover.Activate();
    await Task.Delay(300);
    Helper.fixtureHandle=main.Handle;var h=new Helper();
    var detected=await Task.Run(()=>h.FixtureScan(0));Console.WriteLine(detected);if(!detected.Contains("Edit") || hits!="")throw new Exception("background");await Task.Delay(300);
    for(int i=0;i<5;i++){
     if(i==1){cover.Hide();main.Activate();await Task.Delay(180);}
     if(i==3){
       var replacement=new Button{Text="Cho phép",Bounds=original.Bounds};
       replacement.Click+=delegate{hits+="A";};
       original.Parent.Controls.Add(replacement);
       if(replacement.Handle==original.Handle)throw new Exception("same handle");
       original.Dispose();await Task.Delay(250);
     }
     var msg=await Task.Run(()=>h.FixtureScan(7));await Task.Delay(180);
     Console.WriteLine(i+" "+hits+" bad="+bad+" "+msg);
     if(bad!=0 || hits.Length!=Math.Min(i+1,3))throw new Exception("wrong count");
    }
    if(!hits.Contains("A")||!hits.Contains("B")||!hits.Contains("C"))throw new Exception("wrong card");
    Console.WriteLine("PASS replaced button, three distinct Bash cards, background, foreground, no repeats, ambiguous and Write skipped");
   }catch(Exception e){Console.WriteLine(e.Message);Environment.ExitCode=1;}
   finally{cover.Close();main.Close();}
  };Application.Run(main);
 }
}
