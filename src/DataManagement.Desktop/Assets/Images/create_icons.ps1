# Create better sun and moon icons
Add-Type -AssemblyName System.Drawing

# Create Sun Icon (32x32)
$sunSize = 32
$sunBitmap = New-Object System.Drawing.Bitmap($sunSize, $sunSize)
$g = [System.Drawing.Graphics]::FromImage($sunBitmap)
$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g.Clear([System.Drawing.Color]::Transparent)

# Draw sun circle
$orangeBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 255, 165, 0))
$centerX = $sunSize / 2
$centerY = $sunSize / 2
$circleSize = 10
$g.FillEllipse($orangeBrush, $centerX - $circleSize/2, $centerY - $circleSize/2, $circleSize, $circleSize)

# Draw sun rays
$orangePen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(255, 255, 165, 0), 2)
for($i = 0; $i -lt 8; $i++) {
    $angle = $i * 45 * [Math]::PI / 180
    $x1 = $centerX + 8 * [Math]::Cos($angle)
    $y1 = $centerY + 8 * [Math]::Sin($angle)
    $x2 = $centerX + 14 * [Math]::Cos($angle)
    $y2 = $centerY + 14 * [Math]::Sin($angle)
    $g.DrawLine($orangePen, $x1, $y1, $x2, $y2)
}

$sunBitmap.Save("sun.png", [System.Drawing.Imaging.ImageFormat]::Png)
$g.Dispose()
$sunBitmap.Dispose()
Write-Host "Sun icon created: sun.png"

# Create Moon Icon (32x32)
$moonSize = 32
$moonBitmap = New-Object System.Drawing.Bitmap($moonSize, $moonSize)
$g2 = [System.Drawing.Graphics]::FromImage($moonBitmap)
$g2.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g2.Clear([System.Drawing.Color]::Transparent)

# Draw crescent moon
$skyBlueBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 135, 206, 250))
$g2.FillEllipse($skyBlueBrush, 6, 6, 20, 20)

# Cut out to make crescent
$transparentBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(0, 0, 0, 0))
$g2.CompositingMode = [System.Drawing.Drawing2D.CompositingMode]::SourceCopy
$g2.FillEllipse($transparentBrush, 12, 6, 20, 20)

$moonBitmap.Save("moon.png", [System.Drawing.Imaging.ImageFormat]::Png)
$g2.Dispose()
$moonBitmap.Dispose()
Write-Host "Moon icon created: moon.png"
