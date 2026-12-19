# Kế hoạch triển khai module (lập trình)

> Tài liệu này chi tiết hóa `docs/ke-hoach-trien-khai.md` thành kế hoạch code theo từng module.
> Áp dụng các quyết định đã chốt:
> - Kiến trúc **3 tầng**: Client WinForms → Server REST (ASP.NET Core) → SQL Server.
> - **1 người dùng 1 vai trò** (VaiTro 1 — N NguoiDung).
> - Khóa chính **`INT IDENTITY`** cho mọi bảng nghiệp vụ.
> - Xóa mềm bằng **`DaXoa BIT` + `DaXoaVaoThoiDiem`**; khôi phục = `DaXoa = 0`.
> - Phân quyền theo vai trò qua `Quyen` + `VaiTroQuyen`.
> - Làm **MVP chạy end-to-end trước**, sau đó mở rộng.
> - **Báo cáo/mẫu in dùng SAP Crystal Reports**, chạy trong Client .NET Framework 4.8 (x64).
> - Cấu trúc code hiện tại (local): [`docs/cau-truc-source.md`](cau-truc-source.md).

---

## 0. Cấu trúc source hiện tại (đang code)

```text
QuanLyBenhNhan/
├─ src/App/        ← Common, Database, Modules/<Module> (Model + Dtos + Repository + Service + Controller)
├─ src/Winforms/   ← Modules/<Module>/ chứa trực tiếp Form/UserControl, không có Views/
├─ sql/
├─ bin/, obj/
└─ QuanLyBenhNhan.csproj
```

Namespace hiện tại: `QuanLyBenhNhan.App.*` (logic) và `QuanLyBenhNhan.Winforms.*` (view).
Chi tiết cây thư mục và quy ước xem [`docs/cau-truc-source.md`](cau-truc-source.md).

Phần `## 1` dưới đây là **cấu trúc đích sau Phase 1** (Client/Server/Shared), giữ nguyên sơ đồ triển khai 3 tầng.

---

## 1. Cấu trúc solution đích

```
QuanLyBenhNhan.slnx
├─ QuanLyBenhNhan.Client        (WinForms, net48, x64 — bắt buộc cho Crystal Reports)
│  ├─ Program.cs
│  ├─ Common/ (ApiClient, PhienDangNhap, UiHelper, PermissionCodes)
│  ├─ Modules/
│  │  ├─ XacThuc/Views/ (DangNhapView, DoiMatKhauForm)
│  │  ├─ TrangChu/Views/ (TrangChuView)
│  │  ├─ <Module>/Views/ (QuanLyXUserControl, ThemXForm, SuaXForm...)
│  │  └─ ...
│  ├─ Reports/
│  │  ├─ Datasets/ReportDataSet.xsd   (DataSet định nghĩa field cho .rpt)
│  │  ├─ Templates/*.rpt              (mẫu in, Embedded Resource)
│  │  ├─ ReportService.cs             (map DTO → DataTable, set tham số, export)
│  │  └─ ReportViewerForm.cs          (CrystalReportViewer + nút In/PDF/Excel)
│  └─ App.config / appsettings.json (ServerUrl, thông tin bệnh viện)
│
├─ QuanLyBenhNhan.Server        (ASP.NET Core Web API, net10.0)
│  ├─ Program.cs
│  ├─ appsettings.json (ConnectionStrings, Jwt)
│  ├─ Common/ (ApiException, ErrorHandlingMiddleware, PasswordHasher, JwtService)
│  ├─ Database/ (DatabaseConnection, TransactionHelper)
│  └─ Modules/<Module>/
│     ├─ <Module>Model.cs
│     ├─ Dtos/ (CreateXDto, UpdateXDto, XFilterDto)
│     ├─ <Module>Repository.cs
│     ├─ <Module>Service.cs
│     └─ <Module>Controller.cs
│
└─ QuanLyBenhNhan.Shared        (netstandard2.0)
   ├─ Dtos/<Module>/...         (request/response dùng chung)
   └─ Common/ (PagedResult<T>, ApiError, PermissionCodes, Enums)
```

**Quy tắc phụ thuộc:**

- `Client` **không** tham chiếu `Microsoft.Data.SqlClient`, không có connection string.
- `Client` và `Server` cùng tham chiếu `Shared`; DTO không chứa logic.
- `Server` là nơi duy nhất truy cập SQL Server qua ADO.NET.
- View chỉ gọi `ApiClient`, không gọi Repository/Service trực tiếp.
- `Client` đích **`net48` + `x64`** vì SAP Crystal Reports for Visual Studio chỉ chạy trên
  .NET Framework 4.5.2–4.8; **không** dùng .NET 10 cho Client.
- `Shared` đích **`netstandard2.0`** để cả `net48` (Client) và `net10.0` (Server) tham chiếu được;
  DTO dùng class, tránh `record`/`required` để không phải thêm polyfill.
- Crystal Reports chỉ tham chiếu ở Client (`CrystalReports.Engine`, `CrystalReports.Shared`,
  `CrystalReports.Windows.Forms`); Server không cài report engine.

---

## 2. Quy ước chung

### 2.1. API

- Base route: `/api/<danh-tu-so-nhieu>` (ví dụ `/api/benh-nhan`, `/api/phieu-nhap-vien`).
- JSON camelCase; ngày giờ ISO-8601.
- Phân trang: `?page=1&pageSize=20` (mặc định 20, tối đa 100), trả `PagedResult<T>`.
- Tìm kiếm: `?keyword=...`; lọc: `?maKhoa=...&trangThai=...`.
- Lỗi dùng `ProblemDetails` + HTTP status:
  - `400` dữ liệu không hợp lệ (kèm `errors` theo trường),
  - `401` chưa đăng nhập/hết token,
  - `403` không có quyền,
  - `404` không tồn tại,
  - `409` vi phạm ràng buộc nghiệp vụ (trùng mã, đang được dùng, sai trạng thái).
- Thông báo lỗi trả về **tiếng Việt**, hiển thị nguyên văn ở Client.

### 2.2. Xác thực & phân quyền

- Đăng nhập trả JWT (HS256, hết hạn 8 giờ).
- Claims: `sub` (MaNguoiDung), `tenDangNhap`, `maVaiTro`, `quyen` (nhiều claim).
- Client lưu token trong bộ nhớ (`PhienDangNhap`), đính `Authorization: Bearer`.
- Server kiểm tra quyền ở **endpoint** bằng policy `[HasPermission("BENHNHAN_XEM")]`;
  không tin menu/UI.
- Mã quyền: `<CHUCNANG>_<HANHDONG>` với hành động `XEM`, `THEM`, `SUA`, `XOA`,
  `DUYET`, `IN`, `THANHTOAN`.

### 2.3. Xóa mềm & khôi phục

- Mọi bảng nghiệp vụ có `DaXoa BIT NOT NULL DEFAULT 0`, `DaXoaVaoThoiDiem DATETIME2 NULL`.
- `DELETE /api/x/{id}` = set `DaXoa = 1`, `DaXoaVaoThoiDiem = SYSDATETIME()`.
- `POST /api/x/{id}/khoi-phuc` = set `DaXoa = 0`, `DaXoaVaoThoiDiem = NULL`
  (kiểm tra trùng mã/unique trước khi khôi phục).
- Danh sách mặc định `WHERE DaXoa = 0`; màn hình quản trị có bộ lọc "Đã xóa".

### 2.4. Nhật ký

- `NhatKyHoatDong`: `MaNhatKy INT IDENTITY`, `ThoiDiemXayRa`, `MaNguoiDung`,
  `HanhDong`, `DoiTuongBiTacDong`, `Metadata` (JSON), `DiaChiIp`, `KetQua`.
- Ghi sau mỗi thao tác ghi: thêm/sửa/xóa mềm/khôi phục/khóa, lập/hủy/chốt chứng từ,
  thanh toán, in/xuất báo cáo, đăng nhập thành công/thất bại, đăng xuất.
- Ghi log **không** làm rollback nghiệp vụ; lỗi ghi log được nuốt và ghi file/console.

### 2.5. Transaction & tính toán

- Dùng transaction cho: lập/hủy phiếu nhập viện, kết thúc đợt điều trị, chốt bảng kê,
  lập/hủy/thanh toán hóa đơn.
- Tiền: `DECIMAL(18,2)`; làm tròn `MidpointRounding.AwayFromZero`.
- Ngày: so sánh theo ngày (`Date`) cho công thức giường; lưu `DATETIME2`.

### 2.6. Cấu trúc một module Server

1. `XModel` — đọc dữ liệu từ SqlDataReader.
2. `Dtos/CreateXDto`, `UpdateXDto`, `XFilterDto` — request.
3. `XRepository` — SQL, transaction, map model.
4. `XService` — validate + quy tắc nghiệp vụ + gọi audit.
5. `XController` — route, phân quyền, chuyển DTO ↔ Service.

### 2.7. Cấu trúc một module Client

1. `QuanLyXUserControl` — grid, tìm kiếm/lọc, nút thêm/sửa/xóa/khôi phục.
2. `ThemXForm`, `SuaXForm` — nhập liệu + validate hiển thị.
3. Form nghiệp vụ riêng cho chứng từ (lập phiếu, chốt bảng kê, thanh toán...).
4. Gọi `ApiClient`; bắt `ApiException` và hiện `MessageBox` tiếng Việt.

### 2.8. Báo cáo & Crystal Reports

**Ràng buộc kỹ thuật (đã kiểm tra 12/2026)**

- SAP Crystal Reports for Visual Studio **chỉ chạy trên .NET Framework 4.5.2–4.8**,
  không hỗ trợ .NET Core/.NET 5–10 và SAP không có kế hoạch nâng cấp.
- Bản **SP40 chỉ còn 64-bit** (32-bit runtime ngừng hỗ trợ sau 12/2025) → Client phải build `x64`.
- SDK/designer miễn phí, tích hợp Visual Studio 2022 (SP32+) / 2026 (SP40);
  runtime được phép phân phối kèm ứng dụng.
- Engine nhúng giới hạn ~3 request đồng thời — không ảnh hưởng app desktop 1 người dùng.

**Nguyên tắc thiết kế báo cáo**

- **Push model:** `.rpt` **không** chứa connection string, không kết nối SQL Server.
  Server trả dữ liệu qua API → Client map DTO sang `DataTable`/typed `DataSet` →
  `ReportDocument.SetDataSource(...)`. Như vậy vẫn giữ đúng kiến trúc 3 tầng và sơ đồ triển khai.
- Tham số báo cáo (`TuNgay`, `DenNgay`, `MaKhoa`, `TenBenhVien`, `NguoiLap`...) truyền bằng
  `ParameterFields`, không hardcode trong `.rpt`.
- Field của `.rpt` thiết kế dựa trên `Reports/Datasets/ReportDataSet.xsd`; DTO API và DataSet
  phải khớp tên/cột — chốt “hợp đồng dữ liệu báo cáo” sớm với Server.
- `.rpt` để **Embedded Resource** trong Client; nạp bằng `Assembly.GetManifestResourceStream`.
- Một form xem chung `ReportViewerForm` (CrystalReportViewer) + `ReportService` dùng lại cho mọi mẫu:
  xem trước, in, xuất **PDF/Excel/Word**, phóng to/thu nhỏ.
- Định dạng Việt Nam: `dd/MM/yyyy`, số tiền `#,##0 đ`, header có tên/địa chỉ/điện thoại bệnh viện,
  footer có số trang và chỗ ký.
- Mỗi lần in/xuất ghi nhật ký `IN`/`XUAT_BAO_CAO` kèm `maBaoCao`, tham số lọc.

**Danh sách mẫu in/báo cáo cần làm**

| # | Mẫu | Nguồn dữ liệu |
|---|---|---|
| 1 | Phiếu nhập viện | `GET /api/phieu-nhap-vien/{id}` |
| 2 | Phiếu xuất viện | `GET /api/phieu-xuat-vien/{id}` |
| 3 | Phiếu thu tạm ứng (2 liên) | `GET /api/phieu-thu-tam-ung/{id}` |
| 4 | Bảng kê chi phí | `GET /api/bang-ke/{id}` |
| 5 | Hóa đơn viện phí | `GET /api/hoa-don/{id}` |
| 6 | Báo cáo nhập viện | `GET /api/bao-cao/nhap-vien` |
| 7 | Báo cáo xuất viện | `GET /api/bao-cao/xuat-vien` |
| 8 | Báo cáo thu viện phí | `GET /api/bao-cao/thu-vien-phi` |
| 9 | Báo cáo công suất giường | `GET /api/bao-cao/cong-suat-giuong` |
| 10 | Danh sách bệnh nhân (tùy chọn) | `GET /api/benh-nhan` |

**Cài đặt & triển khai**

- Máy dev: cài **SAP Crystal Reports for Visual Studio SP40 (64-bit)**, thêm NuGet
  `CrystalReports.Engine`, `CrystalReports.Shared`, `CrystalReports.Windows.Forms` (13.0.4003)
  vào Client; đặt `<PlatformTarget>x64</PlatformTarget>`.
- Máy demo/máy khác: cài **CR runtime 64-bit** (`CRRuntime_64bit_13_0_*.msi`) trước khi chạy;
  đưa bước này vào README và checklist demo.
- Gỡ các bản runtime cũ trước khi cài để tránh xung đột phiên bản.

---

## 3. Danh mục module & thứ tự thực hiện

| ID | Module | Ưu tiên | Phụ thuộc | Người-ngày |
|---|---|---|---:|---:|
| M00 | Tách solution 3 tầng + ApiClient + khung lỗi | Bắt buộc | — | 2.0 |
| M01 | CSDL đầy đủ + seed | Bắt buộc | M00 | 2.0 |
| M02 | Đăng nhập / đăng xuất / đổi mật khẩu | Bắt buộc | M01 | 2.0 |
| M03 | Vai trò & phân quyền | Bắt buộc | M01, M02 | 2.5 |
| M04 | Nhật ký hoạt động | Bắt buộc | M01, M02 | 1.5 |
| M05 | Quản lý người dùng (nâng cấp) | Bắt buộc | M02, M03, M04 | 1.5 |
| M06 | Khoa | Cao | M01 | 0.5 |
| M07 | Phòng | Cao | M06 | 0.5 |
| M08 | Giường | Cao | M07 | 1.0 |
| M09 | Dịch vụ | Cao | M01 | 0.5 |
| M10 | Loại đối tượng thanh toán | Cao | M01 | 0.5 |
| M11 | Bệnh nhân | Bắt buộc | M01 | 1.5 |
| M12 | Phiếu nhập viện + Đợt điều trị + Phân giường | Bắt buộc | M06–M11 | 3.0 |
| M13 | Phiếu xuất viện | Bắt buộc | M12 | 1.5 |
| M14 | Phiếu thu tạm ứng | Bắt buộc | M12 | 1.0 |
| M15 | Bảng kê chi phí + chi tiết | Bắt buộc | M08, M09, M10, M12 | 2.5 |
| M16 | Hóa đơn viện phí | Bắt buộc | M14, M15 | 2.0 |
| M17 | Báo cáo thống kê (API + màn hình lọc) | Cao | M12–M16 | 1.5 |
| M18 | Hoàn thiện UI, kiểm thử, tài liệu | Bắt buộc | tất cả | 2.0 |
| M19 | Crystal Reports (mẫu in & báo cáo) | Bắt buộc | M13–M17, M00 | 4.0 |

**Tổng ~33,5 người-ngày.** Với 6 thành viên, chia song song theo nhóm dưới đây.

### Ánh xạ UC → module

| UC | Module |
|---|---|
| Đăng nhập, Đăng xuất | M02 |
| Quản lý người dùng | M05 |
| Phân quyền người dùng | M03 |
| Theo dõi nhật ký hoạt động | M04 |
| Quản lý bệnh nhân | M11 |
| Quản lý phiếu nhập viện (+ phân giường) | M12 |
| Quản lý đợt điều trị | M12 |
| Quản lý phiếu xuất viện | M13 |
| Quản lý phiếu thu tạm ứng | M14 |
| Quản lý bảng kê chi phí | M15 |
| Quản lý hóa đơn viện phí | M16 |
| Lập báo cáo thống kê | M17 + M19 |
| In phiếu nhập/xuất viện, phiếu thu, bảng kê, hóa đơn | M19 |
| Quản lý khoa / phòng / giường | M06 / M07 / M08 |
| Quản lý dịch vụ | M09 |
| Quản lý loại đối tượng thanh toán | M10 |

---

## 4. Chi tiết từng module

### M00 — Tách solution 3 tầng + ApiClient + khung lỗi

**Việc làm**

- Tạo 3 project `Client`, `Server`, `Shared`; cập nhật `QuanLyBenhNhan.slnx`.
- `Client` = `net48` + `x64`; `Shared` = `netstandard2.0`; `Server` = `net10.0`.
  Bật `LangVersion` mới nhưng **không** dùng `record`/`required` trong `Shared`.
- Với Client `net48` kiểu SDK-style: thêm reference `System.Windows.Forms`, `System.Drawing`,
  `System.Configuration` nếu template không tự sinh.
- Cài **SAP Crystal Reports for Visual Studio SP40 (64-bit)** trên máy dev; thêm NuGet
  `CrystalReports.Engine`, `CrystalReports.Shared`, `CrystalReports.Windows.Forms` cho Client.
- Spike: tạo 1 `.rpt` tối giản + `DataTable` giả, xuất thử PDF để xác nhận môi trường
  trước khi làm nghiệp vụ.
- Chuyển `NguoiDung`, `VaiTro`, `NhatKyHoatDong` hiện có sang Server (Repository/Service).
- Client: thêm `ApiClient` dùng `HttpClient` (singleton), `ApiException`, `PhienDangNhap`.
- Server: `ErrorHandlingMiddleware`, `ApiException`, cấu hình `appsettings` + Swagger.
- Bật CORS/Swagger cho dev; log request cơ bản.
- Chuyển connection string khỏi code cứng sang `appsettings.Development.json`.

**Đầu ra:** Client chạy được, gọi `GET /api/health` thành công; xuất được 1 PDF mẫu từ `.rpt`;
build 0 warning/0 error.

**Done:** không còn `Microsoft.Data.SqlClient` trong Client; không còn SQL trong View;
Crystal Reports render được với dữ liệu push từ `DataTable` (không cần kết nối DB).

---

### M01 — CSDL đầy đủ + seed

**Bảng & cột chính**

| Nhóm | Bảng | Cột chính |
|---|---|---|
| Danh mục | `Khoa` | MaKhoa (PK), TenKhoa, TruongKhoa, SoDienThoai, MoTa, DaXoa |
| | `Phong` | MaPhong (PK), MaKhoa (FK), TenPhong, LoaiPhong, SucChua, DaXoa |
| | `Giuong` | MaGiuong (PK), MaPhong (FK), TenGiuong, LoaiGiuong, GiaGiuong, TrangThai, DaXoa |
| | `DichVu` | MaDichVu (PK), TenDichVu, NhomDichVu, DonViTinh, DonGia, TrongPhamViBHYT, DaXoa |
| | `LoaiDoiTuongThanhToan` | MaLoai (PK), TenLoai, TyLeHuong (0–1), LaBHYT, MoTa, DaXoa |
| Tiếp nhận | `BenhNhan` | MaBenhNhan (PK), HoTen, NgaySinh, GioiTinh, SoCCCD (UQ), SoBHYT, DiaChi, SoDienThoai, NgheNghiep, DanToc, NguoiThanLienHe, SDTNguoiThan, DaXoa |
| | `PhieuNhapVien` | MaPhieuNhap (PK), MaBenhNhan (FK), MaDoiTuongThanhToan (FK), MaKhoa/MaPhong/MaGiuong, MaBacSi, NgayVao, LyDoVaoVien, ChanDoanSoBo, TrangThai, DaXoa |
| | `DotDieuTri` | MaDotDieuTri (PK), MaBenhNhan (FK), MaPhieuNhap (FK, UQ), MaPhieuXuat (FK, UQ, NULL), NgayVao, NgayRa, TrangThai, DaXoa |
| | `PhanGiuong` | MaPhanGiuong (PK), MaDotDieuTri (FK), MaGiuong (FK), NgayBatDau, NgayKetThuc, GhiChu |
| Xuất viện | `PhieuXuatVien` | MaPhieuXuat (PK), MaDotDieuTri (FK, UQ), NgayXuat, ChanDoanRaVien, TinhTrangRa, HinhThucRaVien, LoiDan, TrangThai, DaXoa |
| Tạm ứng | `PhieuThuTamUng` | MaPhieuThu (PK), MaDotDieuTri (FK), SoTien, NgayThu, HinhThucThanhToan, NguoiThu, GhiChu, TrangThai, DaXoa |
| Bảng kê | `BangKeChiPhi` | MaBangKe (PK), MaDotDieuTri (FK, UQ), NgayLap, TongTien, TrangThai, DaXoa |
| | `ChiTietBangKe` | MaChiTiet (PK), MaBangKe (FK), MaDichVu (FK), SoLuong, DonGia, ThanhTien, NgaySuDung, TrongPhamViBHYT, GhiChu |
| Hóa đơn | `HoaDonVienPhi` | MaHoaDon (PK), MaDotDieuTri (FK, UQ), MaBangKe (FK), TongChiPhi, BHYTTra, BenhNhanTra, DaTamUng, ConNo, NgayLap, TrangThai, DaXoa |
| Quản trị | `VaiTro` | MaVaiTro (PK), TenVaiTro, MoTa, DaXoa |
| | `Quyen` | MaQuyen (PK), MaQuyenCode (UQ), TenQuyen, NhomChucNang, HanhDong |
| | `VaiTroQuyen` | MaVaiTro (PK/FK), MaQuyen (PK/FK) |
| | `NguoiDung` | MaNguoiDung (PK), HoTenNguoiDung, TenDangNhap (UQ), MatKhauHash, Salt, Email (UQ), MaVaiTro (FK), DoiMatKhauLanDau, LanDangNhapCuoi, DaXoa, DaXoaVaoThoiDiem, NgayTao, NgaySua |
| | `NhatKyHoatDong` | MaNhatKy (PK), ThoiDiemXayRa, MaNguoiDung (FK, NULL), HanhDong, DoiTuongBiTacDong, Metadata, DiaChiIp, KetQua |

**Ràng buộc**

- UNIQUE: `TenDangNhap`, `Email`, `SoCCCD`; `MaPhieuNhap`/`MaPhieuXuat`/`MaBangKe`/`MaPhieuXuat` trong `DotDieuTri` là 1–1.
- CHECK: `TyLeHuong BETWEEN 0 AND 1`; `SoTien >= 0`; `DonGia >= 0`;
  `NgayRa >= NgayVao`; `NgayKetThuc >= NgayBatDau`; `TrongPhamViBHYT IN (0,1)`.
- FK có `ON DELETE NO ACTION` (xóa mềm ở tầng ứng dụng).
- Index: tên bệnh nhân, SĐT, CCCD; ngày vào/ra; trạng thái; `MaNguoiDung` trong nhật ký.

**Seed**

- 5 vai trò: `QuanTriVien`, `TiepNhan`, `BacSi`, `ThuNgan`, `BanQuanLy`.
- Bộ quyền theo nhóm chức năng; gán cho vai trò qua `VaiTroQuyen`.
- Tài khoản demo: `admin`, `tiepnhan`, `bacsi`, `thungan`, `banquanly` (mật khẩu `Demo@123`).
- 3 khoa, 6 phòng, 12 giường, 8 dịch vụ, 4 loại đối tượng thanh toán mẫu.

**Script:** `sql/schema.sql`, `sql/seed.sql`; chạy được trên DB sạch, có thể chạy lại.

**Done:** tạo DB từ script thành công; `SELECT` đủ bảng; seed đăng nhập được.

---

### M02 — Đăng nhập / đăng xuất / đổi mật khẩu

**Server**

- `POST /api/auth/dang-nhap` — `{ tenDangNhap, matKhau }` → `{ token, hoTen, maVaiTro, tenVaiTro, quyen[] }`.
- `POST /api/auth/dang-xuat` — ghi nhật ký, client xóa token.
- `POST /api/auth/doi-mat-khau` — `{ matKhauCu, matKhauMoi }`.
- Băm mật khẩu PBKDF2: salt 16 byte, hash 32 byte, 100.000 vòng, SHA-256; lưu Base64.
- Kiểm tra `DaXoa = 0`; cập nhật `LanDangNhapCuoi`; trả cờ `DoiMatKhauLanDau`.

**Quy tắc**

- Sai tên đăng nhập/mật khẩu → cùng một thông báo "Tên đăng nhập hoặc mật khẩu không chính xác".
- Tài khoản đã xóa mềm → "Tài khoản đã bị khóa hoặc không tồn tại".
- Mật khẩu mới ≥ 8 ký tự, có chữ và số; khác mật khẩu cũ.
- Ghi nhật ký đăng nhập thành công/thất bại (metadata có `tenDangNhap`, IP).

**Client**

- `DangNhapView`: ô tên đăng nhập/mật khẩu, hiện/ẩn mật khẩu, Enter để đăng nhập, hiện lỗi.
- `DoiMatKhauForm`: bắt buộc khi cờ `DoiMatKhauLanDau = 1`.
- Thành công → mở `TrangChuView`, nạp menu theo quyền.

**Done:** đăng nhập đúng/sai, khóa tài khoản, đổi mật khẩu, đăng xuất đều đúng; token hết hạn bị chặn.

---

### M03 — Vai trò & phân quyền

**Server**

- `GET /api/vai-tro` (kèm số người dùng), `POST`, `PUT /{id}`, `DELETE /{id}`, `POST /{id}/khoi-phuc`.
- `GET /api/quyen` (nhóm theo chức năng).
- `GET /api/vai-tro/{id}/quyen`, `PUT /api/vai-tro/{id}/quyen` — danh sách `maQuyen`.
- `[HasPermission("VAITRO_XEM")]`... trên từng endpoint.

**Quy tắc**

- Tên vai trò không trống, không trùng (trong các bản ghi chưa xóa).
- Không xóa vai trò đang có người dùng (`NguoiDung.MaVaiTro`) hoặc đang là vai trò duy nhất của admin cuối cùng.
- Cập nhật quyền áp dụng từ lần đăng nhập sau (token cũ giữ quyền cũ) — ghi rõ trong thông báo.

**Client**

- `QuanLyVaiTroUserControl`: grid vai trò + số người dùng; thêm/sửa/xóa mềm/khôi phục.
- `PhanQuyenForm`: cây quyền theo nhóm chức năng, checkbox; lưu theo vai trò.

**Done:** 2 tài khoản khác vai trò thấy menu khác nhau; gọi API trái quyền trả 403.

---

### M04 — Nhật ký hoạt động

**Server**

- `GET /api/nhat-ky?from=&to=&maNguoiDung=&hanhDong=&doiTuong=&page=&pageSize=`.
- Chỉ đọc; không có endpoint sửa/xóa.
- `NhatKyHoatDongService.Ghi(...)` dùng chung; repository có `Insert`.
- Sửa `NhatKyHoatDongModel.MaNhatKy` thành `int`, `MaNguoiDung` nullable, `DiaChiIp` nullable.

**Client**

- `QuanLyNhatKyUserControl`: bộ lọc thời gian/tài khoản/hành động/đối tượng, grid phân trang,
  nút "Xem chi tiết" hiển thị metadata JSON; chỉ đọc.

**Done:** mọi thao tác ghi ở M05–M16 sinh bản ghi; lọc đúng; không sửa/xóa được.

---

### M05 — Quản lý người dùng (nâng cấp)

**Server**

- `GET /api/nguoi-dung?keyword=&maVaiTro=&daXoa=&page=`.
- `POST`, `PUT /{id}`, `DELETE /{id}` (xóa mềm), `POST /{id}/khoi-phuc`.
- `POST /{id}/dat-lai-mat-khau` → mật khẩu tạm + bắt đổi lần đầu.
- `PUT /{id}/vai-tro` (hoặc nằm trong `PUT`).

**Quy tắc**

- Tên đăng nhập/email không trùng (kể cả bản ghi đã xóa — báo rõ).
- Không xóa mềm chính mình; không xóa admin cuối cùng.
- `UpdateNguoiDungDto` không cho đổi `TenDangNhap`/`MatKhau`.
- Mọi thao tác ghi nhật ký (che mật khẩu).

**Client**

- `QuanLyNguoiDungUserControl`: thêm/sửa/xóa mềm/khôi phục, reset mật khẩu, lọc vai trò/trạng thái.
- `ThemNguoiDungForm`, `SuaNguoiDungForm` cập nhật theo DTO mới.

**Done:** CRUD + khôi phục + reset mật khẩu; lỗi trùng hiển thị đúng; audit đầy đủ.

---

### M06 — Khoa

- Server: `GET /api/khoa?keyword=&daXoa=`, `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}`, `POST /{id}/khoi-phuc`.
- Quy tắc: tên không trống/trùng; không xóa mềm khi còn `Phong` chưa xóa.
- Client: `QuanLyKhoaUserControl`, `ThemKhoaForm`, `SuaKhoaForm`.
- Done: CRUD + tìm kiếm + ràng buộc xóa + audit.

### M07 — Phòng

- Server: `GET /api/phong?maKhoa=&keyword=`, CRUD + khôi phục.
- Quy tắc: thuộc khoa đang hoạt động; sức chứa > 0; không xóa khi còn giường/bệnh nhân.
- Client: `QuanLyPhongUserControl`, form thêm/sửa (combo khoa).
- Done: CRUD + lọc theo khoa + ràng buộc.

### M08 — Giường

- Server: `GET /api/giuong?maPhong=&trangThai=&keyword=`, CRUD + khôi phục,
  `GET /api/giuong-trong?maPhong=` (giường chưa có phân giường mở).
- Quy tắc: mã/ tên không trùng trong phòng; `GiaGiuong >= 0`; không xóa khi đang có
  `PhanGiuong` mở; kiểm tra sức chứa phòng khi thêm.
- Client: `QuanLyGiuongUserControl`, form thêm/sửa; hiển thị trạng thái trống/đang dùng.
- Done: CRUD + lọc + chặn xóa giường đang dùng.

### M09 — Dịch vụ

- Server: `GET /api/dich-vu?nhom=&keyword=`, CRUD + khôi phục.
- Quy tắc: đơn giá ≥ 0; không xóa khi đã có trong `ChiTietBangKe`.
- Client: `QuanLyDichVuUserControl`, form thêm/sửa (checkbox BHYT).
- Done: CRUD + lọc nhóm + ràng buộc.

### M10 — Loại đối tượng thanh toán

- Server: `GET /api/loai-doi-tuong-thanh-toan`, CRUD + khôi phục.
- Quy tắc: `TyLeHuong` 0–1; `LaBHYT` chỉ 0/1; không xóa khi đã dùng trong phiếu nhập viện.
- Client: `QuanLyLoaiDoiTuongThanhToanUserControl`, form thêm/sửa.
- Done: CRUD + validate tỷ lệ + ràng buộc.

### M11 — Bệnh nhân

- Server: `GET /api/benh-nhan?keyword=&page=`, `GET /{id}`, `POST`, `PUT /{id}`,
  `DELETE /{id}`, `POST /{id}/khoi-phuc`, `GET /api/benh-nhan/kiem-tra-trung?cccd=&bhyt=`.
- Quy tắc: họ tên bắt buộc; ngày sinh ≤ hôm nay; CCCD 9/12 số (nếu có); SĐT 10–11 số;
  UNIQUE CCCD/BHYT; không xóa khi có đợt điều trị đang mở; xóa mềm chỉ khi không còn đợt.
- Client: `QuanLyBenhNhanUserControl`, `ThemBenhNhanForm`, `SuaBenhNhanForm`,
  tìm theo mã/họ tên/CCCD/SĐT; xem lịch sử đợt điều trị (tab hoặc form chi tiết).
- Done: CRUD + tìm kiếm + chống trùng + ràng buộc + audit.

---

### M12 — Phiếu nhập viện + Đợt điều trị + Phân giường

> Gộp "Phân giường" vào UC lập phiếu nhập viện (theo docs 07).

**Server**

- `GET /api/phieu-nhap-vien?keyword=&from=&to=&trangThai=&page=`, `GET /{id}`.
- `POST /api/phieu-nhap-vien` — tạo phiếu + đợt + phân giường (transaction).
- `PUT /api/phieu-nhap-vien/{id}` — chỉ khi đợt đang điều trị, chưa phát sinh dịch vụ/thanh toán.
- `POST /api/phieu-nhap-vien/{id}/huy` — lý do; đóng phân giường, đợt → `DaDong`.
- `GET /api/dot-dieu-tri?...`, `GET /{id}`, `PUT /{id}`, `POST /{id}/ket-thuc`.
- `POST /api/dot-dieu-tri/{id}/chuyen-giuong` — đóng phân giường cũ, mở phân giường mới.

**Quy tắc**

- Bệnh nhân không có đợt đang mở; giường trống và thuộc đúng phòng/khoa.
- Ngày vào không trước ngày sinh; loại đối tượng thanh toán đang hoạt động.
- Tạo: `PhieuNhapVien` + `DotDieuTri(Đang điều trị)` + `PhanGiuong(NgayKetThuc = NULL)`.
- Hủy: chặn nếu đã có `ChiTietBangKe`, `PhieuThuTamUng`, `HoaDon`; nếu hợp lệ thì
  đóng phân giường, đợt → `DaDong`, phiếu → `DaHuy`.
- Kết thúc đợt: bắt buộc có `PhieuXuatVien` chưa hủy; bảng kê/hóa đơn (nếu có) đã chốt/thanh toán;
  đặt `NgayRa`, trạng thái `DaRaVien`, đóng phân giường.
- Chỉ `DangDieuTri` mới được sửa/kết thúc.

**Client**

- `QuanLyPhieuNhapVienUserControl`: danh sách + lọc + nút lập/hủy/xem.
- `LapPhieuNhapVienForm`: chọn bệnh nhân, khoa → phòng → giường trống, bác sĩ, loại ĐTTT.
- `QuanLyDotDieuTriUserControl`: danh sách đợt, cập nhật, chuyển giường, kết thúc.
- `ChonBenhNhanForm` dùng chung (tìm nhanh).

**Done:** end-to-end tiếp nhận → nhập viện → đợt đang điều trị → chuyển giường → hủy/kết thúc;
không mồ côi dữ liệu; audit + transaction.

---

### M13 — Phiếu xuất viện

**Server**

- `GET /api/phieu-xuat-vien?maDotDieuTri=&from=&to=`, `GET /{id}`.
- `POST /api/phieu-xuat-vien` — `{ maDotDieuTri, ngayXuat, chanDoanRaVien, tinhTrangRa, hinhThucRaVien, loiDan }`.
- `PUT /{id}`, `POST /{id}/huy`.

**Quy tắc**

- Đợt đang điều trị, chưa có phiếu xuất chưa hủy.
- `NgayXuat >= NgayVao`; không trước hôm nay quá 1 ngày (tùy chọn cấu hình).
- Hủy khi chưa chốt bảng kê/lập hóa đơn; đợt vẫn `DangDieuTri`.
- In phiếu (Client) bằng mẫu Crystal Reports ở M19 — ghi nhật ký `IN`.

**Client**

- `LapPhieuXuatVienForm`, `QuanLyPhieuXuatVienUserControl`, `XemPhieuXuatVienForm`
  (nút In gọi `ReportViewerForm` của M19).

**Done:** lập/xem/in/hủy đúng trạng thái; ràng buộc với bảng kê/hóa đơn.

---

### M14 — Phiếu thu tạm ứng

- Server: `GET /api/phieu-thu-tam-ung?maDotDieuTri=`, `POST`, `POST /{id}/huy`, `GET /{id}`.
- Quy tắc: đợt `DangDieuTri`; `SoTien > 0`; không vượt hạn mức cấu hình (tùy chọn);
  hủy khi chưa đối trừ vào hóa đơn; tổng tạm ứng = tổng phiếu chưa hủy.
- Client: `LapPhieuThuTamUngForm`, `QuanLyPhieuThuTamUngUserControl`; in phiếu 2 liên qua M19.
- Done: lập/hủy/in; tổng tạm ứng cập nhật đúng; audit.

---

### M15 — Bảng kê chi phí + chi tiết

**Server**

- `GET /api/bang-ke?maDotDieuTri=`, `GET /{id}` (kèm chi tiết).
- `POST /api/bang-ke` — `{ maDotDieuTri }`: tổng hợp dịch vụ + tiền giường, tạo bảng kê `DangLap`.
- `POST /{id}/chi-tiet` — `{ maDichVu, soLuong, ngaySuDung, ghiChu }` (đơn giá lấy từ `DichVu`).
- `PUT /{id}/chi-tiet/{maChiTiet}`, `DELETE /{id}/chi-tiet/{maChiTiet}`.
- `POST /{id}/chot` — khóa sửa, trạng thái `DaChot`.
- `POST /{id}/huy` — chỉ khi chưa có hóa đơn; trạng thái `DaHuy`.

**Quy tắc**

- Chỉ đợt `DangDieuTri` hoặc vừa `DaRaVien` trong ngày được lập/sửa.
- Tiền giường: mỗi đoạn `PhanGiuong` → số ngày × `GiaGiuong` (theo công thức docs 02 mục 2.2.1);
  tránh trùng dòng khi chốt lại.
- `ThanhTien = SoLuong * DonGia`; `TrongPhamViBHYT` lấy từ `DichVu` tại thời điểm thêm.
- Chốt: không cho thêm/sửa/xóa chi tiết; tổng tiền lưu vào `BangKeChiPhi.TongTien`.
- Hủy: chỉ trước khi lập hóa đơn.

**Client**

- `QuanLyBangKeUserControl`: chọn đợt, hiển thị chi tiết, thêm/sửa/xóa dòng, chốt/hủy.
- `LapBangKeForm`, `ThemChiTietBangKeForm` (chọn dịch vụ, số lượng, ngày); in bảng kê qua M19.

**Done:** bảng kê đúng tiền giường + dịch vụ; chốt khóa sửa; hủy đúng điều kiện; audit.

---

### M16 — Hóa đơn viện phí

**Server**

- `GET /api/hoa-don?maDotDieuTri=&from=&to=&trangThai=`, `GET /{id}`.
- `POST /api/hoa-don` — `{ maBangKe }`: tạo từ bảng kê `DaChot` + tạm ứng.
- `POST /{id}/thanh-toan` — `{ soTien, hinhThuc }`.
- `POST /{id}/huy` — chỉ khi chưa thanh toán.

**Quy tắc**

- Bảng kê phải `DaChot`, chưa có hóa đơn chưa hủy.
- `TongChiPhi` = tổng chi tiết; `BHYTTra` = tổng phần trong phạm vi × `TyLeHuong` của loại ĐTTT;
  `BenhNhanTra = TongChiPhi - BHYTTra`; `DaTamUng` = tổng phiếu tạm ứng chưa hủy;
  `ConNo = max(0, BenhNhanTra - DaTamUng)`.
- Trạng thái: `ChuaThanhToan` → `ThanhToanMotPhan` → `DaThanhToan`; hủy `DaHuy` khi chưa thu tiền.
- Thanh toán không vượt `ConNo`; ghi nhật ký.

**Client**

- `LapHoaDonForm`: xem bảng kê, tạm ứng, BHYT, số phải trả; xác nhận lập.
- `QuanLyHoaDonUserControl`: danh sách, xem chi tiết, thanh toán, hủy, in/xuất PDF
  bằng mẫu Crystal Reports (M19).

**Done:** tính đúng BHYT/tạm ứng/còn nợ; thanh toán cập nhật trạng thái; hủy đúng; audit.

---

### M17 — Báo cáo thống kê

- Server:
  - `GET /api/bao-cao/nhap-vien?from=&to=&maKhoa=`
  - `GET /api/bao-cao/xuat-vien?from=&to=&maKhoa=`
  - `GET /api/bao-cao/thu-vien-phi?from=&to=`
  - `GET /api/bao-cao/cong-suat-giuong?from=&to=&maKhoa=`
- Quy tắc: `from <= to`; số liệu lấy từ phiếu/bảng kê/hóa đơn đã chốt (không tính bản ghi hủy).
- Công suất giường = tổng ngày-giường sử dụng / (số giường hoạt động × số ngày).
- Client: `BaoCaoUserControl` với tab/filter + grid tổng hợp + biểu đồ (tùy chọn);
  nút "Xem/In" và "Xuất PDF/Excel" gọi mẫu Crystal Reports ở M19; ghi nhật ký khi in/xuất.
- Done: số liệu khớp truy vấn DB; mẫu báo cáo hiển thị đúng; xuất file mở được; lọc đúng.

---

### M18 — Hoàn thiện UI, kiểm thử, tài liệu

- Menu nhóm: **Danh mục**, **Nghiệp vụ**, **Hệ thống**; ẩn theo quyền; hiển thị user/vai trò + đăng xuất.
- Trạng thái rỗng, loading, validate inline, phím tắt (Ctrl+S, Esc), DPI, căn chỉnh layout.
- Test project `QuanLyBenhNhan.Tests`:
  - Unit: validator, công thức tiền giường/BHYT/hóa đơn, chuyển trạng thái.
  - Integration: đăng nhập, phân quyền, luồng nhập viện → xuất viện → hóa đơn trên DB test.
- Checklist test thủ công 18 UC + ngoại lệ chính.
- Cập nhật README: cách chạy Server/Client, tạo DB/seed, tài khoản demo, kịch bản demo.
- Bổ sung báo cáo Chương 3–4 (triển khai, kiểm thử) — tách việc.

---

### M19 — Crystal Reports (mẫu in & báo cáo)

**Mục tiêu:** thay toàn bộ chức năng in/xuất báo cáo bằng SAP Crystal Reports, dùng dữ liệu
push từ API, không để `.rpt` nối trực tiếp SQL Server.

**Client — hạ tầng báo cáo**

- `Reports/Datasets/ReportDataSet.xsd`: typed DataSet định nghĩa đúng cột cho từng mẫu
  (khớp DTO API); dùng làm nguồn field khi thiết kế `.rpt`.
- `Reports/ReportCatalog.cs`: danh mục mẫu (mã, tên file `.rpt`, loại dữ liệu, quyền `IN`).
- `ReportService`:
  - `LoadTemplate(string maBaoCao)` từ Embedded Resource;
  - `BuildDataTable<T>(IEnumerable<T> rows)` / map DTO → DataSet;
  - `SetParameters(...)`; `Show(owner, ...)`; `Export(maBaoCao, dinhDang, path)`;
  - `ExportFormatType.PortableDocFormat | Excel | WordDoc`.
- `ReportViewerForm` (dùng chung): `CrystalReportViewer`, nút In, Xuất PDF/Excel/Word,
  làm mới, đóng; bắt lỗi thiếu runtime và báo tiếng Việt.
- `App.config`: binding redirect cho assembly Crystal nếu VS sinh ra; giữ `PlatformTarget = x64`;
  cấu hình header/footer (tên bệnh viện, địa chỉ, điện thoại, logo).
- Mọi lần in/xuất gọi `POST /api/nhat-ky` (hoặc service log phía Server) với `HanhDong = IN`,
  `Metadata` gồm `maBaoCao`, tham số lọc.

**Mẫu `.rpt` cần hoàn thành**

| Mã | Mẫu | Ghi chú layout |
|---|---|---|
| `PHIEU_NHAP_VIEN` | Phiếu nhập viện | A5/A4 dọc, thông tin BN + khoa/phòng/giường + bác sĩ |
| `PHIEU_XUAT_VIEN` | Phiếu xuất viện | Chẩn đoán, tình trạng, hình thức ra viện, lời dặn |
| `PHIEU_THU_TAM_UNG` | Phiếu thu tạm ứng | 2 liên, số tiền bằng chữ, người thu |
| `BANG_KE_CHI_PHI` | Bảng kê chi phí | Nhóm theo ngày/dịch vụ, tổng cộng |
| `HOA_DON_VIEN_PHI` | Hóa đơn viện phí | BHYT trả/bệnh nhân trả/tạm ứng/còn nợ |
| `BC_NHAP_VIEN` | Báo cáo nhập viện | Nhóm theo khoa, cột số lượng, khoảng ngày |
| `BC_XUAT_VIEN` | Báo cáo xuất viện | Nhóm theo khoa/tháng |
| `BC_THU_VIEN_PHI` | Báo cáo thu viện phí | Tổng thu, BHYT, bệnh nhân trả |
| `BC_CONG_SUAT_GIUONG` | Báo cáo công suất giường | Ngày-giường, tỷ lệ %, theo khoa |

**Quy ước trình bày**

- Ngày `dd/MM/yyyy`; tiền `#,##0 đ`; căn phải cột số.
- Header: tên bệnh viện, địa chỉ, điện thoại, tiêu đề mẫu; Footer: `Trang X / Y`, ngày in, người lập.
- Không hiển thị mật khẩu/token trong tham số hay metadata.

**Kiểm thử & bàn giao**

- Test từng mẫu với dữ liệu thật + dữ liệu rỗng + nhiều trang.
- Test in máy in thật (hoặc PDF), xuất Excel mở được, tiếng Việt không lỗi font.
- Test trên máy **chưa từng cài** gì: chỉ cài CR runtime 64-bit theo README → chạy được.
- Ghi README: link tải CR4VS SP40 + runtime, thứ tự cài, lỗi thường gặp (sai bit, thiếu runtime,
  xung đột phiên bản cũ).
- **Done:** 9 mẫu chạy đúng; in/xuất PDF/Excel OK; `.rpt` không có connection string;
  log đầy đủ; demo trên máy sạch thành công.

---

## 5. Lịch & phân công (6 thành viên)

| Sprint | Thời lượng | Nội dung | Phụ trách chính |
|---|---|---|---|
| S0 | 3 ngày | M00 + M01: tách solution, schema/seed, API skeleton | Cả nhóm + 1 dev hạ tầng |
| S1 | 5 ngày | M02, M03, M04, M05 | Dev A |
| S2 | 5 ngày | M06, M07, M08, M09, M10, M11 | Dev B + Dev C |
| S3 | 6 ngày | M12, M13, M14 | Dev D + Dev E |
| S4 | 5 ngày | M15, M16 + mẫu in Crystal cho chứng từ | Dev E + Dev D + Dev F |
| S5 | 5 ngày | M17 + M19 (báo cáo thống kê), M18, test, tài liệu, demo | Dev F + cả nhóm |

**Nguyên tắc phối hợp**

- Chốt DTO/API trước khi làm song song Client/Server (dùng `Shared`).
- Mỗi module tạo nhánh riêng; review chéo trước khi merge.
- S0 phải xong schema trước khi bắt đầu S1–S2.
- M12 là điểm nghẽn: ưu tiên xong sớm để M13–M16 chạy song song.
- **Spike Crystal Reports ở S0** để chốt môi trường (net48, x64, runtime 64-bit) trước khi
  các mẫu in phụ thuộc vào nó.

---

## 6. Checklist chung cho mỗi module

- [ ] Đủ Model/DTO/Repository/Service/Controller (Server) và View (Client).
- [ ] API có phân quyền, validate, thông báo lỗi tiếng Việt.
- [ ] Client không chứa SQL/connection string; gọi qua `ApiClient`.
- [ ] Xóa mềm/khôi phục đúng; kiểm tra ràng buộc trước khi xóa.
- [ ] Thao tác ghi có nhật ký (không log mật khẩu/token).
- [ ] Có tìm kiếm/lọc/phân trang cho danh sách lớn.
- [ ] Transaction cho thao tác nhiều bảng.
- [ ] Swagger/Postman cập nhật endpoint mới.
- [ ] Build 0 warning/0 error; chạy thử luồng chính + ngoại lệ.
- [ ] Mẫu in/báo cáo dùng Crystal Reports; `.rpt` chỉ nhận push-data, không có connection string.
- [ ] In và xuất PDF/Excel chạy trên máy đã cài CR runtime 64-bit.
- [ ] Cập nhật tài liệu/báo cáo nếu thay đổi so với đặc tả.

### Test tối thiểu theo nhóm

| Nhóm | Test |
|---|---|
| Auth | đăng nhập đúng/sai, tài khoản xóa mềm, token hết hạn, đổi mật khẩu |
| Phân quyền | menu theo vai trò, gọi API trái quyền 403 |
| Danh mục | CRUD, trùng mã, xóa khi đang được dùng |
| Bệnh nhân | trùng CCCD/BHYT, xóa khi có đợt mở |
| Nhập viện | giường đã dùng, bệnh nhân có đợt mở, hủy khi đã phát sinh |
| Viện phí | tiền giường nhiều đoạn, BHYT, tạm ứng, còn nợ, hủy |
| Báo cáo | số liệu khớp, lọc ngày, xuất file |
| Crystal Reports | xem/in/xuất PDF-Excel; dữ liệu khớp API; `.rpt` không nối DB; chạy trên máy chỉ có runtime 64-bit |
| Nhật ký | ghi đủ thao tác, lọc, không sửa/xóa |

---

## 7. Rủi ro & cách giảm

| Rủi ro | Cách giảm |
|---|---|
| Dựng API 3 tầng tốn thời gian | Làm M00 sớm, chốt DTO/route trước; dùng Swagger để test |
| Lệch DTO giữa Client/Server | Để DTO trong `Shared`, một nguồn duy nhất |
| Nghiệp vụ viện phí sai | Viết test cho công thức trước khi làm UI; đối chiếu docs 02 |
| Dữ liệu mồ côi khi hủy | Transaction + kiểm tra ràng buộc + test luồng hủy |
| Token chứa quyền cũ | Ghi rõ "áp dụng lần đăng nhập sau"; hoặc kiểm tra quyền DB mỗi request |
| Client buộc dùng .NET Framework 4.8 cho Crystal Reports | Tách `Shared` `netstandard2.0`; không kéo thư viện chỉ hỗ trợ .NET 10 vào Client; chốt sớm ở M00 |
| Máy demo/chấm chưa cài CR runtime | Đóng gói `CRRuntime_64bit_13_0_*.msi`; test trên máy sạch; build x64 |
| `.rpt` vô tình nối trực tiếp SQL Server | Luôn dùng DataSet + `SetDataSource`; review `.rpt` không có connection; dữ liệu chỉ qua API |
| Lệch phiên bản CR (SP39 32-bit / SP40 64-bit) | Thống nhất SP40 64-bit; gỡ bản cũ trước khi cài |
| Thiếu thời gian | Ưu tiên MVP (M00–M18); mẫu báo cáo nâng cao làm sau |

---

## 8. Bắt đầu ngay

1. Tạo 3 project + `ApiClient` + `GET /api/health` (M00); Client `net48/x64`, `Shared` `netstandard2.0`.
2. **Spike Crystal Reports:** cài CR4VS SP40 64-bit, tạo 1 `.rpt` + DataTable giả, xuất PDF thành công.
3. Viết `sql/schema.sql` + `sql/seed.sql`, tạo DB sạch (M01).
4. Làm M02 → M03 → M04 → M05.
5. Làm song song M06–M11.
6. Làm M12 → M13/M14 → M15 → M16.
7. Làm mẫu in chứng từ (M19) song song với M13–M16.
8. Làm M17 + M19 (báo cáo thống kê) → M18 → test → demo.
