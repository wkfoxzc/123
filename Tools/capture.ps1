param(
    [string]$OutDir = "C:\Users\Admin\My project\Captures",
    [string]$Prefix = "shot",
    [string[]]$Steps = @("0:menu"),
    [switch]$NoLaunch
)

Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Windows.Forms

Add-Type @"
using System;
using System.Runtime.InteropServices;
public class Win32 {
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
    [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr hWnd, IntPtr hdcBlt, uint nFlags);
    [DllImport("user32.dll")] public static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);
    [DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);
    [DllImport("user32.dll")] public static extern bool ClientToScreen(IntPtr hWnd, ref POINT lpPoint);
    [StructLayout(LayoutKind.Sequential)] public struct RECT { public int Left, Top, Right, Bottom; }
    [StructLayout(LayoutKind.Sequential)] public struct POINT { public int X, Y; }
}
"@

function Capture-Window([IntPtr]$hwnd, [string]$path) {
    $r = New-Object Win32+RECT
    [Win32]::GetClientRect($hwnd, [ref]$r) | Out-Null
    $w = $r.Right - $r.Left
    $h = $r.Bottom - $r.Top
    if ($w -le 0 -or $h -le 0) { $w = 1280; $h = 720 }

    # chụp đúng phần client (bỏ thanh tiêu đề) để không bị lệch khung
    $pt = New-Object Win32+POINT
    [Win32]::ClientToScreen($hwnd, [ref]$pt) | Out-Null
    $bmp = New-Object System.Drawing.Bitmap($w, $h)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.CopyFromScreen($pt.X, $pt.Y, 0, 0, (New-Object System.Drawing.Size($w, $h)))
    $g.Dispose()
    $bmp.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
    return $true
}

function Send-Key([byte]$vk) {
    [Win32]::keybd_event($vk, 0, 0, [UIntPtr]::Zero)
    Start-Sleep -Milliseconds 60
    [Win32]::keybd_event($vk, 0, 2, [UIntPtr]::Zero)
}

if (-not $NoLaunch) {
    Start-Process -FilePath "C:\Users\Admin\My project\Builds\Windows\BepTruong.exe" |
        Out-Null
    Start-Sleep -Seconds 8
}

$p = Get-Process BepTruong -ErrorAction SilentlyContinue | Select-Object -First 1
if (-not $p) { Write-Output "BepTruong is not running"; exit 1 }
$hwnd = $p.MainWindowHandle
[Win32]::ShowWindow($hwnd, 9) | Out-Null
[Win32]::SetForegroundWindow($hwnd) | Out-Null
Start-Sleep -Milliseconds 800

foreach ($step in $Steps) {
    $parts = $step.Split(":")
    $delay = [int]$parts[0]
    $name = $parts[1]
    if ($delay -gt 0) { Start-Sleep -Seconds $delay }
    if ($parts.Count -ge 3) { Send-Key ([byte]::Parse($parts[2], 'HexNumber')) }
    $path = Join-Path $OutDir ("{0}_{1}.png" -f $Prefix, $name)
    Capture-Window $hwnd $path | Out-Null
    Write-Output ("saved " + $path)
}
