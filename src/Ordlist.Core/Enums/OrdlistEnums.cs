namespace Ordlist.Core.Enums
{
    public enum UserRole
    {
        Staff,
        Admin
    }

    public enum MenuItemStatus
    {
        Available,
        OutOfStock
    }

    public enum OrderStatus
    {
        Draft,
        Confirmed,
        Exported,
        Completed,
        Cancelled
    }
}
