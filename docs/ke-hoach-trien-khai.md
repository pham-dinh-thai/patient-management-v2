# Kế hoạch triển khai — Hệ thống quản lý bệnh nhân

> Lập ngày 13/12/2026, dựa trên:
> - `docs/baitoan/01..09` (đặc tả bài toán, UC, biểu đồ lớp, mô hình vật lý)
> - `nhom3_quanlybenhnhan_udthtcnh_final_final_final_final.docx` (báo cáo Chương 1–2)
> - Mã nguồn hiện tại trong `QuanLyBenhNhan/`

---

## 0. Kết luận đánh giá

- **Tài liệu bài toán:** tốt, đủ chi tiết để làm đặc tả: 5 tác nhân, 19 chức năng, 18 UC,
  kịch bản UC đầy đủ (mục 2.3), có biểu đồ tuần tự/hoạt động/lớp/mô hình vật lý/triển khai.
- **Báo cáo docx:** phần phân tích–thiết kế khá đầy đủ (120 ảnh nhúng), nhưng **chỉ có Chương 1–2**,
  thiếu Chương 3 (triển khai), Chương 4 (kiểm thử/đánh giá), kết luận, tài liệu tham khảo, phụ lục.
- **Mã nguồn:** mới có nền tảng 3 lớp + CRUD Người dùng/Vai trò + đăng nhập giả lập + khung trang chủ.
  Chưa có phần lớn nghiệp vụ (bệnh nhân, nhập/xuất viện, viện phí, báo cáo, phân quyền, nhật ký thực).
- **Mức độ lệch spec/code:** đáng kể (xem mục 1.3). Đã chốt các điểm đơn giản hóa:
  **1 người dùng 1 vai trò**, **khóa chính `INT IDENTITY`**, **xóa mềm bằng `DaXoa`**,
  và **giữ nguyên sơ đồ triển khai 3 tầng** (Client → Application Server → SQL Server).
  Chỉ còn chốt phạm vi MVP/Full (D5).

**Kết luận:** tài liệu **OK** để làm spec và lập kế hoạch; báo cáo cần bổ sung chương cuối;
code cần triển khai tiếp theo đúng thứ tự phụ thuộc.

---

## 1. Đánh giá chi tiết

### 1.1. Điểm mạnh của tài liệu/báo cáo

| Hạng mục | Nhận xét |
|---|---|
| Phạm vi nghiệp vụ | Rõ 5 tác nhân, 19 chức năng, 15 đối tượng; có quy trình nhập viện → điều trị → xuất viện → viện phí |
| Kịch bản UC | Mỗi UC có mục đích, tác nhân, tiền điều kiện, chuỗi sự kiện, ngoại lệ, mức độ sử dụng |
| Mô hình | Có biểu đồ UC tổng quát + phân rã, tuần tự, hoạt động, lớp phân tích/thiết kế, mô hình vật lý, triển khai |
| Tính nhất quán docs ↔ báo cáo | Docs 01–09 phản ánh đúng Chương 1–2 của báo cáo |
| Tự đánh giá | `docs/baitoan/07` đã chỉ ra các lệch của UC tổng quát và đề xuất sửa |

### 1.2. Điểm thiếu / cần sửa của báo cáo

1. **Thiếu chương triển khai & kiểm thử** (Chương 3–4), kết luận, tài liệu tham khảo, phụ lục.
2. **Bảng phân công**: trong phần text trích xuất chỉ thấy tiêu đề; cần kiểm tra lại bảng/ảnh.
3. **Mục 2.9** chỉ có tiêu đề trong text; cần đảm bảo ảnh mô hình vật lý/triển khai đã chèn.
4. **Mục 2.8** chủ yếu là ảnh giao diện, thiếu mô tả ngắn từng màn hình.
5. **UC tổng quát** còn 2 điểm `docs/07` đã nêu:
   - "Đăng xuất" chưa nối tác nhân, còn `Đăng xuất --include--> Đăng nhập` (sai ngữ nghĩa).
   - "Lập báo cáo thống kê" chưa nối Thu ngân (nếu muốn khớp tiến trình 1.1.5).
6. **Mâu thuẫn số liệu nhỏ:** báo cáo nói "18 UC bao phủ 19/19 chức năng"; docs 03 liệt kê 19 chức năng
   nhưng "Phân giường" được gộp vào "Lập phiếu nhập viện" — cần ghi chú thống nhất.

### 1.3. Lệch giữa spec và code hiện tại

| # | Spec (docs/báo cáo) | Code hiện tại | Ảnh hưởng | Đề xuất |
|---|---|---|---|---|
| 1 | Kiến trúc 3 tầng: Client → Application Server (WCF/REST) → SQL Server; client không nối trực tiếp DB | WinForms nối trực tiếp SQL Server qua ADO.NET | Báo cáo mô tả khác thực tế | **Đã chốt:** giữ nguyên sơ đồ triển khai 3 tầng; tách Client WinForms → Server REST (ASP.NET Core) → SQL Server, client chỉ gọi API |
| 2 | Tách `TaiKhoan` khỏi `NguoiDung` | Gộp tài khoản vào `NguoiDung` | **Đã chốt:** gộp; dùng `DaXoa`; bổ sung salt + lần đăng nhập cuối; docs 08/09 cần sửa |
| 3 | `NguoiDung N—N VaiTro`, `VaiTro N—N Quyen` | `NguoiDung.MaVaiTro` (VaiTro 1 — N NguoiDung), chưa có bảng `Quyen` | **Đã chốt:** 1 người dùng 1 vai trò (một vai trò có nhiều người dùng); vẫn làm `Quyen` + `VaiTroQuyen` để phân quyền theo chức năng |
| 4 | Khóa chính nghiệp vụ `NVARCHAR(20)` | `INT IDENTITY` | **Đã chốt:** dùng `INT IDENTITY` cho mọi khóa chính nghiệp vụ; docs 09 cần sửa |
| 5 | Tài khoản có `TrangThai` (khóa/mở) | Chỉ có `DaXoa` (xóa mềm) | **Đã chốt:** dùng `DaXoa BIT` + `DaXoaVaoThoiDiem`; khôi phục = set `DaXoa = false`; không thêm `TrangThai` |
| 6 | Nhật ký ghi mọi thao tác, có lọc/phân trang, chỉ đọc | Module `NhatKyHoatDong` chỉ là khung rỗng | Không truy vết được | Làm service ghi log + màn hình tra cứu |
| 7 | Đăng nhập thật, kiểm tra mật khẩu đã băm, phân quyền menu | `DangNhapView` bấm nút là vào thẳng | Không có bảo mật | Làm auth + session + phân quyền |
| 8 | Bảng `NhatKyHoatDong`: `MaNhatKy BIGINT`, `DiaChiIp` cho phép NULL | Model: `MaNhatKy string`, `DiaChiIp string` non-null; DB: `INT`, `NVARCHAR` | Lệch kiểu dữ liệu | Sửa model/DB cho khớp |
| 9 | Mật khẩu băm có salt (PBKDF2/bcrypt) | SHA-256 không salt | Yếu, dễ rainbow table | Đổi sang PBKDF2 + salt (DB đang trống nên đổi dễ) |
| 10 | 18 UC nghiệp vụ | Mới có Người dùng, Vai trò; các module khác chưa có | Thiếu ~16/18 UC | Triển khai theo Phase 2–4 |
| 11 | CSDL ~17 bảng | `schema.sql` chỉ có 3 bảng | Không chạy được nghiệp vụ | Viết schema đầy đủ + seed |
| 12 | Báo cáo thống kê có lọc kỳ, biểu đồ, xuất PDF/Excel | Chưa có | Thiếu chức năng cuối | **Đã chốt:** làm ở Phase 4 bằng **SAP Crystal Reports** (mẫu in + báo cáo, push-data qua API) |

### 1.4. Chấm điểm nhanh (thang 10)

| Hạng mục | Điểm | Ghi chú |
|---|---:|---|
| Đặc tả nghiệp vụ (docs) | 8.5 | Rõ ràng, có ngoại lệ, có biểu đồ |
| Tính hoàn chỉnh của báo cáo | 5.0 | Thiếu Chương 3–4, kết luận, phụ lục |
| Nhất quán báo cáo ↔ code | 5.5 | Nhiều điểm lệch kiến trúc/mô hình |
| Nền tảng code (3 lớp, CRUD mẫu) | 7.0 | Sạch, dễ nhân bản |
| Độ phủ chức năng | 2.0 | ~3/19 chức năng |
| Bảo mật | 4.0 | Chưa auth thật, hash yếu |
| Kiểm thử | 0.0 | Chưa có test project |

---

## 2. Kế hoạch triển khai

### Nguyên tắc

- Làm theo thứ tự phụ thuộc: **dữ liệu → xác thực/phân quyền → danh mục → nghiệp vụ → báo cáo → kiểm thử**.
- Mỗi module đủ 4 lớp: Model → DTO → Repository → Service → Controller → View.
- Không viết SQL trong View; mọi thao tác ghi đều qua Service (validate) và có ghi nhật ký.
- Ưu tiên **MVP chạy được end-to-end** trước, sau đó mở rộng đủ 18 UC.
- Cập nhật docs/báo cáo song song với code để tránh lệch lần nữa.

### Cấu trúc source hiện tại

Code đang nằm trong một project đơn với `src/App` (logic) và `src/Winforms` (view).
Chi tiết cây thư mục, namespace và quy ước xem [`docs/cau-truc-source.md`](cau-truc-source.md).
Đây là trạng thái phát triển local; không làm thay đổi sơ đồ triển khai 3 tầng sẽ tách ở Phase 1.

### Tổng quan các phase

| Phase | Nội dung | Ước lượng | Phụ thuộc |
|---|---|---|---:|
| 0 | Chốt quyết định thiết kế & phạm vi | 0.5–1 ngày | — |
| 1 | Tách solution 3 tầng + CSDL đầy đủ + xác thực + phân quyền + nhật ký | 6–8 ngày | Phase 0 |
| 2 | Danh mục (Khoa, Phòng, Giường, Dịch vụ, Loại ĐTTT) + Bệnh nhân | 5–6 ngày | Phase 1 |
| 3 | Nhập viện → Đợt điều trị → Tạm ứng → Xuất viện → Bảng kê → Hóa đơn | 7–9 ngày | Phase 2 |
| 4 | Báo cáo thống kê + mẫu in Crystal Reports + hoàn thiện UI | 5–6 ngày | Phase 3 |
| 5 | Kiểm thử, tài liệu, demo | 2–3 ngày | Phase 3–4 |

> Ước lượng theo **người-ngày**, có thể chia song song cho 3–6 thành viên.
> Tổng: ~26–34 người-ngày cho bản đầy đủ; MVP rút gọn khoảng 18–22 người-ngày.
> Việc giữ mô hình 3 tầng tốn thêm ~3 ngày so với làm 2 tầng (dựng API + chuyển client sang gọi API).
> Crystal Reports tốn thêm ~4 ngày (hạ tầng net48/x64 + 9 mẫu in) và buộc Client dùng .NET Framework 4.8.

---

### Phase 0 — Chốt quyết định thiết kế & phạm vi

**Việc cần làm**

- Chốt quyết định còn lại về phạm vi MVP/Full (D5); các quyết định về kiến trúc/tài khoản/phân quyền/khóa chính/xóa mềm/công cụ báo cáo đã chốt.
- Ghi lại quyết định vào `docs/quyet-dinh-thiet-ke.md` (ADR ngắn: bối cảnh, lựa chọn, lý do).
- Cập nhật docs 08/09 cho khớp các điểm đã chốt: gộp `TaiKhoan` vào `NguoiDung`,
  1 người dùng 1 vai trò, khóa chính `INT IDENTITY`, xóa mềm `DaXoa`.
  Riêng sơ đồ triển khai 3 tầng giữ nguyên.

**Đầu ra:** danh sách quyết định + phạm vi chốt.

**Điều kiện hoàn thành:** không còn câu hỏi mở về phạm vi; docs 08/09 đã cập nhật theo quyết định.

---

### Phase 1 — Tách solution 3 tầng, CSDL, xác thực, phân quyền, nhật ký

**1.0. Tái cấu trúc solution theo mô hình 3 tầng (giữ nguyên sơ đồ triển khai)**

- Tách thành 3 project trong `QuanLyBenhNhan.slnx`:
  - **`QuanLyBenhNhan.Client`** (WinForms, **`net48` + `x64`**): chỉ chứa View/Controller,
    lớp gọi API (`ApiClient`) và Crystal Reports; **không tham chiếu `Microsoft.Data.SqlClient`**,
    không có connection string. Bắt buộc `net48` vì Crystal Reports for Visual Studio chỉ hỗ trợ
    .NET Framework 4.5.2–4.8 (không chạy trên .NET 10).
  - **`QuanLyBenhNhan.Server`** (ASP.NET Core Web API, `net10.0`): REST API, chứa
    Repository/Service/DAL ADO.NET và chuỗi kết nối SQL Server; xử lý nghiệp vụ, xác thực,
    phân quyền, ghi nhật ký.
  - **`QuanLyBenhNhan.Shared`** (**`netstandard2.0`**): DTO/request/response dùng chung
    Client ↔ Server.
- Luồng: `Client → HTTP/REST (JSON) → Server → ADO.NET → SQL Server`.
- Xác thực bằng token (JWT hoặc session token): client gửi kèm khi gọi API; server kiểm tra
  quyền ở từng endpoint (không tin UI).
- Cấu hình địa chỉ server trong `appsettings`/file config của client (ví dụ
  `http://localhost:5080`); không hardcode trong code.
- Chuyển các module hiện có (`NguoiDung`, `VaiTro`, `NhatKyHoatDong`) sang Server;
  client chỉ còn View + gọi API.
- Cài **SAP Crystal Reports for Visual Studio SP40 (64-bit)** và spike xuất PDF từ một `.rpt`
  đơn giản với `DataTable` giả (M00) trước khi làm nghiệp vụ.
- Tạo script chạy: `dotnet run --project QuanLyBenhNhan.Server` rồi mở Client;
  hoặc cho Client tự khởi động server ở chế độ dev (tùy chọn).

**1.1. CSDL đầy đủ (`sql/schema.sql` + `sql/seed.sql`)**

- Nhóm danh mục: `Khoa`, `Phong`, `Giuong`, `DichVu`.
- Nhóm tiếp nhận/điều trị: `BenhNhan`, `LoaiDoiTuongThanhToan`, `PhieuNhapVien`,
  `DotDieuTri`, `PhieuXuatVien`, `PhieuThuTamUng`, `PhanGiuong`.
- Nhóm chi phí: `BangKeChiPhi`, `ChiTietBangKe`, `HoaDonVienPhi`.
- Nhóm quản trị: `NguoiDung` (có `MaVaiTro` FK, `DaXoa`, `DaXoaVaoThoiDiem`), `VaiTro`,
  `Quyen`, `VaiTroQuyen`, `NhatKyHoatDong`.
- Tất cả bảng nghiệp vụ dùng khóa chính `INT IDENTITY`; xóa mềm bằng `DaXoa BIT` +
  `DaXoaVaoThoiDiem`; khôi phục bằng `UPDATE ... SET DaXoa = 0`.
- Khóa ngoại, UNIQUE (CCCD, BHYT, tên đăng nhập, email, mã phòng/giường...), CHECK
  (tỷ lệ hưởng 0–1, số tiền ≥ 0, ngày ra ≥ ngày vào), index cho tìm kiếm.
- Script idempotent: chạy lại được (DROP/CREATE theo thứ tự hoặc `IF NOT EXISTS`).
- Seed: 5 vai trò mẫu, bộ quyền theo chức năng, tài khoản admin + tài khoản demo cho từng vai trò,
  vài khoa/phòng/giường/dịch vụ/loại ĐTTT mẫu.

**1.2. Xác thực & phiên đăng nhập**

- `XacThucNguoiDung`: `DangNhap(username, password)`, `DangXuat()`, `DoiMatKhau()`.
- Băm mật khẩu: PBKDF2 (salt ngẫu nhiên) hoặc bcrypt; lưu `MatKhauHash` + `Salt`.
- `PhienDangNhap` (singleton/static): `NguoiDungHienTai`, vai trò, tập quyền.
- `DangNhapView`: ô tên đăng nhập/mật khẩu, hiện/ẩn mật khẩu, thông báo lỗi, chỉ cho đăng nhập khi
  `DaXoa = 0`, cập nhật `LanDangNhapCuoi`, buộc đổi mật khẩu lần đầu nếu cờ = 1.
  Khóa tài khoản = set `DaXoa = 1`; khôi phục = set `DaXoa = 0`.
- Đăng xuất: xóa phiên, quay về đăng nhập; ghi nhật ký.

**1.3. Phân quyền**

- Bảng `Quyen` (mã quyền, tên, nhóm chức năng, hành động: xem/thêm/sửa/xóa/duyệt/in).
- `NguoiDung.MaVaiTro` (1 người dùng 1 vai trò); `VaiTroQuyen` (vai trò N–N quyền).
- `PermissionService` / `Authorizer`: `CoQuyen(maQuyen)`, `YeuCau(maQuyen)`.
- Ẩn/hiện menu theo quyền; chặn thao tác ở Controller/Service (không chỉ ẩn UI).
- Quy tắc an toàn: không tự khóa/xóa tài khoản đang đăng nhập; không tự bỏ quyền quản trị cuối cùng.

**1.4. Nhật ký hoạt động**

- `NhatKyHoatDongService.Ghi(hanhDong, doiTuong, metadata, ketQua)`.
- Gọi ở: đăng nhập/đăng xuất, thêm/sửa/xóa mềm, khóa/mở, lập/hủy phiếu, chốt bảng kê,
  lập/hủy hóa đơn, in/xuất báo cáo, xem nhật ký.
- Metadata JSON: dữ liệu trước/sau (với sửa), lý do hủy, mã đối tượng.
- Màn hình nhật ký: lọc thời gian/tài khoản/vai trò/hành động/đối tượng, phân trang, chỉ đọc.

**1.5. Khung giao diện**

- Sidebar nhóm: **Danh mục**, **Nghiệp vụ**, **Hệ thống**; ẩn theo quyền.
- Hiển thị người dùng + vai trò đang đăng nhập; nút Đăng xuất.
- Giữ nguyên quyết định bỏ dashboard trang chủ (chỉ hiển thị thông tin tài khoản nếu cần).

**Điều kiện hoàn thành**

- Tạo DB từ `schema.sql` + `seed.sql` trên máy sạch.
- Đăng nhập bằng 2 tài khoản khác vai trò → menu khác nhau.
- Thao tác thêm/sửa/xóa → có bản ghi nhật ký.
- Build 0 warning/0 error.

---

### Phase 2 — Danh mục & Bệnh nhân

**Module cần làm** (mỗi module đủ 4 lớp + view):

- `Khoa`: mã/tên/trưởng khoa/SĐT/mô tả/trạng thái; không xóa khi còn phòng.
- `Phong`: mã/tên/loại/khoa/sức chứa/trạng thái; không xóa khi còn giường/bệnh nhân.
- `Giuong`: mã/phòng/loại/giá/trạng thái; không xóa khi đang có bệnh nhân; kiểm tra sức chứa phòng.
- `DichVu`: mã/tên/đơn giá/đơn vị/trong phạm vi BHYT/trạng thái; không xóa khi đã dùng trong bảng kê.
- `LoaiDoiTuongThanhToan`: mã/tên/tỷ lệ hưởng (0–1)/cờ BHYT/mô tả/trạng thái.
- `BenhNhan`: họ tên, ngày sinh, giới tính, CCCD, BHYT, địa chỉ, SĐT, nghề nghiệp, dân tộc,
  người thân + SĐT; UNIQUE CCCD/BHYT; tìm theo mã/họ tên/CCCD/SĐT; xóa mềm chỉ khi chưa có đợt điều trị.

**Nâng cấp Người dùng**

- Xóa mềm/khôi phục bằng `DaXoa`; đổi mật khẩu; reset mật khẩu; gán 1 vai trò (`MaVaiTro`).
- Lọc/tìm kiếm; chặn xóa mềm tài khoản đang đăng nhập.

**Điều kiện hoàn thành**

- CRUD + tìm kiếm + validate + ràng buộc xóa cho từng module.
- Lỗi trùng mã/CCCD/BHYT hiển thị thông báo đúng.
- Mọi thao tác ghi nhật ký.

---

### Phase 3 — Nghiệp vụ nhập viện, điều trị và viện phí

**3.1. Phiếu nhập viện + Đợt điều trị + Phân giường**

- Lập phiếu: chọn bệnh nhân, khoa/phòng/giường trống, bác sĩ, loại ĐTTT, ghi chú.
- Transaction: tạo `PhieuNhapVien` + `DotDieuTri` (Đang điều trị) + `PhanGiuong` + cập nhật giường.
- Chặn: bệnh nhân đang có đợt mở, giường đã dùng, thiếu chỉ định/bắt buộc.
- Hủy phiếu: nhập lý do, giải phóng giường, đợt → Đã đóng; chặn nếu đã phát sinh dịch vụ/thanh toán.
- Danh sách/tìm kiếm theo mã, bệnh nhân, khoảng ngày, trạng thái.

**3.2. Đợt điều trị**

- Cập nhật ngày vào/ghi chú (chỉ khi Đang điều trị).
- Kết thúc: yêu cầu có phiếu xuất viện + bảng kê/hóa đơn/tạm ứng đã hoàn tất; đặt ngày ra,
  chuyển Đã ra viện, giải phóng giường, khóa hồ sơ.
- Tra cứu + xem chứng từ liên quan.

**3.3. Phiếu thu tạm ứng**

- Lập: chọn đợt đang điều trị, số tiền > 0, phương thức, ghi chú; cập nhật tổng tạm ứng.
- Hủy: chưa đối trừ; hoàn lại tổng tạm ứng; in phiếu.

**3.4. Phiếu xuất viện**

- Lập: bệnh nhân đang điều trị, ngày xuất viện ≥ ngày vào, chẩn đoán/tình trạng/hình thức/lời dặn.
- Xem/in; hủy khi chưa chốt bảng kê/lập hóa đơn.

**3.5. Bảng kê chi phí + chi tiết**

- Tổng hợp dịch vụ theo ngày/nhóm + tiền giường theo từng đoạn phân giường.
- Thêm/sửa dòng chi tiết; tính thành tiền; đánh dấu trong/ngoài phạm vi BHYT.
- Chốt bảng kê (khóa sửa); hủy bảng kê đã chốt khi chưa lập hóa đơn.

**3.6. Hóa đơn viện phí**

- Lập từ bảng kê đã chốt + tạm ứng; tính BHYT chi trả, bệnh nhân trả, còn thiếu.
- Ghi nhận thanh toán, trạng thái; hủy hóa đơn chưa quyết toán; in/xuất file.

**Điều kiện hoàn thành**

- Chạy end-to-end: tiếp nhận → nhập viện → tạm ứng → dịch vụ → xuất viện → chốt bảng kê →
  hóa đơn → kết thúc đợt.
- Các luồng hủy/hoàn tác đúng trạng thái, không mồ côi dữ liệu.
- Dùng transaction cho thao tác nhiều bảng.

---

### Phase 4 — Báo cáo thống kê, mẫu in Crystal Reports & hoàn thiện UI

- Báo cáo: nhập viện, xuất viện, thu viện phí, công suất giường; lọc ngày/tháng/năm.
- Hiển thị bảng tổng hợp; tổng hợp đúng với dữ liệu phiếu/bảng kê/hóa đơn.
- **Mẫu in/báo cáo dùng SAP Crystal Reports** (CR for VS SP40, 64-bit, chạy trong Client `net48`):
  phiếu nhập viện, phiếu xuất viện, phiếu thu tạm ứng, bảng kê chi phí, hóa đơn viện phí và
  4 báo cáo thống kê.
  - `.rpt` dùng **push data** (`ReportDocument.SetDataSource`) từ dữ liệu API; **không** nối
    trực tiếp SQL Server để giữ đúng kiến trúc 3 tầng.
  - Xem trước/in/xuất **PDF/Excel/Word**; ghi nhật ký khi in/xuất.
  - Cài CR runtime 64-bit trên máy demo; đóng gói hướng dẫn cài trong README.
- Hoàn thiện UI: layout thống nhất, trạng thái rỗng, loading, validate inline, phím tắt, DPI.
- Chỉ thêm dashboard nếu người dùng yêu cầu (hiện đã bỏ).

**Điều kiện hoàn thành:** số liệu báo cáo khớp truy vấn DB; các mẫu in hiển thị đúng;
xuất PDF/Excel mở được trên máy chỉ cài CR runtime 64-bit; không lỗi runtime.

---

### Phase 5 — Kiểm thử, tài liệu, demo

- Tạo project test (xUnit): validate Service, phân quyền, công thức viện phí, chuyển trạng thái.
- Test tích hợp (tùy chọn): chạy trên DB local với seed.
- Checklist test thủ công theo 18 UC + các ngoại lệ chính.
- Bổ sung báo cáo:
  - **Chương 3 — Triển khai:** kiến trúc thực tế, cấu trúc project, lớp chính, screenshot,
    cài đặt Crystal Reports runtime 64-bit và quy trình tạo mẫu in.
  - **Chương 4 — Kiểm thử/đánh giá:** môi trường, bảng test case/kết quả, hạn chế, hướng phát triển.
  - Kết luận, tài liệu tham khảo, phụ lục, bảng phân công.
- Cập nhật Chương 1–2 theo quyết định Phase 0 (tên DB, khóa chính, mô hình tài khoản/quyền).
- `README`: hướng dẫn tạo DB, seed, chạy app, tài khoản demo, kịch bản demo.

**Điều kiện hoàn thành:** build sạch, test pass, demo chạy theo script, báo cáo đủ chương.

---

## 3. Quyết định thiết kế (Phase 0)

| # | Câu hỏi | Quyết định | Trạng thái |
|---|---|---|---|
| D1 | Kiến trúc triển khai | **Giữ nguyên sơ đồ triển khai 3 tầng**: Client WinForms → Server REST (ASP.NET Core) → SQL Server; client không nối trực tiếp DB | Đã chốt |
| D2 | Tài khoản | **Gộp vào `NguoiDung`**; bổ sung `Salt`, `LanDangNhapCuoi`; dùng `DaXoa` thay `TrangThai` | Đã chốt |
| D3 | Phân quyền | **1 người dùng 1 vai trò** (`NguoiDung.MaVaiTro`); vẫn giữ `Quyen` + `VaiTroQuyen` | Đã chốt |
| D4 | Khóa chính nghiệp vụ | **`INT IDENTITY` cho mọi bảng nghiệp vụ**; sửa docs 09 | Đã chốt |
| D5 | Phạm vi | **MVP trước** (auth + danh mục + bệnh nhân + nhập/xuất viện + tạm ứng + bảng kê + hóa đơn + báo cáo cơ bản), rồi mở rộng | Cần chốt |
| D6 | Xóa mềm / khôi phục | **`DaXoa BIT` + `DaXoaVaoThoiDiem`**; khôi phục = `UPDATE ... SET DaXoa = 0` | Đã chốt |
| D7 | Công cụ báo cáo | **SAP Crystal Reports** cho mẫu in/báo cáo; Client buộc `net48` + `x64`; `.rpt` dùng push-data qua API, không nối SQL; phát hành kèm CR runtime 64-bit | Đã chốt |

> Khuyến nghị: chọn D5 = MVP. D1, D2, D3, D4, D6, D7 đã chốt theo yêu cầu.
> Với 6 thành viên, có thể chia Phase 2 theo module và Phase 3 theo nhóm chứng từ.

---

## 4. Definition of Done (mỗi module)

- [ ] Client không chứa chuỗi kết nối/SQL; mọi truy cập dữ liệu đi qua API của Server.
- [ ] Server đủ Model/DTO/Repository/Service/Controller; View nằm ở Client.
- [ ] Validate ở Service; thông báo lỗi tiếng Việt rõ ràng.
- [ ] Có ràng buộc xóa mềm theo nghiệp vụ; khôi phục bằng `DaXoa = 0`.
- [ ] Mọi thao tác ghi có nhật ký.
- [ ] Có tìm kiếm/lọc cơ bản; danh sách không tải quá lớn (phân trang nếu cần).
- [ ] Có test cho logic quan trọng (nếu thuộc Phase 5).
- [ ] Build 0 warning/0 error; không lỗi runtime khi mở form.
- [ ] Mẫu in/báo cáo (nếu có) dùng Crystal Reports push-data; in/xuất PDF/Excel chạy với runtime 64-bit.
- [ ] Docs/báo cáo cập nhật nếu có thay đổi so với đặc tả.

---

## 5. Rủi ro & cách giảm

| Rủi ro | Mức | Cách giảm |
|---|---|---|
| Scope 18 UC quá lớn | Cao | Làm MVP trước; chia module song song; cắt phần ít quan trọng nếu sát hạn |
| Dữ liệu liên kết nhiều bảng, dễ mồ côi | Cao | Dùng transaction; kiểm tra ràng buộc trước khi xóa/hủy; test luồng hủy |
| Auth/phân quyền làm muộn | Cao | Đưa vào Phase 1, không để cuối |
| Báo cáo lệch code | Trung bình | Chốt Phase 0; cập nhật docs mỗi khi đổi thiết kế |
| Dựng API 3 tầng tốn thời gian, dễ phát sinh lỗi kết nối | Trung bình | Dựng skeleton API + `ApiClient` sớm ở Phase 1; cấu hình URL server linh hoạt; test bằng Swagger/Postman |
| SHA-256 không salt | Trung bình | Đổi sang PBKDF2 ngay Phase 1 (DB đang trống) |
| Không có test | Trung bình | Test Service + luồng nghiệp vụ chính ở Phase 5 |
| Thời gian | Cao | Ưu tiên demo end-to-end; tài liệu viết song song |
| Crystal Reports chỉ chạy .NET Framework 4.8 | Cao | Client `net48` + `x64`; `Shared` `netstandard2.0`; spike xuất PDF ngay Phase 1 |
| Máy chấm/demo chưa cài CR runtime | Cao | Kèm `CRRuntime_64bit_13_0_*.msi` + hướng dẫn; test trên máy sạch |
| `.rpt` nối trực tiếp SQL Server | Trung bình | Dùng DataSet + `SetDataSource`; review `.rpt` không có connection string |
| Xung đột phiên bản CR (32/64-bit, SP cũ) | Trung bình | Thống nhất SP40 64-bit; gỡ runtime cũ trước khi cài |

---

## 6. Thứ tự bắt tay ngay (nếu chọn MVP)

1. Chốt D5, ghi `docs/quyet-dinh-thiet-ke.md` (D1–D4, D6, D7 đã chốt).
2. Tách solution thành `Client` (`net48`/x64) / `Server` (`net10.0`) / `Shared` (`netstandard2.0`);
   dựng API skeleton + `ApiClient`, chuyển `NguoiDung`/`VaiTro` sang Server, xác nhận client
   không còn kết nối DB trực tiếp.
3. **Spike Crystal Reports:** cài CR4VS SP40 64-bit, tạo 1 `.rpt` + `DataTable` giả, xuất PDF;
   chốt hạ tầng báo cáo trước khi làm nghiệp vụ.
4. Viết `sql/schema.sql` + `sql/seed.sql` đầy đủ; tạo DB sạch.
5. Làm auth + token + PBKDF2 + đăng nhập/đăng xuất.
6. Làm `Quyen`/`VaiTroQuyen` + gán 1 vai trò cho người dùng (`NguoiDung.MaVaiTro`) + ẩn menu theo quyền.
7. Làm `NhatKyHoatDongService` + màn hình nhật ký.
8. Làm `Khoa` → `Phong` → `Giuong` → `DichVu` → `LoaiDoiTuongThanhToan` → `BenhNhan`.
9. Làm `PhieuNhapVien` + `DotDieuTri` + `PhanGiuong`.
10. Làm `PhieuThuTamUng` → `PhieuXuatVien` → `BangKeChiPhi` → `HoaDonVienPhi`.
11. Làm mẫu in chứng từ (Crystal) song song; làm báo cáo thống kê + xuất PDF/Excel.
12. Test, bổ sung báo cáo, demo trên máy sạch.
