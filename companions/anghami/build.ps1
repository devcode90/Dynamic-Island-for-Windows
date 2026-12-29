# Builds AnghamiIsland.exe with the C# compiler that is part of Windows (.NET Framework 4.8, 64-bit).
$gac = 'C:\Windows\Microsoft.NET\assembly\GAC_MSIL'
$refs = @(
    "$gac\System.Runtime\v4.0_4.0.0.0__b03f5f7f11d50a3a\System.Runtime.dll"
    "$gac\System.Runtime.WindowsRuntime\v4.0_4.0.0.0__b77a5c561934e089\System.Runtime.WindowsRuntime.dll"
    "$gac\System.Runtime.InteropServices.WindowsRuntime\v4.0_4.0.0.0__b03f5f7f11d50a3a\System.Runtime.InteropServices.WindowsRuntime.dll"
    'Accessibility.dll', 'System.Web.Extensions.dll', 'System.Windows.Forms.dll', 'System.Drawing.dll'
) + (Get-ChildItem C:\Windows\System32\WinMetadata\*.winmd | Select-Object -ExpandProperty FullName)
& C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /codepage:65001 /target:winexe /optimize+ /platform:x64 "/win32icon:$PSScriptRoot\island.ico" "/out:$PSScriptRoot\AnghamiIsland.exe" ($refs | ForEach-Object { "/r:$_" }) "$PSScriptRoot\AnghamiIsland.cs"
exit $LASTEXITCODE
