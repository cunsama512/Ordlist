# Printing (in ra giấy)

- `PhieuNhiet`: lớp gốc cho phiếu khổ 80 mm, dùng cho cả in và xem trước
- `HoaDonNhiet`, `PhieuBepNhiet`: hai loại phiếu
- `MayInBep`: chạy nền ở máy quầy, lấy từng phiếu bếp trong hàng chờ ra in
- `XuatPhieu`: in hóa đơn hoặc xuất Word

Bản demo không gửi lệnh ra máy in mà hiện hình tờ phiếu (`frmBanInDemo`). "Đã in" nghĩa là Windows đã nhận lệnh, app không biết chắc giấy đã ra.
