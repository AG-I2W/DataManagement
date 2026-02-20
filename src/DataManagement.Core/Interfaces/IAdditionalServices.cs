using DataManagement.Core.DTOs;

namespace DataManagement.Core.Interfaces;

public interface ICategoryService
{
    Task<CategoryDto?> GetCategoryByIdAsync(int categoryId);
    Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
    Task<IEnumerable<CategoryDto>> GetRootCategoriesAsync();
    Task<IEnumerable<CategoryDto>> GetSubCategoriesAsync(int parentCategoryId);
    Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto createCategoryDto);
    Task<CategoryDto?> UpdateCategoryAsync(int categoryId, CategoryDto categoryDto);
    Task<bool> DeleteCategoryAsync(int categoryId);
    Task<IEnumerable<CategoryDto>> GetCategoryHierarchyAsync();
}

public interface ITagService
{
    Task<TagDto?> GetTagByIdAsync(int tagId);
    Task<IEnumerable<TagDto>> GetUserTagsAsync(int userId);
    Task<IEnumerable<TagDto>> GetGlobalTagsAsync();
    Task<TagDto> CreateTagAsync(CreateTagDto createTagDto, int userId);
    Task<TagDto?> UpdateTagAsync(int tagId, TagDto tagDto, int userId);
    Task<bool> DeleteTagAsync(int tagId, int userId);
    Task<bool> AssignTagToReceiptAsync(int receiptId, int tagId, int userId);
    Task<bool> RemoveTagFromReceiptAsync(int receiptId, int tagId, int userId);
}

public interface IImageService
{
    Task<ImageUploadResultDto> UploadReceiptImageAsync(Stream imageStream, string fileName, int receiptId);
    Task<bool> DeleteImageAsync(string imagePath);
    Task<string> GetImageUrlAsync(string imagePath);
    Task<bool> ValidateImageAsync(Stream imageStream);
}

public interface IReportingService
{
    Task<SpendingSummaryDto> GetSpendingSummaryAsync(int userId, DateTime? startDate, DateTime? endDate);
    Task<IEnumerable<CategorySpendingDto>> GetCategoryBreakdownAsync(int userId, DateTime? startDate, DateTime? endDate);
    Task<IEnumerable<StoreSpendingDto>> GetStoreBreakdownAsync(int userId, DateTime? startDate, DateTime? endDate);
    Task<IEnumerable<MonthlySpendingDto>> GetMonthlyTrendsAsync(int userId, int months = 12);
    Task<byte[]> ExportReceiptsToExcelAsync(int userId, DateTime? startDate, DateTime? endDate);
    Task<byte[]> ExportReceiptsToPdfAsync(int userId, DateTime? startDate, DateTime? endDate);
}

public interface INotificationService
{
    Task SendWelcomeEmailAsync(string email, string username);
    Task SendPasswordResetEmailAsync(string email, string resetToken);
    Task SendReceiptSharedNotificationAsync(int userId, int receiptId, string sharedByUsername);
    Task SendBudgetAlertAsync(int userId, decimal amount, string period);
}