using System;
using System.Windows.Forms;
using System.Threading.Tasks;
partial class Helper {
 internal long SentCount {get{return count;}}
 internal void EnableEdit(){SetAll(true);}
 internal static bool IsFront(){return GetForegroundWindow()==fixtureHandle;} internal static IntPtr fixtureHandle; internal string FixtureScan(int mode){active=7;return Scan(mode);}
}
class MixedTests {
 [STAThread]static void Main(){
  Button first=null;
  int bad=0;string hits="";
  var main=new FixtureForm{Width=630,Height=540,ShowInTaskbar=false,Text="RMH test"};
  var cover=new Form{Width=700,Height=580,ShowInTaskbar=false};
  foreach(string key in new[]{"E","B","S","W","T"}){
   var card=new Panel{Width=580,Height=90,Top=main.Controls.Count*94};
   main.Controls.Add(card);
   card.Controls.Add(new Label{Text="Em xin phép dùng "+(key=="T"?"Codex Task":key=="S"?"WebSearch":key=="W"?"Write":key=="E"?"Edit":"Bash"),Width=300});
   var reject=new Button{Text="Từ chối",Top=35};
   var always=new Button{Text="Cho phép luôn",Top=35,Left=90,Width=135};
   var allow=new Button{Text="Cho phép",Left=250,Top=35,Width=120};
   reject.Click+=delegate{bad++;};always.Click+=delegate{bad++;};
   if(first==null)first=allow;
   allow.Click+=delegate{
      if(hits.Contains(key))Console.WriteLine("DUP "+key+" "+Environment.StackTrace);
      hits+=key;
   };
   var container=card;
   for(int j=0;j<8;j++){var nested=new Panel{Dock=DockStyle.Fill};container.Controls.Add(nested);container=nested;}
   container.Controls.AddRange(new Control[]{reject,always,allow});
   if(key=="X"){
    var extra=new Button{Text="Cho phép",Top=35,Left=390};
    extra.Click+=delegate{bad++;};card.Controls.Add(extra);
   }
  }
  main.Shown+=async delegate{
   try{
    cover.StartPosition=FormStartPosition.Manual;cover.Location=main.Location;cover.Show();cover.Activate();
    await Task.Delay(300);
    Helper.fixtureHandle=main.Handle;var h=new Helper();h.EnableEdit();
    var detected=await Task.Run(()=>h.FixtureScan(0));Console.WriteLine(detected);if(!detected.Contains("Edit") || hits!="")throw new Exception("background");await Task.Delay(300);
    for(int i=0;i<7;i++){
     if(Helper.IsFront())Console.WriteLine("WARN fixture gained keyboard focus after invoke");
     if(i==1){
       first.Text="...";await Task.Delay(250);
       await Task.Run(()=>h.FixtureScan(0));
       first.Text="Cho phép";await Task.Delay(250);
     }
     var msg=await Task.Run(()=>h.FixtureScan(7));await Task.Delay(180);
     Console.WriteLine(i+" "+hits+" bad="+bad+" "+msg);
     if(h.SentCount!=hits.Length || bad!=0 || hits.Length!=Math.Min(i+1,5))throw new Exception("wrong count");
    }
    if(hits!="EBSWT")throw new Exception("wrong card");
    Console.WriteLine("PASS 5 mixed deep cards (started in background, focus tracked separately), no repeats");
   }catch(Exception e){Console.WriteLine(e.Message);Environment.ExitCode=1;}
   finally{cover.Close();main.Close();}
  };Application.Run(main);
 }
}
