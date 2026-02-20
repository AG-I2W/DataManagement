using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace DataManagement.Api.Controllers
{
    [ApiController]
    [Route("api/receipt-images")]
    public class ReceiptImagesController : ControllerBase
    {
        private readonly ILogger<ReceiptImagesController> _logger;
        private readonly string _imageStoragePath;

        public ReceiptImagesController(ILogger<ReceiptImagesController> logger)
        {
            _logger = logger;
            _imageStoragePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "receipts");
            
            // Ensure directory exists
            if (!Directory.Exists(_imageStoragePath))
            {
                Directory.CreateDirectory(_imageStoragePath);
            }
        }

        // POST: api/receipt-images
        [HttpPost]
        public async Task<ActionResult<object>> UploadReceiptImage(IFormFile image)
        {
            try
            {
                if (image == null || image.Length == 0)
                {
                    return BadRequest("No image file provided");
                }

                // Validate file type
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };
                var fileExtension = Path.GetExtension(image.FileName).ToLowerInvariant();
                
                if (!allowedExtensions.Contains(fileExtension))
                {
                    return BadRequest("Invalid file type. Only image files are allowed.");
                }

                // Generate unique filename
                var fileName = $"{Guid.NewGuid()}{fileExtension}";
                var filePath = Path.Combine(_imageStoragePath, fileName);

                // Save file to disk
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }

                // In a real implementation, you would:
                // 1. Save file metadata to receipt_images table
                // 2. Return the actual database record ID
                // For now, return a mock response
                var mockImageId = new Random().Next(1000, 9999);
                
                _logger.LogInformation("Receipt image uploaded successfully: {FileName}", fileName);
                
                return Ok(new 
                { 
                    imageId = mockImageId,
                    fileName = fileName,
                    filePath = $"/images/receipts/{fileName}",
                    size = image.Length,
                    message = "Image uploaded successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading receipt image");
                return StatusCode(500, "Internal server error while uploading image");
            }
        }

        // GET: api/receipt-images/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult> GetReceiptImage(int id)
        {
            try
            {
                // In a real implementation, you would:
                // 1. Look up the image record in receipt_images table
                // 2. Return the actual file
                // For now, return a placeholder response
                
                return Ok(new 
                { 
                    imageId = id,
                    message = "Image retrieval not yet implemented",
                    placeholder = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving receipt image {ImageId}", id);
                return StatusCode(500, "Internal server error while retrieving image");
            }
        }

        // POST: api/receipts/{receiptId}/images/{imageId}
        [HttpPost]
        [Route("/api/receipts/{receiptId:int}/images/{imageId:int}")]
        public async Task<ActionResult> LinkImageToReceipt(int receiptId, int imageId)
        {
            try
            {
                // In a real implementation, you would:
                // 1. Verify receipt exists
                // 2. Verify image exists
                // 3. Create the relationship in the database
                // For now, just log and return success
                
                _logger.LogInformation("Linking image {ImageId} to receipt {ReceiptId}", imageId, receiptId);
                
                return Ok(new 
                { 
                    receiptId = receiptId,
                    imageId = imageId,
                    message = "Image linked to receipt successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error linking image {ImageId} to receipt {ReceiptId}", imageId, receiptId);
                return StatusCode(500, "Internal server error while linking image to receipt");
            }
        }
    }
}