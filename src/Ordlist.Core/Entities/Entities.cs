using System;
using System.Collections.Generic;
using Ordlist.Core.Enums;

namespace Ordlist.Core.Entities
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.Staff;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsAdmin => Role == UserRole.Admin;
    }

    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryCode { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int SortOrder { get; set; }

        public override string ToString() => CategoryName;
    }

    public class MenuItem
    {
        public int MenuItemId { get; set; }
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public string Unit { get; set; } = "Phần";
        public string ImagePath { get; set; } = string.Empty;
        public MenuItemStatus Status { get; set; } = MenuItemStatus.Available;
        public bool IsDeleted { get; set; }

        public string StatusDisplay => Status == MenuItemStatus.Available ? "Còn" : "Hết";
        public string DisplayWithPrice => Status == MenuItemStatus.OutOfStock
            ? $"[HẾT] {ItemName} ({UnitPrice:N0} đ/{Unit})"
            : $"{ItemName} ({UnitPrice:N0} đ/{Unit})";
    }

    public class MenuTemplate
    {
        public int TemplateId { get; set; }
        public string TemplateCode { get; set; } = string.Empty;
        public string TemplateName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string DefaultNote { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<MenuTemplateItem> Items { get; set; } = new();

        public override string ToString() => $"{TemplateCode} - {TemplateName}";
    }

    public class MenuTemplateItem
    {
        public int TemplateItemId { get; set; }
        public int TemplateId { get; set; }
        public int MenuItemId { get; set; }
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string Unit { get; set; } = "Phần";
        public decimal UnitPrice { get; set; }
        public MenuItemStatus ItemStatus { get; set; } = MenuItemStatus.Available;
        public int DefaultQuantity { get; set; } = 1;
        public string DefaultNote { get; set; } = string.Empty;
    }

    public class Order
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string TableOrAddress { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public string DeliveryDate { get; set; } = string.Empty;
        public int? TemplateId { get; set; }
        public string TemplateName { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public decimal Subtotal { get; set; }
        public string DiscountCode { get; set; } = string.Empty;
        public decimal DiscountPercent { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal Surcharge { get; set; }
        public decimal VatPercent { get; set; } = 8m;
        public decimal VatAmount { get; set; }
        public decimal GrandTotal { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Draft;
        public string Note { get; set; } = string.Empty;
        public List<OrderItem> Items { get; set; } = new();

        public string StatusDisplay => Status switch
        {
            OrderStatus.Draft => "Nháp",
            OrderStatus.Confirmed => "Đã xác nhận",
            OrderStatus.Exported => "Đã xuất .docx",
            OrderStatus.Completed => "Hoàn thành",
            OrderStatus.Cancelled => "Đã hủy",
            _ => Status.ToString()
        };
    }

    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int? MenuItemId { get; set; }
        public string ItemNameSnapshot { get; set; } = string.Empty;
        public string UnitSnapshot { get; set; } = "Phần";
        public decimal UnitPriceSnapshot { get; set; }
        public int Quantity { get; set; } = 1;
        public decimal LineTotal => UnitPriceSnapshot * Quantity;
        public string ItemNote { get; set; } = string.Empty;
    }

    public class StoreSettings
    {
        public int SettingId { get; set; } = 1;
        public string StoreName { get; set; } = "QUÁN ĂN ORDLIST BISTRO";
        public string Address { get; set; } = "123 Nguyễn Văn Cừ, Quận 5, TP.HCM";
        public string Phone { get; set; } = "0909 123 456";
        public string Email { get; set; } = "lienhe@ordlist.vn";
        public string LogoPath { get; set; } = string.Empty;
        public string DocxTemplatePath { get; set; } = string.Empty;
        public decimal DefaultVatPercent { get; set; } = 8m;
    }
}
