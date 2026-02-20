using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using DataManagement.Core.Models;
using DataManagement.Core.Enums;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Text.Json;

namespace DataManagement.Infrastructure.Data
{
    public class DataManagementDbContext : DbContext
    {
        public DataManagementDbContext(DbContextOptions<DataManagementDbContext> options) : base(options)
        {
        }

        // =====================================================
        // DBSETS - Entity Collections
        // =====================================================

        // User Management
        public DbSet<User> Users { get; set; }
        public DbSet<UserSession> UserSessions { get; set; }

        // Store and Location
        public DbSet<Store> Stores { get; set; }

        // Product Catalog
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        // Tagging System
        public DbSet<Tag> Tags { get; set; }

        // Receipt Management
        public DbSet<Receipt> Receipts { get; set; }
        public DbSet<ReceiptImage> ReceiptImages { get; set; }
        public DbSet<ReceiptItem> ReceiptItems { get; set; }

        // Relationships and Permissions
        public DbSet<UserReceipt> UserReceipts { get; set; }
        public DbSet<ReceiptTag> ReceiptTags { get; set; }

        // Audit and Tracking
        public DbSet<AuditTrail> AuditTrails { get; set; }

        // =====================================================
        // MODEL CONFIGURATION
        // =====================================================

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure composite keys
            ConfigureCompositeKeys(modelBuilder);

            // Configure relationships
            ConfigureRelationships(modelBuilder);

            // Configure indexes
            ConfigureIndexes(modelBuilder);

            // Configure check constraints
            ConfigureCheckConstraints(modelBuilder);

            // Configure computed columns and functions
            ConfigureComputedColumns(modelBuilder);

            // Configure value converters
            ConfigureValueConverters(modelBuilder);

            // Seed initial data
            SeedInitialData(modelBuilder);
        }

        // =====================================================
        // COMPOSITE KEYS CONFIGURATION
        // =====================================================

        private void ConfigureCompositeKeys(ModelBuilder modelBuilder)
        {
            // UserReceipts composite key
            modelBuilder.Entity<UserReceipt>()
                .HasKey(ur => new { ur.UserId, ur.ReceiptId });

            // ReceiptTags composite key
            modelBuilder.Entity<ReceiptTag>()
                .HasKey(rt => new { rt.ReceiptId, rt.TagId });
        }

        // =====================================================
        // RELATIONSHIPS CONFIGURATION
        // =====================================================

        private void ConfigureRelationships(ModelBuilder modelBuilder)
        {
            // User relationships
            modelBuilder.Entity<User>()
                .HasMany(u => u.Sessions)
                .WithOne(s => s.User)
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>()
                .HasMany(u => u.CreatedTags)
                .WithOne(t => t.Creator)
                .HasForeignKey(t => t.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull);

            // Category self-referencing relationship
            modelBuilder.Entity<Category>()
                .HasOne(c => c.ParentCategory)
                .WithMany(c => c.SubCategories)
                .HasForeignKey(c => c.ParentCategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            // Product relationships
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            // Receipt relationships
            modelBuilder.Entity<Receipt>()
                .HasOne(r => r.Store)
                .WithMany(s => s.Receipts)
                .HasForeignKey(r => r.StoreId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Receipt>()
                .HasOne(r => r.OriginalReceipt)
                .WithMany(r => r.ReturnReceipts)
                .HasForeignKey(r => r.OriginalReceiptId)
                .OnDelete(DeleteBehavior.SetNull);

            // Receipt Items relationships
            modelBuilder.Entity<ReceiptItem>()
                .HasOne(ri => ri.Receipt)
                .WithMany(r => r.ReceiptItems)
                .HasForeignKey(ri => ri.ReceiptId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ReceiptItem>()
                .HasOne(ri => ri.Product)
                .WithMany(p => p.ReceiptItems)
                .HasForeignKey(ri => ri.ProductId)
                .OnDelete(DeleteBehavior.SetNull);

            // Receipt Images relationships
            modelBuilder.Entity<ReceiptImage>()
                .HasOne(ri => ri.Receipt)
                .WithMany(r => r.ReceiptImages)
                .HasForeignKey(ri => ri.ReceiptId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ReceiptImage>()
                .HasOne(ri => ri.UploadedByUser)
                .WithMany()
                .HasForeignKey(ri => ri.UploadedBy)
                .OnDelete(DeleteBehavior.SetNull);

            // UserReceipts relationships
            modelBuilder.Entity<UserReceipt>()
                .HasOne(ur => ur.User)
                .WithMany(u => u.UserReceipts)
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserReceipt>()
                .HasOne(ur => ur.Receipt)
                .WithMany(r => r.UserReceipts)
                .HasForeignKey(ur => ur.ReceiptId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserReceipt>()
                .HasOne(ur => ur.AssignedByUser)
                .WithMany()
                .HasForeignKey(ur => ur.AssignedBy)
                .OnDelete(DeleteBehavior.SetNull);

            // ReceiptTags relationships
            modelBuilder.Entity<ReceiptTag>()
                .HasOne(rt => rt.Receipt)
                .WithMany(r => r.ReceiptTags)
                .HasForeignKey(rt => rt.ReceiptId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ReceiptTag>()
                .HasOne(rt => rt.Tag)
                .WithMany(t => t.ReceiptTags)
                .HasForeignKey(rt => rt.TagId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ReceiptTag>()
                .HasOne(rt => rt.AssignedByUser)
                .WithMany(u => u.AssignedTags)
                .HasForeignKey(rt => rt.AssignedBy)
                .OnDelete(DeleteBehavior.SetNull);

            // Audit Trail relationships
            modelBuilder.Entity<AuditTrail>()
                .HasOne(at => at.User)
                .WithMany(u => u.AuditTrails)
                .HasForeignKey(at => at.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<AuditTrail>()
                .HasOne(at => at.Session)
                .WithMany(s => s.AuditTrails)
                .HasForeignKey(at => at.SessionId)
                .OnDelete(DeleteBehavior.SetNull);
        }

        // =====================================================
        // INDEXES CONFIGURATION
        // =====================================================

        private void ConfigureIndexes(ModelBuilder modelBuilder)
        {
            // Users indexes
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique()
                .HasDatabaseName("IX_users_email");

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique()
                .HasDatabaseName("IX_users_username");

            modelBuilder.Entity<User>()
                .HasIndex(u => u.IsActive)
                .HasDatabaseName("IX_users_active");

            // UserSessions indexes
            modelBuilder.Entity<UserSession>()
                .HasIndex(s => s.UserId)
                .HasDatabaseName("IX_user_sessions_user_id");

            modelBuilder.Entity<UserSession>()
                .HasIndex(s => s.ExpiresAt)
                .HasDatabaseName("IX_user_sessions_expires_at");

            // Stores indexes
            modelBuilder.Entity<Store>()
                .HasIndex(s => s.StoreName)
                .HasDatabaseName("IX_stores_name");

            modelBuilder.Entity<Store>()
                .HasIndex(s => new { s.City, s.State })
                .HasDatabaseName("IX_stores_city_state");

            // Categories indexes
            modelBuilder.Entity<Category>()
                .HasIndex(c => c.ParentCategoryId)
                .HasDatabaseName("IX_categories_parent");

            // Products indexes
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.CategoryId)
                .HasDatabaseName("IX_products_category");

            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Barcode)
                .HasDatabaseName("IX_products_barcode");

            modelBuilder.Entity<Product>()
                .HasIndex(p => p.UpcCode)
                .HasDatabaseName("IX_products_upc");

            // Receipts indexes (Performance Critical)
            modelBuilder.Entity<Receipt>()
                .HasIndex(r => r.PurchaseDate)
                .HasDatabaseName("IX_receipts_purchase_date");

            modelBuilder.Entity<Receipt>()
                .HasIndex(r => r.StoreId)
                .HasDatabaseName("IX_receipts_store_id");

            modelBuilder.Entity<Receipt>()
                .HasIndex(r => r.TotalAmount)
                .HasDatabaseName("IX_receipts_total_amount");

            modelBuilder.Entity<Receipt>()
                .HasIndex(r => new { r.StoreId, r.PurchaseDate })
                .HasDatabaseName("IX_receipts_store_date");

            // ReceiptItems indexes
            modelBuilder.Entity<ReceiptItem>()
                .HasIndex(ri => ri.ReceiptId)
                .HasDatabaseName("IX_receipt_items_receipt_id");

            modelBuilder.Entity<ReceiptItem>()
                .HasIndex(ri => ri.ProductId)
                .HasDatabaseName("IX_receipt_items_product_id");

            // AuditTrails indexes
            modelBuilder.Entity<AuditTrail>()
                .HasIndex(at => new { at.TableName, at.RecordId })
                .HasDatabaseName("IX_audit_trails_table_record");

            modelBuilder.Entity<AuditTrail>()
                .HasIndex(at => at.ActionTimestamp)
                .HasDatabaseName("IX_audit_trails_timestamp");
        }

        // =====================================================
        // CHECK CONSTRAINTS CONFIGURATION
        // =====================================================

        private void ConfigureCheckConstraints(ModelBuilder modelBuilder)
        {
            // User constraints
            modelBuilder.Entity<User>()
                .HasCheckConstraint("CHK_users_email", "email LIKE '%@%.%'");

            modelBuilder.Entity<User>()
                .HasCheckConstraint("CHK_users_failed_attempts", 
                    "failed_login_attempts >= 0 AND failed_login_attempts <= 10");

            // Store constraints
            modelBuilder.Entity<Store>()
                .HasCheckConstraint("CHK_stores_coordinates", 
                    "(latitude IS NULL AND longitude IS NULL) OR (latitude BETWEEN -90 AND 90 AND longitude BETWEEN -180 AND 180)");

            // Receipt constraints
            modelBuilder.Entity<Receipt>()
                .HasCheckConstraint("CHK_receipts_amounts", 
                    "total_amount >= 0 AND subtotal_amount >= 0 AND tax_amount >= 0 AND discount_amount >= 0 AND tip_amount >= 0");

            // ReceiptItem constraints
            modelBuilder.Entity<ReceiptItem>()
                .HasCheckConstraint("CHK_receipt_items_quantity", "quantity > 0");

            modelBuilder.Entity<ReceiptItem>()
                .HasCheckConstraint("CHK_receipt_items_prices", 
                    "unit_price >= 0 AND total_price >= 0 AND discount_amount >= 0 AND tax_amount >= 0");
        }

        // =====================================================
        // COMPUTED COLUMNS CONFIGURATION
        // =====================================================

        private void ConfigureComputedColumns(ModelBuilder modelBuilder)
        {
            // Configure computed properties (if database supports them)
            // Note: These would be implemented as database computed columns in SQL Server
            
            // User full name computed column (example)
            // modelBuilder.Entity<User>()
            //     .Property(u => u.FullName)
            //     .HasComputedColumnSql("CONCAT(first_name, ' ', last_name)");
        }

        // =====================================================
        // VALUE CONVERTERS CONFIGURATION
        // =====================================================

        private void ConfigureValueConverters(ModelBuilder modelBuilder)
        {
            // Enum converters
            modelBuilder.Entity<UserSession>()
                .Property(s => s.DeviceType)
                .HasConversion<string>();

            modelBuilder.Entity<Receipt>()
                .Property(r => r.PaymentMethod)
                .HasConversion<string>();

            modelBuilder.Entity<Receipt>()
                .Property(r => r.ReceiptStatus)
                .HasConversion<string>();

            modelBuilder.Entity<Tag>()
                .Property(t => t.TagType)
                .HasConversion<string>();

            modelBuilder.Entity<UserReceipt>()
                .Property(ur => ur.RelationshipType)
                .HasConversion<string>();

            modelBuilder.Entity<UserReceipt>()
                .Property(ur => ur.PermissionLevel)
                .HasConversion<string>();

            modelBuilder.Entity<AuditTrail>()
                .Property(at => at.ActionType)
                .HasConversion<string>();

            modelBuilder.Entity<ReceiptImage>()
                .Property(ri => ri.ImageFormat)
                .HasConversion<string>();

            modelBuilder.Entity<ReceiptImage>()
                .Property(ri => ri.ImageQuality)
                .HasConversion<string>();

            modelBuilder.Entity<ReceiptImage>()
                .Property(ri => ri.ProcessingStatus)
                .HasConversion<string>();

            // JSON converters for complex properties
            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            modelBuilder.Entity<Store>()
                .Property(s => s.StoreHours)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, jsonOptions),
                    v => JsonSerializer.Deserialize<string>(v, jsonOptions));

            modelBuilder.Entity<Product>()
                .Property(p => p.NutritionalInfo)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, jsonOptions),
                    v => JsonSerializer.Deserialize<string>(v, jsonOptions));

            modelBuilder.Entity<UserReceipt>()
                .Property(ur => ur.NotificationPreferences)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, jsonOptions),
                    v => JsonSerializer.Deserialize<string>(v, jsonOptions));
        }

        // =====================================================
        // SEED INITIAL DATA
        // =====================================================

        private void SeedInitialData(ModelBuilder modelBuilder)
        {
            // Seed categories
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Groceries", Description = "Food and beverage items", HierarchyLevel = 0, SortOrder = 1, ColorCode = "#4CAF50" },
                new Category { CategoryId = 2, CategoryName = "Fresh Produce", Description = "Fresh fruits and vegetables", ParentCategoryId = 1, HierarchyLevel = 1, SortOrder = 1, ColorCode = "#8BC34A" },
                new Category { CategoryId = 3, CategoryName = "Electronics", Description = "Electronic devices and accessories", HierarchyLevel = 0, SortOrder = 2, ColorCode = "#2196F3" },
                new Category { CategoryId = 4, CategoryName = "Clothing", Description = "Apparel and accessories", HierarchyLevel = 0, SortOrder = 3, ColorCode = "#E91E63" },
                new Category { CategoryId = 5, CategoryName = "Health & Beauty", Description = "Health, beauty, and personal care", HierarchyLevel = 0, SortOrder = 4, ColorCode = "#9C27B0" }
            );

            // Seed system tags
            modelBuilder.Entity<Tag>().HasData(
                new Tag { TagId = 1, TagName = "Business", Color = "#FF5733", Description = "Business-related expenses", TagType = "SYSTEM", IsGlobal = true },
                new Tag { TagId = 2, TagName = "Personal", Color = "#33C4FF", Description = "Personal purchases", TagType = "SYSTEM", IsGlobal = true },
                new Tag { TagId = 3, TagName = "Tax Deductible", Color = "#28A745", Description = "Tax deductible items", TagType = "SYSTEM", IsGlobal = true },
                new Tag { TagId = 4, TagName = "Recurring", Color = "#FFC107", Description = "Recurring monthly expenses", TagType = "AUTO", IsGlobal = true },
                new Tag { TagId = 5, TagName = "Large Purchase", Color = "#DC3545", Description = "High-value purchases over $500", TagType = "AUTO", IsGlobal = true }
            );
        }

        // =====================================================
        // OVERRIDE SAVE CHANGES FOR AUDIT TRAILS
        // =====================================================

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await AddAuditTrails();
            UpdateTimestamps();
            return await base.SaveChangesAsync(cancellationToken);
        }

        public override int SaveChanges()
        {
            AddAuditTrails().Wait();
            UpdateTimestamps();
            return base.SaveChanges();
        }

        private async Task AddAuditTrails()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified || e.State == EntityState.Deleted)
                .Where(e => e.Entity is not AuditTrail) // Don't audit the audit trail itself
                .ToList();

            foreach (var entry in entries)
            {
                var auditTrail = new AuditTrail
                {
                    TableName = entry.Entity.GetType().Name.ToLower(),
                    ActionType = entry.State.ToString().ToUpper(),
                    ActionTimestamp = DateTime.UtcNow
                };

                // Get the primary key value
                var keyProperty = entry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey());
                if (keyProperty != null)
                {
                    auditTrail.RecordId = Convert.ToInt32(keyProperty.CurrentValue ?? keyProperty.OriginalValue);
                }

                // Get old and new values
                if (entry.State == EntityState.Modified)
                {
                    var oldValues = new Dictionary<string, object>();
                    var newValues = new Dictionary<string, object>();
                    var changedFields = new List<string>();

                    foreach (var property in entry.Properties.Where(p => p.IsModified))
                    {
                        oldValues[property.Metadata.Name] = property.OriginalValue;
                        newValues[property.Metadata.Name] = property.CurrentValue;
                        changedFields.Add(property.Metadata.Name);
                    }

                    auditTrail.OldValues = JsonSerializer.Serialize(oldValues);
                    auditTrail.NewValues = JsonSerializer.Serialize(newValues);
                    auditTrail.ChangedFields = string.Join(",", changedFields);
                }
                else if (entry.State == EntityState.Added)
                {
                    var newValues = new Dictionary<string, object>();
                    foreach (var property in entry.Properties)
                    {
                        newValues[property.Metadata.Name] = property.CurrentValue;
                    }
                    auditTrail.NewValues = JsonSerializer.Serialize(newValues);
                }
                else if (entry.State == EntityState.Deleted)
                {
                    var oldValues = new Dictionary<string, object>();
                    foreach (var property in entry.Properties)
                    {
                        oldValues[property.Metadata.Name] = property.OriginalValue;
                    }
                    auditTrail.OldValues = JsonSerializer.Serialize(oldValues);
                }

                // TODO: Set UserId and SessionId from current context
                // This would typically come from the HTTP context or service
                // auditTrail.UserId = currentUserId;
                // auditTrail.SessionId = currentSessionId;

                AuditTrails.Add(auditTrail);
            }
        }

        private void UpdateTimestamps()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                var entity = entry.Entity;
                var now = DateTime.UtcNow;

                // Set CreatedAt for new entities
                if (entry.State == EntityState.Added)
                {
                    var createdAtProperty = entity.GetType().GetProperty("CreatedAt");
                    if (createdAtProperty != null && createdAtProperty.PropertyType == typeof(DateTime))
                    {
                        createdAtProperty.SetValue(entity, now);
                    }
                }

                // Always update UpdatedAt
                var updatedAtProperty = entity.GetType().GetProperty("UpdatedAt");
                if (updatedAtProperty != null && updatedAtProperty.PropertyType == typeof(DateTime))
                {
                    updatedAtProperty.SetValue(entity, now);
                }
            }
        }

        // =====================================================
        // UTILITY METHODS
        // =====================================================

        public async Task<bool> DatabaseExistsAsync()
        {
            return await Database.CanConnectAsync();
        }

        public async Task EnsureDatabaseCreatedAsync()
        {
            await Database.EnsureCreatedAsync();
        }

        public async Task<bool> HasPendingMigrationsAsync()
        {
            var pendingMigrations = await Database.GetPendingMigrationsAsync();
            return pendingMigrations.Any();
        }

        public async Task MigrateDatabaseAsync()
        {
            await Database.MigrateAsync();
        }

        // Cleanup expired sessions
        public async Task CleanupExpiredSessionsAsync()
        {
            var expiredSessions = UserSessions.Where(s => s.ExpiresAt < DateTime.UtcNow);
            UserSessions.RemoveRange(expiredSessions);
            await SaveChangesAsync();
        }

        // Get user receipt permissions
        public async Task<UserReceipt> GetUserReceiptPermissionAsync(int userId, int receiptId)
        {
            return await UserReceipts
                .Include(ur => ur.User)
                .Include(ur => ur.Receipt)
                .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.ReceiptId == receiptId);
        }

        // Check if user can access receipt
        public async Task<bool> CanUserAccessReceiptAsync(int userId, int receiptId, string requiredPermission = "READ")
        {
            var userReceipt = await GetUserReceiptPermissionAsync(userId, receiptId);
            if (userReceipt == null) return false;
            if (userReceipt.IsExpired) return false;

            return requiredPermission.ToUpper() switch
            {
                "READ" => true, // If they have any access, they can read
                "EDIT" => userReceipt.CanEdit,
                "DELETE" => userReceipt.CanDelete,
                "SHARE" => userReceipt.CanShare,
                "EXPORT" => userReceipt.CanExport,
                _ => false
            };
        }
    }
}

// =====================================================
// DB CONTEXT EXTENSIONS
// =====================================================

namespace DataManagement.Infrastructure.Extensions
{
    public static class DbContextExtensions
    {
        public static async Task<PagedResult<T>> GetPagedAsync<T>(
            this IQueryable<T> query,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PagedResult<T>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
            };
        }
    }

    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public bool HasNextPage => Page < TotalPages;
        public bool HasPreviousPage => Page > 1;
    }
}