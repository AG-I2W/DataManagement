# DataManagement Database Schema Design

## Overview

This enhanced database schema is designed for a comprehensive .NET Core DataManagement application that supports both web and mobile interfaces. The schema provides robust receipt management, multi-user support, and advanced analytics capabilities.

## Core Design Principles

### 1. **Scalability**
- Strategic indexing for high-performance queries
- Optimized data types (DECIMAL for money, proper Unicode support)
- Efficient table relationships and constraints

### 2. **Data Integrity**
- Comprehensive foreign key relationships
- Check constraints for data validation
- Audit trails for all critical operations
- Triggers for maintaining data consistency

### 3. **Multi-Platform Support**
- Unicode (NVARCHAR) for international support
- Multi-currency support with exchange rates
- Session management for web and mobile apps
- Device-specific tracking

### 4. **Advanced Features**
- OCR integration for receipt image processing
- Hierarchical category system
- Flexible tagging with auto-tagging capabilities
- Role-based access control

## Database Tables

### **Core Tables**

#### 1. **users** - User Account Management
```sql
- user_id (PK) - Primary identifier
- username, email - Unique identifiers
- password_hash, password_salt - Secure authentication
- profile information (names, phone, date_of_birth)
- preferences (currency, timezone, language)
- security fields (lockout, failed attempts, verification flags)
- audit fields (created_at, updated_at, last_login)
```

**Key Features:**
- Account lockout protection (max 10 failed attempts)
- Email and phone verification
- Multi-language and currency support
- Password change tracking

#### 2. **user_sessions** - Session Management
```sql
- session_id (PK) - Unique session identifier (GUID)
- user_id (FK) - Links to users table
- device_type - Web, Mobile, Tablet, Desktop
- device_info, ip_address, user_agent - Device tracking
- refresh_token - For JWT token refresh
- expiration and activity tracking
```

**Key Features:**
- Multi-device session support
- Security tracking (IP, User Agent)
- Automatic session cleanup

#### 3. **stores** - Enhanced Store Information
```sql
- store_id (PK) - Primary identifier
- store information (name, code, chain_name)
- location data (address, city, state, coordinates)
- contact info (phone, email, website)
- operational data (hours, manager, tax_rate)
- categorization (store_type)
```

**Key Features:**
- GPS coordinates for location services
- Store hours in JSON format
- Chain/franchise support
- Default tax rates

#### 4. **categories** - Hierarchical Product Categorization
```sql
- category_id (PK) - Primary identifier
- category_name, description - Basic info
- parent_category_id (FK) - Self-referencing for hierarchy
- hierarchy_level - Tree depth (0=root, 1=child, etc.)
- UI elements (sort_order, icon_url, color_code)
```

**Key Features:**
- Multi-level category hierarchy (up to 5 levels)
- Visual elements for UI (icons, colors)
- Sorting capabilities

#### 5. **products** - Comprehensive Product Catalog
```sql
- product_id (PK) - Primary identifier
- product information (name, brand, manufacturer, model)
- identification codes (barcode, upc_code, sku)
- pricing data (average, min, max ranges)
- specifications (unit_type, unit_size, package_quantity)
- attributes (organic, gluten_free, vegan flags)
- tracking options (expiration_tracking)
```

**Key Features:**
- Multiple identification systems
- Price range tracking
- Dietary and health attributes
- Nutritional information storage (JSON)

### **Receipt Management Tables**

#### 6. **receipts** - Main Receipt Data
```sql
- receipt_id (PK) - Primary identifier
- store_id (FK) - Links to stores
- financial data (amounts with 4 decimal precision)
- payment information (method, details, currency)
- transaction details (number, ID, cashier info)
- metadata (weather, context, loyalty programs)
- status tracking (processed, disputed, voided)
```

**Key Features:**
- Multi-currency support with exchange rates
- Comprehensive payment method support
- Return/void tracking with reasons
- Contextual purchase information

#### 7. **receipt_images** - Receipt Image Storage
```sql
- image_id (PK) - Primary identifier
- receipt_id (FK) - Links to receipts
- storage info (url, path, filename, size)
- image metadata (dimensions, format, quality)
- OCR data (extracted text, confidence score)
- processing status tracking
```

**Key Features:**
- Multiple image formats support
- OCR text extraction with confidence scoring
- Image quality assessment
- Cloud and local storage options

#### 8. **receipt_items** - Individual Line Items
```sql
- item_id (PK) - Primary identifier
- receipt_id (FK) - Links to receipts
- product_id (FK) - Optional link to products catalog
- item details (name, description, brand, category)
- pricing (quantity, unit_price, total_price, discounts, tax)
- metadata (line_number, codes, expiration, warranty)
- tracking (lot_number, points_earned)
```

**Key Features:**
- Detailed tax and discount tracking
- Product linking with catalog fallback
- Warranty and expiration tracking
- Promotion code tracking

### **Advanced Feature Tables**

#### 9. **tags** - Custom Labeling System
```sql
- tag_id (PK) - Primary identifier
- tag_name, description - Basic info
- UI elements (color, icon_name)
- tag_type - SYSTEM, CUSTOM, AUTO
- usage tracking (usage_count)
- access control (is_global, created_by)
```

**Key Features:**
- Three tag types (system, custom, auto-generated)
- Global vs. user-specific tags
- Usage analytics
- Visual customization

#### 10. **user_receipts** - Multi-user Support
```sql
- user_id, receipt_id (Composite PK) - Links users to receipts
- relationship_type - OWNER, SHARED, VIEWER, COLLABORATOR
- permission_level - READ, EDIT, FULL, ADMIN
- access control (can_edit, can_delete, can_share, can_export)
- tracking (assigned_at, expires_at, last_viewed, view_count)
```

**Key Features:**
- Granular permission system
- Temporary access with expiration
- Activity tracking
- Flexible sharing options

#### 11. **receipt_tags** - Tagging System
```sql
- receipt_id, tag_id (Composite PK) - Links receipts to tags
- assigned_by (FK) - User who applied tag
- auto-tagging support (is_auto_tagged, confidence_score)
- notes for tag context
```

**Key Features:**
- Manual and automatic tagging
- AI confidence scoring
- Tag attribution tracking

#### 12. **audit_trails** - Comprehensive Audit System
```sql
- audit_id (PK) - Primary identifier
- operation tracking (table_name, record_id, action_type)
- change tracking (old_values, new_values, changed_fields)
- user context (user_id, session_id, ip_address)
- application context (application_name, api_endpoint, request_id)
- performance tracking (execution_time_ms)
```

**Key Features:**
- Complete change history
- Performance monitoring
- Security auditing
- Request correlation

## Performance Optimizations

### **Strategic Indexing**
- **Frequently queried fields**: purchase_date, total_amount, user_id
- **Search optimization**: Full-text search on products and OCR text
- **Composite indexes**: store_id + purchase_date for common queries
- **Covering indexes**: Include frequently selected columns

### **Data Types**
- **DECIMAL(12,4)** for monetary values (supports large amounts with precision)
- **NVARCHAR** for Unicode support
- **DATETIME2** for precise timestamps
- **UNIQUEIDENTIFIER** for session management

### **Query Optimization Features**
- **Analytical views** for common reporting queries
- **Stored procedures** for complex operations
- **Functions** for calculated fields
- **Triggers** for automatic data maintenance

## Security Features

### **Access Control**
- **Role-based permissions**: ReadOnly, User, Admin roles
- **Row-level security**: Users can only access their own receipts
- **Audit trails**: Complete activity logging
- **Session management**: Device tracking and automatic cleanup

### **Data Protection**
- **Password hashing**: Separate salt storage
- **Account lockout**: Protection against brute force
- **Sensitive data restrictions**: Audit trail deletion prevention

## Multi-Platform Support

### **Web Application**
- Session-based authentication
- Responsive design support
- Real-time notifications
- Advanced reporting interface

### **Mobile Application**
- Token-based authentication
- Offline data synchronization
- Camera integration for receipt capture
- Push notifications

### **API Features**
- RESTful endpoints
- JWT authentication
- Rate limiting support
- Comprehensive error handling

## Analytics and Reporting

### **Built-in Views**
1. **vw_user_receipt_summary** - User spending analytics
2. **vw_store_performance** - Store revenue analysis
3. **vw_category_spending** - Category-based spending
4. **vw_monthly_spending_trends** - Time-based analysis
5. **vw_tag_analytics** - Tag usage statistics

### **Stored Procedures**
1. **sp_AddReceiptWithItems** - Complete receipt creation with auto-tagging
2. **fn_GetUserSpendingAnalysis** - Flexible spending analysis

### **Reporting Capabilities**
- Spending by category, store, date range
- Tax analysis and deduction tracking
- Budget vs. actual comparisons
- Trend analysis and forecasting
- Receipt search and filtering

## .NET Core Integration

The schema is optimized for Entity Framework Core with:
- Proper navigation properties
- Computed columns support
- Concurrency tokens (updated_at fields)
- Value converters for JSON fields
- Custom data annotations

## Scalability Considerations

### **Performance**
- Indexed foreign keys for fast joins
- Partitioning ready (by date ranges)
- Archive strategy for old data
- Query optimization hints

### **Storage**
- Image storage abstraction (local/cloud)
- Large text fields for JSON data
- Efficient data types
- Compression-ready design

### **Maintenance**
- Automated cleanup procedures
- Health check endpoints
- Performance monitoring
- Backup and recovery procedures

This schema provides a solid foundation for a production-ready DataManagement application with room for future enhancements and scaling.