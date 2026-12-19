# Cấu trúc source hiện tại

> Đây là cấu trúc của code đang phát triển local: **một project WinForms đơn**.
> Sơ đồ triển khai 3 tầng (Client WinForms → Server REST → SQL Server) vẫn giữ nguyên;
> việc tách solution `Client` / `Server` / `Shared` nằm ở Phase 1, xem
> [Kế hoạch triển khai module](ke-hoach-modules.md#1-cấu-trúc-solution-đích).

## 1. Cây thư mục

```text
QuanLyBenhNhan/
├─ src/                              ← toàn bộ source
│  ├─ Program.cs                     ← entry point
│  ├─ App/                           ← logic nghiệp vụ + hạ tầng dữ liệu
│  │  ├─ Common/                     LoginSession, Role, PasswordHasher
│  │  ├─ Database/                   DatabaseConnection
│  │  └─ Modules/
│  │     ├─ NguoiDung/
│  │     ├─ XacThucNguoiDung/
│  │     ├─ PhanQuyenNguoiDung/
│  │     └─ NhatKyHoatDong/
│  └─ Winforms/                      ← chính là tầng View
│     └─ Modules/
│        ├─ NguoiDung/
│        ├─ XacThucNguoiDung/
│        ├─ PhanQuyenNguoiDung/
│        ├─ TrangChu/
│        └─ NhatKyHoatDong/          ← thêm form vào đây khi làm module
├─ sql/                              schema.sql (và seed.sql khi có)
├─ bin/, obj/                        thư mục sinh ra khi build
└─ QuanLyBenhNhan.csproj
```

Mỗi module logic trong `src/App/Modules/<Module>/` gồm:

```text
<Module>Model.cs
Dtos/
<Module>Repository.cs
<Module>Service.cs
<Module>Controller.cs
```

Mỗi module giao diện trong `src/Winforms/Modules/<Module>/` gồm trực tiếp:

```text
GiaoDien...Form.cs       (.Designer.cs, .resx)
QuanLy...UserControl.cs  (.Designer.cs, .resx)
Them...Form.cs           (.Designer.cs, .resx)
Sua...Form.cs            (.Designer.cs, .resx)
```

Không tạo thêm thư mục `Views/` bên dưới `Winforms/`: bản thân `Winforms/` đã là view.

## 2. Namespace

| Vị trí | Namespace |
|---|---|
| `src/App/Common` | `QuanLyBenhNhan.App.Common` |
| `src/App/Database` | `QuanLyBenhNhan.App.Database` |
| `src/App/Modules/<Module>` | `QuanLyBenhNhan.App.Modules.<Module>` |
| `src/App/Modules/<Module>/Dtos` | `QuanLyBenhNhan.App.Modules.<Module>.Dtos` |
| `src/Winforms/Modules/<Module>` | `QuanLyBenhNhan.Winforms.Modules.<Module>` |

`src/` chỉ là nơi chứa source vật lý; không đưa `src` vào namespace.

## 3. Quy ước code

- `Model` là object mapper, các field để nullable; truy vấn chọn cột nào thì map cột đó, cột không select để `null`.
- DTO đặt trong `Dtos/` của chính module đó.
- SQL chỉ nằm ở `Repository`; validate/nghiệp vụ ở `Service`; `Controller` điều phối; View không viết SQL.
- Mỗi module có một `<Module>Factory` để ráp `Repository → Service → Controller`; View chỉ gọi
  `<Module>Factory.CreateController()`, không tự `new` các lớp bên dưới.
- Tên Form/UserControl: `GiaoDien...Form`, `Them...Form`, `Sua...Form`, `QuanLy...UserControl`.
- 1 người dùng 1 vai trò; khóa chính `INT IDENTITY`; xóa mềm bằng `DaXoa` + `DaXoaVaoThoiDiem`.
- Không dùng folder `Properties/Resources` vì project hiện không dùng resource.
- `bin/` và `obj/` do build tạo, có thể xóa khi đóng ứng dụng rồi build lại.

## 4. Trạng thái triển khai

Hiện `DatabaseConnection` đang nối thẳng SQL Server local (`.\SQLEXPRESS`) để dev nhanh.
Đây là trạng thái trung gian. Khi sang Phase 1, phần `src/App` sẽ chuyển sang project
Server (API), còn `src/Winforms` là Client gọi API. **Sơ đồ triển khai 3 tầng không thay đổi.**
