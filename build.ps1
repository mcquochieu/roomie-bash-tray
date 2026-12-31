$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$f = "$env:windir\Microsoft.NET\Framework64\v4.0.30319"
New-Item -ItemType Directory -Force bin | Out-Null
foreach ($pair in @{Tray='RoomieBashTray'; Notice='RMHNotice'}.GetEnumerator()) {
    $extra = @()
    if ($pair.Key -eq "Tray") { $extra = @("src\Updater.cs","src\Alerts.cs","src\Recovery.cs") }
    & "$f\csc.exe" /nologo /codepage:65001 /target:winexe "/out:bin\$($pair.Value).exe" /reference:"$f\WPF\UIAutomationClient.dll" /reference:"$f\WPF\UIAutomationTypes.dll" /reference:"$f\WPF\WindowsBase.dll" "src\$($pair.Key).cs" "src\RoomieWindow.cs" @extra
    if ($LASTEXITCODE) { throw 'Build failed' }
}

