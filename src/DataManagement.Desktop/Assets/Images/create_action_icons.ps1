# Create Refresh and Notification icons with better quality
Add-Type -AssemblyName System.Drawing

# Create Refresh Icon (32x32) - Circular arrow
$refreshSize = 32
$refreshBitmap = New-Object System.Drawing.Bitmap($refreshSize, $refreshSize)
$g = [System.Drawing.Graphics]::FromImage($refreshBitmap)
$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$g.Clear([System.Drawing.Color]::Transparent)

# Draw circular arrow (refresh symbol) in blue
$blueBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 70, 130, 180))
$bluePen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(255, 70, 130, 180), 2.5)
$bluePen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
$bluePen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round

# Draw main circular arc
$g.DrawArc($bluePen, 4, 4, 24, 24, 50, 280)

# Draw arrow head (triangle)
$arrowPoints = @(
    [System.Drawing.PointF]::new(26, 6),
    [System.Drawing.PointF]::new(29, 11),
    [System.Drawing.PointF]::new(23, 10)
)
$g.FillPolygon($blueBrush, $arrowPoints)

$refreshBitmap.Save("refresh.png", [System.Drawing.Imaging.ImageFormat]::Png)
$g.Dispose()
$refreshBitmap.Dispose()
$bluePen.Dispose()
$blueBrush.Dispose()
Write-Host "Refresh icon created: refresh.png"

# Create Notification Bell Icon (32x32)
$bellSize = 32
$bellBitmap = New-Object System.Drawing.Bitmap($bellSize, $bellSize)
$g2 = [System.Drawing.Graphics]::FromImage($bellBitmap)
$g2.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g2.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$g2.Clear([System.Drawing.Color]::Transparent)

# Draw bell in gold/yellow
$goldBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 255, 193, 7))

# Bell top knob
$g2.FillEllipse($goldBrush, 13, 4, 6, 6)

# Bell main body (using path for smooth curve)
$bellPath = New-Object System.Drawing.Drawing2D.GraphicsPath

# Create bell shape
$bellPath.AddBezier(11, 10, 8, 12, 7, 16, 7, 20)  # Left curve
$bellPath.AddLine(7, 20, 7, 22)  # Left bottom
$bellPath.AddLine(7, 22, 25, 22)  # Bottom
$bellPath.AddLine(25, 22, 25, 20)  # Right bottom
$bellPath.AddBezier(25, 20, 25, 16, 24, 12, 21, 10)  # Right curve
$bellPath.CloseFigure()

$g2.FillPath($goldBrush, $bellPath)

# Bell clapper (small circle)
$g2.FillEllipse($goldBrush, 14, 22, 4, 5)

$bellBitmap.Save("notification.png", [System.Drawing.Imaging.ImageFormat]::Png)
$g2.Dispose()
$bellBitmap.Dispose()
$goldBrush.Dispose()
Write-Host "Notification icon created: notification.png"

