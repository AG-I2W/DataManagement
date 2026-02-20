# Test both registration and login endpoints
Write-Host "=== Testing API Endpoints ===" -ForegroundColor Yellow

# Test Registration
Write-Host "`n1. Testing Registration..." -ForegroundColor Cyan
$regBody = @{
    Username = "newuser$(Get-Random -Maximum 9999)"
    Email = "newuser$(Get-Random -Maximum 9999)@test.com"
    Password = "Test123!"
    FirstName = "New"
    LastName = "User"
} | ConvertTo-Json

try {
    $regResponse = Invoke-RestMethod -Uri "http://localhost:5094/api/Auth/register" -Method POST -Body $regBody -ContentType "application/json"
    Write-Host "✅ REGISTRATION SUCCESS!" -ForegroundColor Green
    Write-Host "Success: $($regResponse.Success)" -ForegroundColor Green
    Write-Host "Message: $($regResponse.ErrorMessage)" -ForegroundColor Green
    if ($regResponse.User) {
        Write-Host "User ID: $($regResponse.User.UserId)" -ForegroundColor Cyan
        $testUsername = $regResponse.User.Username
    }
} catch {
    Write-Host "❌ REGISTRATION FAILED!" -ForegroundColor Red
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
    $testUsername = "uitest2024"  # fallback to existing user
}

# Test Login
Write-Host "`n2. Testing Login..." -ForegroundColor Cyan
$loginBody = @{
    Username = $testUsername
    Password = "Test123!"
} | ConvertTo-Json

try {
    $loginResponse = Invoke-RestMethod -Uri "http://localhost:5094/api/Auth/login" -Method POST -Body $loginBody -ContentType "application/json"
    Write-Host "✅ LOGIN SUCCESS!" -ForegroundColor Green
    Write-Host "Success: $($loginResponse.Success)" -ForegroundColor Green
    Write-Host "Message: $($loginResponse.Message)" -ForegroundColor Green
    if ($loginResponse.User) {
        Write-Host "User ID: $($loginResponse.User.UserId)" -ForegroundColor Cyan
        Write-Host "Username: $($loginResponse.User.Username)" -ForegroundColor Cyan
    }
} catch {
    Write-Host "❌ LOGIN FAILED!" -ForegroundColor Red
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "`n=== Test Complete ===" -ForegroundColor Yellow