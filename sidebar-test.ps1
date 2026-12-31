$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$t=(Get-Content src/Tray.cs -Raw).Replace('Process.GetProcessesByName("DOHAGI TECH")','new[]{Process.GetCurrentProcess()}')
foreach($x in 'p','candidate','known'){
 $t=$t.Replace("RoomieWindow.Valid($x)","($x.Id==Process.GetCurrentProcess().Id)")
}
if($t.Contains('Process.GetProcessesByName') -or $t.Contains('RoomieWindow.Valid(')){throw "fixture must only see itself"}
$t=$t.Replace("candidate.MainWindowHandle","fixtureHandle").Replace("p.MainWindowHandle","fixtureHandle")
$t=$t.Replace("Invoke();}catch{if(task", "Invoke();}catch(Exception error){Console.WriteLine(error.Message);if(task")
$a=$t.IndexOf(' static bool IdleInput(')
$b=$t.IndexOf(' static bool StillIdle(')
$t=$t.Substring(0,$a)+' static bool IdleInput(out uint tick){tick=sequence;return true;}'+$t.Substring($b)
$a=$t.IndexOf(' static int RowMark(')
$b=$t.IndexOf(' static bool ChatButton(')
$t=$t.Substring(0,$a)+' static int RowMark(A button,IntPtr hwnd){return button.Current.Name=="First"?(switched?0:1):(switched?1:2);}'+$t.Substring($b)
$t=$t.Replace('GetForegroundWindow()==h','fixtureHandle==h').Replace('GetForegroundWindow()!=hwnd','fixtureHandle!=hwnd')
$t |Set-Content bin/BatchTray.cs -NoNewline -Encoding utf8NoBOM
$f="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
& "$f\csc.exe" /nologo /codepage:65001 /out:bin\SidebarTests.exe /main:SidebarTests /reference:"$f\WPF\UIAutomationClient.dll" /reference:"$f\WPF\UIAutomationTypes.dll" /reference:"$f\WPF\WindowsBase.dll" bin\BatchTray.cs src\RoomieWindow.cs src\Updater.cs src\Alerts.cs src\Recovery.cs src\Pending.cs src\Home.cs tests\SidebarTests.cs
if($LASTEXITCODE){throw "compile"}
./bin/SidebarTests.exe
if($LASTEXITCODE){throw "UI test failed"}
