$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
./build.ps1
$f="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
foreach($test in "AlertTests","UpdateTests","RoomieWindowTests","RecoveryTests"){
 $files=@("src\RoomieWindow.cs","tests\$test.cs")
 if($test -ne "RoomieWindowTests"){$files+=@("src\Tray.cs","src\Updater.cs","src\Alerts.cs","src\Recovery.cs","src\Pending.cs","src\Home.cs","/main:$test")}
 & "$f\csc.exe" /nologo /codepage:65001 "/out:bin\$test.exe" /reference:"$f\WPF\UIAutomationClient.dll" /reference:"$f\WPF\UIAutomationTypes.dll" /reference:"$f\WPF\WindowsBase.dll" @files
 if($LASTEXITCODE){throw "compile $test"}
 & ".\bin\$test.exe"
 if($LASTEXITCODE){throw "test $test"}
}
