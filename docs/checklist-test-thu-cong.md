# Checklist kiểm thử thủ công — 18 UC

Đánh dấu từng ô sau khi thực hiện trên SQL Server demo. Kiểm tra phân quyền bằng cách đăng nhập riêng từng vai trò; kiểm tra cả dữ liệu rỗng và dữ liệu đã có.

| # | UC / luồng | Kết quả cần xác nhận | Đạt |
|---:|---|---|:---:|
| 1 | Đăng nhập | Tài khoản hợp lệ vào đúng màn hình vai trò; sai mật khẩu báo lỗi; tài khoản bị xóa/vô hiệu không vào được. | [ ] |
| 2 | Đăng xuất | Đăng xuất xóa session và rời màn hình hiện tại. | [ ] |
| 3 | Quản lý bệnh nhân | Tìm, thêm, sửa; dữ liệu bắt buộc và CCCD trùng được kiểm tra. | [ ] |
| 4 | Quản lý loại đối tượng thanh toán | Thêm/sửa/xóa theo quyền; không xóa mục đang được sử dụng. | [ ] |
| 5 | Quản lý phiếu nhập viện | Lập phiếu cho bệnh nhân hợp lệ; xem/in phiếu; kiểm tra trường bắt buộc. | [ ] |
| 6 | Quản lý đợt điều trị | Tạo và tra cứu đợt; trạng thái và ngày vào/ra hợp lệ. | [ ] |
| 7 | Quản lý phiếu thu tạm ứng | Lập, xem/in, hủy theo điều kiện; tiền thu dương và phương thức hợp lệ. | [ ] |
| 8 | Quản lý giường | Thêm/sửa/xóa; không xóa giường đang được phân. | [ ] |
| 9 | Phân giường cho bệnh nhân | Chỉ chọn giường trống; không phân trùng; giải phóng khi kết thúc phân giường. | [ ] |
| 10 | Quản lý khoa | Thêm/sửa/xóa mềm; tìm kiếm và trạng thái khoa phản ánh đúng. | [ ] |
| 11 | Quản lý phòng | Thêm/sửa/xóa; mã phòng và khoa hợp lệ; không xóa phòng có giường đang dùng. | [ ] |
| 12 | Quản lý dịch vụ | Thêm/sửa/xóa; đơn giá và phạm vi BHYT hợp lệ. | [ ] |
| 13 | Quản lý bảng kê chi phí | Chỉ lập từ đợt đủ điều kiện; thêm/sửa/xóa dòng; chốt và in bảng kê. | [ ] |
| 14 | Quản lý phiếu xuất viện | Bác sĩ lập/xem/in phiếu; kiểm tra ngày, chẩn đoán và nội dung dặn dò. | [ ] |
| 15 | Quản lý hóa đơn viện phí | Chỉ lập từ bảng kê đã chốt; kiểm tra tổng tiền, BHYT, tạm ứng và còn nợ. | [ ] |
| 16 | Quản lý người dùng | Tạo/sửa/xóa mềm; đăng nhập bằng mật khẩu seed `123456` và đổi mật khẩu nếu được yêu cầu. | [ ] |
| 17 | Phân quyền người dùng | Vai trò chỉ thấy chức năng được cấp; truy cập trái quyền bị chặn ở Controller. | [ ] |
| 18 | Nhật ký và báo cáo thống kê | Tra cứu nhật ký; chạy 4 báo cáo, lọc ngày/khoa, in và xuất PDF/Excel có log. | [ ] |

## Ngoại lệ UI và nghiệp vụ

- Danh sách rỗng hiển thị hướng dẫn thay vì bảng trống khó hiểu; lúc truy vấn có con trỏ chờ.
- Ngày bắt đầu sau ngày kết thúc bị từ chối; lỗi nhập liệu hiện cạnh vùng thao tác và đưa focus về trường cần sửa.
- `Ctrl+S` lưu/xác nhận; `Esc` hủy/đóng form. Thử ở form đăng nhập, form modal và kích thước cửa sổ/DPI 100%, 125%, 150%.
- Thu một phần hóa đơn: trạng thái chuyển thành `ThanhToanMotPhan`; không thể thu vượt số còn nợ; thu hết chuyển `DaThanhToan` và lưu ngày thanh toán.
- Hủy hóa đơn chỉ khi chưa thu tiền; bảng kê đã chốt mới được lập hóa đơn.
- In/xuất từng loại báo cáo tạo file mở được, tiếng Việt không lỗi dấu; kiểm tra dữ liệu rỗng và báo cáo nhiều trang, đồng thời xác nhận nhật ký hành động `IN`.
- Thử menu theo cả bốn vai trò `QuanTri`, `NhanVienTiepNhan`, `BacSi`, `ThuNgan`; xác nhận quyền nút in phiếu nhập, xuất viện và phiếu thu tạm ứng tương ứng.
