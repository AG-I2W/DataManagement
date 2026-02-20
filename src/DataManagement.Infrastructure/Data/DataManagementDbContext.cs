using Microsoft.EntityFrameworkCore;
using DataManagement.Core.Models;

namespace DataManagement.Infrastructure.Data;

public class DataManagementDbContext : DbContext
{
    public DataManagementDbContext(DbContextOptions<DataManagementDbContext> options) : base(options) { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        // Suppress the PendingModelChangesWarning
        optionsBuilder.ConfigureWarnings(warnings =>
            warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
    }

    // DbSets for all entities
    public DbSet<User> Users { get; set; }
    public DbSet<Store> Stores { get; set; }
    public DbSet<Receipt> Receipts { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<ReceiptItem> ReceiptItems { get; set; }
    public DbSet<UserReceipt> UserReceipts { get; set; }
    public DbSet<ReceiptTag> ReceiptTags { get; set; }
    public DbSet<UserAudit> UserAudits { get; set; }
    public DbSet<ReceiptAudit> ReceiptAudits { get; set; }
    public DbSet<CategoryProduct> CategoryProducts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure User entity
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Username).IsRequired().HasMaxLength(50).HasColumnName("username");
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255).HasColumnName("email");
            entity.Property(e => e.PasswordHash).IsRequired().HasMaxLength(255).HasColumnName("password_hash");
            entity.Property(e => e.PasswordSalt).HasColumnName("password_salt");
            entity.Property(e => e.FirstName).HasMaxLength(100).HasColumnName("first_name");
            entity.Property(e => e.LastName).HasMaxLength(100).HasColumnName("last_name");
            entity.Property(e => e.PhoneNumber).HasColumnName("phone_number");
            entity.Property(e => e.CreatedAt).IsRequired().HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).IsRequired().HasColumnName("updated_at");
            entity.Property(e => e.LastLoginAt).HasColumnName("last_login");
            entity.Property(e => e.LastPasswordChange).HasColumnName("last_password_change");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.IsEmailVerified).HasColumnName("is_email_verified");
            entity.Property(e => e.IsPhoneVerified).HasColumnName("is_phone_verified");
            entity.Property(e => e.FailedLoginAttempts).HasColumnName("failed_login_attempts");

            // Ignore navigation properties that would cause FK issues
            entity.Ignore(e => e.CreatedTags);
            entity.Ignore(e => e.UserAudits);

            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // Configure Store entity
        modelBuilder.Entity<Store>(entity =>
        {
            entity.ToTable("stores");
            entity.HasKey(e => e.StoreId);
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.StoreName).IsRequired().HasMaxLength(255).HasColumnName("store_name");
            entity.Property(e => e.StoreAddress).HasMaxLength(500).HasColumnName("store_address");
            entity.Property(e => e.City).HasMaxLength(100).HasColumnName("city");
            entity.Property(e => e.State).HasMaxLength(100).HasColumnName("state");
            entity.Property(e => e.ZipCode).HasMaxLength(20).HasColumnName("zip_code");
            entity.Property(e => e.Country).HasMaxLength(100).HasColumnName("country");
            entity.Property(e => e.PhoneNumber).HasMaxLength(20).HasColumnName("phone_number");
            entity.Property(e => e.Email).HasMaxLength(255).HasColumnName("email");
            entity.Property(e => e.Website).HasMaxLength(500).HasColumnName("website");
            entity.Property(e => e.StoreType).HasMaxLength(50).HasColumnName("store_type");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.CreatedAt).IsRequired().HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).IsRequired().HasColumnName("updated_at");
        });

        // Configure Receipt entity
        modelBuilder.Entity<Receipt>(entity =>
        {
            entity.HasKey(e => e.ReceiptId);
            entity.Property(e => e.ReceiptId).HasColumnName("receipt_id").ValueGeneratedOnAdd();
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.PurchaseDate).IsRequired().HasColumnName("purchase_date");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(10,2)").IsRequired().HasColumnName("total_amount");
            entity.Property(e => e.SubtotalAmount).HasColumnType("decimal(10,2)").HasColumnName("subtotal_amount");
            entity.Property(e => e.TaxAmount).HasColumnType("decimal(10,2)").HasColumnName("tax_amount");
            entity.Property(e => e.DiscountAmount).HasColumnType("decimal(10,2)").HasColumnName("discount_amount");
            entity.Property(e => e.TipAmount).HasColumnType("decimal(10,2)").HasColumnName("tip_amount");
            entity.Property(e => e.PaymentMethod).HasMaxLength(50).HasColumnName("payment_method");
            entity.Property(e => e.ReceiptNumber).HasMaxLength(100).HasColumnName("receipt_number");
            entity.Property(e => e.CashierName).HasMaxLength(100).HasColumnName("cashier_name");
            entity.Property(e => e.Notes).HasMaxLength(1000).HasColumnName("notes");
            entity.Property(e => e.ReceiptStatus).HasMaxLength(20).HasColumnName("receipt_status");
            entity.Property(e => e.IsReturn).HasColumnName("is_return");
            entity.Property(e => e.OriginalReceiptId).HasColumnName("original_receipt_id");
            entity.Property(e => e.CreatedAt).IsRequired().HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).IsRequired().HasColumnName("updated_at");
            
            // Ignore properties that don't exist in database
            entity.Ignore(e => e.ImagePath);
            entity.Ignore(e => e.ImageUrl);
            
            // Disable OUTPUT clause to work with triggers
            entity.ToTable(tb => tb.HasTrigger("ReceiptAuditTrigger"));

            entity.HasOne(e => e.Store)
                  .WithMany(s => s.Receipts)
                  .HasForeignKey(e => e.StoreId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure Product entity
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("products");
            entity.HasKey(e => e.ProductId);
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.ProductName).IsRequired().HasMaxLength(255).HasColumnName("product_name");
            entity.Property(e => e.Brand).HasMaxLength(100).HasColumnName("brand");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.Barcode).HasMaxLength(100).HasColumnName("barcode");
            entity.Property(e => e.UpcCode).HasMaxLength(100).HasColumnName("upc_code");
            entity.Property(e => e.Description).HasMaxLength(1000).HasColumnName("description");
            entity.Property(e => e.AveragePrice).HasColumnType("decimal(10,2)").HasColumnName("average_price");
            entity.Property(e => e.UnitType).HasMaxLength(20).HasColumnName("unit_type");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.CreatedAt).IsRequired().HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).IsRequired().HasColumnName("updated_at");

            // Ignore CategoryProducts collection - not used in current schema
            entity.Ignore(e => e.CategoryProducts);

            entity.HasIndex(e => e.Barcode).IsUnique();
            entity.HasIndex(e => e.UpcCode).IsUnique();
        });

        // Configure Category entity
        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("categories");
            entity.HasKey(e => e.CategoryId);
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.CategoryName).IsRequired().HasMaxLength(100).HasColumnName("category_name");
            entity.Property(e => e.Description).HasMaxLength(500).HasColumnName("description");
            entity.Property(e => e.ParentCategoryId).HasColumnName("parent_category_id");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.CreatedAt).IsRequired().HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).IsRequired().HasColumnName("updated_at");

            // Ignore CategoryProducts collection - not used in current schema
            entity.Ignore(e => e.CategoryProducts);
            // Ignore navigation properties for parent/sub categories
            entity.Ignore(e => e.ParentCategory);
            entity.Ignore(e => e.SubCategories);

            entity.HasIndex(e => e.CategoryName).IsUnique();
        });

        // Configure Tag entity
        modelBuilder.Entity<Tag>(entity =>
        {
            entity.ToTable("tags");
            entity.HasKey(e => e.TagId);
            entity.Property(e => e.TagId).HasColumnName("tag_id");
            entity.Property(e => e.TagName).IsRequired().HasMaxLength(50).HasColumnName("tag_name");
            entity.Property(e => e.Color).HasMaxLength(7).HasColumnName("color");
            entity.Property(e => e.Description).HasMaxLength(255).HasColumnName("description");
            entity.Property(e => e.IconName).HasMaxLength(50).HasColumnName("icon_name");
            entity.Property(e => e.TagType).HasMaxLength(20).HasColumnName("tag_type");
            entity.Property(e => e.IsGlobal).HasColumnName("is_global");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.UsageCount).HasColumnName("usage_count");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.CreatedAt).IsRequired().HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).IsRequired().HasColumnName("updated_at");

            entity.HasOne(e => e.CreatedByUser)
                  .WithMany()
                  .HasForeignKey(e => e.CreatedBy)
                  .OnDelete(DeleteBehavior.NoAction);
        });

        // Configure ReceiptItem entity
        modelBuilder.Entity<ReceiptItem>(entity =>
        {
            entity.ToTable("receipt_items", tb => tb.HasTrigger("tr_receipt_items_total_check"));
            entity.HasKey(e => e.ItemId);
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.ReceiptId).HasColumnName("receipt_id");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.ItemName).HasColumnName("item_name");
            entity.Property(e => e.Quantity).HasColumnType("decimal(10,3)").IsRequired().HasColumnName("quantity");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10,2)").IsRequired().HasColumnName("unit_price");
            entity.Property(e => e.TotalPrice).HasColumnType("decimal(10,2)").IsRequired().HasColumnName("total_price");
            entity.Property(e => e.DiscountAmount).HasColumnType("decimal(10,2)").HasColumnName("discount_amount");
            entity.Property(e => e.TaxAmount).HasColumnType("decimal(10,2)").HasColumnName("tax_amount");
            entity.Property(e => e.TaxRate).HasColumnType("decimal(5,4)").HasColumnName("tax_rate");
            entity.Property(e => e.ItemNotes).HasColumnName("item_notes");
            entity.Property(e => e.LineNumber).HasColumnName("line_number");
            entity.Property(e => e.IsReturnItem).HasColumnName("is_return_item");
            entity.Property(e => e.CreatedAt).IsRequired().HasColumnName("created_at");

            entity.HasOne(e => e.Receipt)
                  .WithMany(r => r.ReceiptItems)
                  .HasForeignKey(e => e.ReceiptId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Product)
                  .WithMany(p => p.ReceiptItems)
                  .HasForeignKey(e => e.ProductId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure UserReceipt entity (many-to-many relationship)
        modelBuilder.Entity<UserReceipt>(entity =>
        {
            entity.ToTable("user_receipts");
            entity.HasKey(e => new { e.UserId, e.ReceiptId });
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.ReceiptId).HasColumnName("receipt_id");
            entity.Property(e => e.RelationshipType).HasColumnName("relationship_type");
            entity.Property(e => e.CreatedAt).HasColumnName("assigned_at").IsRequired();
            entity.Property(e => e.AssignedBy).HasColumnName("assigned_by");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.CanEdit).HasColumnName("can_edit");
            entity.Property(e => e.CanDelete).HasColumnName("can_delete");

            entity.HasOne(e => e.User)
                  .WithMany(u => u.UserReceipts)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Receipt)
                  .WithMany(r => r.UserReceipts)
                  .HasForeignKey(e => e.ReceiptId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.AssignedByUser)
                  .WithMany()
                  .HasForeignKey(e => e.AssignedBy)
                  .OnDelete(DeleteBehavior.NoAction);
        });

        // Configure ReceiptTag entity (many-to-many relationship)
        modelBuilder.Entity<ReceiptTag>(entity =>
        {
            entity.ToTable("receipt_tags");
            entity.HasKey(e => new { e.ReceiptId, e.TagId });
            entity.Property(e => e.ReceiptId).HasColumnName("receipt_id");
            entity.Property(e => e.TagId).HasColumnName("tag_id");
            entity.Property(e => e.CreatedAt).HasColumnName("assigned_at").IsRequired();
            entity.Property(e => e.AssignedBy).HasColumnName("assigned_by");
            
            // Ignore AppliedAt as it maps to the same column as CreatedAt
            entity.Ignore(e => e.AppliedAt);

            entity.HasOne(e => e.Receipt)
                  .WithMany(r => r.ReceiptTags)
                  .HasForeignKey(e => e.ReceiptId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Tag)
                  .WithMany(t => t.ReceiptTags)
                  .HasForeignKey(e => e.TagId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.AssignedByUser)
                  .WithMany()
                  .HasForeignKey(e => e.AssignedBy)
                  .OnDelete(DeleteBehavior.NoAction);
        });

        // Configure UserAudit entity
        modelBuilder.Entity<UserAudit>(entity =>
        {
            entity.HasKey(e => e.AuditId);
            entity.Property(e => e.Action).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Details).HasMaxLength(1000);
            entity.Property(e => e.CreatedAt).IsRequired();

            entity.HasOne(e => e.User)
                  .WithMany(u => u.UserAudits)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure ReceiptAudit entity
        modelBuilder.Entity<ReceiptAudit>(entity =>
        {
            entity.HasKey(e => e.AuditId);
            entity.Property(e => e.Action).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Details).HasMaxLength(1000);
            entity.Property(e => e.CreatedAt).IsRequired();

            entity.HasOne(e => e.Receipt)
                  .WithMany(r => r.ReceiptAudits)
                  .HasForeignKey(e => e.ReceiptId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.User)
                  .WithMany()
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure CategoryProduct entity (many-to-many relationship)
        modelBuilder.Entity<CategoryProduct>(entity =>
        {
            entity.ToTable("CategoryProducts");
            entity.HasKey(e => new { e.CategoryId, e.ProductId });
            entity.Property(e => e.CategoryId).HasColumnName("CategoryId");
            entity.Property(e => e.ProductId).HasColumnName("ProductId");
            entity.Property(e => e.CreatedAt).HasColumnName("CreatedAt").IsRequired();

            entity.HasOne(e => e.Category)
                  .WithMany()
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Product)
                  .WithMany()
                  .HasForeignKey(e => e.ProductId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed default data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        var seedDate = new DateTime(2025, 10, 15, 0, 0, 0, DateTimeKind.Utc);

        // Seed Categories
        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = 1, CategoryName = "Groceries", Description = "Food and household items", CreatedAt = seedDate },
            new Category { CategoryId = 2, CategoryName = "Electronics", Description = "Electronic devices and accessories", CreatedAt = seedDate },
            new Category { CategoryId = 3, CategoryName = "Clothing", Description = "Apparel and fashion items", CreatedAt = seedDate },
            new Category { CategoryId = 4, CategoryName = "Health & Beauty", Description = "Healthcare and beauty products", CreatedAt = seedDate },
            new Category { CategoryId = 5, CategoryName = "Home & Garden", Description = "Home improvement and gardening items", CreatedAt = seedDate }
        );

        // Seed Tags
        modelBuilder.Entity<Tag>().HasData(
            new Tag { TagId = 1, TagName = "Business", Description = "Business related expenses", CreatedAt = seedDate },
            new Tag { TagId = 2, TagName = "Personal", Description = "Personal expenses", CreatedAt = seedDate },
            new Tag { TagId = 3, TagName = "Gift", Description = "Gift purchases", CreatedAt = seedDate },
            new Tag { TagId = 4, TagName = "Urgent", Description = "Urgent purchases", CreatedAt = seedDate },
            new Tag { TagId = 5, TagName = "Tax Deductible", Description = "Tax deductible expenses", CreatedAt = seedDate }
        );
    }
}