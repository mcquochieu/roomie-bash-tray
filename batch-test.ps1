$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$t=(Get-Content src/Tray.cs -Raw).Replace('Process.GetProcessesByName("DOHAGI TECH")','new[]{Process.GetCurrentProcess()}')
foreach($x in 'p','candidate','known'){
 $t=$t.Replace("RoomieWindow.Valid($x)","($x.Id==Process.GetCurrentProcess().Id)")
}
if($t.Contains('Process.GetProcessesByName') -or $t.Contains('RoomieWindow.Valid(')){throw "fixture must only see itself"}
$t=$t.Replace("candidate.MainWindowHandle","fixtureHandle").Replace("p.MainWindowHandle","fixtureHandle")
$t=$t.Replace("Invoke();}catch{if(task", "Invoke();}catch(Exception error){Console.WriteLine(error.Message);if(task")
$t |Set-Content bin/BatchTray.cs -NoNewline -Encoding utf8NoBOM
$f="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
& "$f\csc.exe" /nologo /codepage:65001 /out:bin\BatchTests.exe /main:BatchTests /reference:"$f\WPF\UIAutomationClient.dll" /reference:"$f\WPF\UIAutomationTypes.dll" /reference:"$f\WPF\WindowsBase.dll" bin\BatchTray.cs src\RoomieWindow.cs src\Updater.cs src\Alerts.cs src\Recovery.cs src\Pending.cs src\Home.cs tests\FixtureForm.cs tests\BatchTests.cs
if($LASTEXITCODE){throw "compile"}
./bin/BatchTests.exe
if($LASTEXITCODE){throw "UI test failed"}
