# Services

| Phần | Service |
|---|---|
| Đơn hàng, tiền, bếp | `DonHangService`, `TinhTienService`, `PhieuBepService` |
| Thực đơn, khách, khuyến mãi | `ThucDonService`, `KhachHangService`, `KhuyenMaiService` |
| Đăng nhập, nhân viên | `AuthService`, `MaKhoiPhucService`, `NhanVienService` |
| Ca, báo cáo, nhật ký | `CaLamService`, `BaoCaoService`, `NhatKyService` |
| Cài đặt, cài và gỡ | `CauHinhService`, `ThietLapService`, `KichHoatService`, `KetNoiMangService`, `GoCaiDatService` |

Hàm nào cần quyền thì tự đọc lại vai trò từ CSDL, vì tài khoản có thể vừa bị khóa ở máy khác. Service mới phải đăng ký trong `src/Ordlist.UI/DichVu.cs`.
