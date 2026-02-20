# PowerShell script to create sun icon for WPF application
# Creates 64x64 PNG icon to match moon size

Add-Type -AssemblyName System.Drawing

# Create Sun Icon (64x64) - For Light Mode
$sunSize = 64
$sunBitmap = New-Object System.Drawing.Bitmap($sunSize, $sunSize)
$g = [System.Drawing.Graphics]::FromImage($sunBitmap)
$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::HighQuality
$g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$g.Clear([System.Drawing.Color]::Transparent)

# Orange/Yellow color for sun
$sunBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 255, 165, 0))
$sunPen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(255, 255, 165, 0), 3)
$sunPen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
$sunPen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round

# Draw sun circle (center) - larger for 64x64
$g.FillEllipse($sunBrush, 20, 20, 24, 24)

# Draw sun rays (8 rays) - scaled for 64x64
$centerX = 32
$centerY = 32
$rayLength = 12
$rayStartDist = 16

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

Write-Host "Created sun.png (64x64)" -ForegroundColor Green
