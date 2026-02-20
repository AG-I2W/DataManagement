# Test both successful and failed login scenarios
Write-Host "=== Testing Login API After Fixes ===" -ForegroundColor Yellow

# Test 1: Valid credentials
Write-Host "`n1. Testing VALID credentials:" -ForegroundColor Cyan
$validBody = @{
    Username = "uitest2024"
    Password = "Test123!"
} | ConvertTo-Json

try {
    $response = Invoke-RestMethod -Uri "http://localhost:5094/api/Auth/login" -Method POST -Body $validBody -ContentType "application/json"
    Write-Host "✅ SUCCESS: $($response.Success)" -ForegroundColor Green
    Write-Host "Message: $($response.Message)" -ForegroundColor Green
    Write-Host "User: $($response.User.Username)" -ForegroundColor Cyan
} catch {
    Write-Host "❌ ERROR: $($_.Exception.Message)" -ForegroundColor Red
}

# Test 2: Invalid credentials
Write-Host "`n2. Testing INVALID credentials:" -ForegroundColor Cyan
$invalidBody = @{
    Username = "uitest2024"
    Password = "WrongPassword!"
} | ConvertTo-Json

try {
    $response = Invoke-RestMethod -Uri "http://localhost:5094/api/Auth/login" -Method POST -Body $invalidBody -ContentType "application/json"
    Write-Host "Response Success: $($response.Success)" -ForegroundColor $(if($response.Success) { "Green" } else { "Yellow" })
    Write-Host "Message: $($response.Message)" -ForegroundColor $(if($response.Success) { "Green" } else { "Yellow" })
} catch {
    Write-Host "❌ ERROR: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "`n=== Test Complete ===" -ForegroundColor Yellow