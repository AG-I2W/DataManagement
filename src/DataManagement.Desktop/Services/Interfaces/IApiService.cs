using DataManagement.Core.DTOs;
using DataManagement.Core.Enums;

namespace DataManagement.Desktop.Services;

public interface IApiService
{
    // Connection testing
    Task<bool> TestConnectionAsync();
    
    // Authentication
    Task<AuthResultDTO> LoginAsync(LoginRequestDTO loginDto);
    Task<AuthResultDTO> RegisterAsync(RegisterUserDTO registerDto);
    Task<bool> LogoutAsync();
    Task<UserDTO> GetCurrentUserAsync();

    // Users
    Task<IEnumerable<UserDTO>> GetUsersAsync(int page = 1, int pageSize = 20);
    Task<UserDTO> GetUserAsync(int userId);
    Task<UserDTO> CreateUserAsync(CreateUserDTO userDto);
    Task<UserDTO> UpdateUserAsync(int userId, UpdateUserDTO userDto);
    Task<bool> DeleteUserAsync(int userId);

    // Receipts
    Task<IEnumerable<ReceiptDTO>> GetReceiptsAsync(int page = 1, int pageSize = 20);
    Task<ReceiptDTO> GetReceiptAsync(int receiptId);
    Task<ReceiptDTO> CreateReceiptAsync(CreateReceiptDTO receiptDto);
    Task<ReceiptDTO> UpdateReceiptAsync(int receiptId, UpdateReceiptDTO receiptDto);
    Task<bool> DeleteReceiptAsync(int receiptId);
    Task<byte[]> UploadReceiptImageAsync(int receiptId, byte[] imageData, string fileName);
    Task<IEnumerable<ReceiptDTO>> SearchReceiptsAsync(string query, DateTime? startDate = null, DateTime? endDate = null);

    // Stores
    Task<IEnumerable<StoreDTO>> GetStoresAsync(int page = 1, int pageSize = 20);
    Task<StoreDTO> GetStoreAsync(int storeId);
    Task<StoreDTO> CreateStoreAsync(CreateStoreDTO storeDto);
    Task<StoreDTO> UpdateStoreAsync(int storeId, UpdateStoreDTO storeDto);
    Task<bool> DeleteStoreAsync(int storeId);

    // Products
    Task<IEnumerable<ProductDTO>> GetProductsAsync(int page = 1, int pageSize = 20);
    Task<ProductDTO> GetProductAsync(int productId);
    Task<ProductDTO> CreateProductAsync(CreateProductDTO productDto);
    Task<ProductDTO> UpdateProductAsync(int productId, UpdateProductDTO productDto);
    Task<bool> DeleteProductAsync(int productId);

    // Categories
    Task<IEnumerable<CategoryDTO>> GetCategoriesAsync();
    Task<CategoryDTO> GetCategoryAsync(int categoryId);
    Task<CategoryDTO> CreateCategoryAsync(CreateCategoryDTO categoryDto);
    Task<CategoryDTO> UpdateCategoryAsync(int categoryId, UpdateCategoryDTO categoryDto);
    Task<bool> DeleteCategoryAsync(int categoryId);

    // Tags
    Task<IEnumerable<TagDTO>> GetTagsAsync();
    Task<TagDTO> GetTagAsync(int tagId);
    Task<TagDTO> CreateTagAsync(CreateTagDTO tagDto);
    Task<TagDTO> UpdateTagAsync(int tagId, UpdateTagDTO tagDto);
    Task<bool> DeleteTagAsync(int tagId);

    // Analytics
    Task<DashboardDataDTO> GetDashboardDataAsync(DateTime? startDate = null, DateTime? endDate = null);
    Task<IEnumerable<CategorySpendingDTO>> GetCategorySpendingAsync(DateTime? startDate = null, DateTime? endDate = null);
    Task<IEnumerable<StoreSpendingDTO>> GetStoreSpendingAsync(DateTime? startDate = null, DateTime? endDate = null);
    Task<IEnumerable<MonthlySpendingDTO>> GetMonthlySpendingAsync(int year);
    Task<TaxAnalysisDTO> GetTaxAnalysisAsync(DateTime? startDate = null, DateTime? endDate = null);
}