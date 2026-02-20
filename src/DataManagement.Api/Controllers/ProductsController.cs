using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DataManagement.Core.Interfaces;
using DataManagement.Core.DTOs;
using DataManagement.Core.Models;
using DataManagement.Infrastructure.Data;

namespace DataManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ProductsController> _logger;
        private readonly DataManagementDbContext _dbContext;

        public ProductsController(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository,
            IUnitOfWork unitOfWork,
            ILogger<ProductsController> logger,
            DataManagementDbContext dbContext)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _dbContext = dbContext;
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts(
            [FromQuery] int? categoryId = null,
            [FromQuery] string? brand = null,
            [FromQuery] string? search = null,
            [FromQuery] bool activeOnly = true)
        {
            try
            {
                _logger.LogInformation("Getting products with filters - CategoryId: {CategoryId}, Brand: {Brand}, Search: {Search}, ActiveOnly: {ActiveOnly}", 
                    categoryId, brand, search, activeOnly);

                IEnumerable<Product> products;

                if (categoryId.HasValue)
                {
                    products = await _productRepository.GetProductsByCategoryAsync(categoryId.Value);
                }
                else if (!string.IsNullOrEmpty(brand))
                {
                    products = await _productRepository.GetProductsByBrandAsync(brand);
                }
                else if (!string.IsNullOrEmpty(search))
                {
                    products = await _productRepository.SearchProductsAsync(search);
                }
                else
                {
                    products = await _productRepository.GetAllAsync();
                }

                if (products == null)
                {
                    _logger.LogWarning("Repository returned null products");
                    return Ok(new List<ProductDto>());
                }

                // Temporarily remove activeOnly filter to test
                // if (activeOnly)
                // {
                //     products = products.Where(p => p.IsActive);
                // }

                var productDtos = products.Select(p => new ProductDto
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName ?? "",
                    Brand = p.Brand,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category?.CategoryName,
                    Barcode = p.Barcode,
                    UpcCode = p.UpcCode,
                    Description = p.Description,
                    AveragePrice = p.AveragePrice,
                    UnitType = p.UnitType ?? "Each",
                    IsActive = p.IsActive,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt
                }).ToList();

                _logger.LogInformation("Successfully retrieved {Count} products", productDtos.Count);
                return Ok(productDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving products with filters - CategoryId: {CategoryId}, Brand: {Brand}, Search: {Search}", 
                    categoryId, brand, search);
                return Ok(new List<ProductDto>()); // Return empty list instead of 500 error
            }
        }

        // GET: api/products/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct(int id)
        {
            try
            {
                var product = await _productRepository.GetByIdAsync(id);
                if (product == null)
                {
                    return NotFound($"Product with ID {id} not found");
                }

                var productDto = new ProductDto
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    Brand = product.Brand,
                    CategoryId = product.CategoryId,
                    CategoryName = product.Category?.CategoryName,
                    Barcode = product.Barcode,
                    Description = product.Description,
                    AveragePrice = product.AveragePrice,
                    UnitType = product.UnitType,
                    IsActive = product.IsActive,
                    CreatedAt = product.CreatedAt,
                    UpdatedAt = product.UpdatedAt
                };

                return Ok(productDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving product {ProductId}", id);
                return StatusCode(500, "An error occurred while retrieving the product");
            }
        }

        // GET: api/products/{id}/receipts
        [HttpGet("{id}/receipts")]
        public async Task<ActionResult<IEnumerable<ReceiptDto>>> GetReceiptsByProduct(int id)
        {
            try
            {
                var product = await _productRepository.GetByIdAsync(id);
                if (product == null)
                {
                    return NotFound($"Product with ID {id} not found");
                }

                var receipts = await _productRepository.GetReceiptsByProductIdAsync(id);

                var receiptDtos = receipts.Select(r => new ReceiptDto
                {
                    ReceiptId = r.ReceiptId,
                    StoreId = r.StoreId,
                    StoreName = r.Store?.StoreName,
                    PurchaseDate = r.PurchaseDate,
                    TotalAmount = r.TotalAmount,
                    SubtotalAmount = r.SubtotalAmount,
                    TaxAmount = r.TaxAmount,
                    DiscountAmount = r.DiscountAmount,
                    PaymentMethod = r.PaymentMethod,
                    ReceiptNumber = r.ReceiptNumber,
                    CashierName = r.CashierName,
                    ReceiptStatus = r.ReceiptStatus,
                    IsReturn = r.IsReturn,
                    CreatedAt = r.CreatedAt,
                    UpdatedAt = r.UpdatedAt
                }).ToList();

                _logger.LogInformation("Found {Count} receipts containing product {ProductId}", receiptDtos.Count, id);
                return Ok(receiptDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving receipts for product {ProductId}", id);
                return StatusCode(500, "An error occurred while retrieving receipts");
            }
        }

        // POST: api/products
        [HttpPost]
        public async Task<ActionResult<ProductDto>> CreateProduct(CreateProductDto createProductDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Validate category exists if provided
                if (createProductDto.CategoryId.HasValue)
                {
                    var category = await _categoryRepository.GetByIdAsync(createProductDto.CategoryId.Value);
                    if (category == null)
                    {
                        return BadRequest($"Category with ID {createProductDto.CategoryId} not found");
                    }
                }

                var product = new Product
                {
                    ProductName = createProductDto.ProductName,
                    Brand = createProductDto.Brand,
                    CategoryId = createProductDto.CategoryId,
                    Barcode = createProductDto.Barcode,
                    Description = createProductDto.Description,
                    AveragePrice = createProductDto.AveragePrice,
                    UnitType = createProductDto.UnitType ?? "Each",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                await _productRepository.AddAsync(product);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Successfully created product {ProductId}: {ProductName}", product.ProductId, product.ProductName);

                var responseDto = new ProductDto
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    Brand = product.Brand,
                    CategoryId = product.CategoryId,
                    Barcode = product.Barcode,
                    Description = product.Description,
                    AveragePrice = product.AveragePrice,
                    UnitType = product.UnitType,
                    IsActive = product.IsActive,
                    CreatedAt = product.CreatedAt,
                    UpdatedAt = product.UpdatedAt
                };

                return CreatedAtAction(nameof(GetProduct), new { id = product.ProductId }, responseDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product");
                return StatusCode(500, "An error occurred while creating the product");
            }
        }

        // PUT: api/products/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, UpdateProductDto updateProductDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingProduct = await _productRepository.GetByIdAsync(id);
                if (existingProduct == null)
                {
                    return NotFound($"Product with ID {id} not found");
                }

                // Validate category exists if provided
                if (updateProductDto.CategoryId.HasValue)
                {
                    var category = await _categoryRepository.GetByIdAsync(updateProductDto.CategoryId.Value);
                    if (category == null)
                    {
                        return BadRequest($"Category with ID {updateProductDto.CategoryId} not found");
                    }
                }

                existingProduct.ProductName = updateProductDto.ProductName;
                existingProduct.Brand = updateProductDto.Brand;
                existingProduct.CategoryId = updateProductDto.CategoryId;
                existingProduct.Barcode = updateProductDto.Barcode;
                existingProduct.Description = updateProductDto.Description;
                existingProduct.AveragePrice = updateProductDto.AveragePrice;
                existingProduct.UnitType = updateProductDto.UnitType ?? existingProduct.UnitType;
                existingProduct.IsActive = updateProductDto.IsActive;
                existingProduct.UpdatedAt = DateTime.UtcNow;

                await _productRepository.UpdateAsync(existingProduct);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Successfully updated product {ProductId}: {ProductName}", id, existingProduct.ProductName);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product {ProductId}", id);
                return StatusCode(500, "An error occurred while updating the product");
            }
        }

        // DELETE: api/products/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var product = await _productRepository.GetByIdAsync(id);
                if (product == null)
                {
                    return NotFound($"Product with ID {id} not found");
                }

                // Soft delete by marking as inactive
                product.IsActive = false;
                product.UpdatedAt = DateTime.UtcNow;
                await _productRepository.UpdateAsync(product);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Successfully deleted product {ProductId}: {ProductName}", id, product.ProductName);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product {ProductId}", id);
                return StatusCode(500, "An error occurred while deleting the product");
            }
        }

        // GET: api/products/barcode/{barcode}
        [HttpGet("barcode/{barcode}")]
        public async Task<ActionResult<ProductDto>> GetProductByBarcode(string barcode)
        {
            try
            {
                var product = await _productRepository.GetProductByBarcodeAsync(barcode);
                if (product == null)
                {
                    return NotFound($"Product with barcode {barcode} not found");
                }

                var productDto = new ProductDto
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    Brand = product.Brand,
                    CategoryId = product.CategoryId,
                    CategoryName = product.Category?.CategoryName,
                    Barcode = product.Barcode,
                    Description = product.Description,
                    AveragePrice = product.AveragePrice,
                    UnitType = product.UnitType,
                    IsActive = product.IsActive,
                    CreatedAt = product.CreatedAt,
                    UpdatedAt = product.UpdatedAt
                };

                return Ok(productDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving product by barcode {Barcode}", barcode);
                return StatusCode(500, "An error occurred while retrieving the product");
            }
        }

        // GET: api/products/brands
        [HttpGet("brands")]
        public async Task<ActionResult<IEnumerable<string>>> GetBrands()
        {
            try
            {
                var products = await _productRepository.GetAllAsync();
                var brands = products
                    .Where(p => !string.IsNullOrEmpty(p.Brand))
                    .Select(p => p.Brand!)
                    .Distinct()
                    .OrderBy(b => b)
                    .ToList();

                return Ok(brands);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving brands");
                return StatusCode(500, "An error occurred while retrieving brands");
            }
        }

        // GET: api/products/{id}/categories
        [HttpGet("{id}/categories")]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetProductCategories(int id)
        {
            try
            {
                _logger.LogInformation("Getting categories for product {ProductId}", id);

                var product = await _productRepository.GetByIdAsync(id);
                if (product == null)
                {
                    return NotFound($"Product with ID {id} not found");
                }

                var categoryProducts = await _dbContext.CategoryProducts
                    .Where(cp => cp.ProductId == id)
                    .Include(cp => cp.Category)
                    .ToListAsync();

                var categories = categoryProducts
                    .Where(cp => cp.Category != null)
                    .Select(cp => new CategoryDto
                    {
                        CategoryId = cp.Category!.CategoryId,
                        CategoryName = cp.Category.CategoryName ?? "",
                        Description = cp.Category.Description,
                        ParentCategoryId = cp.Category.ParentCategoryId,
                        IsActive = cp.Category.IsActive,
                        CreatedAt = cp.Category.CreatedAt
                    })
                    .ToList();

                return Ok(categories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving categories for product {ProductId}", id);
                return StatusCode(500, "An error occurred while retrieving product categories");
            }
        }

        // POST: api/products/{id}/categories
        [HttpPost("{id}/categories")]
        public async Task<ActionResult> AssignCategories(int id, [FromBody] List<int> categoryIds)
        {
            try
            {
                _logger.LogInformation("Assigning {Count} categories to product {ProductId}", categoryIds.Count, id);

                var product = await _productRepository.GetByIdAsync(id);
                if (product == null)
                {
                    return NotFound($"Product with ID {id} not found");
                }

                await _unitOfWork.BeginTransactionAsync();

                // Remove existing category assignments
                var existingAssignments = await _dbContext.CategoryProducts
                    .Where(cp => cp.ProductId == id)
                    .ToListAsync();

                _dbContext.CategoryProducts.RemoveRange(existingAssignments);

                // Add new category assignments
                foreach (var categoryId in categoryIds)
                {
                    var category = await _categoryRepository.GetByIdAsync(categoryId);
                    if (category != null)
                    {
                        _dbContext.CategoryProducts.Add(new CategoryProduct
                        {
                            ProductId = id,
                            CategoryId = categoryId,
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                }

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Successfully assigned categories to product {ProductId}", id);
                return Ok(new { message = "Categories assigned successfully", productId = id, categoryCount = categoryIds.Count });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning categories to product {ProductId}", id);
                await _unitOfWork.RollbackTransactionAsync();
                return StatusCode(500, "An error occurred while assigning categories");
            }
        }
    }
}
