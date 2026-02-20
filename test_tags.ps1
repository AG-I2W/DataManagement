# Tag Testing Verification Script

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "TAG TESTING VERIFICATION" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Test 1: Check current tags
Write-Host "1. Current Tags in Database:" -ForegroundColor Yellow
sqlcmd -S localhost -d DataManagement -E -Q @"
SELECT 
    tag_id,
    tag_name,
    color,
    tag_type,
    is_global,
    created_by,
    usage_count,
    is_active,
    created_at
FROM tags
ORDER BY tag_id DESC
"@ -h -1

Write-Host ""

# Test 2: Test Add Tag via API
Write-Host "2. Testing Add Tag via API..." -ForegroundColor Yellow

$newTag = @{
    TagName = "Test Tag $(Get-Date -Format 'HHmmss')"
    Color = "#FF0000"
    Description = "Test tag created via PowerShell"
    TagType = "CUSTOM"
    IsGlobal = $false
    CreatedBy = 11  # User ID for 'anshul'
} | ConvertTo-Json

try {
    $response = Invoke-RestMethod -Uri "http://localhost:5094/api/tags" -Method POST -Body $newTag -ContentType "application/json"
    Write-Host "✅ Tag created successfully!" -ForegroundColor Green
    Write-Host "   Tag ID: $($response.tagId)" -ForegroundColor Green
    Write-Host "   Tag Name: $($response.tagName)" -ForegroundColor Green
    Write-Host "   Color: $($response.color)" -ForegroundColor Green
    Write-Host "   Created By: $($response.createdById)" -ForegroundColor Green
    $newTagId = $response.tagId
} catch {
    Write-Host "❌ Failed to create tag: $($_.Exception.Message)" -ForegroundColor Red
    $newTagId = $null
}

Write-Host ""

# Test 3: Verify tag was added
if ($newTagId) {
    Write-Host "3. Verifying newly created tag:" -ForegroundColor Yellow
    sqlcmd -S localhost -d DataManagement -E -Q "SELECT * FROM tags WHERE tag_id = $newTagId" -h -1
    Write-Host ""
}

# Test 4: Test Update Tag via API
if ($newTagId) {
    Write-Host "4. Testing Update Tag via API..." -ForegroundColor Yellow
    
    $updateTag = @{
        TagName = "Updated Test Tag"
        Color = "#00FF00"
        Description = "Updated description"
        TagType = "CUSTOM"
        IsGlobal = $false
    } | ConvertTo-Json

    try {
        $response = Invoke-RestMethod -Uri "http://localhost:5094/api/tags/$newTagId" -Method PUT -Body $updateTag -ContentType "application/json"
        Write-Host "✅ Tag updated successfully!" -ForegroundColor Green
    } catch {
        Write-Host "❌ Failed to update tag: $($_.Exception.Message)" -ForegroundColor Red
    }
    
    Write-Host ""
    
    Write-Host "5. Verifying updated tag:" -ForegroundColor Yellow
    sqlcmd -S localhost -d DataManagement -E -Q "SELECT tag_id, tag_name, color, description, updated_at FROM tags WHERE tag_id = $newTagId" -h -1
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Testing Complete!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
