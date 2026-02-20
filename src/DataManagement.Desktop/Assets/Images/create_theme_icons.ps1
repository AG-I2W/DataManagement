# PowerShell script to create theme toggle icons (sun and moon) for WPF application
# Creates 32x32 PNG icons with proper rendering

Add-Type -AssemblyName System.Drawing

# Create Sun Icon (32x32) - For Light Mode
$sunSize = 32
$sunBitmap = New-Object System.Drawing.Bitmap($sunSize, $sunSize)
$g = [System.Drawing.Graphics]::FromImage($sunBitmap)
$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$g.Clear([System.Drawing.Color]::Transparent)

# Orange/Yellow color for sun
$sunBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 255, 165, 0))
$sunPen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(255, 255, 165, 0), 2)
$sunPen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
$sunPen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round

# Draw sun circle (center)
$g.FillEllipse($sunBrush, 10, 10, 12, 12)

# Draw sun rays (8 rays)
$centerX = 16
$centerY = 16
$rayLength = 6
$rayStartDist = 8

for ($i = 0; $i -lt 8; $i++) {
    $angle = ($i * 45) * [Math]::PI / 180
    $x1 = $centerX + [Math]::Cos($angle) * $rayStartDist
    $y1 = $centerY + [Math]::Sin($angle) * $rayStartDist
    $x2 = $centerX + [Math]::Cos($angle) * ($rayStartDist + $rayLength)
    $y2 = $centerY + [Math]::Sin($angle) * ($rayStartDist + $rayLength)
    $g.DrawLine($sunPen, $x1, $y1, $x2, $y2)
}

$g.Dispose()
$sunBitmap.Save("sun.png", [System.Drawing.Imaging.ImageFormat]::Png)
$sunBitmap.Dispose()
$sunBrush.Dispose()
$sunPen.Dispose()

Write-Host "Created sun.png (32x32)" -ForegroundColor Green

# Create Moon Icon (32x32) - For Dark Mode
$moonSize = 32
$moonBitmap = New-Object System.Drawing.Bitmap($moonSize, $moonSize)
$g = [System.Drawing.Graphics]::FromImage($moonBitmap)
$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$g.Clear([System.Drawing.Color]::Transparent)

# Sky blue color for moon
$moonBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 135, 206, 235))

# Draw moon crescent
# Full circle
$g.FillEllipse($moonBrush, 8, 6, 18, 18)

# Cut out part to create crescent
$cutoutBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(0, 0, 0, 0))
$g.CompositingMode = [System.Drawing.Drawing2D.CompositingMode]::SourceCopy
$g.FillEllipse($cutoutBrush, 13, 8, 14, 14)

$g.Dispose()
$moonBitmap.Save("moon.png", [System.Drawing.Imaging.ImageFormat]::Png)
$moonBitmap.Dispose()
$moonBrush.Dispose()
$cutoutBrush.Dispose()

Write-Host "Created moon.png (32x32)" -ForegroundColor Green

Write-Host "`nIcon creation complete!" -ForegroundColor Cyan
Write-Host "Files created in current directory" -ForegroundColor Cyan
