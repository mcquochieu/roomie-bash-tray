$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$f="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
$dir=Join-Path (Resolve-Path bin).Path ("Máy thử "+[guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory $dir|Out-Null
$src=(Get-Content src/SetupRMH.cs -Raw).Replace('RoomieHomeBashHelperLocal',[guid]::NewGuid().ToString('N')).Replace('Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)','AppDomain.CurrentDomain.BaseDirectory').Replace('Process.Start(new ProcessStartInfo(target,"/setup"){UseShellExecute=false,WorkingDirectory=folder});','Console.WriteLine("ready");').Replace('MessageBox.Show(ex.Message,"Không cài được RMH");','Console.WriteLine(ex.Message);Environment.ExitCode=9;')
if($src.Contains('Process.Start') -or $src.Contains('SpecialFolder.LocalApplicationData')){throw 'Not isolated'}
$src|Set-Content "$dir/Setup.cs" -Encoding utf8NoBOM
& "$f\csc.exe" /nologo /codepage:65001 /resource:bin\RoomieBashTray.exe,RMH "/out:$dir\test.exe" "$dir\Setup.cs"
if($LASTEXITCODE){throw "compile"}
$target="$dir/Programs/RMH/RoomieBashTray.exe"
function Test-Payload {
 & "$dir/test.exe"
 if($LASTEXITCODE -or (Get-FileHash $target).Hash -ne (Get-FileHash bin/RoomieBashTray.exe).Hash){throw 'payload mismatch'}
}
Test-Payload
"PASS clean setup"
"0`n136" | Set-Content "$target.state"
Test-Payload
"PASS reinstall"
[IO.File]::WriteAllText($target,'damaged fixture')
Test-Payload
if((Get-Content "$target.state")[1] -ne '136'){throw 'counter lost'}
"PASS repair and state"
$backup=Get-ChildItem "$target.*.backup"
if(@($backup).Count -ne 1 -or (Get-Content $backup.FullName -Raw) -ne 'damaged fixture'){throw "backup failed"}
"PASS damaged file backed up"
