using Microsoft.EntityFrameworkCore;
using DataManagement.Core.Interfaces;
using DataManagement.Core.Models;
using DataManagement.Core.DTOs;
using DataManagement.Infrastructure.Data;

namespace DataManagement.Infrastructure.Repositories;

public class ReceiptRepository : Repository<Receipt>, IReceiptRepository
{
    private readonly DataManagementDbContext _dbContext;

    public ReceiptRepository(DataManagementDbContext context) : base(context)
    {
        _dbContext = context;
    }

    public async Task<PagedResultDto<Receipt>> GetUserReceiptsAsync(int userId, ReceiptSearchDto searchDto)
    {
        var query = _dbContext.Receipts
            .Include(r => r.Store)
            .Include(r => r.ReceiptItems)
                .ThenInclude(ri => ri.Product)
            .Include(r => r.ReceiptTags)
                .ThenInclude(rt => rt.Tag)
            .Where(r => r.UserReceipts.Any(ur => ur.UserId == userId));

        // Apply search filters
        if (!string.IsNullOrEmpty(searchDto.SearchTerm))
        {
            query = query.Where(r => 
                r.Store.StoreName.Contains(searchDto.SearchTerm) ||
                r.ReceiptNumber!.Contains(searchDto.SearchTerm) ||
                r.ReceiptItems.Any(ri => ri.Product.ProductName.Contains(searchDto.SearchTerm)) ||
                r.Notes!.Contains(searchDto.SearchTerm));
        }

        if (searchDto.StoreId.HasValue)
        {
            query = query.Where(r => r.StoreId == searchDto.StoreId.Value);
        }

        if (searchDto.StartDate.HasValue)
        {
            query = query.Where(r => r.PurchaseDate >= searchDto.StartDate.Value);
        }

        if (searchDto.EndDate.HasValue)
        {
            query = query.Where(r => r.PurchaseDate <= searchDto.EndDate.Value);
        }

        if (searchDto.MinAmount.HasValue)
        {
            query = query.Where(r => r.TotalAmount >= searchDto.MinAmount.Value);
        }

        if (searchDto.MaxAmount.HasValue)
        {
            query = query.Where(r => r.TotalAmount <= searchDto.MaxAmount.Value);
        }

        // Apply sorting
        query = searchDto.SortBy?.ToLower() switch
        {
            "date" => searchDto.SortDirection?.ToLower() == "desc" ? 
                query.OrderByDescending(r => r.PurchaseDate) : 
                query.OrderBy(r => r.PurchaseDate),
            "amount" => searchDto.SortDirection?.ToLower() == "desc" ? 
                query.OrderByDescending(r => r.TotalAmount) : 
                query.OrderBy(r => r.TotalAmount),
            "store" => searchDto.SortDirection?.ToLower() == "desc" ? 
                query.OrderByDescending(r => r.Store.StoreName) : 
                query.OrderBy(r => r.Store.StoreName),
            _ => query.OrderByDescending(r => r.PurchaseDate)
        };

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((searchDto.Page - 1) * searchDto.PageSize)
            .Take(searchDto.PageSize)
            .ToListAsync();

        return new PagedResultDto<Receipt>
        {
            Items = items,
            TotalCount = totalCount,
            Page = searchDto.Page,
            PageSize = searchDto.PageSize,
            TotalPages = (int)Math.Ceiling((double)totalCount / searchDto.PageSize)
        };
    }

    public async Task<Receipt?> GetUserReceiptByIdAsync(int receiptId, int userId)
    {
        return await _dbContext.Receipts
            .Include(r => r.Store)
            .Include(r => r.ReceiptItems)
                .ThenInclude(ri => ri.Product)
                    .ThenInclude(p => p.Category)
            .Include(r => r.ReceiptTags)
                .ThenInclude(rt => rt.Tag)
            .Include(r => r.UserReceipts)
                .ThenInclude(ur => ur.User)
            .FirstOrDefaultAsync(r => r.ReceiptId == receiptId && 
                                     r.UserReceipts.Any(ur => ur.UserId == userId));
    }

    public async Task<IEnumerable<Receipt>> GetReceiptsByStoreAsync(int storeId)
    {
        return await _dbContext.Receipts
            .Include(r => r.Store)
            .Include(r => r.ReceiptItems)
                .ThenInclude(ri => ri.Product)
            .Where(r => r.StoreId == storeId)
            .OrderByDescending(r => r.PurchaseDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Receipt>> GetReceiptsByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _dbContext.Receipts
            .Include(r => r.Store)
            .Include(r => r.ReceiptItems)
                .ThenInclude(ri => ri.Product)
            .Where(r => r.PurchaseDate >= startDate && r.PurchaseDate <= endDate)
            .OrderByDescending(r => r.PurchaseDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Receipt>> SearchReceiptsAsync(int userId, string searchTerm)
    {
        return await _dbContext.Receipts
            .Include(r => r.Store)
            .Include(r => r.ReceiptItems)
                .ThenInclude(ri => ri.Product)
            .Where(r => r.UserReceipts.Any(ur => ur.UserId == userId) &&
                       (r.Store.StoreName.Contains(searchTerm) ||
                        r.ReceiptNumber!.Contains(searchTerm) ||
                        r.ReceiptItems.Any(ri => ri.Product.ProductName.Contains(searchTerm)) ||
                        r.Notes!.Contains(searchTerm)))
            .OrderByDescending(r => r.PurchaseDate)
            .ToListAsync();
    }

    public async Task<SpendingSummaryDto> GetSpendingSummaryAsync(int userId, DateTime? startDate, DateTime? endDate)
    {
        var query = _dbContext.Receipts
            .Where(r => r.UserReceipts.Any(ur => ur.UserId == userId));

        if (startDate.HasValue)
            query = query.Where(r => r.PurchaseDate >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(r => r.PurchaseDate <= endDate.Value);

        var totalAmount = await query.SumAsync(r => r.TotalAmount);
        var totalReceipts = await query.CountAsync();

        return new SpendingSummaryDto
        {
            TotalSpent = totalAmount,
            TotalReceipts = totalReceipts,
            AverageReceiptAmount = totalReceipts > 0 ? totalAmount / totalReceipts : 0
        };
    }

    public async Task<Receipt?> GetReceiptWithDetailsAsync(int receiptId)
    {
        return await _dbContext.Receipts
            .Include(r => r.Store)
            .Include(r => r.ReceiptItems)
                .ThenInclude(ri => ri.Product)
            .Include(r => r.ReceiptTags)
                .ThenInclude(rt => rt.Tag)
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.ReceiptId == receiptId);
    }

    public async Task<Receipt?> GetReceiptWithTagsAsync(int receiptId)
    {
        // Load WITH tracking so we can update the tags
        return await _dbContext.Receipts
            .Include(r => r.ReceiptTags)
            .FirstOrDefaultAsync(r => r.ReceiptId == receiptId);
    }

    public async Task<IEnumerable<Receipt>> GetFilteredReceiptsAsync(
        int? userId, int? storeId, DateTime? startDate, DateTime? endDate, 
        string? paymentMethod, int page, int pageSize)
    {
        var query = _dbContext.Receipts
            .Include(r => r.Store)
            .Include(r => r.ReceiptItems)
            .Include(r => r.UserReceipts)
            .AsQueryable();

        if (userId.HasValue)
        {
            query = query.Where(r => r.UserReceipts.Any(ur => ur.UserId == userId.Value));
        }

        if (storeId.HasValue)
        {
            query = query.Where(r => r.StoreId == storeId.Value);
        }

        if (startDate.HasValue)
        {
            query = query.Where(r => r.PurchaseDate >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(r => r.PurchaseDate <= endDate.Value);
        }

        if (!string.IsNullOrEmpty(paymentMethod))
        {
            query = query.Where(r => r.PaymentMethod == paymentMethod);
        }

        return await query
            .OrderByDescending(r => r.PurchaseDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<SpendingSummaryDTO> GetUserSpendingSummaryAsync(int userId, DateTime? startDate, DateTime? endDate)
    {
        var query = _dbContext.Receipts
            .Where(r => r.UserReceipts.Any(ur => ur.UserId == userId));

        if (startDate.HasValue)
            query = query.Where(r => r.PurchaseDate >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(r => r.PurchaseDate <= endDate.Value);

        var receipts = await query.ToListAsync();
        
        return new SpendingSummaryDTO
        {
            TotalSpent = receipts.Sum(r => r.TotalAmount),
            TotalReceipts = receipts.Count,
            AverageReceiptAmount = receipts.Count > 0 ? receipts.Average(r => r.TotalAmount) : 0,
            TotalTax = receipts.Sum(r => r.TaxAmount),
            TotalDiscount = receipts.Sum(r => r.DiscountAmount),
            PeriodStart = startDate ?? receipts.Min(r => r.PurchaseDate),
            PeriodEnd = endDate ?? receipts.Max(r => r.PurchaseDate)
        };
    }

    public async Task<IEnumerable<MonthlySpendingDTO>> GetMonthlySpendingAsync(int userId, int year)
    {
        var receipts = await _dbContext.Receipts
            .Where(r => r.UserReceipts.Any(ur => ur.UserId == userId) && 
                       r.PurchaseDate.Year == year)
            .ToListAsync();

        return receipts
            .GroupBy(r => new { r.PurchaseDate.Year, r.PurchaseDate.Month })
            .Select(g => new MonthlySpendingDTO
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                MonthName = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMMM"),
                TotalSpent = g.Sum(r => r.TotalAmount),
                ReceiptCount = g.Count(),
                AverageSpent = g.Average(r => r.TotalAmount)
            })
            .OrderBy(m => m.Month)
            .ToList();
    }

    public async Task<IEnumerable<StoreSpendingDTO>> GetSpendingByStoreAsync(int userId, DateTime? startDate, DateTime? endDate)
    {
        var query = _dbContext.Receipts
            .Include(r => r.Store)
            .Where(r => r.UserReceipts.Any(ur => ur.UserId == userId) && r.StoreId.HasValue);

        if (startDate.HasValue)
            query = query.Where(r => r.PurchaseDate >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(r => r.PurchaseDate <= endDate.Value);

        var receipts = await query.ToListAsync();
        var totalSpent = receipts.Sum(r => r.TotalAmount);

        return receipts
            .GroupBy(r => new { r.StoreId, r.Store!.StoreName })
            .Select(g => new StoreSpendingDTO
            {
                StoreId = g.Key.StoreId!.Value,
                StoreName = g.Key.StoreName,
                TotalSpent = g.Sum(r => r.TotalAmount),
                ReceiptCount = g.Count(),
                AverageSpent = g.Average(r => r.TotalAmount),
                Percentage = totalSpent > 0 ? (g.Sum(r => r.TotalAmount) / totalSpent) * 100 : 0,
                LastVisit = g.Max(r => r.PurchaseDate)
            })
            .OrderByDescending(s => s.TotalSpent)
            .ToList();
    }
}