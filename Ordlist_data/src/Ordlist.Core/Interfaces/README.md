# Interfaces

Mỗi interface mô tả một repository. `Business` chỉ biết các interface này, nhờ vậy test có thể thay CSDL thật bằng kho giả.

Thêm hàm mới thì sửa cả lớp tương ứng trong `Ordlist.Data` và các kho giả trong `Ordlist.Tests`.
