// Entity Framework Core Models for DataManagement Application
// These models correspond to the Enhanced Database Schema

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataManagement.Core.Models
{
    // =====================================================
    // USER MANAGEMENT MODELS
    // =====================================================

    [Table("users")]
    public class User
    {
        [Key]
        [Column("user_id")]
        public int UserId { get; set; }

        [Required]
        [StringLength(50)]
        [Column("username")]
        public string Username { get; set; }

        [Required]
        [StringLength(100)]
        [EmailAddress]
        [Column("email")]
        public string Email { get; set; }

        [Required]
        [StringLength(255)]
        [Column("password_hash")]
        public string PasswordHash { get; set; }

        [Required]
        [StringLength(255)]
        [Column("password_salt")]
        public string PasswordSalt { get; set; }

        [StringLength(50)]
        [Column("first_name")]
        public string FirstName { get; set; }

        [StringLength(50)]
        [Column("last_name")]
        public string LastName { get; set; }

        [StringLength(20)]
        [Column("phone_number")]
        public string PhoneNumber { get; set; }

        [Column("date_of_birth")]
        public DateTime? DateOfBirth { get; set; }

        [StringLength(500)]
        [Column("profile_image_url")]
        public string ProfileImageUrl { get; set; }

        [StringLength(3)]
        [Column("preferred_currency")]
        public string PreferredCurrency { get; set; } = "USD";

        [StringLength(50)]
        [Column("timezone")]
        public string Timezone { get; set; } = "UTC";

        [StringLength(10)]
        [Column("language_preference")]
        public string LanguagePreference { get; set; } = "en-US";

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("is_email_verified")]
        public bool IsEmailVerified { get; set; } = false;

        [Column("is_phone_verified")]
        public bool IsPhoneVerified { get; set; } = false;

        [Column("failed_login_attempts")]
        public int FailedLoginAttempts { get; set; } = 0;

        [Column("lockout_end")]
        public DateTime? LockoutEnd { get; set; }

        [Column("last_password_change")]
        public DateTime LastPasswordChange { get; set; } = DateTime.UtcNow;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [Column("last_login")]
        public DateTime? LastLogin { get; set; }

        // Navigation Properties
        public virtual ICollection<UserSession> Sessions { get; set; } = new List<UserSession>();
        public virtual ICollection<UserReceipt> UserReceipts { get; set; } = new List<UserReceipt>();
        public virtual ICollection<Tag> CreatedTags { get; set; } = new List<Tag>();
        public virtual ICollection<ReceiptTag> AssignedTags { get; set; } = new List<ReceiptTag>();
        public virtual ICollection<AuditTrail> AuditTrails { get; set; } = new List<AuditTrail>();

        // Computed Properties
        [NotMapped]
        public string FullName => $"{FirstName} {LastName}".Trim();

        [NotMapped]
        public bool IsLockedOut => LockoutEnd.HasValue && LockoutEnd > DateTime.UtcNow;
    }

    [Table("user_sessions")]
    public class UserSession
    {
        [Key]
        [Column("session_id")]
        public Guid SessionId { get; set; } = Guid.NewGuid();

        [Required]
        [Column("user_id")]
        public int UserId { get; set; }

        [Required]
        [StringLength(20)]
        [Column("device_type")]
        public string DeviceType { get; set; }

        [StringLength(255)]
        [Column("device_info")]
        public string DeviceInfo { get; set; }

        [StringLength(45)]
        [Column("ip_address")]
        public string IpAddress { get; set; }

        [StringLength(500)]
        [Column("user_agent")]
        public string UserAgent { get; set; }

        [StringLength(255)]
        [Column("refresh_token")]
        public string RefreshToken { get; set; }

        [Column("expires_at")]
        public DateTime ExpiresAt { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("last_activity")]
        public DateTime LastActivity { get; set; } = DateTime.UtcNow;

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
        public virtual ICollection<AuditTrail> AuditTrails { get; set; } = new List<AuditTrail>();
    }

    // =====================================================
    // STORE AND LOCATION MODELS
    // =====================================================

    [Table("stores")]
    public class Store
    {
        [Key]
        [Column("store_id")]
        public int StoreId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("store_name")]
        public string StoreName { get; set; }

        [StringLength(20)]
        [Column("store_code")]
        public string StoreCode { get; set; }

        [StringLength(100)]
        [Column("chain_name")]
        public string ChainName { get; set; }

        [StringLength(255)]
        [Column("store_address")]
        public string StoreAddress { get; set; }

        [StringLength(50)]
        [Column("city")]
        public string City { get; set; }

        [StringLength(50)]
        [Column("state")]
        public string State { get; set; }

        [StringLength(10)]
        [Column("zip_code")]
        public string ZipCode { get; set; }

        [StringLength(50)]
        [Column("country")]
        public string Country { get; set; } = "USA";

        [Column("latitude", TypeName = "decimal(10,8)")]
        public decimal? Latitude { get; set; }

        [Column("longitude", TypeName = "decimal(11,8)")]
        public decimal? Longitude { get; set; }

        [StringLength(20)]
        [Column("phone_number")]
        public string PhoneNumber { get; set; }

        [StringLength(100)]
        [EmailAddress]
        [Column("email")]
        public string Email { get; set; }

        [StringLength(255)]
        [Column("website")]
        public string Website { get; set; }

        [StringLength(50)]
        [Column("store_type")]
        public string StoreType { get; set; }

        [StringLength(500)]
        [Column("store_hours")]
        public string StoreHours { get; set; } // JSON format

        [StringLength(100)]
        [Column("manager_name")]
        public string ManagerName { get; set; }

        [Column("tax_rate", TypeName = "decimal(5,4)")]
        public decimal TaxRate { get; set; } = 0;

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual ICollection<Receipt> Receipts { get; set; } = new List<Receipt>();

        // Computed Properties
        [NotMapped]
        public string FullAddress => $"{StoreAddress}, {City}, {State} {ZipCode}".Trim();
    }

    // =====================================================
    // PRODUCT CATALOG MODELS
    // =====================================================

    [Table("categories")]
    public class Category
    {
        [Key]
        [Column("category_id")]
        public int CategoryId { get; set; }

        [Required]
        [StringLength(50)]
        [Column("category_name")]
        public string CategoryName { get; set; }

        [StringLength(20)]
        [Column("category_code")]
        public string CategoryCode { get; set; }

        [StringLength(255)]
        [Column("description")]
        public string Description { get; set; }

        [Column("parent_category_id")]
        public int? ParentCategoryId { get; set; }

        [Column("hierarchy_level")]
        public int HierarchyLevel { get; set; } = 0;

        [Column("sort_order")]
        public int SortOrder { get; set; } = 0;

        [StringLength(255)]
        [Column("icon_url")]
        public string IconUrl { get; set; }

        [StringLength(7)]
        [Column("color_code")]
        public string ColorCode { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        [ForeignKey("ParentCategoryId")]
        public virtual Category ParentCategory { get; set; }
        public virtual ICollection<Category> SubCategories { get; set; } = new List<Category>();
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }

    [Table("products")]
    public class Product
    {
        [Key]
        [Column("product_id")]
        public int ProductId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("product_name")]
        public string ProductName { get; set; }

        [StringLength(50)]
        [Column("brand")]
        public string Brand { get; set; }

        [StringLength(100)]
        [Column("manufacturer")]
        public string Manufacturer { get; set; }

        [StringLength(50)]
        [Column("model_number")]
        public string ModelNumber { get; set; }

        [Column("category_id")]
        public int? CategoryId { get; set; }

        [StringLength(50)]
        [Column("barcode")]
        public string Barcode { get; set; }

        [StringLength(20)]
        [Column("upc_code")]
        public string UpcCode { get; set; }

        [StringLength(50)]
        [Column("sku")]
        public string Sku { get; set; }

        [StringLength(500)]
        [Column("description")]
        public string Description { get; set; }

        [StringLength(1000)]
        [Column("ingredients")]
        public string Ingredients { get; set; }

        [StringLength(1000)]
        [Column("nutritional_info")]
        public string NutritionalInfo { get; set; } // JSON format

        [Column("average_price", TypeName = "decimal(10,2)")]
        public decimal? AveragePrice { get; set; }

        [Column("price_range_min", TypeName = "decimal(10,2)")]
        public decimal? PriceRangeMin { get; set; }

        [Column("price_range_max", TypeName = "decimal(10,2)")]
        public decimal? PriceRangeMax { get; set; }

        [StringLength(20)]
        [Column("unit_type")]
        public string UnitType { get; set; } = "Each";

        [StringLength(50)]
        [Column("unit_size")]
        public string UnitSize { get; set; }

        [Column("package_quantity")]
        public int PackageQuantity { get; set; } = 1;

        [StringLength(500)]
        [Column("product_image_url")]
        public string ProductImageUrl { get; set; }

        [StringLength(500)]
        [Column("website_url")]
        public string WebsiteUrl { get; set; }

        [Column("is_organic")]
        public bool IsOrganic { get; set; } = false;

        [Column("is_gluten_free")]
        public bool IsGlutenFree { get; set; } = false;

        [Column("is_vegan")]
        public bool IsVegan { get; set; } = false;

        [Column("expiration_tracking")]
        public bool ExpirationTracking { get; set; } = false;

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }
        public virtual ICollection<ReceiptItem> ReceiptItems { get; set; } = new List<ReceiptItem>();
    }

    // =====================================================
    // TAGGING SYSTEM MODELS
    // =====================================================

    [Table("tags")]
    public class Tag
    {
        [Key]
        [Column("tag_id")]
        public int TagId { get; set; }

        [Required]
        [StringLength(30)]
        [Column("tag_name")]
        public string TagName { get; set; }

        [StringLength(7)]
        [Column("color")]
        public string Color { get; set; } = "#808080";

        [StringLength(100)]
        [Column("description")]
        public string Description { get; set; }

        [StringLength(50)]
        [Column("icon_name")]
        public string IconName { get; set; }

        [StringLength(20)]
        [Column("tag_type")]
        public string TagType { get; set; } = "CUSTOM";

        [Column("is_global")]
        public bool IsGlobal { get; set; } = false;

        [Column("created_by")]
        public int? CreatedBy { get; set; }

        [Column("usage_count")]
        public int UsageCount { get; set; } = 0;

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        [ForeignKey("CreatedBy")]
        public virtual User Creator { get; set; }
        public virtual ICollection<ReceiptTag> ReceiptTags { get; set; } = new List<ReceiptTag>();
    }

    // =====================================================
    // RECEIPT MANAGEMENT MODELS
    // =====================================================

    [Table("receipts")]
    public class Receipt
    {
        [Key]
        [Column("receipt_id")]
        public int ReceiptId { get; set; }

        [Column("store_id")]
        public int? StoreId { get; set; }

        [Required]
        [Column("purchase_date")]
        public DateTime PurchaseDate { get; set; }

        [Required]
        [Column("total_amount", TypeName = "decimal(12,4)")]
        public decimal TotalAmount { get; set; }

        [Required]
        [Column("subtotal_amount", TypeName = "decimal(12,4)")]
        public decimal SubtotalAmount { get; set; }

        [Column("tax_amount", TypeName = "decimal(12,4)")]
        public decimal TaxAmount { get; set; } = 0;

        [Column("discount_amount", TypeName = "decimal(12,4)")]
        public decimal DiscountAmount { get; set; } = 0;

        [Column("tip_amount", TypeName = "decimal(12,4)")]
        public decimal TipAmount { get; set; } = 0;

        [Column("cashback_amount", TypeName = "decimal(12,4)")]
        public decimal CashbackAmount { get; set; } = 0;

        [Column("points_earned")]
        public int PointsEarned { get; set; } = 0;

        [Column("points_redeemed")]
        public int PointsRedeemed { get; set; } = 0;

        [Required]
        [StringLength(30)]
        [Column("payment_method")]
        public string PaymentMethod { get; set; }

        [StringLength(255)]
        [Column("payment_details")]
        public string PaymentDetails { get; set; }

        [StringLength(3)]
        [Column("currency_code")]
        public string CurrencyCode { get; set; } = "USD";

        [Column("exchange_rate", TypeName = "decimal(10,6)")]
        public decimal ExchangeRate { get; set; } = 1.0m;

        [StringLength(50)]
        [Column("receipt_number")]
        public string ReceiptNumber { get; set; }

        [StringLength(100)]
        [Column("transaction_id")]
        public string TransactionId { get; set; }

        [StringLength(50)]
        [Column("cashier_name")]
        public string CashierName { get; set; }

        [StringLength(20)]
        [Column("cashier_id")]
        public string CashierId { get; set; }

        [StringLength(20)]
        [Column("register_number")]
        public string RegisterNumber { get; set; }

        [StringLength(1000)]
        [Column("notes")]
        public string Notes { get; set; }

        [StringLength(20)]
        [Column("receipt_status")]
        public string ReceiptStatus { get; set; } = "PROCESSED";

        [Column("is_return")]
        public bool IsReturn { get; set; } = false;

        [Column("is_void")]
        public bool IsVoid { get; set; } = false;

        [Column("original_receipt_id")]
        public int? OriginalReceiptId { get; set; }

        [StringLength(255)]
        [Column("void_reason")]
        public string VoidReason { get; set; }

        [StringLength(500)]
        [Column("warranty_info")]
        public string WarrantyInfo { get; set; }

        [StringLength(100)]
        [Column("loyalty_program")]
        public string LoyaltyProgram { get; set; }

        [StringLength(255)]
        [Column("promotion_codes")]
        public string PromotionCodes { get; set; }

        [StringLength(50)]
        [Column("weather_condition")]
        public string WeatherCondition { get; set; }

        [StringLength(100)]
        [Column("purchase_context")]
        public string PurchaseContext { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        [ForeignKey("StoreId")]
        public virtual Store Store { get; set; }
        
        [ForeignKey("OriginalReceiptId")]
        public virtual Receipt OriginalReceipt { get; set; }
        
        public virtual ICollection<Receipt> ReturnReceipts { get; set; } = new List<Receipt>();
        public virtual ICollection<ReceiptItem> ReceiptItems { get; set; } = new List<ReceiptItem>();
        public virtual ICollection<ReceiptImage> ReceiptImages { get; set; } = new List<ReceiptImage>();
        public virtual ICollection<UserReceipt> UserReceipts { get; set; } = new List<UserReceipt>();
        public virtual ICollection<ReceiptTag> ReceiptTags { get; set; } = new List<ReceiptTag>();

        // Computed Properties
        [NotMapped]
        public decimal NetAmount => SubtotalAmount - DiscountAmount;

        [NotMapped]
        public decimal FinalAmount => SubtotalAmount + TaxAmount - DiscountAmount + TipAmount;
    }

    [Table("receipt_images")]
    public class ReceiptImage
    {
        [Key]
        [Column("image_id")]
        public int ImageId { get; set; }

        [Required]
        [Column("receipt_id")]
        public int ReceiptId { get; set; }

        [Required]
        [StringLength(500)]
        [Column("image_url")]
        public string ImageUrl { get; set; }

        [StringLength(255)]
        [Column("image_path")]
        public string ImagePath { get; set; }

        [StringLength(255)]
        [Column("image_filename")]
        public string ImageFilename { get; set; }

        [Column("image_size_bytes")]
        public long? ImageSizeBytes { get; set; }

        [Column("image_width")]
        public int? ImageWidth { get; set; }

        [Column("image_height")]
        public int? ImageHeight { get; set; }

        [StringLength(10)]
        [Column("image_format")]
        public string ImageFormat { get; set; }

        [StringLength(10)]
        [Column("image_quality")]
        public string ImageQuality { get; set; } = "GOOD";

        [Column("is_primary")]
        public bool IsPrimary { get; set; } = false;

        [Column("ocr_text")]
        public string OcrText { get; set; }

        [Column("ocr_confidence", TypeName = "decimal(3,2)")]
        public decimal? OcrConfidence { get; set; }

        [StringLength(20)]
        [Column("processing_status")]
        public string ProcessingStatus { get; set; } = "PENDING";

        [Column("uploaded_by")]
        public int? UploadedBy { get; set; }

        [Column("uploaded_at")]
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        [Column("processed_at")]
        public DateTime? ProcessedAt { get; set; }

        // Navigation Properties
        [ForeignKey("ReceiptId")]
        public virtual Receipt Receipt { get; set; }

        [ForeignKey("UploadedBy")]
        public virtual User UploadedByUser { get; set; }
    }

    [Table("receipt_items")]
    public class ReceiptItem
    {
        [Key]
        [Column("item_id")]
        public int ItemId { get; set; }

        [Required]
        [Column("receipt_id")]
        public int ReceiptId { get; set; }

        [Column("product_id")]
        public int? ProductId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("item_name")]
        public string ItemName { get; set; }

        [StringLength(255)]
        [Column("item_description")]
        public string ItemDescription { get; set; }

        [StringLength(50)]
        [Column("brand")]
        public string Brand { get; set; }

        [StringLength(50)]
        [Column("category_name")]
        public string CategoryName { get; set; }

        [Required]
        [Column("quantity", TypeName = "decimal(10,3)")]
        public decimal Quantity { get; set; }

        [Required]
        [Column("unit_price", TypeName = "decimal(12,4)")]
        public decimal UnitPrice { get; set; }

        [Required]
        [Column("total_price", TypeName = "decimal(12,4)")]
        public decimal TotalPrice { get; set; }

        [Column("discount_amount", TypeName = "decimal(12,4)")]
        public decimal DiscountAmount { get; set; } = 0;

        [Column("discount_percentage", TypeName = "decimal(5,2)")]
        public decimal DiscountPercentage { get; set; } = 0;

        [Column("tax_amount", TypeName = "decimal(12,4)")]
        public decimal TaxAmount { get; set; } = 0;

        [Column("tax_rate", TypeName = "decimal(7,4)")]
        public decimal TaxRate { get; set; } = 0;

        [StringLength(20)]
        [Column("unit_of_measure")]
        public string UnitOfMeasure { get; set; } = "Each";

        [Column("weight", TypeName = "decimal(8,3)")]
        public decimal? Weight { get; set; }

        [StringLength(10)]
        [Column("weight_unit")]
        public string WeightUnit { get; set; }

        [StringLength(50)]
        [Column("item_code")]
        public string ItemCode { get; set; }

        [StringLength(50)]
        [Column("barcode")]
        public string Barcode { get; set; }

        [StringLength(255)]
        [Column("item_notes")]
        public string ItemNotes { get; set; }

        [Column("line_number")]
        public int? LineNumber { get; set; }

        [Column("is_return_item")]
        public bool IsReturnItem { get; set; } = false;

        [Column("is_void_item")]
        public bool IsVoidItem { get; set; } = false;

        [Column("is_tax_exempt")]
        public bool IsTaxExempt { get; set; } = false;

        [Column("expiration_date")]
        public DateTime? ExpirationDate { get; set; }

        [StringLength(50)]
        [Column("lot_number")]
        public string LotNumber { get; set; }

        [StringLength(100)]
        [Column("promotion_applied")]
        public string PromotionApplied { get; set; }

        [Column("points_earned")]
        public int PointsEarned { get; set; } = 0;

        [Column("warranty_period_months")]
        public int? WarrantyPeriodMonths { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        [ForeignKey("ReceiptId")]
        public virtual Receipt Receipt { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        // Computed Properties
        [NotMapped]
        public decimal NetPrice => UnitPrice - (DiscountAmount / Quantity);

        [NotMapped]
        public decimal ExtendedPrice => Quantity * UnitPrice;
    }

    // =====================================================
    // RELATIONSHIP AND PERMISSION MODELS
    // =====================================================

    [Table("user_receipts")]
    public class UserReceipt
    {
        [Key, Column("user_id", Order = 0)]
        public int UserId { get; set; }

        [Key, Column("receipt_id", Order = 1)]
        public int ReceiptId { get; set; }

        [StringLength(20)]
        [Column("relationship_type")]
        public string RelationshipType { get; set; } = "OWNER";

        [StringLength(20)]
        [Column("permission_level")]
        public string PermissionLevel { get; set; } = "FULL";

        [Column("assigned_at")]
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

        [Column("assigned_by")]
        public int? AssignedBy { get; set; }

        [Column("expires_at")]
        public DateTime? ExpiresAt { get; set; }

        [StringLength(255)]
        [Column("notes")]
        public string Notes { get; set; }

        [Column("can_edit")]
        public bool CanEdit { get; set; } = true;

        [Column("can_delete")]
        public bool CanDelete { get; set; } = false;

        [Column("can_share")]
        public bool CanShare { get; set; } = false;

        [Column("can_export")]
        public bool CanExport { get; set; } = true;

        [StringLength(100)]
        [Column("notification_preferences")]
        public string NotificationPreferences { get; set; } // JSON format

        [Column("last_viewed")]
        public DateTime? LastViewed { get; set; }

        [Column("view_count")]
        public int ViewCount { get; set; } = 0;

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("ReceiptId")]
        public virtual Receipt Receipt { get; set; }

        [ForeignKey("AssignedBy")]
        public virtual User AssignedByUser { get; set; }

        // Computed Properties
        [NotMapped]
        public bool IsExpired => ExpiresAt.HasValue && ExpiresAt < DateTime.UtcNow;
    }

    [Table("receipt_tags")]
    public class ReceiptTag
    {
        [Key, Column("receipt_id", Order = 0)]
        public int ReceiptId { get; set; }

        [Key, Column("tag_id", Order = 1)]
        public int TagId { get; set; }

        [Column("assigned_at")]
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

        [Column("assigned_by")]
        public int? AssignedBy { get; set; }

        [Column("confidence_score", TypeName = "decimal(3,2)")]
        public decimal? ConfidenceScore { get; set; }

        [Column("is_auto_tagged")]
        public bool IsAutoTagged { get; set; } = false;

        [StringLength(255)]
        [Column("notes")]
        public string Notes { get; set; }

        // Navigation Properties
        [ForeignKey("ReceiptId")]
        public virtual Receipt Receipt { get; set; }

        [ForeignKey("TagId")]
        public virtual Tag Tag { get; set; }

        [ForeignKey("AssignedBy")]
        public virtual User AssignedByUser { get; set; }
    }

    // =====================================================
    // AUDIT AND TRACKING MODELS
    // =====================================================

    [Table("audit_trails")]
    public class AuditTrail
    {
        [Key]
        [Column("audit_id")]
        public long AuditId { get; set; }

        [Required]
        [StringLength(50)]
        [Column("table_name")]
        public string TableName { get; set; }

        [Required]
        [Column("record_id")]
        public int RecordId { get; set; }

        [Required]
        [StringLength(20)]
        [Column("action_type")]
        public string ActionType { get; set; }

        [Column("old_values")]
        public string OldValues { get; set; } // JSON format

        [Column("new_values")]
        public string NewValues { get; set; } // JSON format

        [StringLength(500)]
        [Column("changed_fields")]
        public string ChangedFields { get; set; }

        [Column("user_id")]
        public int? UserId { get; set; }

        [Column("session_id")]
        public Guid? SessionId { get; set; }

        [StringLength(45)]
        [Column("ip_address")]
        public string IpAddress { get; set; }

        [StringLength(500)]
        [Column("user_agent")]
        public string UserAgent { get; set; }

        [Column("action_timestamp")]
        public DateTime ActionTimestamp { get; set; } = DateTime.UtcNow;

        [Column("execution_time_ms")]
        public int? ExecutionTimeMs { get; set; }

        [StringLength(50)]
        [Column("application_name")]
        public string ApplicationName { get; set; }

        [StringLength(255)]
        [Column("api_endpoint")]
        public string ApiEndpoint { get; set; }

        [Column("request_id")]
        public Guid? RequestId { get; set; }

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("SessionId")]
        public virtual UserSession Session { get; set; }
    }
}

// =====================================================
// ENUMS FOR STRONGLY TYPED VALUES
// =====================================================

namespace DataManagement.Core.Enums
{
    public enum DeviceType
    {
        Web,
        Mobile,
        Tablet,
        Desktop
    }

    public enum PaymentMethod
    {
        CASH,
        CREDIT_CARD,
        DEBIT_CARD,
        DIGITAL_WALLET,
        PAYPAL,
        APPLE_PAY,
        GOOGLE_PAY,
        CHECK,
        GIFT_CARD,
        STORE_CREDIT,
        CRYPTOCURRENCY,
        BUY_NOW_PAY_LATER,
        OTHER
    }

    public enum ReceiptStatus
    {
        PENDING,
        PROCESSED,
        DISPUTED,
        ARCHIVED,
        VOIDED
    }

    public enum TagType
    {
        SYSTEM,
        CUSTOM,
        AUTO
    }

    public enum RelationshipType
    {
        OWNER,
        SHARED,
        VIEWER,
        COLLABORATOR,
        AUDITOR
    }

    public enum PermissionLevel
    {
        READ,
        EDIT,
        FULL,
        ADMIN
    }

    public enum AuditActionType
    {
        INSERT,
        UPDATE,
        DELETE,
        SELECT,
        LOGIN,
        LOGOUT,
        EXPORT
    }

    public enum ImageFormat
    {
        JPEG,
        JPG,
        PNG,
        PDF,
        TIFF,
        BMP,
        WEBP
    }

    public enum ImageQuality
    {
        POOR,
        FAIR,
        GOOD,
        EXCELLENT
    }

    public enum ProcessingStatus
    {
        PENDING,
        PROCESSING,
        PROCESSED,
        FAILED
    }
}