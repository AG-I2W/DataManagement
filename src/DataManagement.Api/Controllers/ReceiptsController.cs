using Microsoft.AspNetCore.Mvc;
using DataManagement.Core.Interfaces;
using DataManagement.Core.DTOs;
using DataManagement.Core.Models;
using DataManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DataManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReceiptsController : ControllerBase
    {
        private readonly IReceiptRepository _receiptRepository;
        private readonly IStoreRepository _storeRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ReceiptsController> _logger;
        private readonly DataManagementDbContext _dbContext;

        public ReceiptsController(
            IReceiptRepository receiptRepository,
            IStoreRepository storeRepository,
            IUserRepository userRepository,
            IUnitOfWork unitOfWork,
            ILogger<ReceiptsController> logger,
            DataManagementDbContext dbContext)
        {
            _receiptRepository = receiptRepository;
            _storeRepository = storeRepository;
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _dbContext = dbContext;
        }

        // GET: api/receipts
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReceiptDto>>> GetReceipts(
            [FromQuery] int? userId = null,
            [FromQuery] int? storeId = null,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null,
            [FromQuery] string? paymentMethod = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                _logger.LogInformation("Getting receipts with userId: {UserId}, storeId: {StoreId}, page: {Page}, pageSize: {PageSize}", 
                    userId, storeId, page, pageSize);
                    
                var receipts = await _receiptRepository.GetFilteredReceiptsAsync(
                    userId, storeId, startDate, endDate, paymentMethod, page, pageSize);

                if (receipts == null)
                {
                    _logger.LogWarning("Repository returned null receipts");
                    return Ok(new List<ReceiptDto>());
                }

                var receiptDtos = receipts.Select(r => new ReceiptDto
                {
                    ReceiptId = r.ReceiptId,
                    StoreId = r.StoreId,
                    StoreName = r.Store?.StoreName ?? "",
                    PurchaseDate = r.PurchaseDate,
                    TotalAmount = r.TotalAmount,
                    SubtotalAmount = r.SubtotalAmount,
                    TaxAmount = r.TaxAmount,
                    DiscountAmount = r.DiscountAmount,
                    TipAmount = r.TipAmount,
                    PaymentMethod = r.PaymentMethod,
                    ReceiptNumber = r.ReceiptNumber,
                    CashierName = r.CashierName,
                    Notes = r.Notes,
                    ImagePath = r.ImagePath,
                    ImageUrl = r.ImageUrl,
                    ReceiptStatus = r.ReceiptStatus,
                    IsReturn = r.IsReturn,
                    OriginalReceiptId = r.OriginalReceiptId,
                    CreatedAt = r.CreatedAt,
                    UpdatedAt = r.UpdatedAt
                }).ToList();

                _logger.LogInformation("Successfully retrieved {Count} receipts", receiptDtos.Count);
                return Ok(receiptDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving receipts");
                return Ok(new List<ReceiptDto>()); // Return empty list instead of 500 error
            }
        }

        // GET: api/receipts/search/byproduct?productName=...
        [HttpGet("search/byproduct")]
        public async Task<ActionResult<IEnumerable<ReceiptDto>>> SearchReceiptsByProduct([FromQuery] string productName)
        {
            try
            {
                _logger.LogInformation("Searching receipts by product name: {ProductName}", productName);

                if (string.IsNullOrWhiteSpace(productName))
                {
                    return BadRequest("Product name is required");
                }

                var receipts = await _dbContext.Receipts
                    .Include(r => r.Store)
                    .Include(r => r.ReceiptItems)
                    .ThenInclude(ri => ri.Product)
                    .Where(r => r.ReceiptItems.Any(ri => 
                        (ri.Product != null && ri.Product.ProductName.Contains(productName)) ||
                        ri.ItemName.Contains(productName)))
                    .OrderByDescending(r => r.PurchaseDate)
                    .ToListAsync();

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
                    TipAmount = r.TipAmount,
                    PaymentMethod = r.PaymentMethod,
                    ReceiptNumber = r.ReceiptNumber,
                    CashierName = r.CashierName,
                    Notes = r.Notes,
                    ImagePath = r.ImagePath,
                    ImageUrl = r.ImageUrl,
                    ReceiptStatus = r.ReceiptStatus,
                    IsReturn = r.IsReturn,
                    OriginalReceiptId = r.OriginalReceiptId,
                    CreatedAt = r.CreatedAt,
                    UpdatedAt = r.UpdatedAt
                }).ToList();

                _logger.LogInformation("Found {Count} receipts containing product '{ProductName}'", receiptDtos.Count, productName);
                return Ok(receiptDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching receipts by product name: {ProductName}", productName);
                return StatusCode(500, $"An error occurred while searching receipts: {ex.Message}");
            }
        }

        // GET: api/receipts/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ReceiptDto>> GetReceipt(int id)
        {
            try
            {
                _logger.LogInformation("Attempting to retrieve receipt with ID {ReceiptId}", id);
                var receipt = await _receiptRepository.GetReceiptWithDetailsAsync(id);
                
                if (receipt == null)
                {
                    _logger.LogWarning("Receipt with ID {ReceiptId} not found", id);
                    return NotFound($"Receipt with ID {id} not found");
                }

                _logger.LogInformation("Receipt found. Store: {Store}, Items: {ItemCount}", 
                    receipt.Store?.StoreName ?? "null", 
                    receipt.ReceiptItems?.Count ?? 0);

                var receiptDto = new ReceiptDto
                {
                    ReceiptId = receipt.ReceiptId,
                    StoreId = receipt.StoreId,
                    StoreName = receipt.Store?.StoreName,
                    PurchaseDate = receipt.PurchaseDate,
                    TotalAmount = receipt.TotalAmount,
                    SubtotalAmount = receipt.SubtotalAmount,
                    TaxAmount = receipt.TaxAmount,
                    DiscountAmount = receipt.DiscountAmount,
                    TipAmount = receipt.TipAmount,
                    PaymentMethod = receipt.PaymentMethod,
                    ReceiptNumber = receipt.ReceiptNumber,
                    CashierName = receipt.CashierName,
                    Notes = receipt.Notes,
                    ImagePath = receipt.ImagePath,
                    ImageUrl = receipt.ImageUrl,
                    ImageData = receipt.ImageData,  // Include image data
                    ReceiptStatus = receipt.ReceiptStatus,
                    IsReturn = receipt.IsReturn,
                    OriginalReceiptId = receipt.OriginalReceiptId,
                    CreatedAt = receipt.CreatedAt,
                    UpdatedAt = receipt.UpdatedAt,
                    Tags = receipt.ReceiptTags?.Select(rt => new TagDto
                    {
                        TagId = rt.Tag.TagId,
                        TagName = rt.Tag.TagName,
                        Color = rt.Tag.Color,
                        Description = rt.Tag.Description
                    }).ToList() ?? new List<TagDto>(),
                    Items = receipt.ReceiptItems?.Select(item => new ReceiptItemDto
                    {
                        ItemId = item.ItemId,
                        ReceiptId = item.ReceiptId,
                        ProductId = item.ProductId,
                        ProductName = item.Product?.ProductName ?? item.ItemName,
                        ItemName = item.ItemName,
                        ItemNotes = item.ItemNotes,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        TotalPrice = item.TotalPrice,
                        DiscountAmount = item.DiscountAmount,
                        TaxAmount = item.TaxAmount,
                        TaxRate = item.TaxRate,
                        LineNumber = item.LineNumber,
                        IsReturnItem = item.IsReturnItem
                    }).ToList() ?? new List<ReceiptItemDto>()
                };

                _logger.LogInformation("Successfully created DTO for receipt {ReceiptId}", id);
                return Ok(receiptDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving receipt {ReceiptId}. Message: {Message}, InnerException: {InnerException}", 
                    id, ex.Message, ex.InnerException?.Message);
                return StatusCode(500, new { 
                    message = "An error occurred while retrieving the receipt",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        // GET: api/receipts/{id}/products
        [HttpGet("{id}/products")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProductsByReceipt(int id)
        {
            try
            {
                var receipt = await _receiptRepository.GetReceiptWithDetailsAsync(id);
                if (receipt == null)
                {
                    return NotFound($"Receipt with ID {id} not found");
                }

                var products = receipt.ReceiptItems?
                    .Where(ri => ri.Product != null)
                    .Select(ri => new ProductDto
                    {
                        ProductId = ri.Product!.ProductId,
                        ProductName = ri.Product.ProductName,
                        Brand = ri.Product.Brand,
                        CategoryId = ri.Product.CategoryId,
                        CategoryName = ri.Product.Category?.CategoryName,
                        Barcode = ri.Product.Barcode,
                        Description = ri.Product.Description,
                        AveragePrice = ri.Product.AveragePrice,
                        UnitType = ri.Product.UnitType,
                        IsActive = ri.Product.IsActive
                    })
                    .Distinct()
                    .ToList() ?? new List<ProductDto>();

                _logger.LogInformation("Found {Count} products in receipt {ReceiptId}", products.Count, id);
                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving products for receipt {ReceiptId}", id);
                return StatusCode(500, "An error occurred while retrieving products");
            }
        }

        // GET: api/receipts/{id}/items
        [HttpGet("{id}/items")]
        public async Task<ActionResult<IEnumerable<ReceiptItemDto>>> GetReceiptItems(int id)
        {
            try
            {
                var receipt = await _receiptRepository.GetReceiptWithDetailsAsync(id);
                if (receipt == null)
                {
                    return NotFound($"Receipt with ID {id} not found");
                }

                var items = receipt.ReceiptItems?.Select(item => new ReceiptItemDto
                {
                    ItemId = item.ItemId,
                    ReceiptId = item.ReceiptId,
                    ProductId = item.ProductId,
                    ProductName = item.Product?.ProductName ?? item.ItemName,
                    ItemName = item.ItemName,
                    ItemNotes = item.ItemNotes,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    TotalPrice = item.TotalPrice,
                    DiscountAmount = item.DiscountAmount,
                    TaxAmount = item.TaxAmount,
                    TaxRate = item.TaxRate,
                    LineNumber = item.LineNumber,
                    IsReturnItem = item.IsReturnItem
                }).ToList() ?? new List<ReceiptItemDto>();

                _logger.LogInformation("Found {Count} items in receipt {ReceiptId}", items.Count, id);
                return Ok(items);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving items for receipt {ReceiptId}", id);
                return StatusCode(500, "An error occurred while retrieving receipt items");
            }
        }

        // POST: api/receipts
        [HttpPost]
        public async Task<ActionResult<ReceiptDto>> CreateReceipt(CreateReceiptDto createReceiptDto)
        {
            try
            {
                _logger.LogInformation("CreateReceipt called. TagIds count: {TagCount}", 
                    createReceiptDto.TagIds?.Count ?? 0);
                
                if (createReceiptDto.TagIds != null && createReceiptDto.TagIds.Any())
                {
                    _logger.LogInformation("TagIds received: {TagIds}", string.Join(", ", createReceiptDto.TagIds));
                }
                
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Validate store exists if provided
                if (createReceiptDto.StoreId.HasValue)
                {
                    var store = await _storeRepository.GetByIdAsync(createReceiptDto.StoreId.Value);
                    if (store == null)
                    {
                        return BadRequest($"Store with ID {createReceiptDto.StoreId} not found");
                    }
                }
                
                // Get user ID from the DTO or use a default
                var userId = createReceiptDto.UserId ?? 11; // Default to first existing user if not provided
                var user = await _userRepository.GetByIdAsync(userId);
                if (user == null)
                {
                    return BadRequest($"User with ID {userId} not found.");
                }

                var receipt = new Receipt
                {
                    StoreId = createReceiptDto.StoreId,
                    PurchaseDate = createReceiptDto.PurchaseDate,
                    TotalAmount = createReceiptDto.TotalAmount,
                    SubtotalAmount = createReceiptDto.SubtotalAmount,
                    TaxAmount = createReceiptDto.TaxAmount,
                    DiscountAmount = createReceiptDto.DiscountAmount,
                    TipAmount = createReceiptDto.TipAmount,
                    PaymentMethod = createReceiptDto.PaymentMethod,
                    ReceiptNumber = createReceiptDto.ReceiptNumber,
                    CashierName = createReceiptDto.CashierName,
                    Notes = createReceiptDto.Notes,
                    ImageData = createReceiptDto.ImageData,  // Save image data
                    ImagePath = createReceiptDto.ImageFileName,  // Save filename
                    ReceiptStatus = "PROCESSED",
                    IsReturn = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                // Add receipt items if provided
                if (createReceiptDto.Items != null && createReceiptDto.Items.Any())
                {
                    foreach (var itemDto in createReceiptDto.Items)
                    {
                        receipt.ReceiptItems.Add(new ReceiptItem
                        {
                            ProductId = itemDto.ProductId,
                            ItemName = itemDto.ItemName,
                            ItemNotes = itemDto.ItemNotes,
                            Quantity = itemDto.Quantity,
                            UnitPrice = itemDto.UnitPrice,
                            TotalPrice = itemDto.TotalPrice,
                            DiscountAmount = itemDto.DiscountAmount,
                            TaxAmount = itemDto.TaxAmount,
                            TaxRate = itemDto.TaxRate,
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                }

                await _receiptRepository.AddAsync(receipt);
                
                // The audit trigger needs a user context - we'll create the UserReceipt first
                // then save everything together in a transaction
                await _unitOfWork.BeginTransactionAsync();
                
                try
                {
                    await _unitOfWork.SaveChangesAsync();
                    
                    // Create UserReceipt relationship for audit trail
                    var userReceipt = new UserReceipt
                    {
                        UserId = userId,
                        ReceiptId = receipt.ReceiptId,
                        RelationshipType = "OWNER",
                        CanEdit = true,
                        CanDelete = true,
                        CreatedAt = DateTime.UtcNow
                    };
                    
                    // Add UserReceipt
                    receipt.UserReceipts.Add(userReceipt);
                    await _unitOfWork.SaveChangesAsync();
                    
                    // Add tags if provided
                    if (createReceiptDto.TagIds != null && createReceiptDto.TagIds.Any())
                    {
                        foreach (var tagId in createReceiptDto.TagIds)
                        {
                            receipt.ReceiptTags.Add(new ReceiptTag
                            {
                                ReceiptId = receipt.ReceiptId,
                                TagId = tagId,
                                CreatedAt = DateTime.UtcNow
                            });
                        }
                        await _unitOfWork.SaveChangesAsync();
                    }
                    
                    await _unitOfWork.CommitTransactionAsync();
                }
                catch
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    throw;
                }
                
                // Reload the receipt to get the generated ID and any trigger-modified values
                var savedReceipt = await _receiptRepository.GetByIdAsync(receipt.ReceiptId);
                if (savedReceipt == null)
                {
                    // If ID was not populated by EF, query the last inserted receipt
                    var allReceipts = await _receiptRepository.GetAllAsync();
                    savedReceipt = allReceipts.OrderByDescending(r => r.ReceiptId).FirstOrDefault();
                }

                var responseDto = new ReceiptDto
                {
                    ReceiptId = savedReceipt?.ReceiptId ?? receipt.ReceiptId,
                    StoreId = savedReceipt?.StoreId ?? receipt.StoreId,
                    PurchaseDate = savedReceipt?.PurchaseDate ?? receipt.PurchaseDate,
                    TotalAmount = savedReceipt?.TotalAmount ?? receipt.TotalAmount,
                    SubtotalAmount = savedReceipt?.SubtotalAmount ?? receipt.SubtotalAmount,
                    TaxAmount = savedReceipt?.TaxAmount ?? receipt.TaxAmount,
                    DiscountAmount = savedReceipt?.DiscountAmount ?? receipt.DiscountAmount,
                    TipAmount = savedReceipt?.TipAmount ?? receipt.TipAmount,
                    PaymentMethod = savedReceipt?.PaymentMethod ?? receipt.PaymentMethod,
                    ReceiptNumber = savedReceipt?.ReceiptNumber ?? receipt.ReceiptNumber,
                    CashierName = savedReceipt?.CashierName ?? receipt.CashierName,
                    Notes = savedReceipt?.Notes ?? receipt.Notes,
                    ReceiptStatus = savedReceipt?.ReceiptStatus ?? receipt.ReceiptStatus,
                    IsReturn = savedReceipt?.IsReturn ?? receipt.IsReturn,
                    CreatedAt = savedReceipt?.CreatedAt ?? receipt.CreatedAt,
                    UpdatedAt = savedReceipt?.UpdatedAt ?? receipt.UpdatedAt
                };

                return CreatedAtAction(nameof(GetReceipt), new { id = responseDto.ReceiptId }, responseDto);
            }
            catch (Exception ex)
            {
                var innerMessage = ex.InnerException?.Message ?? "";
                var innerInnerMessage = ex.InnerException?.InnerException?.Message ?? "";
                _logger.LogError(ex, "Error creating receipt. Inner: {Inner}. InnerInner: {InnerInner}", innerMessage, innerInnerMessage);
                return StatusCode(500, $"An error occurred while creating the receipt: {ex.Message}. Inner: {innerMessage}. Details: {innerInnerMessage}");
            }
        }

        // PUT: api/receipts/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReceipt(int id, UpdateReceiptDto updateReceiptDto)
        {
            try
            {
                _logger.LogInformation("UpdateReceipt called for ID {ReceiptId}. TagIds count: {TagCount}", 
                    id, updateReceiptDto.TagIds?.Count ?? 0);
                
                if (updateReceiptDto.TagIds != null && updateReceiptDto.TagIds.Any())
                {
                    _logger.LogInformation("TagIds received: {TagIds}", string.Join(", ", updateReceiptDto.TagIds));
                }
                
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Load receipt WITH tracking so we can update the tags
                var existingReceipt = await _receiptRepository.GetReceiptWithTagsAsync(id);
                    
                if (existingReceipt == null)
                {
                    return NotFound($"Receipt with ID {id} not found");
                }

                if (updateReceiptDto.StoreId.HasValue)
                {
                    var store = await _storeRepository.GetByIdAsync(updateReceiptDto.StoreId.Value);
                    if (store == null)
                    {
                        return BadRequest($"Store with ID {updateReceiptDto.StoreId} not found");
                    }
                    existingReceipt.StoreId = updateReceiptDto.StoreId;
                }

                if (updateReceiptDto.PurchaseDate.HasValue)
                    existingReceipt.PurchaseDate = updateReceiptDto.PurchaseDate.Value;

                if (updateReceiptDto.TotalAmount.HasValue)
                    existingReceipt.TotalAmount = updateReceiptDto.TotalAmount.Value;

                if (updateReceiptDto.SubtotalAmount.HasValue)
                    existingReceipt.SubtotalAmount = updateReceiptDto.SubtotalAmount.Value;

                if (updateReceiptDto.TaxAmount.HasValue)
                    existingReceipt.TaxAmount = updateReceiptDto.TaxAmount.Value;

                if (updateReceiptDto.DiscountAmount.HasValue)
                    existingReceipt.DiscountAmount = updateReceiptDto.DiscountAmount.Value;

                if (updateReceiptDto.TipAmount.HasValue)
                    existingReceipt.TipAmount = updateReceiptDto.TipAmount.Value;

                if (!string.IsNullOrEmpty(updateReceiptDto.PaymentMethod))
                    existingReceipt.PaymentMethod = updateReceiptDto.PaymentMethod;

                if (updateReceiptDto.ReceiptNumber != null)
                    existingReceipt.ReceiptNumber = updateReceiptDto.ReceiptNumber;

                if (updateReceiptDto.CashierName != null)
                    existingReceipt.CashierName = updateReceiptDto.CashierName;

                if (updateReceiptDto.Notes != null)
                    existingReceipt.Notes = updateReceiptDto.Notes;

                // Update image data if provided
                if (updateReceiptDto.ImageData != null && updateReceiptDto.ImageData.Length > 0)
                {
                    existingReceipt.ImageData = updateReceiptDto.ImageData;
                    existingReceipt.ImagePath = updateReceiptDto.ImageFileName;
                }

                existingReceipt.UpdatedAt = DateTime.UtcNow;
                
                // Update tags if provided
                if (updateReceiptDto.TagIds != null)
                {
                    _logger.LogInformation("Updating tags for receipt {ReceiptId}. Current tags: {CurrentTags}, New tags: {NewTags}", 
                        id, 
                        string.Join(",", existingReceipt.ReceiptTags.Select(rt => rt.TagId)),
                        string.Join(",", updateReceiptDto.TagIds));
                    
                    // Remove tags that are no longer selected
                    var tagsToRemove = existingReceipt.ReceiptTags
                        .Where(rt => !updateReceiptDto.TagIds.Contains(rt.TagId))
                        .ToList();
                    
                    foreach (var tag in tagsToRemove)
                    {
                        _logger.LogInformation("Removing tag {TagId} from receipt {ReceiptId}", tag.TagId, id);
                        existingReceipt.ReceiptTags.Remove(tag);
                    }
                    
                    // Add new tags
                    foreach (var tagId in updateReceiptDto.TagIds)
                    {
                        if (!existingReceipt.ReceiptTags.Any(rt => rt.TagId == tagId))
                        {
                            _logger.LogInformation("Adding tag {TagId} to receipt {ReceiptId}", tagId, id);
                            existingReceipt.ReceiptTags.Add(new ReceiptTag
                            {
                                ReceiptId = id,
                                TagId = tagId,
                                CreatedAt = DateTime.UtcNow
                            });
                        }
                    }
                }

                // Update items if provided
                if (updateReceiptDto.Items != null)
                {
                    _logger.LogInformation("Updating items for receipt {ReceiptId}. Items count: {ItemCount}", 
                        id, updateReceiptDto.Items.Count);

                    // Get existing items directly without tracking the parent receipt entity
                    var existingItems = await _dbContext.ReceiptItems
                        .Where(ri => ri.ReceiptId == id)
                        .ToListAsync();

                    // Track which existing items to keep (by ItemId)
                    var updatedItemIds = updateReceiptDto.Items
                        .Where(i => i.ItemId.HasValue)
                        .Select(i => i.ItemId!.Value)
                        .ToHashSet();

                    // Remove items that are no longer in the list
                    var itemsToRemove = existingItems
                        .Where(ei => !updatedItemIds.Contains(ei.ItemId))
                        .ToList();

                    foreach (var item in itemsToRemove)
                    {
                        _logger.LogInformation("Removing item {ItemId} from receipt {ReceiptId}", item.ItemId, id);
                        _dbContext.ReceiptItems.Remove(item);
                    }

                    // Update existing items and add new items
                    foreach (var itemDto in updateReceiptDto.Items)
                    {
                        if (itemDto.ItemId.HasValue)
                        {
                            // Update existing item
                            var existingItem = existingItems.FirstOrDefault(ei => ei.ItemId == itemDto.ItemId.Value);
                            if (existingItem != null)
                            {
                                _logger.LogInformation("Updating item {ItemId}: {ItemName}, Qty={Qty}, UnitPrice={UnitPrice}, Total={Total}", 
                                    existingItem.ItemId, itemDto.ItemName, itemDto.Quantity, itemDto.UnitPrice, itemDto.TotalPrice);
                                _logger.LogInformation("Existing values: Qty={Qty}, UnitPrice={UnitPrice}, Total={Total}", 
                                    existingItem.Quantity, existingItem.UnitPrice, existingItem.TotalPrice);
                                
                                if (itemDto.ProductId.HasValue)
                                    existingItem.ProductId = itemDto.ProductId;
                                if (!string.IsNullOrEmpty(itemDto.ItemName))
                                    existingItem.ItemName = itemDto.ItemName!;
                                if (itemDto.Quantity.HasValue)
                                    existingItem.Quantity = itemDto.Quantity.Value;
                                if (itemDto.UnitPrice.HasValue)
                                    existingItem.UnitPrice = itemDto.UnitPrice.Value;
                                if (itemDto.TotalPrice.HasValue)
                                    existingItem.TotalPrice = itemDto.TotalPrice.Value;
                                if (itemDto.DiscountAmount.HasValue)
                                    existingItem.DiscountAmount = itemDto.DiscountAmount.Value;
                                if (itemDto.TaxAmount.HasValue)
                                    existingItem.TaxAmount = itemDto.TaxAmount.Value;
                                if (itemDto.TaxRate.HasValue)
                                    existingItem.TaxRate = itemDto.TaxRate.Value;
                                if (itemDto.ItemNotes != null)
                                    existingItem.ItemNotes = itemDto.ItemNotes;
                                if (itemDto.LineNumber.HasValue)
                                    existingItem.LineNumber = itemDto.LineNumber;
                                if (itemDto.IsReturnItem.HasValue)
                                    existingItem.IsReturnItem = itemDto.IsReturnItem.Value;
                                
                                // Explicitly mark the entity as modified to ensure EF Core tracks the changes
                                _dbContext.Entry(existingItem).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                                
                                _logger.LogInformation("After update: Qty={Qty}, UnitPrice={UnitPrice}, Total={Total}", 
                                    existingItem.Quantity, existingItem.UnitPrice, existingItem.TotalPrice);
                            }
                        }
                        else
                        {
                            // Add new item
                            _logger.LogInformation("Adding new item to receipt {ReceiptId}: {ItemName}", id, itemDto.ItemName);
                            
                            var newItem = new ReceiptItem
                            {
                                ReceiptId = id,
                                ProductId = itemDto.ProductId,
                                ItemName = itemDto.ItemName ?? "Unknown Item",
                                Quantity = itemDto.Quantity ?? 1,
                                UnitPrice = itemDto.UnitPrice ?? 0,
                                TotalPrice = itemDto.TotalPrice ?? 0,
                                DiscountAmount = itemDto.DiscountAmount ?? 0,
                                TaxAmount = itemDto.TaxAmount ?? 0,
                                TaxRate = itemDto.TaxRate ?? 0,
                                ItemNotes = itemDto.ItemNotes,
                                LineNumber = itemDto.LineNumber,
                                IsReturnItem = itemDto.IsReturnItem ?? false
                            };
                            
                            _dbContext.ReceiptItems.Add(newItem);
                        }
                    }
                }

                await _receiptRepository.UpdateAsync(existingReceipt);
                await _unitOfWork.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating receipt {ReceiptId}: {Message}", id, ex.Message);
                _logger.LogError("Stack trace: {StackTrace}", ex.StackTrace);
                if (ex.InnerException != null)
                {
                    _logger.LogError("Inner exception: {InnerMessage}", ex.InnerException.Message);
                }
                return StatusCode(500, $"An error occurred while updating the receipt: {ex.Message}");
            }
        }

        // DELETE: api/receipts/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReceipt(int id)
        {
            try
            {
                _logger.LogInformation("Attempting to delete receipt with ID {ReceiptId}", id);
                
                var receipt = await _receiptRepository.GetByIdAsync(id);
                if (receipt == null)
                {
                    _logger.LogWarning("Receipt with ID {ReceiptId} not found for deletion", id);
                    return NotFound($"Receipt with ID {id} not found");
                }

                await _unitOfWork.BeginTransactionAsync();
                
                try
                {
                    await _receiptRepository.DeleteAsync(receipt.ReceiptId);
                    await _unitOfWork.SaveChangesAsync();
                    await _unitOfWork.CommitTransactionAsync();
                    
                    _logger.LogInformation("Successfully deleted receipt with ID {ReceiptId}", id);
                    return NoContent();
                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    _logger.LogError(ex, "Transaction failed while deleting receipt {ReceiptId}", id);
                    throw;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting receipt {ReceiptId}", id);
                return StatusCode(500, "An error occurred while deleting the receipt");
            }
        }

        // GET: api/receipts/summary/{userId}
        [HttpGet("summary/{userId}")]
        public async Task<ActionResult<SpendingSummaryDTO>> GetUserSpendingSummary(
            int userId,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(userId);
                if (user == null)
                {
                    return NotFound($"User with ID {userId} not found");
                }

                var summary = await _receiptRepository.GetUserSpendingSummaryAsync(userId, startDate, endDate);

                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving spending summary for user {UserId}", userId);
                return StatusCode(500, "An error occurred while retrieving spending summary");
            }
        }

        // GET: api/receipts/analytics/monthly/{userId}
        [HttpGet("analytics/monthly/{userId}")]
        public async Task<ActionResult<IEnumerable<MonthlySpendingDTO>>> GetMonthlySpending(
            int userId,
            [FromQuery] int? year = null)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(userId);
                if (user == null)
                {
                    return NotFound($"User with ID {userId} not found");
                }

                var monthlySpending = await _receiptRepository.GetMonthlySpendingAsync(userId, year ?? DateTime.UtcNow.Year);

                return Ok(monthlySpending);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving monthly spending for user {UserId}", userId);
                return StatusCode(500, "An error occurred while retrieving monthly spending");
            }
        }

        // GET: api/receipts/analytics/stores/{userId}
        [HttpGet("analytics/stores/{userId}")]
        public async Task<ActionResult<IEnumerable<StoreSpendingDTO>>> GetSpendingByStore(
            int userId,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(userId);
                if (user == null)
                {
                    return NotFound($"User with ID {userId} not found");
                }

                var storeSpending = await _receiptRepository.GetSpendingByStoreAsync(userId, startDate, endDate);

                return Ok(storeSpending);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving store spending for user {UserId}", userId);
                return StatusCode(500, "An error occurred while retrieving store spending");
            }
        }
    }
}