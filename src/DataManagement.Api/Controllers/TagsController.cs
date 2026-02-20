using Microsoft.AspNetCore.Mvc;
using DataManagement.Core.Interfaces;
using DataManagement.Core.DTOs;
using DataManagement.Core.Models;

namespace DataManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TagsController : ControllerBase
    {
        private readonly ITagRepository _tagRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<TagsController> _logger;

        public TagsController(
            ITagRepository tagRepository,
            IUserRepository userRepository,
            IUnitOfWork unitOfWork,
            ILogger<TagsController> logger)
        {
            _tagRepository = tagRepository;
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        // GET: api/tags
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TagDto>>> GetTags(
            [FromQuery] string? search = null,
            [FromQuery] int? userId = null,
            [FromQuery] bool globalOnly = false,
            [FromQuery] bool activeOnly = true)
        {
            try
            {
                _logger.LogInformation("Getting tags with search: {Search}, userId: {UserId}, globalOnly: {GlobalOnly}, activeOnly: {ActiveOnly}", 
                    search, userId, globalOnly, activeOnly);
                    
                // Get all tags from database
                var tags = await _tagRepository.GetAllAsync();

                // Apply search filter
                if (!string.IsNullOrWhiteSpace(search))
                {
                    tags = tags.Where(t => 
                        (t.TagName != null && t.TagName.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                        (t.Description != null && t.Description.Contains(search, StringComparison.OrdinalIgnoreCase)));
                }

                // Apply filters
                if (activeOnly)
                {
                    tags = tags.Where(t => t.IsActive);
                }

                if (globalOnly)
                {
                    tags = tags.Where(t => t.IsGlobal);
                }

                if (userId.HasValue)
                {
                    tags = tags.Where(t => t.CreatedBy == userId.Value || t.IsGlobal);
                }

                var tagDtos = tags.Select(t => new TagDto
                {
                    TagId = t.TagId,
                    TagName = t.TagName ?? "",
                    Color = t.Color,
                    Description = t.Description,
                    TagType = t.TagType,
                    IsGlobal = t.IsGlobal,
                    CreatedById = t.CreatedBy,
                    CreatedByName = t.CreatedByUser?.Username,
                    UsageCount = t.UsageCount,
                    IsActive = t.IsActive,
                    CreatedAt = t.CreatedAt,
                    UpdatedAt = t.UpdatedAt
                }).ToList();

                _logger.LogInformation("Successfully retrieved {Count} tags", tagDtos.Count);
                return Ok(tagDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving tags");
                return Ok(new List<TagDto>()); // Return empty list instead of 500 error
            }
        }

        // GET: api/tags/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<TagDto>> GetTag(int id)
        {
            try
            {
                var tag = await _tagRepository.GetByIdAsync(id);
                if (tag == null)
                {
                    return NotFound($"Tag with ID {id} not found");
                }

                var tagDto = new TagDto
                {
                    TagId = tag.TagId,
                    TagName = tag.TagName,
                    Color = tag.Color,
                    Description = tag.Description,
                    TagType = tag.TagType,
                    IsGlobal = tag.IsGlobal,
                    CreatedById = tag.CreatedBy,
                    CreatedByName = tag.CreatedByUser?.Username,
                    UsageCount = tag.UsageCount,
                    IsActive = tag.IsActive,
                    CreatedAt = tag.CreatedAt,
                    UpdatedAt = tag.UpdatedAt
                };

                return Ok(tagDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving tag {TagId}", id);
                return StatusCode(500, "An error occurred while retrieving the tag");
            }
        }

        // POST: api/tags
        [HttpPost]
        public async Task<ActionResult<TagDto>> CreateTag(CreateTagDto createTagDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Validate user exists if provided
                if (createTagDto.CreatedBy.HasValue)
                {
                    var user = await _userRepository.GetByIdAsync(createTagDto.CreatedBy.Value);
                    if (user == null)
                    {
                        return BadRequest($"User with ID {createTagDto.CreatedBy} not found");
                    }
                }

                var tag = new Tag
                {
                    TagName = createTagDto.TagName,
                    Color = createTagDto.Color ?? "#808080",
                    Description = createTagDto.Description,
                    TagType = createTagDto.TagType ?? "CUSTOM",
                    IsGlobal = createTagDto.IsGlobal,
                    CreatedBy = createTagDto.CreatedBy,
                    UsageCount = 0,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                await _tagRepository.AddAsync(tag);
                await _unitOfWork.SaveChangesAsync(); // Save to database

                var responseDto = new TagDto
                {
                    TagId = tag.TagId,
                    TagName = tag.TagName,
                    Color = tag.Color,
                    Description = tag.Description,
                    TagType = tag.TagType,
                    IsGlobal = tag.IsGlobal,
                    CreatedById = tag.CreatedBy,
                    UsageCount = tag.UsageCount,
                    IsActive = tag.IsActive,
                    CreatedAt = tag.CreatedAt,
                    UpdatedAt = tag.UpdatedAt
                };

                return CreatedAtAction(nameof(GetTag), new { id = tag.TagId }, responseDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating tag. Message: {Message}, InnerException: {InnerException}", 
                    ex.Message, ex.InnerException?.Message);
                return StatusCode(500, new { 
                    message = "An error occurred while creating the tag",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        // PUT: api/tags/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTag(int id, UpdateTagDto updateTagDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingTag = await _tagRepository.GetByIdAsync(id);
                if (existingTag == null)
                {
                    return NotFound($"Tag with ID {id} not found");
                }

                existingTag.TagName = updateTagDto.TagName;
                existingTag.Color = updateTagDto.Color ?? existingTag.Color;
                existingTag.Description = updateTagDto.Description;
                existingTag.TagType = updateTagDto.TagType ?? existingTag.TagType;
                existingTag.IsGlobal = updateTagDto.IsGlobal;
                existingTag.IsActive = updateTagDto.IsActive;
                existingTag.UpdatedAt = DateTime.UtcNow;

                await _tagRepository.UpdateAsync(existingTag);
                await _unitOfWork.SaveChangesAsync(); // Save to database

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating tag {TagId}", id);
                return StatusCode(500, "An error occurred while updating the tag");
            }
        }

        // DELETE: api/tags/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTag(int id)
        {
            try
            {
                var tag = await _tagRepository.GetByIdAsync(id);
                if (tag == null)
                {
                    return NotFound($"Tag with ID {id} not found");
                }

                // Soft delete by marking as inactive
                tag.IsActive = false;
                tag.UpdatedAt = DateTime.UtcNow;
                await _tagRepository.UpdateAsync(tag);
                await _unitOfWork.SaveChangesAsync(); // Save to database

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting tag {TagId}", id);
                return StatusCode(500, "An error occurred while deleting the tag");
            }
        }

        // POST: api/tags/{tagId}/apply/{receiptId}
        [HttpPost("{tagId}/apply/{receiptId}")]
        public async Task<IActionResult> ApplyTagToReceipt(int tagId, int receiptId)
        {
            try
            {
                var result = await _tagRepository.ApplyTagToReceiptAsync(tagId, receiptId);
                if (!result)
                {
                    return BadRequest("Failed to apply tag to receipt. Tag or receipt may not exist, or tag is already applied.");
                }

                return Ok(new { message = "Tag applied to receipt successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error applying tag {TagId} to receipt {ReceiptId}", tagId, receiptId);
                return StatusCode(500, "An error occurred while applying the tag");
            }
        }

        // DELETE: api/tags/{tagId}/remove/{receiptId}
        [HttpDelete("{tagId}/remove/{receiptId}")]
        public async Task<IActionResult> RemoveTagFromReceipt(int tagId, int receiptId)
        {
            try
            {
                var result = await _tagRepository.RemoveTagFromReceiptAsync(tagId, receiptId);
                if (!result)
                {
                    return NotFound("Tag is not applied to this receipt");
                }

                return Ok(new { message = "Tag removed from receipt successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing tag {TagId} from receipt {ReceiptId}", tagId, receiptId);
                return StatusCode(500, "An error occurred while removing the tag");
            }
        }

        // GET: api/tags/receipt/{receiptId}
        [HttpGet("receipt/{receiptId}")]
        public async Task<ActionResult<IEnumerable<TagDto>>> GetTagsForReceipt(int receiptId)
        {
            try
            {
                var tags = await _tagRepository.GetTagsForReceiptAsync(receiptId);

                var tagDtos = tags.Select(t => new TagDto
                {
                    TagId = t.TagId,
                    TagName = t.TagName,
                    Color = t.Color,
                    Description = t.Description,
                    TagType = t.TagType,
                    IsGlobal = t.IsGlobal,
                    CreatedById = t.CreatedBy,
                    CreatedByName = t.CreatedByUser?.Username,
                    UsageCount = t.UsageCount,
                    IsActive = t.IsActive,
                    CreatedAt = t.CreatedAt,
                    UpdatedAt = t.UpdatedAt
                });

                return Ok(tagDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving tags for receipt {ReceiptId}", receiptId);
                return StatusCode(500, "An error occurred while retrieving tags for the receipt");
            }
        }

        // GET: api/tags/popular
        [HttpGet("popular")]
        public async Task<ActionResult<IEnumerable<TagUsageDTO>>> GetPopularTags([FromQuery] int limit = 10)
        {
            try
            {
                var popularTags = await _tagRepository.GetMostUsedTagsAsync(limit);

                var tagUsageDtos = popularTags.Select(t => new TagUsageDTO
                {
                    TagId = t.TagId,
                    TagName = t.TagName,
                    Color = t.Color,
                    UsageCount = t.UsageCount,
                    IsGlobal = t.IsGlobal
                });

                return Ok(tagUsageDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving popular tags");
                return StatusCode(500, "An error occurred while retrieving popular tags");
            }
        }
    }
}
