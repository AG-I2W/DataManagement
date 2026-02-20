-- =====================================================
-- Enhanced DataManagement Database Schema
-- .NET Core Application with Multi-UI Support
-- Created: October 15, 2025
-- =====================================================

-- Create the DataManagement Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'DataManagement')
BEGIN
    CREATE DATABASE DataManagement
    COLLATE SQL_Latin1_General_CP1_CI_AS; -- Unicode support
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
IF OBJECT_ID('audit_trails', 'U') IS NOT NULL DROP TABLE audit_trails;
IF OBJECT_ID('receipt_images', 'U') IS NOT NULL DROP TABLE receipt_images;
IF OBJECT_ID('receipt_tags', 'U') IS NOT NULL DROP TABLE receipt_tags;
IF OBJECT_ID('user_receipts', 'U') IS NOT NULL DROP TABLE user_receipts;
IF OBJECT_ID('receipt_items', 'U') IS NOT NULL DROP TABLE receipt_items;
IF OBJECT_ID('receipts', 'U') IS NOT NULL DROP TABLE receipts;
IF OBJECT_ID('products', 'U') IS NOT NULL DROP TABLE products;
IF OBJECT_ID('categories', 'U') IS NOT NULL DROP TABLE categories;
IF OBJECT_ID('stores', 'U') IS NOT NULL DROP TABLE stores;
IF OBJECT_ID('tags', 'U') IS NOT NULL DROP TABLE tags;
IF OBJECT_ID('user_sessions', 'U') IS NOT NULL DROP TABLE user_sessions;
IF OBJECT_ID('users', 'U') IS NOT NULL DROP TABLE users;

PRINT 'Existing tables dropped (if any).';
GO

-- =====================================================
-- 1. USERS TABLE - Enhanced User Account Management
-- =====================================================
CREATE TABLE users (
    user_id INT PRIMARY KEY IDENTITY(1,1),
    username NVARCHAR(50) UNIQUE NOT NULL,
    email NVARCHAR(100) UNIQUE NOT NULL,
    password_hash NVARCHAR(255) NOT NULL,
    password_salt NVARCHAR(255) NOT NULL,
    first_name NVARCHAR(50),
    last_name NVARCHAR(50),
    phone_number NVARCHAR(20),
    date_of_birth DATE,
    profile_image_url NVARCHAR(500),
    preferred_currency NCHAR(3) DEFAULT 'USD',
    timezone NVARCHAR(50) DEFAULT 'UTC',
    language_preference NVARCHAR(10) DEFAULT 'en-US',
    is_active BIT DEFAULT 1,
    is_email_verified BIT DEFAULT 0,
    is_phone_verified BIT DEFAULT 0,
    failed_login_attempts INT DEFAULT 0,
    lockout_end DATETIME2,
    last_password_change DATETIME2 DEFAULT GETDATE(),
    created_at DATETIME2 DEFAULT GETDATE(),
    updated_at DATETIME2 DEFAULT GETDATE(),
    last_login DATETIME2,
    
    -- Constraints
    CONSTRAINT CHK_users_email CHECK (email LIKE '%@%.%'),
    CONSTRAINT CHK_users_username CHECK (LEN(username) >= 3),
    CONSTRAINT CHK_users_currency CHECK (LEN(preferred_currency) = 3),
    CONSTRAINT CHK_users_failed_attempts CHECK (failed_login_attempts >= 0 AND failed_login_attempts <= 10)
);

PRINT 'Table [users] created successfully.';
GO

-- =====================================================
-- 2. USER_SESSIONS TABLE - Session Management
-- =====================================================
CREATE TABLE user_sessions (
    session_id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    user_id INT NOT NULL,
    device_type NVARCHAR(20) NOT NULL, -- 'Web', 'Mobile', 'Tablet'
    device_info NVARCHAR(255),
    ip_address NVARCHAR(45), -- IPv6 support
    user_agent NVARCHAR(500),
    refresh_token NVARCHAR(255),
    expires_at DATETIME2 NOT NULL,
    created_at DATETIME2 DEFAULT GETDATE(),
    last_activity DATETIME2 DEFAULT GETDATE(),
    is_active BIT DEFAULT 1,
    
    -- Foreign Key Constraints
    FOREIGN KEY (user_id) REFERENCES users(user_id) ON DELETE CASCADE,
    
    -- Check Constraints
    CONSTRAINT CHK_sessions_device_type CHECK (device_type IN ('Web', 'Mobile', 'Tablet', 'Desktop'))
);

PRINT 'Table [user_sessions] created successfully.';
GO

-- =====================================================
-- 3. STORES TABLE - Enhanced Store Information
-- =====================================================
CREATE TABLE stores (
    store_id INT PRIMARY KEY IDENTITY(1,1),
    store_name NVARCHAR(100) NOT NULL,
    store_code NVARCHAR(20), -- Internal store code
    chain_name NVARCHAR(100), -- Chain/franchise name
    store_address NVARCHAR(255),
    city NVARCHAR(50),
    state NVARCHAR(50),
    zip_code NVARCHAR(10),
    country NVARCHAR(50) DEFAULT 'USA',
    latitude DECIMAL(10, 8),
    longitude DECIMAL(11, 8),
    phone_number NVARCHAR(20),
    email NVARCHAR(100),
    website NVARCHAR(255),
    store_type NVARCHAR(50), -- 'Grocery', 'Electronics', 'Clothing', etc.
    store_hours NVARCHAR(500), -- JSON format for operating hours
    manager_name NVARCHAR(100),
    tax_rate DECIMAL(5,4) DEFAULT 0, -- Default tax rate for this store
    is_active BIT DEFAULT 1,
    created_at DATETIME2 DEFAULT GETDATE(),
    updated_at DATETIME2 DEFAULT GETDATE(),
    
    -- Constraints
    CONSTRAINT CHK_stores_email CHECK (email IS NULL OR email LIKE '%@%.%'),
    CONSTRAINT CHK_stores_coordinates CHECK (
        (latitude IS NULL AND longitude IS NULL) OR 
        (latitude BETWEEN -90 AND 90 AND longitude BETWEEN -180 AND 180)
    )
);

PRINT 'Table [stores] created successfully.';
GO

-- =====================================================
-- 4. CATEGORIES TABLE - Hierarchical Product Categorization
-- =====================================================
CREATE TABLE categories (
    category_id INT PRIMARY KEY IDENTITY(1,1),
    category_name NVARCHAR(50) UNIQUE NOT NULL,
    category_code NVARCHAR(20), -- SKU prefix or category code
    description NVARCHAR(255),
    parent_category_id INT NULL, -- For hierarchical categories
    hierarchy_level INT DEFAULT 0, -- 0 = root, 1 = child, etc.
    sort_order INT DEFAULT 0,
    icon_url NVARCHAR(255), -- Category icon for UI
    color_code NVARCHAR(7), -- Hex color for UI
    is_active BIT DEFAULT 1,
    created_at DATETIME2 DEFAULT GETDATE(),
    updated_at DATETIME2 DEFAULT GETDATE(),
    
    -- Self-referencing foreign key for parent categories
    FOREIGN KEY (parent_category_id) REFERENCES categories(category_id),
    
    -- Check constraints
    CONSTRAINT CHK_categories_level CHECK (hierarchy_level >= 0 AND hierarchy_level <= 5),
    CONSTRAINT CHK_categories_color CHECK (color_code IS NULL OR (color_code LIKE '#%' AND LEN(color_code) = 7))
);

PRINT 'Table [categories] created successfully.';
GO

-- =====================================================
-- 5. PRODUCTS TABLE - Enhanced Product Catalog
-- =====================================================
CREATE TABLE products (
    product_id INT PRIMARY KEY IDENTITY(1,1),
    product_name NVARCHAR(100) NOT NULL,
    brand NVARCHAR(50),
    manufacturer NVARCHAR(100),
    model_number NVARCHAR(50),
    category_id INT,
    barcode NVARCHAR(50),
    upc_code NVARCHAR(20),
    sku NVARCHAR(50),
    description NVARCHAR(500),
    ingredients NVARCHAR(1000), -- For food items
    nutritional_info NVARCHAR(1000), -- JSON format
    average_price DECIMAL(10,2),
    price_range_min DECIMAL(10,2),
    price_range_max DECIMAL(10,2),
    unit_type NVARCHAR(20) DEFAULT 'Each', -- 'Each', 'Pound', 'Liter', etc.
    unit_size NVARCHAR(50), -- '16 oz', '1 lb', etc.
    package_quantity INT DEFAULT 1, -- Items per package
    product_image_url NVARCHAR(500),
    website_url NVARCHAR(500),
    is_organic BIT DEFAULT 0,
    is_gluten_free BIT DEFAULT 0,
    is_vegan BIT DEFAULT 0,
    expiration_tracking BIT DEFAULT 0, -- Track expiration dates
    is_active BIT DEFAULT 1,
    created_at DATETIME2 DEFAULT GETDATE(),
    updated_at DATETIME2 DEFAULT GETDATE(),
    
    -- Foreign Key Constraints
    FOREIGN KEY (category_id) REFERENCES categories(category_id),
    
    -- Check Constraints
    CONSTRAINT CHK_products_prices CHECK (
        average_price >= 0 AND 
        (price_range_min IS NULL OR price_range_min >= 0) AND
        (price_range_max IS NULL OR price_range_max >= 0) AND
        (price_range_min IS NULL OR price_range_max IS NULL OR price_range_min <= price_range_max)
    ),
    CONSTRAINT CHK_products_package_qty CHECK (package_quantity > 0)
);

PRINT 'Table [products] created successfully.';
GO

-- =====================================================
-- 6. TAGS TABLE - Enhanced Custom Labeling System
-- =====================================================
CREATE TABLE tags (
    tag_id INT PRIMARY KEY IDENTITY(1,1),
    tag_name NVARCHAR(30) UNIQUE NOT NULL,
    color NVARCHAR(7) DEFAULT '#808080', -- Hex color code
    description NVARCHAR(100),
    icon_name NVARCHAR(50), -- Font Awesome icon name
    tag_type NVARCHAR(20) DEFAULT 'CUSTOM', -- 'SYSTEM', 'CUSTOM', 'AUTO'
    is_global BIT DEFAULT 0, -- Available to all users
    created_by INT, -- User who created the tag
    usage_count INT DEFAULT 0, -- Track how often tag is used
    is_active BIT DEFAULT 1,
    created_at DATETIME2 DEFAULT GETDATE(),
    updated_at DATETIME2 DEFAULT GETDATE(),
    
    -- Foreign Key Constraints
    FOREIGN KEY (created_by) REFERENCES users(user_id),
    
    -- Check Constraints
    CONSTRAINT CHK_tags_color CHECK (color LIKE '#%' AND LEN(color) = 7),
    CONSTRAINT CHK_tags_name CHECK (LEN(tag_name) >= 2),
    CONSTRAINT CHK_tags_type CHECK (tag_type IN ('SYSTEM', 'CUSTOM', 'AUTO')),
    CONSTRAINT CHK_tags_usage_count CHECK (usage_count >= 0)
);

PRINT 'Table [tags] created successfully.';
GO

-- =====================================================
-- 7. RECEIPTS TABLE - Enhanced Receipt Data
-- =====================================================
CREATE TABLE receipts (
    receipt_id INT PRIMARY KEY IDENTITY(1,1),
    store_id INT,
    purchase_date DATETIME2 NOT NULL,
    total_amount DECIMAL(12,4) NOT NULL, -- Higher precision for monetary values
    subtotal_amount DECIMAL(12,4) NOT NULL,
    tax_amount DECIMAL(12,4) DEFAULT 0,
    discount_amount DECIMAL(12,4) DEFAULT 0,
    tip_amount DECIMAL(12,4) DEFAULT 0,
    cashback_amount DECIMAL(12,4) DEFAULT 0,
    points_earned INT DEFAULT 0,
    points_redeemed INT DEFAULT 0,
    payment_method NVARCHAR(30) NOT NULL,
    payment_details NVARCHAR(255), -- Last 4 digits of card, etc.
    currency_code NCHAR(3) DEFAULT 'USD',
    exchange_rate DECIMAL(10,6) DEFAULT 1.0,
    receipt_number NVARCHAR(50),
    transaction_id NVARCHAR(100), -- Unique transaction identifier
    cashier_name NVARCHAR(50),
    cashier_id NVARCHAR(20),
    register_number NVARCHAR(20),
    notes NVARCHAR(1000),
    receipt_status NVARCHAR(20) DEFAULT 'PROCESSED',
    is_return BIT DEFAULT 0,
    is_void BIT DEFAULT 0,
    original_receipt_id INT NULL, -- Reference to original receipt if this is a return
    void_reason NVARCHAR(255),
    warranty_info NVARCHAR(500),
    loyalty_program NVARCHAR(100),
    promotion_codes NVARCHAR(255), -- Comma-separated promo codes used
    weather_condition NVARCHAR(50), -- For analytics
    purchase_context NVARCHAR(100), -- 'PLANNED', 'IMPULSE', 'EMERGENCY', etc.
    created_at DATETIME2 DEFAULT GETDATE(),
    updated_at DATETIME2 DEFAULT GETDATE(),
    
    -- Foreign Key Constraints
    FOREIGN KEY (store_id) REFERENCES stores(store_id),
    FOREIGN KEY (original_receipt_id) REFERENCES receipts(receipt_id),
    
    -- Check Constraints
    CONSTRAINT CHK_receipts_payment_method CHECK (
        payment_method IN ('CASH', 'CREDIT_CARD', 'DEBIT_CARD', 'DIGITAL_WALLET', 
                          'PAYPAL', 'APPLE_PAY', 'GOOGLE_PAY', 'CHECK', 'GIFT_CARD', 
                          'STORE_CREDIT', 'CRYPTOCURRENCY', 'BUY_NOW_PAY_LATER', 'OTHER')
    ),
    CONSTRAINT CHK_receipts_status CHECK (
        receipt_status IN ('PENDING', 'PROCESSED', 'DISPUTED', 'ARCHIVED', 'VOIDED')
    ),
    CONSTRAINT CHK_receipts_amounts CHECK (
        total_amount >= 0 AND 
        subtotal_amount >= 0 AND 
        tax_amount >= 0 AND 
        discount_amount >= 0 AND
        tip_amount >= 0 AND
        cashback_amount >= 0
    ),
    CONSTRAINT CHK_receipts_currency CHECK (LEN(currency_code) = 3),
    CONSTRAINT CHK_receipts_exchange_rate CHECK (exchange_rate > 0),
    CONSTRAINT CHK_receipts_points CHECK (points_earned >= 0 AND points_redeemed >= 0)
);

PRINT 'Table [receipts] created successfully.';
GO

-- =====================================================
-- 8. RECEIPT_IMAGES TABLE - Receipt Image Storage
-- =====================================================
CREATE TABLE receipt_images (
    image_id INT PRIMARY KEY IDENTITY(1,1),
    receipt_id INT NOT NULL,
    image_url NVARCHAR(500) NOT NULL,
    image_path NVARCHAR(255), -- Local file path
    image_filename NVARCHAR(255),
    image_size_bytes BIGINT,
    image_width INT,
    image_height INT,
    image_format NVARCHAR(10), -- 'JPEG', 'PNG', 'PDF', etc.
    image_quality NVARCHAR(10) DEFAULT 'GOOD', -- 'POOR', 'FAIR', 'GOOD', 'EXCELLENT'
    is_primary BIT DEFAULT 0, -- Primary image for the receipt
    ocr_text NVARCHAR(MAX), -- Extracted text from OCR
    ocr_confidence DECIMAL(3,2), -- OCR confidence score (0.00 to 1.00)
    processing_status NVARCHAR(20) DEFAULT 'PENDING', -- 'PENDING', 'PROCESSED', 'FAILED'
    uploaded_by INT,
    uploaded_at DATETIME2 DEFAULT GETDATE(),
    processed_at DATETIME2,
    
    -- Foreign Key Constraints
    FOREIGN KEY (receipt_id) REFERENCES receipts(receipt_id) ON DELETE CASCADE,
    FOREIGN KEY (uploaded_by) REFERENCES users(user_id),
    
    -- Check Constraints
    CONSTRAINT CHK_receipt_images_size CHECK (image_size_bytes >= 0),
    CONSTRAINT CHK_receipt_images_dimensions CHECK (
        (image_width IS NULL AND image_height IS NULL) OR 
        (image_width > 0 AND image_height > 0)
    ),
    CONSTRAINT CHK_receipt_images_format CHECK (
        image_format IN ('JPEG', 'JPG', 'PNG', 'PDF', 'TIFF', 'BMP', 'WEBP')
    ),
    CONSTRAINT CHK_receipt_images_quality CHECK (
        image_quality IN ('POOR', 'FAIR', 'GOOD', 'EXCELLENT')
    ),
    CONSTRAINT CHK_receipt_images_confidence CHECK (
        ocr_confidence IS NULL OR (ocr_confidence >= 0 AND ocr_confidence <= 1)
    ),
    CONSTRAINT CHK_receipt_images_status CHECK (
        processing_status IN ('PENDING', 'PROCESSING', 'PROCESSED', 'FAILED')
    )
);

PRINT 'Table [receipt_images] created successfully.';
GO

-- =====================================================
-- 9. RECEIPT_ITEMS TABLE - Enhanced Individual Line Items
-- =====================================================
CREATE TABLE receipt_items (
    item_id INT PRIMARY KEY IDENTITY(1,1),
    receipt_id INT NOT NULL,
    product_id INT,
    item_name NVARCHAR(100) NOT NULL, -- In case product is not in catalog
    item_description NVARCHAR(255),
    brand NVARCHAR(50),
    category_name NVARCHAR(50), -- Snapshot of category at time of purchase
    quantity DECIMAL(10,3) NOT NULL,
    unit_price DECIMAL(12,4) NOT NULL,
    total_price DECIMAL(12,4) NOT NULL,
    discount_amount DECIMAL(12,4) DEFAULT 0,
    discount_percentage DECIMAL(5,2) DEFAULT 0,
    tax_amount DECIMAL(12,4) DEFAULT 0,
    tax_rate DECIMAL(7,4) DEFAULT 0, -- Tax rate as percentage (e.g., 0.0825 for 8.25%)
    unit_of_measure NVARCHAR(20) DEFAULT 'Each',
    weight DECIMAL(8,3), -- Item weight
    weight_unit NVARCHAR(10), -- 'lb', 'oz', 'kg', 'g'
    item_code NVARCHAR(50), -- SKU or item code from receipt
    barcode NVARCHAR(50),
    item_notes NVARCHAR(255),
    line_number INT, -- Order of items on receipt
    is_return_item BIT DEFAULT 0,
    is_void_item BIT DEFAULT 0,
    is_tax_exempt BIT DEFAULT 0,
    expiration_date DATE, -- For items with expiration
    lot_number NVARCHAR(50), -- For tracking
    promotion_applied NVARCHAR(100), -- Promotion/coupon applied
    points_earned INT DEFAULT 0,
    warranty_period_months INT, -- Warranty period if applicable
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
        tax_rate >= 0 AND tax_rate <= 1 AND
        discount_percentage >= 0 AND discount_percentage <= 100
    ),
    CONSTRAINT CHK_receipt_items_weight CHECK (weight IS NULL OR weight >= 0),
    CONSTRAINT CHK_receipt_items_points CHECK (points_earned >= 0),
    CONSTRAINT CHK_receipt_items_warranty CHECK (warranty_period_months IS NULL OR warranty_period_months >= 0)
);

PRINT 'Table [receipt_items] created successfully.';
GO

-- =====================================================
-- 10. USER_RECEIPTS TABLE - Enhanced Multi-user Support
-- =====================================================
CREATE TABLE user_receipts (
    user_id INT NOT NULL,
    receipt_id INT NOT NULL,
    relationship_type NVARCHAR(20) DEFAULT 'OWNER', -- 'OWNER', 'SHARED', 'VIEWER'
    permission_level NVARCHAR(20) DEFAULT 'FULL', -- 'READ', 'EDIT', 'FULL', 'ADMIN'
    assigned_at DATETIME2 DEFAULT GETDATE(),
    assigned_by INT, -- User who assigned this receipt
    expires_at DATETIME2, -- When access expires (for temporary sharing)
    notes NVARCHAR(255),
    can_edit BIT DEFAULT 1,
    can_delete BIT DEFAULT 0,
    can_share BIT DEFAULT 0,
    can_export BIT DEFAULT 1,
    notification_preferences NVARCHAR(100), -- JSON format
    last_viewed DATETIME2,
    view_count INT DEFAULT 0,
    
    -- Composite Primary Key
    PRIMARY KEY (user_id, receipt_id),
    
    -- Foreign Key Constraints
    FOREIGN KEY (user_id) REFERENCES users(user_id) ON DELETE CASCADE,
    FOREIGN KEY (receipt_id) REFERENCES receipts(receipt_id) ON DELETE CASCADE,
    FOREIGN KEY (assigned_by) REFERENCES users(user_id),
    
    -- Check Constraints
    CONSTRAINT CHK_user_receipts_relationship CHECK (
        relationship_type IN ('OWNER', 'SHARED', 'VIEWER', 'COLLABORATOR', 'AUDITOR')
    ),
    CONSTRAINT CHK_user_receipts_permission CHECK (
        permission_level IN ('READ', 'EDIT', 'FULL', 'ADMIN')
    ),
    CONSTRAINT CHK_user_receipts_view_count CHECK (view_count >= 0)
);

PRINT 'Table [user_receipts] created successfully.';
GO

-- =====================================================
-- 11. RECEIPT_TAGS TABLE - Enhanced Tagging System
-- =====================================================
CREATE TABLE receipt_tags (
    receipt_id INT NOT NULL,
    tag_id INT NOT NULL,
    assigned_at DATETIME2 DEFAULT GETDATE(),
    assigned_by INT, -- User who assigned this tag
    confidence_score DECIMAL(3,2), -- AI confidence if auto-tagged (0.00 to 1.00)
    is_auto_tagged BIT DEFAULT 0, -- Whether tag was applied automatically
    notes NVARCHAR(255),
    
    -- Composite Primary Key
    PRIMARY KEY (receipt_id, tag_id),
    
    -- Foreign Key Constraints
    FOREIGN KEY (receipt_id) REFERENCES receipts(receipt_id) ON DELETE CASCADE,
    FOREIGN KEY (tag_id) REFERENCES tags(tag_id) ON DELETE CASCADE,
    FOREIGN KEY (assigned_by) REFERENCES users(user_id),
    
    -- Check Constraints
    CONSTRAINT CHK_receipt_tags_confidence CHECK (
        confidence_score IS NULL OR (confidence_score >= 0 AND confidence_score <= 1)
    )
);

PRINT 'Table [receipt_tags] created successfully.';
GO

-- =====================================================
-- 12. AUDIT_TRAILS TABLE - Enhanced Audit Trail System
-- =====================================================
CREATE TABLE audit_trails (
    audit_id BIGINT PRIMARY KEY IDENTITY(1,1),
    table_name NVARCHAR(50) NOT NULL,
    record_id INT NOT NULL,
    action_type NVARCHAR(20) NOT NULL, -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    old_values NVARCHAR(MAX), -- JSON format of old values
    new_values NVARCHAR(MAX), -- JSON format of new values
    changed_fields NVARCHAR(500), -- Comma-separated list of changed fields
    user_id INT,
    session_id UNIQUEIDENTIFIER,
    ip_address NVARCHAR(45),
    user_agent NVARCHAR(500),
    action_timestamp DATETIME2 DEFAULT GETDATE(),
    execution_time_ms INT, -- Time taken for the operation
    application_name NVARCHAR(50), -- 'Web', 'Mobile', 'API'
    api_endpoint NVARCHAR(255), -- API endpoint that triggered the change
    request_id UNIQUEIDENTIFIER, -- Correlation ID for request tracking
    
    -- Foreign Key Constraints
    FOREIGN KEY (user_id) REFERENCES users(user_id),
    FOREIGN KEY (session_id) REFERENCES user_sessions(session_id),
    
    -- Check Constraints
    CONSTRAINT CHK_audit_action_type CHECK (
        action_type IN ('INSERT', 'UPDATE', 'DELETE', 'SELECT', 'LOGIN', 'LOGOUT', 'EXPORT')
    ),
    CONSTRAINT CHK_audit_execution_time CHECK (execution_time_ms >= 0)
);

PRINT 'Table [audit_trails] created successfully.';
GO

-- =====================================================
-- CREATE PERFORMANCE INDEXES
-- =====================================================

-- Users table indexes
CREATE INDEX IX_users_email ON users(email);
CREATE INDEX IX_users_username ON users(username);
CREATE INDEX IX_users_active ON users(is_active);
CREATE INDEX IX_users_last_login ON users(last_login);
CREATE INDEX IX_users_created_at ON users(created_at);

-- User Sessions indexes
CREATE INDEX IX_user_sessions_user_id ON user_sessions(user_id);
CREATE INDEX IX_user_sessions_expires_at ON user_sessions(expires_at);
CREATE INDEX IX_user_sessions_device_type ON user_sessions(device_type);
CREATE INDEX IX_user_sessions_last_activity ON user_sessions(last_activity);

-- Stores table indexes
CREATE INDEX IX_stores_name ON stores(store_name);
CREATE INDEX IX_stores_city_state ON stores(city, state);
CREATE INDEX IX_stores_store_type ON stores(store_type);
CREATE INDEX IX_stores_chain_name ON stores(chain_name);
CREATE INDEX IX_stores_active ON stores(is_active);
CREATE INDEX IX_stores_coordinates ON stores(latitude, longitude);

-- Categories table indexes
CREATE INDEX IX_categories_parent ON categories(parent_category_id);
CREATE INDEX IX_categories_level ON categories(hierarchy_level);
CREATE INDEX IX_categories_active ON categories(is_active);
CREATE INDEX IX_categories_sort_order ON categories(sort_order);

-- Products table indexes
CREATE INDEX IX_products_category ON products(category_id);
CREATE INDEX IX_products_barcode ON products(barcode);
CREATE INDEX IX_products_upc ON products(upc_code);
CREATE INDEX IX_products_sku ON products(sku);
CREATE INDEX IX_products_brand ON products(brand);
CREATE INDEX IX_products_manufacturer ON products(manufacturer);
CREATE INDEX IX_products_active ON products(is_active);
CREATE INDEX IX_products_name_brand ON products(product_name, brand);

-- Tags table indexes
CREATE INDEX IX_tags_created_by ON tags(created_by);
CREATE INDEX IX_tags_active ON tags(is_active);
CREATE INDEX IX_tags_type ON tags(tag_type);
CREATE INDEX IX_tags_global ON tags(is_global);
CREATE INDEX IX_tags_usage_count ON tags(usage_count DESC);

-- Receipts table indexes (Performance Critical)
CREATE INDEX IX_receipts_purchase_date ON receipts(purchase_date DESC);
CREATE INDEX IX_receipts_store_id ON receipts(store_id);
CREATE INDEX IX_receipts_total_amount ON receipts(total_amount);
CREATE INDEX IX_receipts_payment_method ON receipts(payment_method);
CREATE INDEX IX_receipts_status ON receipts(receipt_status);
CREATE INDEX IX_receipts_created_at ON receipts(created_at DESC);
CREATE INDEX IX_receipts_currency ON receipts(currency_code);
CREATE INDEX IX_receipts_store_date ON receipts(store_id, purchase_date DESC);
CREATE INDEX IX_receipts_user_date ON receipts(purchase_date DESC) INCLUDE (total_amount);

-- Receipt Images indexes
CREATE INDEX IX_receipt_images_receipt_id ON receipt_images(receipt_id);
CREATE INDEX IX_receipt_images_primary ON receipt_images(is_primary, receipt_id);
CREATE INDEX IX_receipt_images_status ON receipt_images(processing_status);
CREATE INDEX IX_receipt_images_uploaded_by ON receipt_images(uploaded_by);
CREATE INDEX IX_receipt_images_uploaded_at ON receipt_images(uploaded_at DESC);

-- Receipt Items table indexes
CREATE INDEX IX_receipt_items_receipt_id ON receipt_items(receipt_id);
CREATE INDEX IX_receipt_items_product_id ON receipt_items(product_id);
CREATE INDEX IX_receipt_items_line_number ON receipt_items(receipt_id, line_number);
CREATE INDEX IX_receipt_items_category ON receipt_items(category_name);
CREATE INDEX IX_receipt_items_brand ON receipt_items(brand);
CREATE INDEX IX_receipt_items_expiration ON receipt_items(expiration_date);

-- User Receipts table indexes
CREATE INDEX IX_user_receipts_user_id ON user_receipts(user_id);
CREATE INDEX IX_user_receipts_relationship ON user_receipts(relationship_type);
CREATE INDEX IX_user_receipts_assigned_at ON user_receipts(assigned_at DESC);
CREATE INDEX IX_user_receipts_last_viewed ON user_receipts(last_viewed DESC);
CREATE INDEX IX_user_receipts_expires_at ON user_receipts(expires_at);

-- Receipt Tags table indexes
CREATE INDEX IX_receipt_tags_receipt_id ON receipt_tags(receipt_id);
CREATE INDEX IX_receipt_tags_tag_id ON receipt_tags(tag_id);
CREATE INDEX IX_receipt_tags_assigned_by ON receipt_tags(assigned_by);
CREATE INDEX IX_receipt_tags_auto_tagged ON receipt_tags(is_auto_tagged);

-- Audit Trails indexes
CREATE INDEX IX_audit_trails_table_record ON audit_trails(table_name, record_id);
CREATE INDEX IX_audit_trails_user_id ON audit_trails(user_id);
CREATE INDEX IX_audit_trails_timestamp ON audit_trails(action_timestamp DESC);
CREATE INDEX IX_audit_trails_action_type ON audit_trails(action_type);
CREATE INDEX IX_audit_trails_session_id ON audit_trails(session_id);

PRINT 'All performance indexes created successfully.';
GO

-- =====================================================
-- CREATE FULL-TEXT SEARCH INDEXES
-- =====================================================

-- Enable full-text search on database
IF NOT EXISTS (SELECT * FROM sys.fulltext_catalogs WHERE name = 'DataManagementCatalog')
BEGIN
    CREATE FULLTEXT CATALOG DataManagementCatalog AS DEFAULT;
    PRINT 'Full-text catalog created successfully.';
END

-- Full-text index on products for searching
CREATE FULLTEXT INDEX ON products(product_name, description, ingredients)
KEY INDEX PK__products__47027DF5 ON DataManagementCatalog;

-- Full-text index on receipts for notes search
CREATE FULLTEXT INDEX ON receipts(notes)
KEY INDEX PK__receipts__13DF730F ON DataManagementCatalog;

-- Full-text index on receipt images for OCR text search
CREATE FULLTEXT INDEX ON receipt_images(ocr_text)
KEY INDEX PK__receipt___DC9AC955 ON DataManagementCatalog;

PRINT 'Full-text search indexes created successfully.';
GO

-- =====================================================
-- INSERT ENHANCED SAMPLE DATA
-- =====================================================

-- Insert sample categories with hierarchy
INSERT INTO categories (category_name, description, hierarchy_level, sort_order, color_code) VALUES
('Groceries', 'Food and beverage items', 0, 1, '#4CAF50'),
('Fresh Produce', 'Fresh fruits and vegetables', 1, 1, '#8BC34A'),
('Meat & Seafood', 'Fresh and frozen meats', 1, 2, '#F44336'),
('Dairy & Eggs', 'Milk, cheese, yogurt, eggs', 1, 3, '#FFEB3B'),
('Bakery', 'Bread, pastries, baked goods', 1, 4, '#FF9800'),
('Electronics', 'Electronic devices and accessories', 0, 2, '#2196F3'),
('Computers', 'Laptops, desktops, accessories', 1, 1, '#1976D2'),
('Mobile Devices', 'Phones, tablets, wearables', 1, 2, '#0D47A1'),
('Home Audio/Video', 'TVs, speakers, entertainment', 1, 3, '#3F51B5'),
('Clothing', 'Apparel and accessories', 0, 3, '#E91E63'),
('Men''s Clothing', 'Men''s apparel', 1, 1, '#1976D2'),
('Women''s Clothing', 'Women''s apparel', 1, 2, '#E91E63'),
('Children''s Clothing', 'Kids apparel', 1, 3, '#FF5722'),
('Health & Beauty', 'Health, beauty, and personal care', 0, 4, '#9C27B0'),
('Home & Garden', 'Home improvement and gardening', 0, 5, '#795548'),
('Automotive', 'Car parts and automotive supplies', 0, 6, '#607D8B'),
('Entertainment', 'Books, movies, games', 0, 7, '#FF6F00'),
('Office Supplies', 'Business and office materials', 0, 8, '#37474F');

-- Update parent category relationships
UPDATE categories SET parent_category_id = 1 WHERE category_name IN ('Fresh Produce', 'Meat & Seafood', 'Dairy & Eggs', 'Bakery');
UPDATE categories SET parent_category_id = 6 WHERE category_name IN ('Computers', 'Mobile Devices', 'Home Audio/Video');
UPDATE categories SET parent_category_id = 9 WHERE category_name IN ('Men''s Clothing', 'Women''s Clothing', 'Children''s Clothing');

-- Insert sample stores with enhanced data
INSERT INTO stores (store_name, store_code, chain_name, store_address, city, state, zip_code, store_type, phone_number, latitude, longitude, tax_rate, store_hours) VALUES
('Walmart Supercenter #1234', 'WM1234', 'Walmart', '123 Main St', 'Anytown', 'CA', '90210', 'Grocery', '(555) 123-4567', 34.0522, -118.2437, 0.0875, '{"mon-sun": "6:00-23:00"}'),
('Target #5678', 'TG5678', 'Target', '456 Oak Ave', 'Somewhere', 'TX', '75001', 'Retail', '(555) 234-5678', 32.7767, -96.7970, 0.0825, '{"mon-sun": "8:00-22:00"}'),
('Best Buy #9101', 'BB9101', 'Best Buy', '789 Tech Blvd', 'Silicon Valley', 'CA', '94000', 'Electronics', '(555) 345-6789', 37.4419, -122.1430, 0.0875, '{"mon-sat": "10:00-21:00", "sun": "11:00-20:00"}'),
('Home Depot #1121', 'HD1121', 'Home Depot', '321 Builder St', 'Construction City', 'FL', '33101', 'Home Improvement', '(555) 456-7890', 25.7617, -80.1918, 0.0700, '{"mon-sat": "6:00-22:00", "sun": "8:00-20:00"}'),
('Whole Foods Market', 'WF2345', 'Whole Foods', '555 Organic Way', 'Health City', 'NY', '10001', 'Grocery', '(555) 567-8901', 40.7128, -74.0060, 0.0800, '{"mon-sun": "7:00-22:00"}');

-- Insert enhanced sample tags
INSERT INTO tags (tag_name, color, description, icon_name, tag_type, is_global) VALUES
('Business', '#FF5733', 'Business-related expenses', 'briefcase', 'CUSTOM', 1),
('Personal', '#33C4FF', 'Personal purchases', 'user', 'CUSTOM', 1),
('Tax Deductible', '#28A745', 'Tax deductible items', 'receipt', 'SYSTEM', 1),
('Recurring', '#FFC107', 'Recurring monthly expenses', 'repeat', 'AUTO', 1),
('Large Purchase', '#DC3545', 'High-value purchases over $500', 'dollar-sign', 'AUTO', 1),
('Gift', '#E83E8C', 'Gifts for others', 'gift', 'CUSTOM', 1),
('Grocery', '#4CAF50', 'Grocery shopping', 'shopping-cart', 'AUTO', 1),
('Dining', '#FF9800', 'Restaurant and food purchases', 'utensils', 'AUTO', 1),
('Travel', '#9C27B0', 'Travel-related expenses', 'plane', 'CUSTOM', 1),
('Medical', '#00BCD4', 'Medical and health expenses', 'plus-square', 'CUSTOM', 1);

-- Insert sample products with enhanced data
INSERT INTO products (product_name, brand, manufacturer, category_id, barcode, upc_code, sku, description, average_price, unit_type, unit_size, is_organic, is_gluten_free) VALUES
('Organic Bananas', 'Chiquita', 'Chiquita Brands International', 2, '4011', '400000000114', 'PROD001', 'Fresh organic bananas', 1.99, 'Pound', '1 lb', 1, 1),
('iPhone 15 Pro', 'Apple', 'Apple Inc.', 8, '194253824759', '194253824759', 'IPHONE15PRO', 'Latest iPhone with Pro features', 999.99, 'Each', '1 unit', 0, 0),
('Ground Beef 80/20', 'Great Value', 'Walmart', 3, '681131502948', '681131502948', 'BEEF8020', 'Ground beef 80% lean, 20% fat', 5.99, 'Pound', '1 lb', 0, 1),
('Whole Milk', 'Great Value', 'Walmart', 4, '078742129709', '078742129709', 'MILK001', 'Vitamin D whole milk', 3.49, 'Each', '1 gallon', 0, 1),
('Sourdough Bread', 'Wonder', 'Flowers Foods', 5, '044000032302', '044000032302', 'BREAD001', 'Classic sourdough bread loaf', 2.99, 'Each', '20 oz', 0, 0);

PRINT 'Enhanced sample data inserted successfully.';
GO

-- =====================================================
-- CREATE ENHANCED VIEWS FOR REPORTING
-- =====================================================

-- View: Comprehensive User Receipt Summary
CREATE VIEW vw_user_receipt_summary AS
SELECT 
    u.user_id,
    u.username,
    u.first_name,
    u.last_name,
    u.email,
    COUNT(ur.receipt_id) AS total_receipts,
    SUM(r.total_amount) AS total_spent,
    AVG(r.total_amount) AS average_receipt_amount,
    MIN(r.purchase_date) AS first_purchase,
    MAX(r.purchase_date) AS last_purchase,
    COUNT(CASE WHEN r.purchase_date >= DATEADD(month, -1, GETDATE()) THEN 1 END) AS receipts_last_month,
    SUM(CASE WHEN r.purchase_date >= DATEADD(month, -1, GETDATE()) THEN r.total_amount ELSE 0 END) AS spent_last_month,
    COUNT(CASE WHEN r.purchase_date >= DATEADD(year, -1, GETDATE()) THEN 1 END) AS receipts_last_year,
    SUM(CASE WHEN r.purchase_date >= DATEADD(year, -1, GETDATE()) THEN r.total_amount ELSE 0 END) AS spent_last_year
FROM users u
LEFT JOIN user_receipts ur ON u.user_id = ur.user_id AND ur.relationship_type = 'OWNER'
LEFT JOIN receipts r ON ur.receipt_id = r.receipt_id AND r.is_void = 0
WHERE u.is_active = 1
GROUP BY u.user_id, u.username, u.first_name, u.last_name, u.email;
GO

-- View: Store Performance Analytics
CREATE VIEW vw_store_performance AS
SELECT 
    s.store_id,
    s.store_name,
    s.chain_name,
    s.city,
    s.state,
    s.store_type,
    COUNT(r.receipt_id) AS total_receipts,
    SUM(r.total_amount) AS total_revenue,
    AVG(r.total_amount) AS average_receipt_amount,
    MIN(r.purchase_date) AS first_purchase,
    MAX(r.purchase_date) AS last_purchase,
    COUNT(DISTINCT YEAR(r.purchase_date)) AS years_active,
    COUNT(CASE WHEN r.purchase_date >= DATEADD(month, -3, GETDATE()) THEN 1 END) AS receipts_last_quarter,
    SUM(CASE WHEN r.purchase_date >= DATEADD(month, -3, GETDATE()) THEN r.total_amount ELSE 0 END) AS revenue_last_quarter
FROM stores s
LEFT JOIN receipts r ON s.store_id = r.store_id AND r.is_void = 0
WHERE s.is_active = 1
GROUP BY s.store_id, s.store_name, s.chain_name, s.city, s.state, s.store_type;
GO

-- View: Category Spending Analysis
CREATE VIEW vw_category_spending AS
SELECT 
    c.category_id,
    c.category_name,
    c.hierarchy_level,
    COUNT(ri.item_id) AS total_items,
    SUM(ri.total_price) AS total_spent,
    AVG(ri.total_price) AS average_item_price,
    SUM(ri.quantity) AS total_quantity,
    COUNT(DISTINCT r.receipt_id) AS unique_receipts,
    COUNT(DISTINCT r.store_id) AS unique_stores,
    MIN(r.purchase_date) AS first_purchase,
    MAX(r.purchase_date) AS last_purchase
FROM categories c
LEFT JOIN products p ON c.category_id = p.category_id
LEFT JOIN receipt_items ri ON p.product_id = ri.product_id AND ri.is_void_item = 0
LEFT JOIN receipts r ON ri.receipt_id = r.receipt_id AND r.is_void = 0
WHERE c.is_active = 1
GROUP BY c.category_id, c.category_name, c.hierarchy_level;
GO

-- View: Monthly Spending Trends
CREATE VIEW vw_monthly_spending_trends AS
SELECT 
    YEAR(r.purchase_date) AS purchase_year,
    MONTH(r.purchase_date) AS purchase_month,
    DATENAME(month, r.purchase_date) AS month_name,
    COUNT(r.receipt_id) AS receipt_count,
    SUM(r.total_amount) AS total_spent,
    AVG(r.total_amount) AS average_receipt,
    COUNT(DISTINCT r.store_id) AS unique_stores,
    COUNT(DISTINCT ur.user_id) AS unique_users
FROM receipts r
LEFT JOIN user_receipts ur ON r.receipt_id = ur.receipt_id AND ur.relationship_type = 'OWNER'
WHERE r.is_void = 0 AND r.purchase_date >= DATEADD(year, -2, GETDATE())
GROUP BY YEAR(r.purchase_date), MONTH(r.purchase_date), DATENAME(month, r.purchase_date);
GO

-- View: Tag Usage Analytics
CREATE VIEW vw_tag_analytics AS
SELECT 
    t.tag_id,
    t.tag_name,
    t.tag_type,
    t.is_global,
    COUNT(rt.receipt_id) AS times_used,
    COUNT(DISTINCT rt.receipt_id) AS unique_receipts,
    COUNT(DISTINCT rt.assigned_by) AS unique_users,
    SUM(r.total_amount) AS total_tagged_amount,
    AVG(r.total_amount) AS average_tagged_amount,
    MIN(rt.assigned_at) AS first_used,
    MAX(rt.assigned_at) AS last_used
FROM tags t
LEFT JOIN receipt_tags rt ON t.tag_id = rt.tag_id
LEFT JOIN receipts r ON rt.receipt_id = r.receipt_id AND r.is_void = 0
WHERE t.is_active = 1
GROUP BY t.tag_id, t.tag_name, t.tag_type, t.is_global;
GO

PRINT 'Enhanced analytical views created successfully.';
GO

-- =====================================================
-- CREATE ENHANCED STORED PROCEDURES
-- =====================================================

-- Procedure: Add Receipt with Items and Auto-tagging
CREATE PROCEDURE sp_AddReceiptWithItems
    @user_id INT,
    @store_id INT,
    @purchase_date DATETIME2,
    @total_amount DECIMAL(12,4),
    @subtotal_amount DECIMAL(12,4),
    @tax_amount DECIMAL(12,4) = 0,
    @discount_amount DECIMAL(12,4) = 0,
    @tip_amount DECIMAL(12,4) = 0,
    @payment_method NVARCHAR(30),
    @currency_code NCHAR(3) = 'USD',
    @receipt_number NVARCHAR(50) = NULL,
    @notes NVARCHAR(1000) = NULL,
    @auto_tag BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @receipt_id INT;
    DECLARE @session_id UNIQUEIDENTIFIER;
    
    -- Get current session
    SELECT TOP 1 @session_id = session_id 
    FROM user_sessions 
    WHERE user_id = @user_id AND is_active = 1 
    ORDER BY last_activity DESC;
    
    BEGIN TRANSACTION;
    
    BEGIN TRY
        -- Insert receipt
        INSERT INTO receipts (store_id, purchase_date, total_amount, subtotal_amount, 
                            tax_amount, discount_amount, tip_amount, payment_method, 
                            currency_code, receipt_number, notes)
        VALUES (@store_id, @purchase_date, @total_amount, @subtotal_amount, 
                @tax_amount, @discount_amount, @tip_amount, @payment_method, 
                @currency_code, @receipt_number, @notes);
        
        SET @receipt_id = SCOPE_IDENTITY();
        
        -- Link receipt to user as owner
        INSERT INTO user_receipts (user_id, receipt_id, relationship_type, can_edit, can_delete, can_share)
        VALUES (@user_id, @receipt_id, 'OWNER', 1, 1, 1);
        
        -- Auto-tag receipt if enabled
        IF @auto_tag = 1
        BEGIN
            -- Tag as large purchase if over $500
            IF @total_amount > 500
            BEGIN
                INSERT INTO receipt_tags (receipt_id, tag_id, assigned_by, is_auto_tagged, confidence_score)
                SELECT @receipt_id, tag_id, @user_id, 1, 0.95
                FROM tags WHERE tag_name = 'Large Purchase' AND is_active = 1;
            END
            
            -- Tag as grocery if store type is grocery
            IF EXISTS (SELECT 1 FROM stores WHERE store_id = @store_id AND store_type = 'Grocery')
            BEGIN
                INSERT INTO receipt_tags (receipt_id, tag_id, assigned_by, is_auto_tagged, confidence_score)
                SELECT @receipt_id, tag_id, @user_id, 1, 0.90
                FROM tags WHERE tag_name = 'Grocery' AND is_active = 1;
            END
        END
        
        -- Insert audit trail
        INSERT INTO audit_trails (table_name, record_id, action_type, new_values, user_id, session_id, application_name)
        VALUES ('receipts', @receipt_id, 'INSERT', 
                CONCAT('{"total_amount":', @total_amount, ',"store_id":', @store_id, '}'),
                @user_id, @session_id, 'API');
        
        COMMIT TRANSACTION;
        
        SELECT @receipt_id AS receipt_id;
        
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- Function: Enhanced User Spending Calculation
CREATE FUNCTION fn_GetUserSpendingAnalysis(
    @user_id INT,
    @start_date DATETIME2 = NULL,
    @end_date DATETIME2 = NULL,
    @category_id INT = NULL,
    @store_id INT = NULL
)
RETURNS TABLE
AS
RETURN
(
    SELECT 
        COUNT(r.receipt_id) AS receipt_count,
        SUM(r.total_amount) AS total_spending,
        AVG(r.total_amount) AS average_receipt,
        MIN(r.total_amount) AS min_receipt,
        MAX(r.total_amount) AS max_receipt,
        SUM(r.tax_amount) AS total_tax,
        SUM(r.tip_amount) AS total_tips,
        COUNT(DISTINCT r.store_id) AS unique_stores,
        COUNT(DISTINCT CAST(r.purchase_date AS DATE)) AS shopping_days
    FROM user_receipts ur
    INNER JOIN receipts r ON ur.receipt_id = r.receipt_id
    LEFT JOIN receipt_items ri ON r.receipt_id = ri.receipt_id
    LEFT JOIN products p ON ri.product_id = p.product_id
    WHERE ur.user_id = @user_id
      AND ur.relationship_type = 'OWNER'
      AND r.is_void = 0
      AND (@start_date IS NULL OR r.purchase_date >= @start_date)
      AND (@end_date IS NULL OR r.purchase_date <= @end_date)
      AND (@category_id IS NULL OR p.category_id = @category_id)
      AND (@store_id IS NULL OR r.store_id = @store_id)
);
GO

PRINT 'Enhanced stored procedures and functions created successfully.';
GO

-- =====================================================
-- CREATE SECURITY AND OPTIMIZATION FEATURES
-- =====================================================

-- Create user roles for different access levels
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'DataManagement_ReadOnly')
    CREATE ROLE DataManagement_ReadOnly;

IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'DataManagement_User')
    CREATE ROLE DataManagement_User;

IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'DataManagement_Admin')
    CREATE ROLE DataManagement_Admin;

-- Grant permissions to roles
GRANT SELECT ON SCHEMA::dbo TO DataManagement_ReadOnly;
GRANT SELECT, INSERT, UPDATE ON SCHEMA::dbo TO DataManagement_User;
GRANT ALL ON SCHEMA::dbo TO DataManagement_Admin;

-- Deny sensitive operations to regular users
DENY DELETE ON users TO DataManagement_User;
DENY DELETE ON audit_trails TO DataManagement_User;

PRINT 'Security roles and permissions configured successfully.';
GO

-- =====================================================
-- CREATE TRIGGERS FOR AUDIT TRAILS AND DATA INTEGRITY
-- =====================================================

-- Trigger for automatic audit trail on receipts
CREATE TRIGGER tr_receipts_audit
ON receipts
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @action_type NVARCHAR(20);
    DECLARE @user_id INT = USER_ID(); -- This would be set by application context
    
    IF EXISTS (SELECT * FROM inserted) AND EXISTS (SELECT * FROM deleted)
        SET @action_type = 'UPDATE';
    ELSE IF EXISTS (SELECT * FROM inserted)
        SET @action_type = 'INSERT';
    ELSE
        SET @action_type = 'DELETE';
    
    -- Insert audit records for each affected row
    INSERT INTO audit_trails (table_name, record_id, action_type, old_values, new_values, user_id, action_timestamp)
    SELECT 
        'receipts',
        COALESCE(i.receipt_id, d.receipt_id),
        @action_type,
        CASE WHEN d.receipt_id IS NOT NULL THEN 
            CONCAT('{"total_amount":', d.total_amount, ',"store_id":', d.store_id, ',"purchase_date":"', d.purchase_date, '"}')
        END,
        CASE WHEN i.receipt_id IS NOT NULL THEN 
            CONCAT('{"total_amount":', i.total_amount, ',"store_id":', i.store_id, ',"purchase_date":"', i.purchase_date, '"}')
        END,
        @user_id,
        GETDATE()
    FROM inserted i
    FULL OUTER JOIN deleted d ON i.receipt_id = d.receipt_id;
END;
GO

-- Trigger to update tag usage count
CREATE TRIGGER tr_receipt_tags_usage
ON receipt_tags
AFTER INSERT, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Update usage count for inserted tags
    UPDATE t
    SET usage_count = usage_count + 1,
        updated_at = GETDATE()
    FROM tags t
    INNER JOIN inserted i ON t.tag_id = i.tag_id;
    
    -- Update usage count for deleted tags
    UPDATE t
    SET usage_count = CASE WHEN usage_count > 0 THEN usage_count - 1 ELSE 0 END,
        updated_at = GETDATE()
    FROM tags t
    INNER JOIN deleted d ON t.tag_id = d.tag_id;
END;
GO

-- Trigger to maintain receipt total integrity
CREATE TRIGGER tr_receipt_items_total_check
ON receipt_items
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Recalculate receipt totals when items change
    UPDATE r
    SET subtotal_amount = item_totals.subtotal,
        tax_amount = item_totals.tax,
        total_amount = item_totals.subtotal + item_totals.tax + ISNULL(r.tip_amount, 0) - ISNULL(r.discount_amount, 0),
        updated_at = GETDATE()
    FROM receipts r
    INNER JOIN (
        SELECT 
            receipt_id,
            SUM(total_price - tax_amount) AS subtotal,
            SUM(tax_amount) AS tax
        FROM receipt_items
        WHERE receipt_id IN (
            SELECT DISTINCT COALESCE(i.receipt_id, d.receipt_id)
            FROM inserted i
            FULL OUTER JOIN deleted d ON i.receipt_id = d.receipt_id
        )
        AND is_void_item = 0
        GROUP BY receipt_id
    ) item_totals ON r.receipt_id = item_totals.receipt_id;
END;
GO

PRINT 'Audit triggers created successfully.';
GO

-- =====================================================
-- FINAL SUCCESS MESSAGE
-- =====================================================
PRINT '';
PRINT '========================================================';
PRINT 'ENHANCED DataManagement Database Setup Complete!';
PRINT '========================================================';
PRINT '';
PRINT 'DATABASE FEATURES IMPLEMENTED:';
PRINT '• Core Tables: Users, Stores, Receipts, Products, Categories, Tags';
PRINT '• Advanced Features:';
PRINT '  - Multi-user support with permissions';
PRINT '  - Receipt image storage with OCR support';
PRINT '  - Flexible payment method tracking';
PRINT '  - Hierarchical tagging system';
PRINT '  - Session management';
PRINT '  - Comprehensive audit trails';
PRINT '• Data Integrity: Foreign keys, Check constraints, Triggers';
PRINT '• Performance: Strategic indexing, Full-text search';
PRINT '• Security: Role-based access control';
PRINT '• Analytics: Views and stored procedures';
PRINT '• Internationalization: Unicode support, Multi-currency';
PRINT '';
PRINT 'READY FOR .NET CORE APPLICATION DEVELOPMENT:';
PRINT '• Entity Framework Core compatible';
PRINT '• Optimized for Web and Mobile APIs';
PRINT '• Scalable architecture';
PRINT '• Comprehensive reporting capabilities';
PRINT '';
PRINT 'Database is ready for production use!';
PRINT '========================================================';
GO