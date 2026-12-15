# Mô Hình Hóa Yêu Cầu — Dự án Ordlist (Nhiệm vụ Tuần 3)

Tài liệu gồm đầy đủ 3 sơ đồ UML: **Use Case**, **Class Diagram**, và **Activity Diagram** (có sẵn mã Mermaid hiển thị trực tiếp trên GitHub).

---

## 1. Use Case Diagram

```mermaid
flowchart LR
    NV((Nhân viên / Thu ngân))
    QL((Quản lý / Chủ quán))

    subgraph Ordlist["Hệ thống Ordlist - Lên đơn theo mẫu & Xuất .docx"]
        UC1([UC01: Đăng nhập & Phân quyền])
        UC2([UC02: Lên đơn món ăn theo mẫu/Combo])
        UC3([UC03: Tùy chỉnh món, SL, ghi chú & kiểm tra hết hàng])
        UC4([UC04: Tính chiết khấu, phụ phí & VAT])
        UC5([UC05: Xuất phiếu đặt món .docx])
        UC6([UC06: Tra cứu, sửa & nhân bản lịch sử đơn])
        UC7([UC07: Quản lý danh mục món ăn & trạng thái Còn/Hết])
        UC8([UC08: Quản lý Combo / Thực đơn mẫu])
        UC9([UC09: Cài đặt quán, biểu mẫu .docx & sao lưu DB])
    end

    NV --> UC1
    NV --> UC2
    NV --> UC3
    NV --> UC4
    NV --> UC5
    NV --> UC6
    NV --> UC7

    QL --> UC1
    QL --> UC2
    QL --> UC4
    QL --> UC5
    QL --> UC6
    QL --> UC7
    QL --> UC8
    QL --> UC9
```

---

## 2. Class Diagram (Kiến trúc 4 lớp: Core - Data - Business - UI)

```mermaid
classDiagram
    class User {
        +int UserId
        +string Username
        +string FullName
        +UserRole Role
        +bool IsAdmin
    }
    class Category {
        +int CategoryId
        +string CategoryCode
        +string CategoryName
    }
    class MenuItem {
        +int MenuItemId
        +string ItemCode
        +string ItemName
        +decimal UnitPrice
        +string Unit
        +MenuItemStatus Status
    }
    class MenuTemplate {
        +int TemplateId
        +string TemplateCode
        +string TemplateName
        +List~MenuTemplateItem~ Items
    }
    class Order {
        +int OrderId
        +string OrderCode
        +string CustomerName
        +decimal Subtotal
        +decimal DiscountPercent
        +decimal DiscountAmount
        +decimal Surcharge
        +decimal VatPercent
        +decimal VatAmount
        +decimal GrandTotal
        +OrderStatus Status
        +List~OrderItem~ Items
    }
    class OrderItem {
        +int OrderItemId
        +string ItemNameSnapshot
        +decimal UnitPriceSnapshot
        +int Quantity
        +decimal LineTotal
        +string ItemNote
    }
    class OrderService {
        +TryResolveDiscountCode()
        +RecalculateTotals(Order)
        +SaveOrder(Order, bool)
        +CloneOrder(Order, int)
    }
    class DocxExportService {
        +ExportOrderToDocx(Order, StoreSettings, string)
    }

    Category "1" --> "*" MenuItem
    MenuTemplate "1" --> "*" MenuItem : gồm món mẫu
    User "1" --> "*" Order : lập đơn
    Order "1" *-- "1..*" OrderItem
    OrderService ..> Order
    DocxExportService ..> Order
```

---

## 3. Activity Diagram — Luồng Lên Đơn Theo Mẫu & Xuất Phiếu .docx

```mermaid
flowchart TD
    Start([Bắt đầu]) --> Login[Đăng nhập tài khoản NV / Quản lý]
    Login --> CheckAuth{Hợp lệ?}
    CheckAuth -- Không --> Login
    CheckAuth -- Có --> OpenOrder[Mở màn hình Lên đơn theo mẫu]
    OpenOrder --> ChooseTpl{Dùng Thực đơn mẫu / Combo?}
    ChooseTpl -- Có --> LoadTpl[Chọn Combo & Nạp nhanh danh sách món]
    ChooseTpl -- Không --> AddSingle[Chọn món lẻ từ danh mục]
    LoadTpl --> CheckStock{Có món trạng thái Hết?}
    AddSingle --> CheckStock
    CheckStock -- Có --> Warn[Cảnh báo / Chặn món hết hàng] --> Custom
    CheckStock -- Không --> Custom[Thêm/bớt món, sửa số lượng, nhập ghi chú món]
    Custom --> Calc[Nhập mã giảm giá, phụ phí, VAT -> Tự động tính Tổng tiền]
    Calc --> SaveDB[Lưu đơn hàng & chi tiết vào SQLite]
    SaveDB --> Export{Xuất phiếu .docx?}
    Export -- Có --> GenDocx[Điền dữ liệu & bảng món vào mẫu .docx]
    GenDocx --> OpenFile[Lưu file .docx & mở kiểm tra]
    OpenFile --> End([Kết thúc])
    Export -- Không --> End
```
