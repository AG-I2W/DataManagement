using Microsoft.EntityFrameworkCore;
using DataManagement.Core.Interfaces;
using DataManagement.Core.Models;
using DataManagement.Core.DTOs;
using DataManagement.Infrastructure.Data;

namespace DataManagement.Infrastructure.Repositories;

public class StoreRepository : Repository<Store>, IStoreRepository
{
    private readonly DataManagementDbContext _dbContext;

    public StoreRepository(DataManagementDbContext context) : base(context)
    {
        _dbContext = context;
    }

    public async Task<IEnumerable<Store>> GetStoresByTypeAsync(string storeType)
    {
        return await _dbContext.Stores
            .Where(s => s.StoreType == storeType && s.IsActive)
            .OrderBy(s => s.StoreName)
            .ToListAsync();
    }

    public async Task<IEnumerable<Store>> GetStoresByCityAsync(string city)
    {
        return await _dbContext.Stores
            .Where(s => s.City == city && s.IsActive)
            .OrderBy(s => s.StoreName)
            .ToListAsync();
    }

    public async Task<IEnumerable<Store>> SearchStoresAsync(string searchTerm)
    {
        return await _dbContext.Stores
            .Where(s => s.IsActive && 
                       (s.StoreName.Contains(searchTerm) ||
                        (s.StoreAddress != null && s.StoreAddress.Contains(searchTerm)) ||
                        (s.City != null && s.City.Contains(searchTerm))))
            .OrderBy(s => s.StoreName)
            .ToListAsync();
    }
}

public class ProductRepository : Repository<Product>, IProductRepository
{
    private readonly DataManagementDbContext _dbContext;

    public ProductRepository(DataManagementDbContext context) : base(context)
    {
        _dbContext = context;
    }

    // Override GetAllAsync to include Category navigation property
    public new async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _dbContext.Products
            .Include(p => p.Category)
            .ToListAsync();
    }

    // Override GetByIdAsync to include Category navigation property
    public new async Task<Product?> GetByIdAsync(int id)
    {
        return await _dbContext.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.ProductId == id);
    }

    public async Task<Product?> GetProductByBarcodeAsync(string barcode)
    {
        return await _dbContext.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Barcode == barcode && p.IsActive);
    }

    public async Task<Product?> GetByUpcCodeAsync(string upcCode)
    {
        return await _dbContext.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.UpcCode == upcCode && p.IsActive);
    }

    public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId)
    {
        return await _dbContext.Products
            .Include(p => p.Category)
            .Where(p => p.CategoryId == categoryId && p.IsActive)
            .OrderBy(p => p.ProductName)
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm)
    {
        return await _dbContext.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive &&
                       (p.ProductName.Contains(searchTerm) ||
                        (p.Brand != null && p.Brand.Contains(searchTerm)) ||
                        (p.Barcode != null && p.Barcode.Contains(searchTerm)) ||
                        (p.Category != null && p.Category.CategoryName.Contains(searchTerm))))
            .OrderBy(p => p.ProductName)
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetProductsByBrandAsync(string brand)
    {
        return await _dbContext.Products
            .Include(p => p.Category)
            .Where(p => p.Brand == brand && p.IsActive)
            .OrderBy(p => p.ProductName)
            .ToListAsync();
    }

    public async Task<IEnumerable<Receipt>> GetReceiptsByProductIdAsync(int productId)
    {
        var receiptIds = await _dbContext.ReceiptItems
            .Where(ri => ri.ProductId == productId)
            .Select(ri => ri.ReceiptId)
            .Distinct()
            .ToListAsync();

        return await _dbContext.Receipts
            .Where(r => receiptIds.Contains(r.ReceiptId))
            .Include(r => r.Store)
            .OrderByDescending(r => r.PurchaseDate)
            .ToListAsync();
    }
}

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    private readonly DataManagementDbContext _dbContext;

    public CategoryRepository(DataManagementDbContext context) : base(context)
    {
        _dbContext = context;
    }

    public async Task<IEnumerable<Category>> GetRootCategoriesAsync()
    {
        return await _dbContext.Categories
            .Where(c => c.ParentCategoryId == null && c.IsActive)
            .OrderBy(c => c.CategoryName)
            .ToListAsync();
    }

    public async Task<IEnumerable<Category>> GetCategoriesByParentAsync(int parentCategoryId)
    {
        return await _dbContext.Categories
            .Where(c => c.ParentCategoryId == parentCategoryId && c.IsActive)
            .OrderBy(c => c.CategoryName)
            .ToListAsync();
    }

    public async Task<IEnumerable<Category>> GetCategoryHierarchyAsync()
    {
        return await _dbContext.Categories
            .Include(c => c.ParentCategory)
            .Include(c => c.SubCategories)
            .Where(c => c.IsActive)
            .OrderBy(c => c.CategoryName)
            .ToListAsync();
    }
}

public class TagRepository : Repository<Tag>, ITagRepository
{
    private readonly DataManagementDbContext _dbContext;

    public TagRepository(DataManagementDbContext context) : base(context)
    {
        _dbContext = context;
    }

    public async Task<IEnumerable<Tag>> GetTagsByUserAsync(int userId)
    {
        return await _dbContext.Tags
            .Where(t => t.CreatedBy == userId && t.IsActive)
            .OrderBy(t => t.TagName)
            .ToListAsync();
    }

    public async Task<IEnumerable<Tag>> GetGlobalTagsAsync()
    {
        return await _dbContext.Tags
            .Where(t => t.IsGlobal && t.IsActive)
            .OrderBy(t => t.TagName)
            .ToListAsync();
    }

    public async Task<Tag?> GetByNameAsync(string tagName)
    {
        return await _dbContext.Tags
            .FirstOrDefaultAsync(t => t.TagName == tagName && t.IsActive);
    }

    public async Task<bool> ApplyTagToReceiptAsync(int tagId, int receiptId)
    {
        try
        {
            // Check if tag and receipt exist
            var tag = await _dbContext.Tags.FindAsync(tagId);
            var receipt = await _dbContext.Receipts.FindAsync(receiptId);
            
            if (tag == null || receipt == null || !tag.IsActive)
                return false;

            // Check if tag is already applied
            var existingRelation = await _dbContext.ReceiptTags
                .FirstOrDefaultAsync(rt => rt.TagId == tagId && rt.ReceiptId == receiptId);
            
            if (existingRelation != null)
                return false;

            // Add the relationship
            _dbContext.ReceiptTags.Add(new ReceiptTag
            {
                TagId = tagId,
                ReceiptId = receiptId,
                AppliedAt = DateTime.UtcNow
            });

            // Update usage count
            tag.UsageCount++;
            tag.UpdatedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> RemoveTagFromReceiptAsync(int tagId, int receiptId)
    {
        try
        {
            var existingRelation = await _dbContext.ReceiptTags
                .FirstOrDefaultAsync(rt => rt.TagId == tagId && rt.ReceiptId == receiptId);
            
            if (existingRelation == null)
                return false;

            _dbContext.ReceiptTags.Remove(existingRelation);

            // Update usage count
            var tag = await _dbContext.Tags.FindAsync(tagId);
            if (tag != null && tag.UsageCount > 0)
            {
                tag.UsageCount--;
                tag.UpdatedAt = DateTime.UtcNow;
            }

            await _dbContext.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<IEnumerable<Tag>> GetTagsForReceiptAsync(int receiptId)
    {
        return await _dbContext.ReceiptTags
            .Where(rt => rt.ReceiptId == receiptId)
            .Include(rt => rt.Tag)
                .ThenInclude(t => t.CreatedByUser)
            .Select(rt => rt.Tag)
            .Where(t => t.IsActive)
            .OrderBy(t => t.TagName)
            .ToListAsync();
    }

    public async Task<IEnumerable<Tag>> GetMostUsedTagsAsync(int limit)
    {
        return await _dbContext.Tags
            .Where(t => t.IsActive)
            .OrderByDescending(t => t.UsageCount)
            .Take(limit)
            .ToListAsync();
    }
}