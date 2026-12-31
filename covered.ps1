$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$f="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
& "$f\csc.exe" /nologo /codepage:65001 /out:bin\PendingTests.exe /main:PendingTests /reference:"$f\WPF\UIAutomationClient.dll" /reference:"$f\WPF\UIAutomationTypes.dll" /reference:"$f\WPF\WindowsBase.dll" src\Tray.cs src\RoomieWindow.cs src\Updater.cs src\Alerts.cs src\Recovery.cs src\Pending.cs src\Home.cs tests\PendingTests.cs
if($LASTEXITCODE){throw "compile"}
./bin/PendingTests.exe
if($LASTEXITCODE){throw "UI test failed"}
