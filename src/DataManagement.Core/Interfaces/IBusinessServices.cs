using DataManagement.Core.DTOs;

namespace DataManagement.Core.Interfaces;

public interface IReceiptService
{
    Task<ReceiptDto?> GetReceiptByIdAsync(int receiptId, int userId);
    Task<PagedResultDto<ReceiptDto>> GetUserReceiptsAsync(int userId, ReceiptSearchDto searchDto);
    Task<ReceiptDto> CreateReceiptAsync(CreateReceiptDto createReceiptDto, int userId);
    Task<ReceiptDto?> UpdateReceiptAsync(int receiptId, UpdateReceiptDto updateReceiptDto, int userId);
    Task<bool> DeleteReceiptAsync(int receiptId, int userId);
    Task<bool> ShareReceiptAsync(int receiptId, int ownerId, ShareReceiptDto shareDto);
    Task<SpendingSummaryDto> GetSpendingSummaryAsync(int userId, DateTime? startDate, DateTime? endDate);
    Task<IEnumerable<ReceiptDto>> SearchReceiptsAsync(int userId, string searchTerm);
}

public interface IStoreService
{
    Task<StoreDto?> GetStoreByIdAsync(int storeId);
    Task<PagedResultDto<StoreDto>> GetStoresAsync(int page, int pageSize);
    Task<StoreDto> CreateStoreAsync(CreateStoreDto createStoreDto);
    Task<StoreDto?> UpdateStoreAsync(int storeId, StoreDto storeDto);
    Task<bool> DeleteStoreAsync(int storeId);
    Task<IEnumerable<StoreDto>> SearchStoresAsync(string searchTerm);
    Task<IEnumerable<StoreDto>> GetStoresByTypeAsync(string storeType);
}

public interface IProductService
{
    Task<ProductDto?> GetProductByIdAsync(int productId);
    Task<ProductDto?> GetProductByBarcodeAsync(string barcode);
    Task<PagedResultDto<ProductDto>> GetProductsAsync(int page, int pageSize);
    Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto);
    Task<ProductDto?> UpdateProductAsync(int productId, ProductDto productDto);
    Task<bool> DeleteProductAsync(int productId);
    Task<IEnumerable<ProductDto>> SearchProductsAsync(string searchTerm);
    Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(int categoryId);
}