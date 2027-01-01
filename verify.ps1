$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
$report=Join-Path $PSScriptRoot 'bin/qa.txt'
New-Item -ItemType Directory -Force bin | Out-Null
"Started UTC $([datetime]::UtcNow.ToString('s'))" | Set-Content $report
foreach($suite in 'test','setup-test','home-test','covered','batch-test','edit-test','read-test','fetch-test','glob-test','mixed-test','route-test','sidebar-test','integration'){
    Set-Location $PSScriptRoot
    $global:LASTEXITCODE=0
    try{
        & "$PSScriptRoot/$suite.ps1" | Tee-Object -FilePath $report -Append
        if($LASTEXITCODE){throw "Exit $LASTEXITCODE"}
    }catch{
        "FAIL $suite $_" | Add-Content $report
        throw
    }finally{Set-Location $PSScriptRoot}
    "PASS $suite" | Add-Content $report
}
$exe=(Resolve-Path bin/RoomieBashTray.exe).Path
$setup=(Resolve-Path bin/RMH-Setup.exe).Path
$version=[Reflection.AssemblyName]::GetAssemblyName($exe).Version.ToString(3)
$embedded=[Reflection.Assembly]::Load([IO.File]::ReadAllBytes($setup)).GetManifestResourceStream("RMH")
if(!$embedded){throw "Missing embedded EXE"}
try{
    $hash=(Get-FileHash $exe -Algorithm SHA256).Hash
    if((Get-FileHash -InputStream $embedded -Algorithm SHA256).Hash -ne $hash){throw "Setup embeds a different build"}
}finally{$embedded.Dispose()}
"PASS installer payload $version $hash" | Tee-Object -FilePath $report -Append
"MANUAL CHECKS REQUIRED: real RoomieHome, new PC, update from previous release, uninstall, macOS" | Add-Content $report
