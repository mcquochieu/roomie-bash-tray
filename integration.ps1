$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$dir=Join-Path (Resolve-Path bin).Path ([guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory $dir|Out-Null
Copy-Item src,build.ps1 $dir -Recurse
Set-Location $dir
(Get-Content src/Updater.cs -Raw).Replace('RoomieHomeBashHelperLocal',[guid]::NewGuid().ToString('N')).Replace('Application.Idle+=FirstCheck;','').Replace('daily.Start();','')|Set-Content src/Updater.cs -Encoding utf8NoBOM
(Get-Content src/Alerts.cs -Raw).Replace('tray.ShowBalloonTip(10000,"RMH • Cần kiểm tra",text,ToolTipIcon.Warning);','')|Set-Content src/Alerts.cs -Encoding utf8NoBOM
(Get-Content src/Tray.cs -Raw).Replace('InitHome(silent);','openRequest=new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.AutoReset);').Replace('>90000','>2500').Replace('tray.Visible=true;','tray.Visible=false;').Replace('string msg=await Task.Run(()=>Scan(v));','string msg=await Task.FromResult("fixture");').Replace('h.BeginHealth(args);Application.Run(h);','h.BeginHealth(args);if(args[0]=="/recovered"){File.WriteAllText(Application.ExecutablePath+".proof",h.active+" "+h.count+" "+h.IdleForUpdate());h.StopGuard();return;}h.busy=true;Application.Run(h);') |Set-Content src/Tray.cs -Encoding utf8NoBOM
./build.ps1
$exe=(Resolve-Path bin/RoomieBashTray.exe).Path
"1" |Set-Content "$exe.recover"
"0`n123"|Set-Content "$exe.state"
$p=Start-Process -FilePath $exe -ArgumentList /fixture -PassThru -WindowStyle Hidden
if(!$p.WaitForExit(10000)){throw 'timeout'}
for($i=0;$i -lt 40 -and !(Test-Path "$exe.proof");$i++){Start-Sleep -Milliseconds 250}
Get-Content "$exe.health.log"
if((Get-Content "$exe.proof") -ne '0 123 True'){throw 'recovery failed'}
"PASS isolated timer recovery and idle check"
