using Microsoft.AspNetCore.Mvc;
using DataManagement.Core.Interfaces;
using DataManagement.Core.DTOs;
using DataManagement.Core.Models;

namespace DataManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StoresController : ControllerBase
    {
        private readonly IStoreRepository _storeRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<StoresController> _logger;

        public StoresController(IStoreRepository storeRepository, IUnitOfWork unitOfWork, ILogger<StoresController> logger)
        {
            _storeRepository = storeRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        // GET: api/stores
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StoreDto>>> GetStores(
            [FromQuery] string? search = null,
            [FromQuery] string? storeType = null,
            [FromQuery] string? city = null,
            [FromQuery] bool activeOnly = true)
        {
            try
            {
                _logger.LogInformation("Getting stores with search: {Search}, storeType: {StoreType}, city: {City}, activeOnly: {ActiveOnly}", 
                    search, storeType, city, activeOnly);
                
                IEnumerable<Store> stores;

                if (!string.IsNullOrEmpty(storeType))
                {
                    stores = await _storeRepository.GetStoresByTypeAsync(storeType);
                }
                else if (!string.IsNullOrEmpty(city))
                {
                    stores = await _storeRepository.GetStoresByCityAsync(city);
                }
                else
                {
                    stores = await _storeRepository.GetAllAsync();
                }
                
                if (stores == null)
                {
                    _logger.LogWarning("Repository returned null stores");
                    return Ok(new List<StoreDto>());
                }

                // Apply search filter
                if (!string.IsNullOrWhiteSpace(search))
                {
                    stores = stores.Where(s => 
                        (s.StoreName != null && s.StoreName.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                        (s.StoreAddress != null && s.StoreAddress.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                        (s.City != null && s.City.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                        (s.StoreType != null && s.StoreType.Contains(search, StringComparison.OrdinalIgnoreCase)));
                }
                
                if (activeOnly && string.IsNullOrEmpty(storeType) && string.IsNullOrEmpty(city))
                {
                    stores = stores.Where(s => s.IsActive);
                }

                var storeDtos = stores.Select(s => new StoreDto
                {
                    StoreId = s.StoreId,
                    StoreName = s.StoreName ?? "",
                    StoreAddress = s.StoreAddress,
                    City = s.City,
                    State = s.State,
                    ZipCode = s.ZipCode,
                    Country = s.Country,
                    PhoneNumber = s.PhoneNumber,
                    Email = s.Email,
                    Website = s.Website,
                    StoreType = s.StoreType,
                    IsActive = s.IsActive,
                    CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt
                }).ToList();

                _logger.LogInformation("Successfully retrieved {Count} stores", storeDtos.Count);
                return Ok(storeDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving stores");
                return Ok(new List<StoreDto>()); // Return empty list instead of 500 error
            }
        }

        // GET: api/stores/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<StoreDto>> GetStore(int id)
        {
            try
            {
                var store = await _storeRepository.GetByIdAsync(id);
                if (store == null)
                {
                    return NotFound($"Store with ID {id} not found");
                }

                var storeDto = new StoreDto
                {
                    StoreId = store.StoreId,
                    StoreName = store.StoreName,
                    StoreAddress = store.StoreAddress,
                    City = store.City,
                    State = store.State,
                    ZipCode = store.ZipCode,
                    Country = store.Country,
                    PhoneNumber = store.PhoneNumber,
                    Email = store.Email,
                    Website = store.Website,
                    StoreType = store.StoreType,
                    IsActive = store.IsActive,
                    CreatedAt = store.CreatedAt,
                    UpdatedAt = store.UpdatedAt
                };

                return Ok(storeDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving store {StoreId}", id);
                return StatusCode(500, "An error occurred while retrieving the store");
            }
        }

        // POST: api/stores
        [HttpPost]
        public async Task<ActionResult<StoreDto>> CreateStore(CreateStoreDto createStoreDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var store = new Store
                {
                    StoreName = createStoreDto.StoreName,
                    StoreAddress = createStoreDto.StoreAddress,
                    City = createStoreDto.City,
                    State = createStoreDto.State,
                    ZipCode = createStoreDto.ZipCode,
                    Country = createStoreDto.Country ?? "USA",
                    PhoneNumber = createStoreDto.PhoneNumber,
                    Email = createStoreDto.Email,
                    Website = createStoreDto.Website,
                    StoreType = createStoreDto.StoreType,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                await _storeRepository.AddAsync(store);
                await _unitOfWork.SaveChangesAsync();
                _logger.LogInformation("Successfully created store {StoreId}: {StoreName}", store.StoreId, store.StoreName);

                var responseDto = new StoreDto
                {
                    StoreId = store.StoreId,
                    StoreName = store.StoreName,
                    StoreAddress = store.StoreAddress,
                    City = store.City,
                    State = store.State,
                    ZipCode = store.ZipCode,
                    Country = store.Country,
                    PhoneNumber = store.PhoneNumber,
                    Email = store.Email,
                    Website = store.Website,
                    StoreType = store.StoreType,
                    IsActive = store.IsActive,
                    CreatedAt = store.CreatedAt,
                    UpdatedAt = store.UpdatedAt
                };

                return CreatedAtAction(nameof(GetStore), new { id = store.StoreId }, responseDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating store");
                return StatusCode(500, "An error occurred while creating the store");
            }
        }

        // PUT: api/stores/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStore(int id, UpdateStoreDto updateStoreDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingStore = await _storeRepository.GetByIdAsync(id);
                if (existingStore == null)
                {
                    return NotFound($"Store with ID {id} not found");
                }

                existingStore.StoreName = updateStoreDto.StoreName;
                existingStore.StoreAddress = updateStoreDto.StoreAddress;
                existingStore.City = updateStoreDto.City;
                existingStore.State = updateStoreDto.State;
                existingStore.ZipCode = updateStoreDto.ZipCode;
                existingStore.Country = updateStoreDto.Country ?? existingStore.Country;
                existingStore.PhoneNumber = updateStoreDto.PhoneNumber;
                existingStore.Email = updateStoreDto.Email;
                existingStore.Website = updateStoreDto.Website;
                existingStore.StoreType = updateStoreDto.StoreType;
                existingStore.IsActive = updateStoreDto.IsActive;
                existingStore.UpdatedAt = DateTime.UtcNow;

                await _storeRepository.UpdateAsync(existingStore);
                await _unitOfWork.SaveChangesAsync();
                _logger.LogInformation("Successfully updated store {StoreId}: {StoreName}", id, existingStore.StoreName);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating store {StoreId}", id);
                return StatusCode(500, "An error occurred while updating the store");
            }
        }

        // DELETE: api/stores/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStore(int id)
        {
            try
            {
                var store = await _storeRepository.GetByIdAsync(id);
                if (store == null)
                {
                    return NotFound($"Store with ID {id} not found");
                }

                // Soft delete by marking as inactive
                store.IsActive = false;
                store.UpdatedAt = DateTime.UtcNow;
                await _storeRepository.UpdateAsync(store);
                await _unitOfWork.SaveChangesAsync();
                _logger.LogInformation("Successfully deleted (soft) store {StoreId}: {StoreName}", id, store.StoreName);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting store {StoreId}", id);
                return StatusCode(500, "An error occurred while deleting the store");
            }
        }

        // GET: api/stores/types
        [HttpGet("types")]
        public async Task<ActionResult<IEnumerable<string>>> GetStoreTypes()
        {
            try
            {
                var stores = await _storeRepository.GetAllAsync();
                var storeTypes = stores
                    .Where(s => !string.IsNullOrEmpty(s.StoreType))
                    .Select(s => s.StoreType!)
                    .Distinct()
                    .OrderBy(t => t)
                    .ToList();

                return Ok(storeTypes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving store types");
                return StatusCode(500, "An error occurred while retrieving store types");
            }
        }
    }
}
