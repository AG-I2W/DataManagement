# User Authentication Fix for Receipt Creation

## Problem
Receipts were being created with a default user ID (hardcoded to 1) instead of using the currently logged-in user's ID. Additionally, the default user ID 1 didn't exist in the database (actual users have IDs 11 and 12), causing foreign key constraint violations.

## Solution Overview
Implemented proper user authentication flow for receipt creation by passing the logged-in user's ID from the Desktop app through to the API.

## Changes Made

### 1. CreateReceiptDto.cs
**Location**: `src/DataManagement.Core/DTOs/CreateReceiptDto.cs`

**Change**: Added `UserId` property to allow the client to specify which user owns the receipt.

```csharp
public int? UserId { get; set; }  // User creating/owning the receipt
```

### 2. AddReceiptWindow.xaml.cs
**Location**: `src/DataManagement.Desktop/Views/Dialogs/AddReceiptWindow.xaml.cs`

**Changes**:
- Modified constructor to accept `userId` parameter
- Added private field to store user ID
- Updated CreateReceiptDto to include the logged-in user's ID

```csharp
private readonly int _userId;

public AddReceiptWindow(int userId)
{
    _userId = userId;
    InitializeComponent();
    // ... existing code
}

// In SaveReceipt_Click:
var createReceiptDto = new CreateReceiptDto
{
    UserId = _userId,  // Use the logged-in user ID
    // ... other properties
};
```

### 3. ReceiptsController.cs
**Location**: `src/DataManagement.Api/Controllers/ReceiptsController.cs`

**Changes**:
- Modified user validation logic to use `createReceiptDto.UserId` instead of hardcoded default
- Changed default fallback from user ID 1 to user ID 11 (first existing user)
- Fixed UserReceipt creation to use the validated `userId` variable

```csharp
// Use userId from DTO, fallback to first existing user if not provided
var userId = createReceiptDto.UserId ?? 11; // Default to first existing user
var user = await _userRepository.GetByIdAsync(userId);
if (user == null)
{
    return BadRequest($"User with ID {userId} not found.");
}

// Later in the transaction:
var userReceipt = new UserReceipt
{
    UserId = userId,  // Fixed from 'defaultUserId' to 'userId'
    ReceiptId = receipt.ReceiptId,
    // ... other properties
};
```

### 4. ReceiptsView.xaml.cs
**Location**: `src/DataManagement.Desktop/Views/ReceiptsView.xaml.cs`

**Changes**:
- Modified `AddReceipt_Click` to retrieve the current user from `AuthenticationService`
- Added validation to ensure user is logged in before allowing receipt creation
- Pass the current user's ID to `AddReceiptWindow` constructor

```csharp
private async void AddReceipt_Click(object sender, RoutedEventArgs e)
{
    // Get the current user from the authentication service
    var app = Application.Current as App;
    var currentUser = app?.AuthenticationService?.CurrentUser;

    if (currentUser == null)
    {
        MessageBox.Show("You must be logged in to add receipts.", "Authentication Required", 
            MessageBoxButton.OK, MessageBoxImage.Warning);
        return;
    }

    // Open the Add Receipt window with the current user ID
    var addReceiptWindow = new AddReceiptWindow(currentUser.UserId);
    if (addReceiptWindow.ShowDialog() == true)
    {
        await LoadReceipts();
    }
}
```

### 5. App.xaml.cs
**Location**: `src/DataManagement.Desktop/App.xaml.cs`

**Change**: Added public property to expose `AuthenticationService` for access by views.

```csharp
// Public property to access authentication service
public AuthenticationService? AuthenticationService => _authService;
```

## Authentication Flow

The complete authentication flow for receipt creation is now:

1. **User Login**: User logs in through `LoginWindow` → credentials validated → `AuthenticationService.CurrentUser` is set
2. **Receipt Creation Request**: User clicks "Add Receipt" button in `ReceiptsView`
3. **User Validation**: `ReceiptsView` retrieves `CurrentUser` from `AuthenticationService` and validates they're logged in
4. **Window Creation**: `AddReceiptWindow` is created with `currentUser.UserId` passed as parameter
5. **DTO Creation**: When user saves the receipt, `CreateReceiptDto` includes the `userId` from the constructor
6. **API Validation**: API receives the DTO, validates the user exists, and creates the receipt with proper user association
7. **Database Persistence**: Receipt is saved with the correct `user_id`, and `UserReceipt` record is created for the audit trail

## Database Impact

- **Receipts Table**: New receipts are now created with valid user references
- **UserReceipt Table**: Proper user-receipt relationships are maintained for audit trail
- **Audit Triggers**: Database audit triggers can now properly reference valid user IDs

## Testing Checklist

- [x] API project compiles successfully
- [x] Desktop project compiles successfully
- [ ] Login to Desktop app
- [ ] Navigate to Receipts view
- [ ] Click "Add Receipt" button
- [ ] Verify form opens correctly
- [ ] Fill receipt details and save
- [ ] Verify receipt saves with correct user_id
- [ ] Check database: `SELECT * FROM receipts ORDER BY receipt_id DESC`
- [ ] Check UserReceipt table: `SELECT * FROM user_receipts WHERE receipt_id = [new_receipt_id]`
- [ ] Verify no authentication errors

## Notes

- Default fallback user ID changed from 1 to 11 (first existing user in database)
- All compile errors fixed successfully
- XAML IntelliSense errors in VS Code are expected and will resolve after IDE reprocesses XAML files
- Build succeeds with only warnings (no errors)

## Related Files

- `src/DataManagement.Core/DTOs/CreateReceiptDto.cs`
- `src/DataManagement.Desktop/Views/Dialogs/AddReceiptWindow.xaml.cs`
- `src/DataManagement.Api/Controllers/ReceiptsController.cs`
- `src/DataManagement.Desktop/Views/ReceiptsView.xaml.cs`
- `src/DataManagement.Desktop/App.xaml.cs`
