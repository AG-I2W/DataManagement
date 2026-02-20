using DataManagement.Core.DTOs;
using DataManagement.Core.Enums;
using Microsoft.Extensions.Options;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace DataManagement.Desktop.Services.Implementations;

public class ApiService : IApiService
{
    private readonly HttpClient _httpClient;
    private readonly ApiSettings _apiSettings;
    private readonly JsonSerializerOptions _jsonOptions;

    public ApiService(HttpClient httpClient, IOptions<ApiSettings> apiSettings)
    {
        _httpClient = httpClient;
        _apiSettings = apiSettings.Value;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };

        // Ensure HttpClient has base address set
        if (_httpClient.BaseAddress == null && !string.IsNullOrEmpty(_apiSettings.BaseUrl))
        {
            _httpClient.BaseAddress = new Uri(_apiSettings.BaseUrl);
            System.Diagnostics.Debug.WriteLine($"ApiService: Set BaseAddress to {_httpClient.BaseAddress}");
        }
    }

    // Test method to check API connectivity
    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/health");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"API Connection Test Failed: {ex.Message}");
            return false;
        }
    }

    // Authentication
    public async Task<AuthResultDTO> LoginAsync(LoginRequestDTO loginDto)
    {
        try
        {
            System.Diagnostics.Debug.WriteLine($"ApiService: Attempting login for user: {loginDto.Username}");
            System.Diagnostics.Debug.WriteLine($"ApiService: HttpClient BaseAddress = {_httpClient.BaseAddress}");
            
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", loginDto, _jsonOptions);
            
            System.Diagnostics.Debug.WriteLine($"ApiService: Login response status: {response.StatusCode}");
            
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<AuthResultDTO>(_jsonOptions) ?? new AuthResultDTO { Success = false, Message = "Failed to parse response" };
                System.Diagnostics.Debug.WriteLine($"ApiService: Login result - Success: {result.Success}, Token: '{result.Token}', Message: '{result.Message}'");
                return result;
            }
            else
            {
                // Try to read error response as AuthResultDTO first
                try
                {
                    var errorResult = await response.Content.ReadFromJsonAsync<AuthResultDTO>(_jsonOptions);
                    if (errorResult != null)
                    {
                        return errorResult;
                    }
                }
                catch
                {
                    // If that fails, try to read as generic error message
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new AuthResultDTO 
                    { 
                        Success = false, 
                        Message = $"Login failed: {response.StatusCode}",
                        ErrorMessage = errorContent 
                    };
                }
                
                return new AuthResultDTO 
                { 
                    Success = false, 
                    Message = "Login failed with unknown error" 
                };
            }
        }
        catch (Exception ex)
        {
            return new AuthResultDTO 
            { 
                Success = false, 
                Message = "Network error during login",
                ErrorMessage = ex.Message 
            };
        }
    }

    public async Task<AuthResultDTO> RegisterAsync(RegisterUserDTO registerDto)
    {
        try
        {
            // Debug logging
            System.Diagnostics.Debug.WriteLine($"ApiService: HttpClient BaseAddress = {_httpClient.BaseAddress}");
            System.Diagnostics.Debug.WriteLine($"ApiService: API Settings BaseUrl = {_apiSettings.BaseUrl}");
            System.Diagnostics.Debug.WriteLine($"ApiService: Attempting to register user: {registerDto.Username}");
            
            // Ensure HttpClient has a base address
            if (_httpClient.BaseAddress == null)
            {
                _httpClient.BaseAddress = new Uri(_apiSettings.BaseUrl);
                System.Diagnostics.Debug.WriteLine($"ApiService: Set BaseAddress to {_httpClient.BaseAddress}");
            }
            
            var response = await _httpClient.PostAsJsonAsync("api/auth/register", registerDto, _jsonOptions);
            
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<AuthResultDTO>(_jsonOptions);
                return result ?? new AuthResultDTO { Success = false, ErrorMessage = "Invalid response from server" };
            }
            else
            {
                // Handle HTTP error responses
                var errorContent = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"ApiService: HTTP Error {response.StatusCode}: {errorContent}");
                
                return new AuthResultDTO 
                { 
                    Success = false, 
                    ErrorMessage = GetErrorMessageFromResponse(response.StatusCode, errorContent)
                };
            }
        }
        catch (HttpRequestException httpEx)
        {
            System.Diagnostics.Debug.WriteLine($"ApiService RegisterAsync HTTP Error: {httpEx.Message}");
            return new AuthResultDTO 
            { 
                Success = false, 
                ErrorMessage = "Unable to connect to the server. Please check your internet connection."
            };
        }
        catch (TaskCanceledException timeoutEx)
        {
            System.Diagnostics.Debug.WriteLine($"ApiService RegisterAsync Timeout: {timeoutEx.Message}");
            return new AuthResultDTO 
            { 
                Success = false, 
                ErrorMessage = "Request timed out. Please try again."
            };
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"ApiService RegisterAsync Error: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"ApiService RegisterAsync Stack: {ex.StackTrace}");
            return new AuthResultDTO 
            { 
                Success = false, 
                ErrorMessage = $"An unexpected error occurred: {ex.Message}"
            };
        }
    }

    private string GetErrorMessageFromResponse(System.Net.HttpStatusCode statusCode, string content)
    {
        switch (statusCode)
        {
            case System.Net.HttpStatusCode.BadRequest:
                if (content.Contains("username", StringComparison.OrdinalIgnoreCase) && content.Contains("already", StringComparison.OrdinalIgnoreCase))
                    return "Username is already taken";
                if (content.Contains("email", StringComparison.OrdinalIgnoreCase) && content.Contains("already", StringComparison.OrdinalIgnoreCase))
                    return "Email address is already registered";
                return "Invalid registration data provided";
                
            case System.Net.HttpStatusCode.Conflict:
                return "Username or email already exists";
                
            case System.Net.HttpStatusCode.InternalServerError:
                return "Server error occurred. Please try again later";
                
            case System.Net.HttpStatusCode.ServiceUnavailable:
                return "Service is temporarily unavailable. Please try again later";
                
            default:
                return $"Registration failed (Error {(int)statusCode}). Please try again";
        }
    }

    public async Task<bool> LogoutAsync()
    {
        var response = await _httpClient.PostAsync("api/users/logout", null);
        return response.IsSuccessStatusCode;
    }

    public async Task<UserDTO> GetCurrentUserAsync()
    {
        var response = await _httpClient.GetAsync("api/users/current");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UserDTO>(_jsonOptions) ?? new UserDTO();
    }

    // Users
    public async Task<IEnumerable<UserDTO>> GetUsersAsync(int page = 1, int pageSize = 20)
    {
        var response = await _httpClient.GetAsync($"api/users?page={page}&pageSize={pageSize}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IEnumerable<UserDTO>>(_jsonOptions) ?? new List<UserDTO>();
    }

    public async Task<UserDTO> GetUserAsync(int userId)
    {
        var response = await _httpClient.GetAsync($"api/users/{userId}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UserDTO>(_jsonOptions) ?? new UserDTO();
    }

    public async Task<UserDTO> CreateUserAsync(CreateUserDTO userDto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/users", userDto, _jsonOptions);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UserDTO>(_jsonOptions) ?? new UserDTO();
    }

    public async Task<UserDTO> UpdateUserAsync(int userId, UpdateUserDTO userDto)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/users/{userId}", userDto, _jsonOptions);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UserDTO>(_jsonOptions) ?? new UserDTO();
    }

    public async Task<bool> DeleteUserAsync(int userId)
    {
        var response = await _httpClient.DeleteAsync($"api/users/{userId}");
        return response.IsSuccessStatusCode;
    }

    // Receipts
    public async Task<IEnumerable<ReceiptDTO>> GetReceiptsAsync(int page = 1, int pageSize = 20)
    {
        var response = await _httpClient.GetAsync($"api/receipts?page={page}&pageSize={pageSize}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IEnumerable<ReceiptDTO>>(_jsonOptions) ?? new List<ReceiptDTO>();
    }

    public async Task<ReceiptDTO> GetReceiptAsync(int receiptId)
    {
        var response = await _httpClient.GetAsync($"api/receipts/{receiptId}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ReceiptDTO>(_jsonOptions) ?? new ReceiptDTO();
    }

    public async Task<ReceiptDTO> CreateReceiptAsync(CreateReceiptDTO receiptDto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/receipts", receiptDto, _jsonOptions);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ReceiptDTO>(_jsonOptions) ?? new ReceiptDTO();
    }

    public async Task<ReceiptDTO> UpdateReceiptAsync(int receiptId, UpdateReceiptDTO receiptDto)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/receipts/{receiptId}", receiptDto, _jsonOptions);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ReceiptDTO>(_jsonOptions) ?? new ReceiptDTO();
    }

    public async Task<bool> DeleteReceiptAsync(int receiptId)
    {
        var response = await _httpClient.DeleteAsync($"api/receipts/{receiptId}");
        return response.IsSuccessStatusCode;
    }

    public async Task<byte[]> UploadReceiptImageAsync(int receiptId, byte[] imageData, string fileName)
    {
        using var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(imageData);
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");
        content.Add(fileContent, "image", fileName);

        var response = await _httpClient.PostAsync($"api/receipts/{receiptId}/upload-image", content);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsByteArrayAsync();
    }

    public async Task<IEnumerable<ReceiptDTO>> SearchReceiptsAsync(string query, DateTime? startDate = null, DateTime? endDate = null)
    {
        var url = $"api/receipts/search?query={Uri.EscapeDataString(query)}";
        if (startDate.HasValue) url += $"&startDate={startDate.Value:yyyy-MM-dd}";
        if (endDate.HasValue) url += $"&endDate={endDate.Value:yyyy-MM-dd}";

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IEnumerable<ReceiptDTO>>(_jsonOptions) ?? new List<ReceiptDTO>();
    }

    // Stores
    public async Task<IEnumerable<StoreDTO>> GetStoresAsync(int page = 1, int pageSize = 20)
    {
        var response = await _httpClient.GetAsync($"api/stores?page={page}&pageSize={pageSize}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IEnumerable<StoreDTO>>(_jsonOptions) ?? new List<StoreDTO>();
    }

    public async Task<StoreDTO> GetStoreAsync(int storeId)
    {
        var response = await _httpClient.GetAsync($"api/stores/{storeId}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<StoreDTO>(_jsonOptions) ?? new StoreDTO();
    }

    public async Task<StoreDTO> CreateStoreAsync(CreateStoreDTO storeDto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/stores", storeDto, _jsonOptions);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<StoreDTO>(_jsonOptions) ?? new StoreDTO();
    }

    public async Task<StoreDTO> UpdateStoreAsync(int storeId, UpdateStoreDTO storeDto)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/stores/{storeId}", storeDto, _jsonOptions);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<StoreDTO>(_jsonOptions) ?? new StoreDTO();
    }

    public async Task<bool> DeleteStoreAsync(int storeId)
    {
        var response = await _httpClient.DeleteAsync($"api/stores/{storeId}");
        return response.IsSuccessStatusCode;
    }

    // Products
    public async Task<IEnumerable<ProductDTO>> GetProductsAsync(int page = 1, int pageSize = 20)
    {
        var response = await _httpClient.GetAsync($"api/products?page={page}&pageSize={pageSize}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IEnumerable<ProductDTO>>(_jsonOptions) ?? new List<ProductDTO>();
    }

    public async Task<ProductDTO> GetProductAsync(int productId)
    {
        var response = await _httpClient.GetAsync($"api/products/{productId}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProductDTO>(_jsonOptions) ?? new ProductDTO();
    }

    public async Task<ProductDTO> CreateProductAsync(CreateProductDTO productDto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/products", productDto, _jsonOptions);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProductDTO>(_jsonOptions) ?? new ProductDTO();
    }

    public async Task<ProductDTO> UpdateProductAsync(int productId, UpdateProductDTO productDto)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/products/{productId}", productDto, _jsonOptions);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProductDTO>(_jsonOptions) ?? new ProductDTO();
    }

    public async Task<bool> DeleteProductAsync(int productId)
    {
        var response = await _httpClient.DeleteAsync($"api/products/{productId}");
        return response.IsSuccessStatusCode;
    }

    // Categories
    public async Task<IEnumerable<CategoryDTO>> GetCategoriesAsync()
    {
        var response = await _httpClient.GetAsync("api/categories");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IEnumerable<CategoryDTO>>(_jsonOptions) ?? new List<CategoryDTO>();
    }

    public async Task<CategoryDTO> GetCategoryAsync(int categoryId)
    {
        var response = await _httpClient.GetAsync($"api/categories/{categoryId}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<CategoryDTO>(_jsonOptions) ?? new CategoryDTO();
    }

    public async Task<CategoryDTO> CreateCategoryAsync(CreateCategoryDTO categoryDto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/categories", categoryDto, _jsonOptions);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<CategoryDTO>(_jsonOptions) ?? new CategoryDTO();
    }

    public async Task<CategoryDTO> UpdateCategoryAsync(int categoryId, UpdateCategoryDTO categoryDto)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/categories/{categoryId}", categoryDto, _jsonOptions);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<CategoryDTO>(_jsonOptions) ?? new CategoryDTO();
    }

    public async Task<bool> DeleteCategoryAsync(int categoryId)
    {
        var response = await _httpClient.DeleteAsync($"api/categories/{categoryId}");
        return response.IsSuccessStatusCode;
    }

    // Tags
    public async Task<IEnumerable<TagDTO>> GetTagsAsync()
    {
        var response = await _httpClient.GetAsync("api/tags");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IEnumerable<TagDTO>>(_jsonOptions) ?? new List<TagDTO>();
    }

    public async Task<TagDTO> GetTagAsync(int tagId)
    {
        var response = await _httpClient.GetAsync($"api/tags/{tagId}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TagDTO>(_jsonOptions) ?? new TagDTO();
    }

    public async Task<TagDTO> CreateTagAsync(CreateTagDTO tagDto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/tags", tagDto, _jsonOptions);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TagDTO>(_jsonOptions) ?? new TagDTO();
    }

    public async Task<TagDTO> UpdateTagAsync(int tagId, UpdateTagDTO tagDto)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/tags/{tagId}", tagDto, _jsonOptions);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TagDTO>(_jsonOptions) ?? new TagDTO();
    }

    public async Task<bool> DeleteTagAsync(int tagId)
    {
        var response = await _httpClient.DeleteAsync($"api/tags/{tagId}");
        return response.IsSuccessStatusCode;
    }

    // Analytics
    public async Task<DashboardDataDTO> GetDashboardDataAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        var url = "api/analytics/dashboard";
        var queryParams = new List<string>();
        if (startDate.HasValue) queryParams.Add($"startDate={startDate.Value:yyyy-MM-dd}");
        if (endDate.HasValue) queryParams.Add($"endDate={endDate.Value:yyyy-MM-dd}");
        if (queryParams.Any()) url += "?" + string.Join("&", queryParams);

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<DashboardDataDTO>(_jsonOptions) ?? new DashboardDataDTO();
    }

    public async Task<IEnumerable<CategorySpendingDTO>> GetCategorySpendingAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        var url = "api/analytics/categories";
        var queryParams = new List<string>();
        if (startDate.HasValue) queryParams.Add($"startDate={startDate.Value:yyyy-MM-dd}");
        if (endDate.HasValue) queryParams.Add($"endDate={endDate.Value:yyyy-MM-dd}");
        if (queryParams.Any()) url += "?" + string.Join("&", queryParams);

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IEnumerable<CategorySpendingDTO>>(_jsonOptions) ?? new List<CategorySpendingDTO>();
    }

    public async Task<IEnumerable<StoreSpendingDTO>> GetStoreSpendingAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        var url = "api/analytics/stores";
        var queryParams = new List<string>();
        if (startDate.HasValue) queryParams.Add($"startDate={startDate.Value:yyyy-MM-dd}");
        if (endDate.HasValue) queryParams.Add($"endDate={endDate.Value:yyyy-MM-dd}");
        if (queryParams.Any()) url += "?" + string.Join("&", queryParams);

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IEnumerable<StoreSpendingDTO>>(_jsonOptions) ?? new List<StoreSpendingDTO>();
    }

    public async Task<IEnumerable<MonthlySpendingDTO>> GetMonthlySpendingAsync(int year)
    {
        var response = await _httpClient.GetAsync($"api/analytics/trends/monthly?year={year}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IEnumerable<MonthlySpendingDTO>>(_jsonOptions) ?? new List<MonthlySpendingDTO>();
    }

    public async Task<TaxAnalysisDTO> GetTaxAnalysisAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        var url = "api/analytics/tax";
        var queryParams = new List<string>();
        if (startDate.HasValue) queryParams.Add($"startDate={startDate.Value:yyyy-MM-dd}");
        if (endDate.HasValue) queryParams.Add($"endDate={endDate.Value:yyyy-MM-dd}");
        if (queryParams.Any()) url += "?" + string.Join("&", queryParams);

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TaxAnalysisDTO>(_jsonOptions) ?? new TaxAnalysisDTO();
    }
}