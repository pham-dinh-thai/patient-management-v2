# Quản lý bệnh nhân (WinForms)

Ứng dụng desktop quản lý tiếp nhận, điều trị nội trú, thu viện phí và báo cáo thống kê.

## Yêu cầu

- Windows với .NET 10 SDK và Windows Desktop Runtime.
- SQL Server Express instance `.\SQLEXPRESS`.
- Database `QuanLyBenhNhan`.

## Chuẩn bị cơ sở dữ liệu

Mở từng tệp trong SSMS, chọn database `QuanLyBenhNhan` và chạy theo thứ tự:

1. `QuanLyBenhNhan/sql/schema.sql`
2. `QuanLyBenhNhan/sql/them-danh-muc-m07-m11.sql`
3. `QuanLyBenhNhan/sql/migration-m12.sql` (nếu có trong bản làm việc)
4. `QuanLyBenhNhan/sql/migration-m13.sql` (nếu có trong bản làm việc)
5. `QuanLyBenhNhan/sql/migration-m14.sql`
6. `QuanLyBenhNhan/sql/migration-m16.sql`
7. `QuanLyBenhNhan/sql/doi-khoa-sang-daxoa.sql`
8. `QuanLyBenhNhan/sql/seed-data.sql`

Migration script có kiểm tra tồn tại cho các thay đổi lặp lại. Chạy seed sau khi schema và migration hoàn tất. Kết nối hiện tại dùng Windows/SQL Server cấu hình trong `src/App/Database/DatabaseConnection.cs`.

## Chạy ứng dụng

Tại thư mục gốc repository:

```powershell
dotnet restore QuanLyBenhNhan.slnx
dotnet run --project QuanLyBenhNhan/QuanLyBenhNhan.csproj
```

Chạy kiểm thử tự động:

```powershell
dotnet test QuanLyBenhNhan.slnx
```

Kiểm thử tích hợp cần SQL Server và dữ liệu DB ở trên:

```powershell
$env:QLBN_RUN_INTEGRATION = '1'
dotnet test QuanLyBenhNhan.Tests/QuanLyBenhNhan.Tests.csproj
Remove-Item Env:QLBN_RUN_INTEGRATION
```

## Tài khoản demo

Tài khoản seed dùng mật khẩu `123456`. Tài khoản seed: `nv.tiepnhan` (Nhân viên tiếp nhận), `tn.thungan` (Thu ngân), `bs.nguyenvan`, `bs.tranthi`, `bs.lehoang` (Bác sĩ). Vai trò Quản trị dùng tài khoản đã cấu hình trong DB môi trường hoặc tạo qua màn hình quản lý người dùng. Hãy đổi mật khẩu sau khi đăng nhập nếu môi trường demo yêu cầu.

## Kịch bản demo

1. Đăng nhập theo vai trò; kiểm tra menu được nhóm và ẩn theo quyền.
2. Nhân viên tiếp nhận tạo bệnh nhân, phiếu nhập viện và đợt điều trị.
3. Bác sĩ xem đợt điều trị, hoàn tất hồ sơ và lập phiếu xuất viện.
4. Thu ngân lập phiếu thu tạm ứng, chốt bảng kê, lập hóa đơn, thu một phần rồi thu hết phần còn nợ.
5. Mở báo cáo nhập viện/xuất viện/thu viện phí/công suất giường, lọc ngày và khoa; xem, in hoặc xuất PDF/Excel.
6. Kiểm tra nhật ký hoạt động có hành động in/xuất tương ứng.

Phím tắt: `Ctrl+S` kích hoạt nút lưu/xác nhận/đăng nhập; `Esc` hủy hoặc đóng form.

## M18/M19: kiểm thử và báo cáo

Danh sách thao tác xác nhận thủ công nằm tại [docs/checklist-test-thu-cong.md](docs/checklist-test-thu-cong.md).

**Deviation M19:** kế hoạch ban đầu mô tả SAP Crystal Reports và file `.rpt`. Theo quyết định triển khai, dự án bỏ Crystal Reports, không cần Crystal runtime hay `.rpt`; dùng QuestPDF để tạo PDF, ClosedXML để xuất Excel, và `PrintDocument` để in. Dữ liệu báo cáo được cung cấp từ các Controller/Service của ứng dụng; thao tác in/xuất được ghi nhật ký `IN`.

