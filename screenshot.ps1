Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

$screen = [System.Windows.Forms.Screen]::PrimaryScreen.Bounds
Write-Host "Screen size: $($screen.Width) x $($screen.Height)"

$bmp = New-Object System.Drawing.Bitmap $screen.Width, $screen.Height
$graphics = [System.Drawing.Graphics]::FromImage($bmp)
$graphics.CopyFromScreen($screen.X, $screen.Y, 0, 0, $bmp.Size)

$dir = "E:\Codespaces\OpenVisionStudio\logs"
if (-not (Test-Path $dir)) { New-Item -ItemType Directory -Path $dir | Out-Null }

$path = Join-Path $dir "screenshot.png"
$bmp.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
$bmp.Dispose()
$graphics.Dispose()

Write-Host "Screenshot saved: $path"
Get-Item $path | Select-Object FullName, Length