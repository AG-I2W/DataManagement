# Receipt Testing Verification Script
# This script helps verify receipt data after testing Add/Update functionality

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "RECEIPT TESTING VERIFICATION SCRIPT" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if API is running
Write-Host "1. Checking API Status..." -ForegroundColor Yellow
$port = 5094
$connection = Get-NetTCPConnection -LocalPort $port -ErrorAction SilentlyContinue
if ($connection) {
    Write-Host "   ✅ API is running on port $port" -ForegroundColor Green
} else {
    Write-Host "   ❌ API is NOT running on port $port" -ForegroundColor Red
    exit
}

Write-Host ""

# Show current users
Write-Host "2. Available Users:" -ForegroundColor Yellow
sqlcmd -S localhost -d DataManagement -E -Q "SELECT user_id, username, email FROM users ORDER BY user_id" -h -1
Write-Host ""

# Show receipts with user information
Write-Host "3. Receipts in Database:" -ForegroundColor Yellow
sqlcmd -S localhost -d DataManagement -E -Q @"
SELECT 
    r.receipt_id,
    r.store_id,
    s.store_name,
    r.purchase_date,
    r.total_amount,
    r.payment_method,
    r.created_at
FROM receipts r
LEFT JOIN stores s ON r.store_id = s.store_id
ORDER BY r.receipt_id DESC
"@ -h -1

Write-Host ""

# Show UserReceipt relationships
Write-Host "4. User-Receipt Relationships (for audit):" -ForegroundColor Yellow
sqlcmd -S localhost -d DataManagement -E -Q @"
SELECT 
    ur.user_receipt_id,
    ur.user_id,
    u.username,
    ur.receipt_id,
    ur.relationship_type,
    ur.can_edit,
    ur.can_delete,
    ur.created_at
FROM user_receipts ur
JOIN users u ON ur.user_id = u.user_id
ORDER BY ur.receipt_id DESC
"@ -h -1

Write-Host ""

# Show latest receipt details
Write-Host "5. Latest Receipt Details:" -ForegroundColor Yellow
sqlcmd -S localhost -d DataManagement -E -Q @"
SELECT TOP 1
    r.receipt_id,
    r.store_id,
    s.store_name,
    r.purchase_date,
    r.total_amount,
    r.subtotal_amount,
    r.tax_amount,
    r.discount_amount,
    r.tip_amount,
    r.payment_method,
    r.receipt_number,
    r.cashier_name,
    r.notes,
    r.receipt_status,
    r.created_at,
    r.updated_at
FROM receipts r
LEFT JOIN stores s ON r.store_id = s.store_id
ORDER BY r.receipt_id DESC
"@ -h -1

Write-Host ""

# Show receipt audit trail
Write-Host "6. Receipt Audit Trail:" -ForegroundColor Yellow
sqlcmd -S localhost -d DataManagement -E -Q @"
SELECT TOP 5
    audit_id,
    receipt_id,
    user_id,
    action,
    old_values,
    new_values,
    created_at
FROM receipt_audits
ORDER BY audit_id DESC
"@ -h -1

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Verification Complete!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
