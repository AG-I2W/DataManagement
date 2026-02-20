using DataManagement.Core.Models;
using DataManagement.Core.DTOs;

namespace DataManagement.Core.Interfaces;

public interface IStoreRepository : IRepository<Store>
{
    Task<IEnumerable<Store>> GetStoresByTypeAsync(string storeType);
    Task<IEnumerable<Store>> GetStoresByCityAsync(string city);
    Task<IEnumerable<Store>> SearchStoresAsync(string searchTerm);
}

public interface IProductRepository : IRepository<Product>
{
    Task<Product?> GetProductByBarcodeAsync(string barcode);
    Task<Product?> GetByUpcCodeAsync(string upcCode);
    Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId);
    Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm);
    Task<IEnumerable<Product>> GetProductsByBrandAsync(string brand);
    Task<IEnumerable<Receipt>> GetReceiptsByProductIdAsync(int productId);
}

public interface ICategoryRepository : IRepository<Category>
{
    Task<IEnumerable<Category>> GetRootCategoriesAsync();
    Task<IEnumerable<Category>> GetCategoriesByParentAsync(int parentCategoryId);
    Task<IEnumerable<Category>> GetCategoryHierarchyAsync();
}

public interface ITagRepository : IRepository<Tag>
{
    Task<IEnumerable<Tag>> GetTagsByUserAsync(int userId);
    Task<IEnumerable<Tag>> GetGlobalTagsAsync();
    Task<Tag?> GetByNameAsync(string tagName);
    Task<bool> ApplyTagToReceiptAsync(int tagId, int receiptId);
    Task<bool> RemoveTagFromReceiptAsync(int tagId, int receiptId);
    Task<IEnumerable<Tag>> GetTagsForReceiptAsync(int receiptId);
    Task<IEnumerable<Tag>> GetMostUsedTagsAsync(int limit);
}