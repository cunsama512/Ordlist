# Yêu cầu của Ordlist

Tài liệu này ghi những gì app phải làm và các quy tắc đã chốt. Khi mã nguồn khác với tài liệu, hãy hỏi lại trước khi sửa một trong hai.

## Phạm vi

Một nhà hàng, một hoặc nhiều máy Windows trong cùng mạng nội bộ. App không quản lý sơ đồ bàn, size hay topping. Đơn tại chỗ có ô ghi chú số bàn, không bắt buộc.

Bản nhà hàng phải nhập mã kích hoạt một lần ở máy giữ dữ liệu, không cần Internet. Bản demo không cần mã.

## Vai trò

| Việc | Chủ quán | Thu ngân | Phục vụ |
|---|:-:|:-:|:-:|
| Lên đơn, lưu đơn | ✓ | ✓ | ✓ |
| Bấm Gửi bếp | | | ✓ |
| Thanh toán, in hóa đơn | ✓ | ✓ | |
| Hủy đơn nháp chưa gửi bếp | ✓ | ✓ | Đơn của mình |
| Hủy đơn đã gửi bếp hoặc đã thanh toán | ✓ | ✓ | |
| Bật tắt món Còn/Hết | ✓ | ✓ | |
| Sửa món, giá, combo | ✓ | | |
| Khách hàng | ✓ | ✓ | |
| Mở và chốt ca | | ✓ | |
| Tổng quan, báo cáo, nhật ký | ✓ | | |
| Khuyến mãi, phụ phí, nhân viên, cài đặt | ✓ | | |

## Đơn hàng

- Có ba loại đơn: tại chỗ, mang đi, giao hàng. Đơn giao hàng bắt buộc có tên, điện thoại và địa chỉ. Gõ số điện thoại cũ thì app tự điền khách.
- Mỗi đơn có số thứ tự trong ngày, ví dụ "Đơn 015", in lớn trên phiếu bếp và hóa đơn.
- Món đã vào đơn giữ giá lúc thêm. Đơn mới dùng giá mới.
- Đơn nháp để qua ngày được giữ lại và đánh dấu "Đơn cũ", app không tự hủy.
- Món vừa hết khi gửi bếp hoặc thanh toán thì app hỏi, nhân viên quyết định.
- Thu ngân và Chủ quán không có nút Gửi bếp. Bếp nhận món khi họ thu tiền, khi lưu đơn giao hàng, hoặc khi lưu đơn bếp đã nhận (chỉ phần thay đổi).
- Ở quầy, đơn sắp tới bếp lần đầu mà bàn hoặc số điện thoại đó đang có đơn khác trong ngày chưa thu thì app hỏi: mở đơn đã có, hay vẫn tiếp tục. Không chặn, vì khách có thể tách hóa đơn.
- Danh sách đơn tô nền theo tình trạng: chưa thu, đơn cũ chưa thu, đang giao. Luôn có chữ đi kèm màu.
- Đơn đã thanh toán không sửa được, chỉ hủy hoặc nhân bản.
- Thu ngân và Chủ quán hủy đơn phải ghi lý do. Đơn đã thu tiền phải chọn trả lại bằng tiền mặt hay chuyển khoản.

## Giao hàng

- Đơn giao hàng đi qua ba bước: Chờ giao, Đang giao, Đã giao. Bước giao tách khỏi việc thu tiền.
- Khách trả tiền trước, hoặc trả lúc nhận hàng. Đơn chưa thu tiền vẫn giao đi được, miễn là đã gửi bếp.
- Chỉ Thu ngân và Chủ quán chuyển bước giao.
- Đơn đang giao không sửa được. Khách trả đúng số tiền lúc đơn rời quán, dù sau đó quán đổi giá, VAT hay mã giảm giá.
- "Đã giao" nghĩa là đã nhận đủ tiền. Đơn chưa thu thì nút là "Đã giao, thu tiền", tiền vào ca đang mở của người nhận tiền.
- Giao không được thì ghi lý do. Đơn quay về Chờ giao để giao lại, sửa hoặc hủy, và nhật ký ghi lại.
- Hủy đơn đang giao thì không in phiếu hủy cho bếp, vì món đã làm xong.
- Chốt ca còn đơn đang giao chưa thu tiền thì app nhắc, không chặn.
- Bản demo có nút "Mô phỏng giao hàng" để đóng vai người giao khi trình bày.

## Cách tính tiền

```
Trước thuế = Tạm tính - Giảm giá + Phụ phí
Tổng tiền  = Trước thuế + VAT
```

- VAT cộng thêm vào tổng. Quán mới mặc định 10%, chỉ Chủ quán đổi được. Đơn cũ giữ mức VAT lúc bán.
- Mỗi đơn có thể có nhiều phụ phí, nhập tay được kèm tên khoản. Chủ quán chọn từng phụ phí được thu ở loại đơn nào: tại chỗ, mang đi, giao hàng. Lên đơn chỉ hiện khoản hợp với loại đơn.
- Phí giao hàng chỉ thu ở đơn giao hàng, mỗi đơn một phí. Đổi loại đơn thì khoản không hợp tự bỏ khỏi tổng tiền.
- Phụ phí đã lưu trong đơn giữ nguyên mức thu, dù Chủ quán sửa hay tắt khoản đó sau này.
- Mỗi đơn dùng tối đa một mã giảm giá do Chủ quán tạo. Mã có thể có ngày hết hạn và mức đơn tối thiểu.
- Chỉ tiền mặt làm tròn đến 1.000 đ: dưới 500 đ thì xuống, từ 500 đ thì lên.

## Thực đơn

- Combo có giá riêng. Bỏ bớt món trong combo thì các món còn lại tính giá lẻ.
- Món hết hàng hiện mờ và không bấm được. Món hoặc combo không bán nữa thì chuyển "Ngừng bán", không xóa.
- Chủ quán đặt sẵn trạng thái bấm nhanh cho từng nhóm món, như "Ướp đá", "Ít cay". Nhân viên vẫn gõ tay được.
- Ảnh món lớn được tự thu nhỏ khi lưu.

## Bếp và in

- Phiếu bếp ghi món, số lượng, ghi chú, không có giá. Sửa đơn đã gửi thì chỉ in phần thay đổi.
- Phiếu bếp và hóa đơn dùng chung máy in ở quầy, hoặc chọn máy in riêng cho bếp.
- Thanh toán xong app hỏi có xuất phiếu không. Luôn xuất lại được từ lịch sử đơn.

## Ca làm và báo cáo

- Thu ngân phải mở ca và nhập tiền đầu ca trước khi thu tiền. Chủ quán thu tiền thì không cần mở ca.
- Chốt ca lệch tiền vẫn được, nhưng phải ghi lý do. Còn đơn chưa thu tiền thì app nhắc, không chặn.
- Nhân viên đang mở ca thì chưa khóa tài khoản hay đổi vai trò được, phải chốt ca trước. Khẩn cấp như bỏ về giữa ca, Chủ quán bấm "Khóa ngay và chốt ca thay", tự đếm két và ghi lý do. Tiền lệch vẫn tính vào ca của người đó, nhật ký ghi rõ ai chốt thay.
- Trả tiền mặt khi hủy đơn thì trừ vào ca đang mở. Chuyển khoản không ảnh hưởng tiền két.
- Doanh thu tính theo ngày thanh toán, trừ đơn đã hủy, và hiện cả số trước VAT lẫn sau VAT.
- Thu ngân chỉ xem ca của mình.

## Hướng dẫn sử dụng

- Đăng nhập xong, app hiện màn hình "Việc cần làm" theo vai trò. Mỗi tài khoản tự tắt được, và mở lại từ menu ở tên người dùng.
- F1 mở file hướng dẫn ở đúng trang của mục đang xem.

## Đồng bộ giữa các máy

- Máy chỉ tải lại thực đơn, khuyến mãi khi có người đổi. Mỗi 5 giây máy hỏi một câu nhỏ để biết có gì mới, nên máy yếu không phải tải và vẽ lại liên tục.
- Mã giảm giá, phụ phí, giá, VAT, món mới, món hết, ngừng bán: các máy khác hiện thông báo nhỏ ở góc dưới, tự tắt sau vài giây. Máy của Chủ quán được báo là đã gửi.
- Khóa tài khoản: chỉ máy đang mở tài khoản đó tự về màn hình đăng nhập kèm lý do. Đơn đang lập được lưu nháp.

## An toàn dữ liệu

- Hai người sửa cùng một đơn nháp: ai lưu trước được giữ, người sau nhận thông báo và tải lại đơn mới nhất.
- Mất kết nối: đơn đang lập còn nguyên trên màn hình, có nút **Thử lại**. App không bán khi mất kết nối.
- Tự sao lưu khi chốt ca, mỗi ngày một bản, giữ 30 bản. Sao lưu lỗi không chặn việc chốt ca.
- Màn hình tự khóa sau 15 phút không dùng, mở lại bằng mật khẩu và không mất đơn.
- Chủ quán nhận một mã khôi phục ở lần cài đầu để đặt lại mật khẩu khi quên. CSDL chỉ giữ bản băm.
- Nhật ký chỉ thêm được, không sửa hay xóa được từ app.

## Yêu cầu kỹ thuật

| Phần | Cần có |
|---|---|
| Máy chạy app | Windows 64-bit. File `.exe` đóng gói đã kèm .NET |
| Máy giữ dữ liệu của quán | SQL Server Express, máy bật suốt giờ bán |
| Máy chạy demo | LocalDB hoặc SQL Server đã cài |
| Máy lập trình | .NET 10 SDK, hoặc Visual Studio 2026 có ".NET desktop development" |
| Máy in | Máy in nhiệt khổ 80 mm đã cài driver Windows |

## Để làm sau

- Báo cáo bằng Crystal Reports
