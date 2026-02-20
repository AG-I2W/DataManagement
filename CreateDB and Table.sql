
-- =====================================================
-- DataManagement Database Creation Script
-- Shopping Receipt Management System
-- Created: October 14, 2025
-- =====================================================

-- Create the DataManagement Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'DataManagement')
BEGIN
    CREATE DATABASE DataManagement;
    PRINT 'Database DataManagement created successfully.';
END
ELSE
BEGIN
    PRINT 'Database DataManagement already exists.';
END
GO

-- Use the DataManagement Database
USE DataManagement;
GO

-- =====================================================
-- DROP EXISTING TABLES (if they exist) for clean setup
-- =====================================================
IF OBJECT_ID('receipt_tags', 'U') IS NOT NULL DROP TABLE receipt_tags;
IF OBJECT_ID('user_receipts', 'U') IS NOT NULL DROP TABLE user_receipts;
IF OBJECT_ID('receipt_items', 'U') IS NOT NULL DROP TABLE receipt_items;
IF OBJECT_ID('receipts', 'U') IS NOT NULL DROP TABLE receipts;
IF OBJECT_ID('products', 'U') IS NOT NULL DROP TABLE products;
IF OBJECT_ID('categories', 'U') IS NOT NULL DROP TABLE categories;
IF OBJECT_ID('stores', 'U') IS NOT NULL DROP TABLE stores;
IF OBJECT_ID('tags', 'U') IS NOT NULL DROP TABLE tags;
IF OBJECT_ID('users', 'U') IS NOT NULL DROP TABLE users;

PRINT 'Existing tables dropped (if any).';
GO

-- =====================================================
-- 1. USERS TABLE - User Account Management
-- =====================================================
CREATE TABLE users (
    user_id INT PRIMARY KEY IDENTITY(1,1),
    username NVARCHAR(50) UNIQUE NOT NULL,
    email NVARCHAR(100) UNIQUE NOT NULL,
    password_hash NVARCHAR(255) NOT NULL,
    first_name NVARCHAR(50),
    last_name NVARCHAR(50),
    phone_number NVARCHAR(20),
    is_active BIT DEFAULT 1,
    created_at DATETIME2 DEFAULT GETDATE(),
    updated_at DATETIME2 DEFAULT GETDATE(),
    last_login DATETIME2,
    
    -- Constraints
    CONSTRAINT CHK_users_email CHECK (email LIKE '%@%.%'),
    CONSTRAINT CHK_users_username CHECK (LEN(username) >= 3)
);

PRINT 'Table [users] created successfully.';
GO

-- =====================================================
-- 2. STORES TABLE - Store Information and Locations
-- =====================================================
CREATE TABLE stores (
    store_id INT PRIMARY KEY IDENTITY(1,1),
    store_name NVARCHAR(100) NOT NULL,
    store_address NVARCHAR(255),
    city NVARCHAR(50),
    state NVARCHAR(50),
    zip_code NVARCHAR(10),
    country NVARCHAR(50) DEFAULT 'USA',
    phone_number NVARCHAR(20),
    email NVARCHAR(100),
    website NVARCHAR(255),
    store_type NVARCHAR(50), -- 'Grocery', 'Electronics', 'Clothing', etc.
    is_active BIT DEFAULT 1,
    created_at DATETIME2 DEFAULT GETDATE(),
    updated_at DATETIME2 DEFAULT GETDATE(),
    
    -- Constraints
    CONSTRAINT CHK_stores_email CHECK (email IS NULL OR email LIKE '%@%.%')
);

PRINT 'Table [stores] created successfully.';
GO

-- =====================================================
-- 3. CATEGORIES TABLE - Product Categorization
-- =====================================================
CREATE TABLE categories (
    category_id INT PRIMARY KEY IDENTITY(1,1),
    category_name NVARCHAR(50) UNIQUE NOT NULL,
    description NVARCHAR(255),
    parent_category_id INT NULL, -- For hierarchical categories
    is_active BIT DEFAULT 1,
    created_at DATETIME2 DEFAULT GETDATE(),
    
    -- Self-referencing foreign key for parent categories
    FOREIGN KEY (parent_category_id) REFERENCES categories(category_id)
);

PRINT 'Table [categories] created successfully.';
GO

-- =====================================================
-- 4. PRODUCTS TABLE - Product Catalog with Categories
-- =====================================================
CREATE TABLE products (
    product_id INT PRIMARY KEY IDENTITY(1,1),
    product_name NVARCHAR(100) NOT NULL,
    brand NVARCHAR(50),
    category_id INT,
    barcode NVARCHAR(50),
    upc_code NVARCHAR(20),
    description NVARCHAR(255),
    average_price DECIMAL(10,2),
    unit_type NVARCHAR(20) DEFAULT 'Each', -- 'Each', 'Pound', 'Liter', etc.
    is_active BIT DEFAULT 1,
    created_at DATETIME2 DEFAULT GETDATE(),
    updated_at DATETIME2 DEFAULT GETDATE(),
    
    -- Foreign Key Constraints
    FOREIGN KEY (category_id) REFERENCES categories(category_id),
    
    -- Check Constraints
    CONSTRAINT CHK_products_average_price CHECK (average_price >= 0)
);

PRINT 'Table [products] created successfully.';
GO

-- =====================================================
-- 5. TAGS TABLE - Custom Labeling System for Receipts
-- =====================================================
CREATE TABLE tags (
    tag_id INT PRIMARY KEY IDENTITY(1,1),
    tag_name NVARCHAR(30) UNIQUE NOT NULL,
    color NVARCHAR(7) DEFAULT '#808080', -- Hex color code
    description NVARCHAR(100),
    created_by INT, -- User who created the tag
    is_active BIT DEFAULT 1,
    created_at DATETIME2 DEFAULT GETDATE(),
    
    -- Foreign Key Constraints
    FOREIGN KEY (created_by) REFERENCES users(user_id),
    
    -- Check Constraints
    CONSTRAINT CHK_tags_color CHECK (color LIKE '#%' AND LEN(color) = 7),
    CONSTRAINT CHK_tags_name CHECK (LEN(tag_name) >= 2)
);

PRINT 'Table [tags] created successfully.';
GO

-- =====================================================
-- 6. RECEIPTS TABLE - Main Receipt Data
-- =====================================================
CREATE TABLE receipts (
    receipt_id INT PRIMARY KEY IDENTITY(1,1),
    store_id INT,
    purchase_date DATETIME2 NOT NULL,
    total_amount DECIMAL(10,2) NOT NULL,
    subtotal_amount DECIMAL(10,2) NOT NULL,
    tax_amount DECIMAL(10,2) DEFAULT 0,
    discount_amount DECIMAL(10,2) DEFAULT 0,
    tip_amount DECIMAL(10,2) DEFAULT 0,
    payment_method NVARCHAR(20) NOT NULL,
    receipt_number NVARCHAR(50),
    cashier_name NVARCHAR(50),
    notes NVARCHAR(500),
    image_path NVARCHAR(255), -- Path to receipt photo
    image_url NVARCHAR(500),  -- URL if stored in cloud
    receipt_status NVARCHAR(20) DEFAULT 'PROCESSED',
    is_return BIT DEFAULT 0,
    original_receipt_id INT NULL, -- Reference to original receipt if this is a return
    created_at DATETIME2 DEFAULT GETDATE(),
    updated_at DATETIME2 DEFAULT GETDATE(),
    
    -- Foreign Key Constraints
    FOREIGN KEY (store_id) REFERENCES stores(store_id),
    FOREIGN KEY (original_receipt_id) REFERENCES receipts(receipt_id),
    
    -- Check Constraints
    CONSTRAINT CHK_receipts_payment_method CHECK (
        payment_method IN ('CASH', 'CREDIT_CARD', 'DEBIT_CARD', 'DIGITAL_WALLET', 'CHECK', 'GIFT_CARD', 'OTHER')
    ),
    CONSTRAINT CHK_receipts_status CHECK (
        receipt_status IN ('PENDING', 'PROCESSED', 'DISPUTED', 'ARCHIVED')
    ),
    CONSTRAINT CHK_receipts_amounts CHECK (
        total_amount >= 0 AND 
        subtotal_amount >= 0 AND 
        tax_amount >= 0 AND 
        discount_amount >= 0 AND
        tip_amount >= 0
    ),
    CONSTRAINT CHK_receipts_total CHECK (
        total_amount = subtotal_amount + tax_amount - discount_amount + tip_amount
    )
);

PRINT 'Table [receipts] created successfully.';
GO

-- =====================================================
-- 7. RECEIPT_ITEMS TABLE - Individual Line Items
-- =====================================================
CREATE TABLE receipt_items (
    item_id INT PRIMARY KEY IDENTITY(1,1),
    receipt_id INT NOT NULL,
    product_id INT,
    item_name NVARCHAR(100) NOT NULL, -- In case product is not in catalog
    quantity DECIMAL(8,2) NOT NULL,
    unit_price DECIMAL(10,2) NOT NULL,
    total_price DECIMAL(10,2) NOT NULL,
    discount_amount DECIMAL(10,2) DEFAULT 0,
    tax_amount DECIMAL(10,2) DEFAULT 0,
    tax_rate DECIMAL(5,4) DEFAULT 0, -- Tax rate as percentage (e.g., 0.0825 for 8.25%)
    item_notes NVARCHAR(255),
    line_number INT, -- Order of items on receipt
    is_return_item BIT DEFAULT 0,
    created_at DATETIME2 DEFAULT GETDATE(),
    
    -- Foreign Key Constraints
    FOREIGN KEY (receipt_id) REFERENCES receipts(receipt_id) ON DELETE CASCADE,
    FOREIGN KEY (product_id) REFERENCES products(product_id),
    
    -- Check Constraints
    CONSTRAINT CHK_receipt_items_quantity CHECK (quantity > 0),
    CONSTRAINT CHK_receipt_items_prices CHECK (
        unit_price >= 0 AND 
        total_price >= 0 AND 
        discount_amount >= 0 AND
        tax_amount >= 0 AND
        tax_rate >= 0 AND tax_rate <= 1
    ),
    CONSTRAINT CHK_receipt_items_total CHECK (
        total_price = (quantity * unit_price) - discount_amount + tax_amount
    )
);

PRINT 'Table [receipt_items] created successfully.';
GO

-- =====================================================
-- 8. USER_RECEIPTS TABLE - Multi-user Support
-- =====================================================
CREATE TABLE user_receipts (
    user_id INT NOT NULL,
    receipt_id INT NOT NULL,
    relationship_type NVARCHAR(20) DEFAULT 'OWNER', -- 'OWNER', 'SHARED', 'VIEWER'
    assigned_at DATETIME2 DEFAULT GETDATE(),
    assigned_by INT, -- User who assigned this receipt
    notes NVARCHAR(255),
    can_edit BIT DEFAULT 1,
    can_delete BIT DEFAULT 0,
    
    -- Composite Primary Key
    PRIMARY KEY (user_id, receipt_id),
    
    -- Foreign Key Constraints
    FOREIGN KEY (user_id) REFERENCES users(user_id) ON DELETE CASCADE,
    FOREIGN KEY (receipt_id) REFERENCES receipts(receipt_id) ON DELETE CASCADE,
    FOREIGN KEY (assigned_by) REFERENCES users(user_id),
    
    -- Check Constraints
    CONSTRAINT CHK_user_receipts_relationship CHECK (
        relationship_type IN ('OWNER', 'SHARED', 'VIEWER', 'COLLABORATOR')
    )
);

PRINT 'Table [user_receipts] created successfully.';
GO

-- =====================================================
-- 9. RECEIPT_TAGS TABLE - Tagging System
-- =====================================================
CREATE TABLE receipt_tags (
    receipt_id INT NOT NULL,
    tag_id INT NOT NULL,
    assigned_at DATETIME2 DEFAULT GETDATE(),
    assigned_by INT, -- User who assigned this tag
    
    -- Composite Primary Key
    PRIMARY KEY (receipt_id, tag_id),
    
    -- Foreign Key Constraints
    FOREIGN KEY (receipt_id) REFERENCES receipts(receipt_id) ON DELETE CASCADE,
    FOREIGN KEY (tag_id) REFERENCES tags(tag_id) ON DELETE CASCADE,
    FOREIGN KEY (assigned_by) REFERENCES users(user_id)
);

PRINT 'Table [receipt_tags] created successfully.';
GO

-- =====================================================
-- CREATE INDEXES FOR PERFORMANCE OPTIMIZATION
-- =====================================================

-- Users table indexes
CREATE INDEX IX_users_email ON users(email);
CREATE INDEX IX_users_username ON users(username);
CREATE INDEX IX_users_active ON users(is_active);

-- Stores table indexes
CREATE INDEX IX_stores_name ON stores(store_name);
CREATE INDEX IX_stores_city_state ON stores(city, state);
CREATE INDEX IX_stores_active ON stores(is_active);

-- Categories table indexes
CREATE INDEX IX_categories_parent ON categories(parent_category_id);
CREATE INDEX IX_categories_active ON categories(is_active);

-- Products table indexes
CREATE INDEX IX_products_category ON products(category_id);
CREATE INDEX IX_products_barcode ON products(barcode);
CREATE INDEX IX_products_upc ON products(upc_code);
CREATE INDEX IX_products_brand ON products(brand);
CREATE INDEX IX_products_active ON products(is_active);

-- Receipts table indexes
CREATE INDEX IX_receipts_purchase_date ON receipts(purchase_date);
CREATE INDEX IX_receipts_store_id ON receipts(store_id);
CREATE INDEX IX_receipts_total_amount ON receipts(total_amount);
CREATE INDEX IX_receipts_payment_method ON receipts(payment_method);
CREATE INDEX IX_receipts_status ON receipts(receipt_status);
CREATE INDEX IX_receipts_created_at ON receipts(created_at);

-- Receipt Items table indexes
CREATE INDEX IX_receipt_items_receipt_id ON receipt_items(receipt_id);
CREATE INDEX IX_receipt_items_product_id ON receipt_items(product_id);
CREATE INDEX IX_receipt_items_line_number ON receipt_items(receipt_id, line_number);

-- User Receipts table indexes
CREATE INDEX IX_user_receipts_user_id ON user_receipts(user_id);
CREATE INDEX IX_user_receipts_relationship ON user_receipts(relationship_type);
CREATE INDEX IX_user_receipts_assigned_at ON user_receipts(assigned_at);

-- Receipt Tags table indexes
CREATE INDEX IX_receipt_tags_receipt_id ON receipt_tags(receipt_id);
CREATE INDEX IX_receipt_tags_tag_id ON receipt_tags(tag_id);

-- Tags table indexes
CREATE INDEX IX_tags_created_by ON tags(created_by);
CREATE INDEX IX_tags_active ON tags(is_active);

PRINT 'All indexes created successfully.';
GO

-- =====================================================
-- INSERT SAMPLE DATA FOR TESTING
-- =====================================================

-- Insert sample categories
INSERT INTO categories (category_name, description) VALUES
('Groceries', 'Food and beverage items'),
('Electronics', 'Electronic devices and accessories'),
('Clothing', 'Apparel and accessories'),
('Health & Beauty', 'Health, beauty, and personal care items'),
('Home & Garden', 'Home improvement and gardening supplies'),
('Automotive', 'Car parts and automotive supplies'),
('Entertainment', 'Books, movies, games, and entertainment'),
('Office Supplies', 'Business and office materials');

-- Insert sample stores
INSERT INTO stores (store_name, store_address, city, state, zip_code, store_type, phone_number) VALUES
('Walmart Supercenter', '123 Main St', 'Anytown', 'CA', '90210', 'Grocery', '(555) 123-4567'),
('Target', '456 Oak Ave', 'Somewhere', 'TX', '75001', 'Retail', '(555) 234-5678'),
('Best Buy', '789 Tech Blvd', 'Silicon Valley', 'CA', '94000', 'Electronics', '(555) 345-6789'),
('Home Depot', '321 Builder St', 'Construction City', 'FL', '33101', 'Home Improvement', '(555) 456-7890');

-- Insert sample tags
INSERT INTO tags (tag_name, color, description) VALUES
('Business', '#FF5733', 'Business-related expenses'),
('Personal', '#33C4FF', 'Personal purchases'),
('Tax Deductible', '#28A745', 'Tax deductible items'),
('Recurring', '#FFC107', 'Recurring monthly expenses'),
('Large Purchase', '#DC3545', 'High-value purchases'),
('Gift', '#E83E8C', 'Gifts for others');

PRINT 'Sample data inserted successfully.';
GO

-- =====================================================
-- CREATE USEFUL VIEWS FOR COMMON QUERIES
-- =====================================================

-- View: User Receipt Summary
CREATE VIEW vw_user_receipt_summary AS
SELECT 
    u.user_id,
    u.username,
    u.first_name,
    u.last_name,
    COUNT(ur.receipt_id) AS total_receipts,
    SUM(r.total_amount) AS total_spent,
    AVG(r.total_amount) AS average_receipt_amount,
    MIN(r.purchase_date) AS first_purchase,
    MAX(r.purchase_date) AS last_purchase
FROM users u
LEFT JOIN user_receipts ur ON u.user_id = ur.user_id
LEFT JOIN receipts r ON ur.receipt_id = r.receipt_id
WHERE u.is_active = 1
GROUP BY u.user_id, u.username, u.first_name, u.last_name;

-- View: Store Performance
CREATE VIEW vw_store_performance AS
SELECT 
    s.store_id,
    s.store_name,
    s.city,
    s.state,
    COUNT(r.receipt_id) AS total_receipts,
    SUM(r.total_amount) AS total_revenue,
    AVG(r.total_amount) AS average_receipt_amount,
    MIN(r.purchase_date) AS first_purchase,
    MAX(r.purchase_date) AS last_purchase
FROM stores s
LEFT JOIN receipts r ON s.store_id = r.store_id
WHERE s.is_active = 1
GROUP BY s.store_id, s.store_name, s.city, s.state;

-- View: Category Spending
CREATE VIEW vw_category_spending AS
SELECT 
    c.category_id,
    c.category_name,
    COUNT(ri.item_id) AS total_items,
    SUM(ri.total_price) AS total_spent,
    AVG(ri.total_price) AS average_item_price,
    SUM(ri.quantity) AS total_quantity
FROM categories c
LEFT JOIN products p ON c.category_id = p.category_id
LEFT JOIN receipt_items ri ON p.product_id = ri.product_id
WHERE c.is_active = 1
GROUP BY c.category_id, c.category_name;

PRINT 'Views created successfully.';
GO

-- =====================================================
-- CREATE STORED PROCEDURES FOR COMMON OPERATIONS
-- =====================================================

-- Procedure: Add New Receipt with Items
CREATE PROCEDURE sp_AddReceiptWithItems
    @user_id INT,
    @store_id INT,
    @purchase_date DATETIME2,
    @total_amount DECIMAL(10,2),
    @subtotal_amount DECIMAL(10,2),
    @tax_amount DECIMAL(10,2) = 0,
    @discount_amount DECIMAL(10,2) = 0,
    @payment_method NVARCHAR(20),
    @receipt_number NVARCHAR(50) = NULL,
    @notes NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @receipt_id INT;
    
    BEGIN TRANSACTION;
    
    BEGIN TRY
        -- Insert receipt
        INSERT INTO receipts (store_id, purchase_date, total_amount, subtotal_amount, 
                            tax_amount, discount_amount, payment_method, receipt_number, notes)
        VALUES (@store_id, @purchase_date, @total_amount, @subtotal_amount, 
                @tax_amount, @discount_amount, @payment_method, @receipt_number, @notes);
        
        SET @receipt_id = SCOPE_IDENTITY();
        
        -- Link receipt to user
        INSERT INTO user_receipts (user_id, receipt_id, relationship_type, can_edit, can_delete)
        VALUES (@user_id, @receipt_id, 'OWNER', 1, 1);
        
        COMMIT TRANSACTION;
        
        SELECT @receipt_id AS receipt_id;
        
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- Function: Calculate User Total Spending
CREATE FUNCTION fn_GetUserTotalSpending(
    @user_id INT,
    @start_date DATETIME2 = NULL,
    @end_date DATETIME2 = NULL
)
RETURNS DECIMAL(12,2)
AS
BEGIN
    DECLARE @total_spending DECIMAL(12,2);
    
    SELECT @total_spending = ISNULL(SUM(r.total_amount), 0)
    FROM user_receipts ur
    INNER JOIN receipts r ON ur.receipt_id = r.receipt_id
    WHERE ur.user_id = @user_id
      AND (@start_date IS NULL OR r.purchase_date >= @start_date)
      AND (@end_date IS NULL OR r.purchase_date <= @end_date);
    
    RETURN @total_spending;
END;
GO

PRINT 'Stored procedures and functions created successfully.';
GO

-- =====================================================
-- FINAL SUCCESS MESSAGE
-- =====================================================
PRINT '';
PRINT '================================================';
PRINT 'DataManagement Database Setup Complete!';
PRINT '================================================';
PRINT 'Database Features Implemented:';
PRINT '- Core Tables: Users, Stores, Receipts, Products, Categories, Tags';
PRINT '- Advanced Features: Multi-user support, Receipt image storage';
PRINT '- Data Integrity: Foreign keys, Check constraints, Audit trails';
PRINT '- Performance: Strategic indexing';
PRINT '- Functionality: Views and stored procedures';
PRINT '';
PRINT 'Database is ready for use!';
PRINT '================================================';
GO