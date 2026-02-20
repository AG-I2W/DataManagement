# PowerShell script to create moon icon with stars for WPF application
# Creates 64x64 PNG icon matching the sun size with blue colors

Add-Type -AssemblyName System.Drawing

# Create Moon Icon with Stars (64x64) - Matching sun.png size
$moonSize = 64
$moonBitmap = New-Object System.Drawing.Bitmap($moonSize, $moonSize)
$g = [System.Drawing.Graphics]::FromImage($moonBitmap)
$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::HighQuality
$g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$g.Clear([System.Drawing.Color]::Transparent)

# Colors - Sky blue like in the reference image
$moonColor = [System.Drawing.Color]::FromArgb(255, 135, 206, 235)  # Sky blue
$starColor = [System.Drawing.Color]::FromArgb(255, 135, 206, 250)  # Light sky blue for stars
$moonBrush = New-Object System.Drawing.SolidBrush($moonColor)
$starBrush = New-Object System.Drawing.SolidBrush($starColor)

# Draw crescent moon - scaled up for 64x64
# Outer circle (full moon shape)
$outerCircle = New-Object System.Drawing.Drawing2D.GraphicsPath
$outerCircle.AddEllipse(12, 12, 28, 28)

# Inner circle to cut out (creates crescent)
$innerCircle = New-Object System.Drawing.Drawing2D.GraphicsPath
$innerCircle.AddEllipse(18, 8, 28, 28)

# Create crescent by excluding inner from outer
$moonRegion = New-Object System.Drawing.Region($outerCircle)
$moonRegion.Exclude($innerCircle)
$g.FillRegion($moonBrush, $moonRegion)

# Helper function to draw a simple 4-pointed star
function Draw-SimpleStar {
    param($g, $brush, $x, $y, $radius)
    
    # Create star with 4 main points (cross shape with small inner points)
    $angle = 0
    $points = New-Object 'System.Collections.Generic.List[System.Drawing.PointF]'
    
    for ($i = 0; $i -lt 8; $i++) {
        $currentAngle = $angle + ($i * 45) * [Math]::PI / 180
        if ($i % 2 -eq 0) {
            # Outer points
            $px = $x + [Math]::Cos($currentAngle) * $radius
            $py = $y + [Math]::Sin($currentAngle) * $radius
        } else {
            # Inner points
            $px = $x + [Math]::Cos($currentAngle) * ($radius * 0.4)
            $py = $y + [Math]::Sin($currentAngle) * ($radius * 0.4)
        }
        $points.Add([System.Drawing.PointF]::new($px, $py))
    }
    
    $g.FillPolygon($brush, $points.ToArray())
}

# Draw stars in positions scaled for 64x64
Draw-SimpleStar $g $starBrush 44 20 4.0   # Upper right star
Draw-SimpleStar $g $starBrush 48 36 3.0   # Middle right star
Draw-SimpleStar $g $starBrush 12 28 2.4   # Left star
Draw-SimpleStar $g $starBrush 32 48 3.6   # Bottom star

# Cleanup
$g.Dispose()
$moonBitmap.Save("moon.png", [System.Drawing.Imaging.ImageFormat]::Png)
$moonBitmap.Dispose()
$moonBrush.Dispose()
$starBrush.Dispose()
$moonRegion.Dispose()
$outerCircle.Dispose()
$innerCircle.Dispose()

Write-Host "Created moon.png with stars (64x64, blue)" -ForegroundColor Green
