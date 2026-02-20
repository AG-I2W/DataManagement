# 🧪 Receipt Add/Update Functionality Testing Guide

## Test Environment Setup

### Prerequisites
- ✅ API running on port 5094
- ✅ Database: DataManagement (SQL Server LocalDB)
- ✅ Test Users: 
  - User ID 11: `anshul` / `anshul1`
  - User ID 12: `anshul1` / `anshul1`
- ✅ Test Stores: 5 stores available (IDs 1-5)

---

## 📝 Test Case 1: Add New Receipt (Basic Test)

### Test Steps:
1. **Login to Desktop Application**
   - Username: `anshul`
   - Password: `anshul1`
   - ✅ Expected: Login successful, shows main dashboard

2. **Navigate to Receipts**
   - Click "Receipts" in the navigation menu
   - ✅ Expected: Receipts view loads (should be empty initially)

3. **Open Add Receipt Window**
   - Click "Add Receipt" button
   - ✅ Expected: Add Receipt dialog opens

4. **Fill Receipt Details** (Test Data):
   - Store: Select "Walmart Supercenter #1234"
   - Purchase Date: Today's date (default)
   - Subtotal: `100.00`
   - Tax: `8.75`
   - Discount: `10.00`
   - Tip: `0.00`
   - Total: Should auto-calculate to `98.75`
   - Payment Method: Select "Credit Card"
   - Receipt Number: `REC-001-TEST`
   - Cashier Name: `John Doe`
   - Notes: `Test receipt for user authentication`

5. **Save Receipt**
   - Click "Save" button
   - ✅ Expected: Success message, dialog closes, receipt appears in grid

6. **Verify in Database**
   - Run: `.\test_receipt_verification.ps1`
   - ✅ Expected Results:
     - Receipt ID: 1
     - Store ID: 1 (Walmart)
     - Total Amount: 98.75
     - Payment Method: Credit Card
     - Receipt Number: REC-001-TEST
     - UserReceipt entry created with user_id = 11 (anshul)
     - Audit trail entry created

---

## 📝 Test Case 2: Add Receipt with Different User

### Test Steps:
1. **Logout and Login as Different User**
   - Logout from current session
   - Login with:
     - Username: `anshul1`
     - Password: `anshul1`

2. **Add Another Receipt**
   - Store: Select "Target #5678"
   - Subtotal: `75.50`
   - Tax: `6.23`
   - Total: Should calculate to `81.73`
   - Payment Method: "Cash"
   - Receipt Number: `REC-002-TEST`

3. **Save and Verify**
   - ✅ Expected: Receipt saved with user_id = 12 (anshul1)
   - ✅ UserReceipt entry should show user_id = 12

---

## 📝 Test Case 3: Update Existing Receipt

### Test Steps:
1. **Select Receipt to Edit**
   - In Receipts grid, select the first receipt
   - Click "Edit" button (if available) or double-click the receipt

2. **Modify Receipt Details**:
   - Change Subtotal: `120.00`
   - Change Tax: `10.50`
   - Change Notes: `Updated receipt - testing update functionality`
   - Total should recalculate to: `130.50`

3. **Save Changes**
   - Click "Save" button
   - ✅ Expected: Success message, changes reflected in grid

4. **Verify in Database**
   - Run verification script
   - ✅ Expected:
     - Receipt total_amount updated to 130.50
     - updated_at timestamp changed
     - Audit trail shows UPDATE action
     - old_values and new_values JSON populated

---

## 📝 Test Case 4: Validation Tests

### Test 4a: Missing Required Fields
- Try to save receipt without selecting a store
- ✅ Expected: Validation error "Please select a store"

### Test 4b: Invalid Total Amount
- Clear the total amount field
- ✅ Expected: Validation error "Please enter a valid total amount"

### Test 4c: Missing Purchase Date
- Clear the purchase date
- ✅ Expected: Validation error "Please select a purchase date"

### Test 4d: Authentication Required
- (If possible) Try to open Add Receipt without being logged in
- ✅ Expected: "You must be logged in to add receipts" message

---

## 📝 Test Case 5: Auto-Calculation Test

### Test Steps:
1. **Open Add Receipt Dialog**
2. **Enter amounts in sequence**:
   - Subtotal: `50.00` → Total shows `50.00`
   - Tax: `4.00` → Total shows `54.00`
   - Discount: `5.00` → Total shows `49.00`
   - Tip: `6.00` → Total shows `55.00`
   - Final calculation: `50 + 4 - 5 + 6 = 55.00`
3. ✅ Expected: Total auto-calculates correctly at each step

---

## 🔍 Verification Queries

After each test, run these SQL queries to verify:

### Query 1: Check Receipt with User Info
```sql
SELECT 
    r.receipt_id,
    r.store_id,
    s.store_name,
    r.total_amount,
    r.payment_method,
    ur.user_id,
    u.username,
    r.created_at,
    r.updated_at
FROM receipts r
LEFT JOIN stores s ON r.store_id = s.store_id
LEFT JOIN user_receipts ur ON r.receipt_id = ur.receipt_id
LEFT JOIN users u ON ur.user_id = u.user_id
ORDER BY r.receipt_id DESC
```

### Query 2: Check Audit Trail
```sql
SELECT 
    audit_id,
    receipt_id,
    user_id,
    action,
    old_values,
    new_values,
    created_at
FROM receipt_audits
ORDER BY audit_id DESC
```

### Query 3: Verify User Association
```sql
SELECT 
    ur.user_receipt_id,
    ur.user_id,
    u.username,
    ur.receipt_id,
    ur.relationship_type,
    ur.can_edit,
    ur.can_delete
FROM user_receipts ur
JOIN users u ON ur.user_id = u.user_id
ORDER BY ur.user_receipt_id DESC
```

---

## 🐛 Expected Issues & Troubleshooting

### Issue 1: Receipt Not Saving
- **Check**: API logs for errors
- **Check**: User is logged in (CurrentUser not null)
- **Solution**: Verify all required fields are filled

### Issue 2: Wrong User ID
- **Check**: Run verification script to see which user_id is stored
- **Expected**: Should match logged-in user (11 for anshul, 12 for anshul1)
- **Solution**: If wrong, check AuthenticationService.CurrentUser

### Issue 3: Foreign Key Violation
- **Check**: API response for error details
- **Check**: Store ID exists in database
- **Solution**: Ensure store is selected from dropdown

### Issue 4: Total Not Auto-Calculating
- **Check**: Browser console for JavaScript errors
- **Check**: TextChanged event handlers are attached
- **Solution**: Restart application, try again

---

## ✅ Success Criteria

All tests pass if:
1. ✅ Receipts save successfully with correct user_id
2. ✅ UserReceipt entries created with proper user association
3. ✅ Audit trail captures INSERT and UPDATE actions
4. ✅ Different users can create receipts with their own user_id
5. ✅ Total amount auto-calculates correctly
6. ✅ Validation prevents invalid data entry
7. ✅ Updates modify existing records correctly
8. ✅ Timestamps (created_at, updated_at) are accurate

---

## 📊 Quick Verification Script

Run this after testing:
```powershell
.\test_receipt_verification.ps1
```

This will show:
- API status
- Available users
- All receipts with store info
- User-receipt relationships
- Latest receipt details
- Audit trail

---

## 📝 Test Results Template

| Test Case | Status | User | Receipt ID | Notes |
|-----------|--------|------|------------|-------|
| TC1: Add Receipt (anshul) | ⏳ | anshul (11) | - | |
| TC2: Add Receipt (anshul1) | ⏳ | anshul1 (12) | - | |
| TC3: Update Receipt | ⏳ | - | - | |
| TC4a: Validation - No Store | ⏳ | - | - | |
| TC4b: Validation - No Amount | ⏳ | - | - | |
| TC4c: Validation - No Date | ⏳ | - | - | |
| TC5: Auto-Calculate | ⏳ | - | - | |

**Legend**: ⏳ Pending | ✅ Pass | ❌ Fail

---

## 🎯 Next Steps After Testing

1. Document any bugs found
2. Verify all receipts have correct user associations
3. Check audit trail completeness
4. Test edge cases (very large amounts, special characters, etc.)
5. Test concurrent updates if needed
6. Performance testing with multiple receipts
