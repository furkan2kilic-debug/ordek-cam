# OrdekCam.exe dosyasini derler (Windows'un kendi derleyicisiyle)
param([string]$Cikti = "$PSScriptRoot\OrdekCam.exe")
$fw = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319'
& "$PSScriptRoot\dil-uret.ps1" -Sozluk "$PSScriptRoot\sozluk.tsv" -Cikti "$PSScriptRoot\Dil.cs" -AyarDosyasi ayar.json | Out-Null
$refs = "$fw\WPF\PresentationFramework.dll", "$fw\WPF\PresentationCore.dll", "$fw\WPF\WindowsBase.dll", 'System.Xaml.dll', 'System.Web.Extensions.dll', 'System.Core.dll', 'System.Drawing.dll', 'System.Windows.Forms.dll'
& "$fw\csc.exe" /nologo /codepage:65001 /optimize+ /target:winexe /platform:x64 "/win32icon:$PSScriptRoot\simge.ico" "/out:$Cikti" ($refs | ForEach-Object { "/r:$_" }) "$PSScriptRoot\Bilgi.cs" "$PSScriptRoot\Cam.cs" "$PSScriptRoot\Deneme.cs" "$PSScriptRoot\Dil.cs"
exit $LASTEXITCODE
