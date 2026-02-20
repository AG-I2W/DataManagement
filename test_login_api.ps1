# Test login endpoint directly
$body = @{
    Username = "uitest2024"
    Password = "Test123!"
} | ConvertTo-Json

$headers = @{
    'Content-Type' = 'application/json'
}

try {
    Write-Host "Testing login API endpoint..." -ForegroundColor Yellow
    $response = Invoke-RestMethod -Uri "http://localhost:5094/api/Auth/login" -Method POST -Body $body -Headers $headers
    
    Write-Host "✅ LOGIN API TEST SUCCESSFUL!" -ForegroundColor Green
    Write-Host "Success: $($response.Success)" -ForegroundColor Green
    Write-Host "Message: $($response.Message)" -ForegroundColor Green
    Write-Host "User ID: $($response.User.UserId)" -ForegroundColor Cyan
    Write-Host "Username: $($response.User.Username)" -ForegroundColor Cyan
    Write-Host "Email: $($response.User.Email)" -ForegroundColor Cyan
    Write-Host "Token: $($response.Token)" -ForegroundColor Cyan
} catch {
    Write-Host "❌ LOGIN API TEST FAILED!" -ForegroundColor Red
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
    if ($_.Exception.Response) {
        $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
        $responseBody = $reader.ReadToEnd()
        Write-Host "Response Body: $responseBody" -ForegroundColor Red
    }
}