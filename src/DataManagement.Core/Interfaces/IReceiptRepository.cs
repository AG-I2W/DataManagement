using DataManagement.Core.Models;
using DataManagement.Core.DTOs;

namespace DataManagement.Core.Interfaces;

public interface IReceiptRepository : IRepository<Receipt>
{
    Task<PagedResultDto<Receipt>> GetUserReceiptsAsync(int userId, ReceiptSearchDto searchDto);
    Task<Receipt?> GetUserReceiptByIdAsync(int receiptId, int userId);
    Task<Receipt?> GetReceiptWithDetailsAsync(int receiptId);
    Task<Receipt?> GetReceiptWithTagsAsync(int receiptId); // For updating tags
    Task<IEnumerable<Receipt>> GetReceiptsByStoreAsync(int storeId);
    Task<IEnumerable<Receipt>> GetReceiptsByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<IEnumerable<Receipt>> GetFilteredReceiptsAsync(int? userId, int? storeId, DateTime? startDate, DateTime? endDate, string? paymentMethod, int page, int pageSize);
    Task<IEnumerable<Receipt>> SearchReceiptsAsync(int userId, string searchTerm);
    Task<SpendingSummaryDto> GetSpendingSummaryAsync(int userId, DateTime? startDate, DateTime? endDate);
    Task<SpendingSummaryDTO> GetUserSpendingSummaryAsync(int userId, DateTime? startDate, DateTime? endDate);
    Task<IEnumerable<MonthlySpendingDTO>> GetMonthlySpendingAsync(int userId, int year);
    Task<IEnumerable<StoreSpendingDTO>> GetSpendingByStoreAsync(int userId, DateTime? startDate, DateTime? endDate);
}