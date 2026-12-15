# Sơ đồ ERD — Dự án Ordlist (ERDPlus & Mermaid)

## 1. Cách mở trực tiếp trên trang ERDPlus (`erdplus.com`)
1. Truy cập https://erdplus.com/standalone (không cần đăng nhập).
2. Chọn **Diagram → Relational Schema** (hoặc **Menu → Import**).
3. Chọn file `Ordlist_ERD.erdplus` nằm cùng thư mục này.
4. Sơ đồ 8 bảng kèm khóa chính (PK), khóa ngoại (FK) và các mũi tên quan hệ sẽ hiện đầy đủ để bạn căn chỉnh và nhấn **Export Image (PNG)** chèn vào báo cáo.

## 2. Sơ đồ ERD (Mermaid — xem trực tiếp trên GitHub / VS Code)

```mermaid
erDiagram
    Users ||--o{ Orders : "lập đơn"
    Categories ||--o{ MenuItems : "phân loại"
    MenuTemplates ||--o{ MenuTemplateItems : "chứa món mẫu"
    MenuItems ||--o{ MenuTemplateItems : "thuộc mẫu"
    MenuTemplates |o--o{ Orders : "áp dụng mẫu"
    Orders ||--|{ OrderItems : "gồm chi tiết"
    MenuItems |o--o{ OrderItems : "tham chiếu"

    Users {
        int UserId PK
        string Username UK
        string PasswordHash
        string FullName
        string Role
        bool IsActive
    }
    Categories {
        int CategoryId PK
        string CategoryCode UK
        string CategoryName
        int SortOrder
    }
    MenuItems {
        int MenuItemId PK
        string ItemCode UK
        string ItemName
        int CategoryId FK
        decimal UnitPrice
        string Unit
        string Status
        bool IsDeleted
    }
    MenuTemplates {
        int TemplateId PK
        string TemplateCode UK
        string TemplateName
        string Description
        string DefaultNote
        bool IsActive
    }
    MenuTemplateItems {
        int TemplateItemId PK
        int TemplateId FK
        int MenuItemId FK
        int DefaultQuantity
        string DefaultNote
    }
    Orders {
        int OrderId PK
        string OrderCode UK
        string CustomerName
        string TableOrAddress
        datetime OrderDate
        int TemplateId FK
        int UserId FK
        decimal Subtotal
        decimal DiscountAmount
        decimal Surcharge
        decimal VatAmount
        decimal GrandTotal
        string Status
    }
    OrderItems {
        int OrderItemId PK
        int OrderId FK
        int MenuItemId FK
        string ItemNameSnapshot
        decimal UnitPriceSnapshot
        int Quantity
        decimal LineTotal
        string ItemNote
    }
    StoreSettings {
        int SettingId PK
        string StoreName
        string Address
        string Phone
        string DocxTemplatePath
        decimal DefaultVatPercent
    }
```
