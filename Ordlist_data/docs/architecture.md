# Kiến trúc Ordlist

- **Ordlist.Core**: Entities, Enums, Interfaces dùng chung, không phụ thuộc các tầng khác.
- **Ordlist.Data**: `DbHelper`, `Migrations/` (SQL), `Repositories/` triển khai interface từ `Ordlist.Core`.
- **Ordlist.Business**: `Services/` xử lý nghiệp vụ và `Printing/` định dạng bill/phiếu bếp.
- **Ordlist.UI**: WinForms (`Forms/`, `Controls/`, `Resources/`, `Program.cs`).
- **Ordlist.Tests**: Unit test cho tầng Business.
