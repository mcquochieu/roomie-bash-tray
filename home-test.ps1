$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
(Get-Content src/Home.cs -Raw).Replace("RoomieHomeBashHelperOpen",[guid]::NewGuid().ToString("N"))|Set-Content bin/Home-test.cs -Encoding utf8NoBOM
$f="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
& "$f\csc.exe" /nologo /codepage:65001 /out:bin\HomeTests.exe /main:HomeTests /reference:"$f\WPF\UIAutomationClient.dll" /reference:"$f\WPF\UIAutomationTypes.dll" /reference:"$f\WPF\WindowsBase.dll" src\Tray.cs src\RoomieWindow.cs src\Updater.cs src\Alerts.cs src\Recovery.cs src\Pending.cs bin\Home-test.cs tests\HomeTests.cs
if($LASTEXITCODE){throw "compile"}
./bin/HomeTests.exe
if($LASTEXITCODE){throw "UI test failed"}
