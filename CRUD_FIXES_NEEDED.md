# CRUD Functionality Fixes Needed

## Current Issues

### 1. **Missing XAML Files or Improper Linking**
The code-behind files (`.xaml.cs`) exist but are not properly connected to their XAML counterparts. This causes:
- `InitializeComponent()` errors
- Named controls (like `ReceiptsDataGrid`, `StoreFilter`) not found
- Views not rendering properly

### 2. **Placeholder Edit/Add Dialog Windows**
All Edit windows (`EditStoreWindow`, `EditCategoryWindow`, etc.) are currently empty placeholders that just close with DialogResult = true without actually performing any updates.

### 3. **Missing API Integration in Dialogs**
The dialog windows need to:
- Load existing data for Edit operations
- Make POST/PUT/DELETE requests to the API
- Handle validation and error messages
- Return updated data to the calling view

## Files That Need Fixing

### Views (Main Screens)
1. `ReceiptsView.xaml` + `.xaml.cs`
2. `StoresView.xaml` + `.xaml.cs`
3. `ProductsView.xaml` + `.xaml.cs`
4. `CategoriesView.xaml` + `.xaml.cs`
5. `TagsView.xaml` + `.xaml.cs`

### Dialog Windows (Add Operations)
1. `AddReceiptWindow.xaml` + `.xaml.cs`
2. `AddStoreWindow.xaml` + `.xaml.cs`
3. `AddProductWindow.xaml` + `.xaml.cs`
4. `AddCategoryWindow.xaml` + `.xaml.cs`
5. `AddTagWindow.xaml` + `.xaml.cs`

### Dialog Windows (Edit Operations)
1. `EditReceiptWindow.xaml` + `.xaml.cs`
2. `EditStoreWindow.xaml` + `.xaml.cs`
3. `EditProductWindow.xaml` + `.xaml.cs`
4. `EditCategoryWindow.xaml` + `.xaml.cs`
5. `EditTagWindow.xaml` + `.xaml.cs`

## Required Functionality for Each Entity

### Stores
**Add Store Window:**
- Store Name (TextBox)
- Address (TextBox)
- City (TextBox)
- State (TextBox)
- Zip Code (TextBox)
- Phone (TextBox)
- Website (TextBox)
- Save/Cancel buttons

**Edit Store Window:**
- Load existing store data by ID
- Same fields as Add
- Update via PUT `/api/stores/{id}`

**Delete:**
- Confirmation dialog
- DELETE `/api/stores/{id}`

### Categories
**Add Category Window:**
- Category Name (TextBox)
- Description (TextBox)
- Parent Category (ComboBox - optional)
- Icon/Color picker (optional)
- Save/Cancel buttons

**Edit Category Window:**
- Load existing category data by ID
- Same fields as Add
- Update via PUT `/api/categories/{id}`

**Delete:**
- Check for child categories/products
- Confirmation dialog
- DELETE `/api/categories/{id}`

### Products
**Add Product Window:**
- Product Name (TextBox)
- Description (TextBox)
- Category (ComboBox)
- Brand (TextBox)
- Barcode/UPC (TextBox)
- Price (TextBox - decimal)
- Save/Cancel buttons

**Edit Product Window:**
- Load existing product data by ID
- Same fields as Add
- Update via PUT `/api/products/{id}`

**Delete:**
- Confirmation dialog
- DELETE `/api/products/{id}`

### Tags
**Add Tag Window:**
- Tag Name (TextBox)
- Description (TextBox)
- Color (ColorPicker)
- Save/Cancel buttons

**Edit Tag Window:**
- Load existing tag data by ID
- Same fields as Add
- Update via PUT `/api/tags/{id}`

**Delete:**
- Confirmation dialog
- DELETE `/api/tags/{id}`

### Receipts
**Add Receipt Window:**
- Store (ComboBox)
- Purchase Date (DatePicker)
- Total Amount (TextBox - decimal)
- Payment Method (ComboBox)
- Receipt Image (File picker)
- Items List (DataGrid with Add/Remove)
- Save/Cancel buttons

**Edit Receipt Window:**
- Load existing receipt data by ID
- Same fields as Add
- Update via PUT `/api/receipts/{id}`

**Delete:**
- Confirmation dialog
- DELETE `/api/receipts/{id}`

## Implementation Pattern

### Standard Dialog Window Structure

```xaml
<Window x:Class="DataManagement.Desktop.Views.EditStoreWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Edit Store" Height="450" Width="500"
        WindowStartupLocation="CenterOwner">
    <Grid Margin="20">
        <Grid.RowDefinitions>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="*"/>
            <RowDefinition Height="Auto"/>
        </Grid.RowDefinitions>
        
        <!-- Form Fields -->
        <StackPanel Grid.Row="1">
            <Label Content="Store Name:"/>
            <TextBox x:Name="StoreNameTextBox" Margin="0,0,0,10"/>
            
            <Label Content="Address:"/>
            <TextBox x:Name="AddressTextBox" Margin="0,0,0,10"/>
            
            <!-- More fields... -->
        </StackPanel>
        
        <!-- Action Buttons -->
        <StackPanel Grid.Row="2" Orientation="Horizontal" HorizontalAlignment="Right">
            <Button Content="Save" Click="Save_Click" Width="80" Margin="0,0,10,0"/>
            <Button Content="Cancel" Click="Cancel_Click" Width="80" IsCancel="True"/>
        </StackPanel>
    </Grid>
</Window>
```

```csharp
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using DataManagement.Core.DTOs;

namespace DataManagement.Desktop.Views
{
    public partial class EditStoreWindow : Window
    {
        private readonly HttpClient _httpClient;
        private readonly int _storeId;
        private StoreDto _currentStore;

        public EditStoreWindow(int storeId)
        {
            InitializeComponent();
            _storeId = storeId;
            
            var baseUrl = "http://localhost:5094";
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(baseUrl + "/");
            
            LoadStoreDataAsync();
        }

        private async void LoadStoreDataAsync()
        {
            try
            {
                _currentStore = await _httpClient.GetFromJsonAsync<StoreDto>($"api/stores/{_storeId}");
                
                if (_currentStore != null)
                {
                    StoreNameTextBox.Text = _currentStore.StoreName;
                    AddressTextBox.Text = _currentStore.Address;
                    // ... populate other fields
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading store: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var updateDto = new UpdateStoreDto
                {
                    StoreName = StoreNameTextBox.Text,
                    Address = AddressTextBox.Text,
                    // ... other fields
                };

                var response = await _httpClient.PutAsJsonAsync($"api/stores/{_storeId}", updateDto);
                
                if (response.IsSuccessStatusCode)
                {
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Failed to update store", "Error", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
```

## Priority Order for Fixes

1. **Stores** - Simplest entity, good starting point
2. **Categories** - Has hierarchy, moderate complexity
3. **Tags** - Similar to categories
4. **Products** - Depends on categories
5. **Receipts** - Most complex, has items and relationships

## API Endpoints to Use

All endpoints are available at `http://localhost:5094/api/`:

- **Stores**: GET/POST/PUT/DELETE `/stores`, GET `/stores/{id}`
- **Categories**: GET/POST/PUT/DELETE `/categories`, GET `/categories/{id}`
- **Products**: GET/POST/PUT/DELETE `/products`, GET `/products/{id}`
- **Tags**: GET/POST/PUT/DELETE `/tags`, GET `/tags/{id}`
- **Receipts**: GET/POST/PUT/DELETE `/receipts`, GET `/receipts/{id}`

## Testing Checklist

For each entity, test:
- [ ] View loads and displays data
- [ ] Add button opens dialog
- [ ] Add dialog saves new record
- [ ] Edit button opens dialog with existing data
- [ ] Edit dialog updates record
- [ ] Delete button shows confirmation
- [ ] Delete removes record
- [ ] Grid refreshes after operations
- [ ] Validation works (required fields)
- [ ] Error messages display properly

## Notes

- All dialogs should use ModernWPF styling for consistency
- Implement proper validation (required fields, data types)
- Show loading indicators during API calls
- Handle network errors gracefully
- Use async/await throughout
- Follow existing theme colors (DynamicResource bindings)
