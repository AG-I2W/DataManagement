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
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CategoriesController> _logger;
        private readonly DataManagementDbContext _dbContext;

        public CategoriesController(
            ICategoryRepository categoryRepository, 
            IUnitOfWork unitOfWork,
            ILogger<CategoriesController> logger,
            DataManagementDbContext dbContext)
        {
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _dbContext = dbContext;
        }

        // GET: api/categories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategories(
            [FromQuery] string? search = null,
            [FromQuery] bool activeOnly = true)
        {
            try
            {
                _logger.LogInformation("Getting categories with search: {Search}, activeOnly: {ActiveOnly}", search, activeOnly);
                
                // Get all categories from database
                var categories = await _categoryRepository.GetAllAsync();

                // Apply search filter
                if (!string.IsNullOrWhiteSpace(search))
                {
                    categories = categories.Where(c => 
                        (c.CategoryName != null && c.CategoryName.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                        (c.Description != null && c.Description.Contains(search, StringComparison.OrdinalIgnoreCase)));
                }

                // Apply filters
                if (activeOnly)
                {
                    categories = categories.Where(c => c.IsActive);
                }

                var categoryDtos = categories.Select(c => new CategoryDto
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName ?? "",
                    Description = c.Description,
                    ParentCategoryId = c.ParentCategoryId,
                    ParentCategoryName = c.ParentCategory?.CategoryName,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt
                }).ToList();

                _logger.LogInformation("Successfully retrieved {Count} categories", categoryDtos.Count);
                return Ok(categoryDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving categories");
                return Ok(new List<CategoryDto>()); // Return empty list instead of 500 error
            }
        }

        // GET: api/categories/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryDto>> GetCategory(int id)
        {
            try
            {
                var category = await _categoryRepository.GetByIdAsync(id);
                if (category == null)
                {
                    return NotFound($"Category with ID {id} not found");
                }

                var categoryDto = new CategoryDto
                {
                    CategoryId = category.CategoryId,
                    CategoryName = category.CategoryName,
                    Description = category.Description,
                    ParentCategoryId = category.ParentCategoryId,
                    ParentCategoryName = category.ParentCategory?.CategoryName,
                    IsActive = category.IsActive,
                    CreatedAt = category.CreatedAt,
                    UpdatedAt = category.UpdatedAt
                };

                return Ok(categoryDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving category {CategoryId}", id);
                return StatusCode(500, "An error occurred while retrieving the category");
            }
        }

        // POST: api/categories
        [HttpPost]
        public async Task<ActionResult<CategoryDto>> CreateCategory(CreateCategoryDto createCategoryDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Validate parent category exists if provided
                if (createCategoryDto.ParentCategoryId.HasValue)
                {
                    var parentCategory = await _categoryRepository.GetByIdAsync(createCategoryDto.ParentCategoryId.Value);
                    if (parentCategory == null)
                    {
                        return BadRequest($"Parent category with ID {createCategoryDto.ParentCategoryId} not found");
                    }
                }

                var category = new Category
                {
                    CategoryName = createCategoryDto.CategoryName,
                    Description = createCategoryDto.Description,
                    ParentCategoryId = createCategoryDto.ParentCategoryId,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                await _categoryRepository.AddAsync(category);
                await _unitOfWork.SaveChangesAsync();

                var responseDto = new CategoryDto
                {
                    CategoryId = category.CategoryId,
                    CategoryName = category.CategoryName,
                    Description = category.Description,
                    ParentCategoryId = category.ParentCategoryId,
                    IsActive = category.IsActive,
                    CreatedAt = category.CreatedAt,
                    UpdatedAt = category.UpdatedAt
                };

                return CreatedAtAction(nameof(GetCategory), new { id = category.CategoryId }, responseDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating category");
                return StatusCode(500, "An error occurred while creating the category");
            }
        }

        // PUT: api/categories/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, UpdateCategoryDto updateCategoryDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingCategory = await _categoryRepository.GetByIdAsync(id);
                if (existingCategory == null)
                {
                    return NotFound($"Category with ID {id} not found");
                }

                // Validate parent category exists if provided
                if (updateCategoryDto.ParentCategoryId.HasValue)
                {
                    var parentCategory = await _categoryRepository.GetByIdAsync(updateCategoryDto.ParentCategoryId.Value);
                    if (parentCategory == null)
                    {
                        return BadRequest($"Parent category with ID {updateCategoryDto.ParentCategoryId} not found");
                    }

                    // Prevent circular reference
                    if (updateCategoryDto.ParentCategoryId == id)
                    {
                        return BadRequest("A category cannot be its own parent");
                    }
                }

                existingCategory.CategoryName = updateCategoryDto.CategoryName;
                existingCategory.Description = updateCategoryDto.Description;
                existingCategory.ParentCategoryId = updateCategoryDto.ParentCategoryId;
                existingCategory.IsActive = updateCategoryDto.IsActive;
                existingCategory.UpdatedAt = DateTime.UtcNow;

                await _categoryRepository.UpdateAsync(existingCategory);
                await _unitOfWork.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating category {CategoryId}", id);
                return StatusCode(500, "An error occurred while updating the category");
            }
        }

        // DELETE: api/categories/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            try
            {
                var category = await _categoryRepository.GetByIdAsync(id);
                if (category == null)
                {
                    return NotFound($"Category with ID {id} not found");
                }

                // Recursively soft delete all child categories
                await DeleteCategoryAndChildrenAsync(category);
                
                // Save all changes
                await _unitOfWork.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting category {CategoryId}", id);
                return StatusCode(500, "An error occurred while deleting the category");
            }
        }

        // Helper method to recursively delete category and its children
        private async Task DeleteCategoryAndChildrenAsync(Category category)
        {
            // Get all child categories
            var childCategories = await _categoryRepository.GetCategoriesByParentAsync(category.CategoryId);
            
            // Recursively delete children first
            foreach (var child in childCategories)
            {
                await DeleteCategoryAndChildrenAsync(child);
            }
            
            // Soft delete the category by marking as inactive
            category.IsActive = false;
            category.UpdatedAt = DateTime.UtcNow;
            await _categoryRepository.UpdateAsync(category);
            
            _logger.LogInformation("Soft deleted category {CategoryId}: {CategoryName}", category.CategoryId, category.CategoryName);
        }

        // PATCH: api/categories/{id}/activate
        [HttpPatch("{id}/activate")]
        public async Task<IActionResult> ActivateCategory(int id)
        {
            try
            {
                var category = await _categoryRepository.GetByIdAsync(id);
                if (category == null)
                {
                    return NotFound($"Category with ID {id} not found");
                }

                category.IsActive = true;
                category.UpdatedAt = DateTime.UtcNow;
                await _categoryRepository.UpdateAsync(category);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Activated category {CategoryId}: {CategoryName}", category.CategoryId, category.CategoryName);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error activating category {CategoryId}", id);
                return StatusCode(500, "An error occurred while activating the category");
            }
        }

        // GET: api/categories/{id}/children
        [HttpGet("{id}/children")]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetChildCategories(int id)
        {
            try
            {
                var category = await _categoryRepository.GetByIdAsync(id);
                if (category == null)
                {
                    return NotFound($"Category with ID {id} not found");
                }

                var childCategories = await _categoryRepository.GetCategoriesByParentAsync(id);

                var categoryDtos = childCategories.Select(c => new CategoryDto
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    Description = c.Description,
                    ParentCategoryId = c.ParentCategoryId,
                    ParentCategoryName = c.ParentCategory?.CategoryName,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt
                });

                return Ok(categoryDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving child categories for {CategoryId}", id);
                return StatusCode(500, "An error occurred while retrieving child categories");
            }
        }

        // GET: api/categories/root
        [HttpGet("root")]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetRootCategories()
        {
            try
            {
                var rootCategories = await _categoryRepository.GetRootCategoriesAsync();

                var categoryDtos = rootCategories.Select(c => new CategoryDto
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    Description = c.Description,
                    ParentCategoryId = c.ParentCategoryId,
                    ParentCategoryName = c.ParentCategory?.CategoryName,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt
                });

                return Ok(categoryDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving root categories");
                return StatusCode(500, "An error occurred while retrieving root categories");
            }
        }

        // GET: api/categories/hierarchy
        [HttpGet("hierarchy")]
        public async Task<ActionResult<IEnumerable<CategoryHierarchyDTO>>> GetCategoryHierarchy(
            [FromQuery] string? search = null,
            [FromQuery] bool activeOnly = true)
        {
            try
            {
                _logger.LogInformation("Getting category hierarchy with search: {Search}, activeOnly: {ActiveOnly}", search, activeOnly);
                
                // Get all categories from database
                var allCategories = await _categoryRepository.GetAllAsync();
                var categoriesList = allCategories.ToList();
                _logger.LogInformation("Retrieved {Count} total categories", categoriesList.Count);

                // Get product counts for all categories efficiently using the direct CategoryId foreign key
                var productCounts = await _dbContext.Products
                    .Where(p => p.CategoryId.HasValue)
                    .GroupBy(p => p.CategoryId!.Value)
                    .Select(g => new { CategoryId = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(x => x.CategoryId, x => x.Count);
                _logger.LogInformation("Retrieved product counts for {Count} categories", productCounts.Count);

                // Apply active filter first
                IEnumerable<Category> filteredCategories = categoriesList;
                if (activeOnly)
                {
                    filteredCategories = filteredCategories.Where(c => c.IsActive);
                }

                // Apply search filter - include both parent and child categories
                if (!string.IsNullOrWhiteSpace(search))
                {
                    var matchingCategories = filteredCategories.Where(c => 
                        (c.CategoryName != null && c.CategoryName.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                        (c.Description != null && c.Description.Contains(search, StringComparison.OrdinalIgnoreCase))).ToList();

                    var categoriesToInclude = new HashSet<int>(matchingCategories.Select(c => c.CategoryId));
                    
                    // For each matching category, include all parent categories AND all child categories
                    foreach (var category in matchingCategories)
                    {
                        // Include all parent categories
                        var parentId = category.ParentCategoryId;
                        while (parentId.HasValue)
                        {
                            categoriesToInclude.Add(parentId.Value);
                            var parent = categoriesList.FirstOrDefault(c => c.CategoryId == parentId.Value);
                            parentId = parent?.ParentCategoryId;
                        }

                        // Include all child categories (recursively)
                        AddAllChildCategories(category.CategoryId, categoriesList, categoriesToInclude);
                    }

                    filteredCategories = filteredCategories.Where(c => categoriesToInclude.Contains(c.CategoryId));
                }

                // Convert to DTOs with product counts
                var allDtos = filteredCategories.Select(c => new CategoryHierarchyDTO
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName ?? "",
                    Description = c.Description,
                    ParentCategoryId = c.ParentCategoryId,
                    Level = CalculateCategoryLevel(c.CategoryId, categoriesList),
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt,
                    ProductCount = productCounts.TryGetValue(c.CategoryId, out var count) ? count : 0
                }).ToList();

                // Build hierarchical structure - only root categories (no parent)
                var rootCategories = allDtos.Where(c => !c.ParentCategoryId.HasValue).ToList();
                
                foreach (var rootCategory in rootCategories)
                {
                    BuildCategoryHierarchy(rootCategory, allDtos);
                    // Calculate total product count including all descendants
                    CalculateTotalProductCount(rootCategory);
                }

                _logger.LogInformation("Successfully retrieved {Count} root category hierarchy items", rootCategories.Count);
                return Ok(rootCategories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving category hierarchy");
                return Ok(new List<CategoryHierarchyDTO>()); // Return empty list instead of 500 error
            }
        }

        private void AddAllChildCategories(int parentCategoryId, List<Category> allCategories, HashSet<int> categoriesToInclude)
        {
            var childCategories = allCategories.Where(c => c.ParentCategoryId == parentCategoryId).ToList();
            foreach (var child in childCategories)
            {
                if (categoriesToInclude.Add(child.CategoryId))
                {
                    // Recursively add children of this child
                    AddAllChildCategories(child.CategoryId, allCategories, categoriesToInclude);
                }
            }
        }

        private int CalculateCategoryLevel(int categoryId, List<Category> allCategories)
        {
            var category = allCategories.FirstOrDefault(c => c.CategoryId == categoryId);
            if (category == null || !category.ParentCategoryId.HasValue)
                return 0;

            return 1 + CalculateCategoryLevel(category.ParentCategoryId.Value, allCategories);
        }

        private void BuildCategoryHierarchy(CategoryHierarchyDTO parentCategory, List<CategoryHierarchyDTO> allCategories)
        {
            var childCategories = allCategories.Where(c => c.ParentCategoryId == parentCategory.CategoryId).ToList();
            
            foreach (var childCategory in childCategories)
            {
                parentCategory.SubCategories.Add(childCategory);
                BuildCategoryHierarchy(childCategory, allCategories); // Recursively build sub-hierarchies
            }
        }

        private int CalculateTotalProductCount(CategoryHierarchyDTO category)
        {
            // Start with this category's own product count
            int totalCount = category.ProductCount;

            // Add product counts from all child categories recursively
            foreach (var subCategory in category.SubCategories)
            {
                totalCount += CalculateTotalProductCount(subCategory);
            }

            // Update the category's product count to include all descendants
            category.ProductCount = totalCount;
            return totalCount;
        }
    }
}
