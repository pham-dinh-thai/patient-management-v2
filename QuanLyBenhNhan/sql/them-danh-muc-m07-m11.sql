-- Chạy sau doi-khoa-sang-daxoa.sql nếu database đã tồn tại từ schema cũ.
-- Script chỉ tạo bảng khi chưa có, không xoá/sửa dữ liệu cũ.

IF OBJECT_ID(N'Phong', N'U') IS NULL
BEGIN
    CREATE TABLE Phong (
        MaPhong INT IDENTITY(1,1) PRIMARY KEY,
        MaKhoa INT NOT NULL FOREIGN KEY REFERENCES Khoa(MaKhoa),
        TenPhong NVARCHAR(100) NOT NULL,
        LoaiPhong NVARCHAR(50) NULL,
        SucChua INT NOT NULL DEFAULT 1 CHECK (SucChua > 0),
        DaXoa BIT NOT NULL DEFAULT 0,
        DaXoaVaoThoiDiem DATETIME2 NULL,
        NgayTao DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        NgaySua DATETIME2 NULL
    );
END;
GO

IF OBJECT_ID(N'Giuong', N'U') IS NULL
BEGIN
    CREATE TABLE Giuong (
        MaGiuong INT IDENTITY(1,1) PRIMARY KEY,
        MaPhong INT NOT NULL FOREIGN KEY REFERENCES Phong(MaPhong),
        TenGiuong NVARCHAR(50) NOT NULL,
        LoaiGiuong NVARCHAR(50) NULL,
        GiaGiuong DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (GiaGiuong >= 0),
        TrangThai NVARCHAR(20) NOT NULL DEFAULT N'Trống'
            CHECK (TrangThai IN (N'Trống', N'Đang dùng', N'Bảo trì')),
        DaXoa BIT NOT NULL DEFAULT 0,
        DaXoaVaoThoiDiem DATETIME2 NULL,
        NgayTao DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        NgaySua DATETIME2 NULL
    );
END;
GO

IF OBJECT_ID(N'DichVu', N'U') IS NULL
BEGIN
    CREATE TABLE DichVu (
        MaDichVu INT IDENTITY(1,1) PRIMARY KEY,
        TenDichVu NVARCHAR(200) NOT NULL,
        NhomDichVu NVARCHAR(100) NULL,
        DonViTinh NVARCHAR(50) NULL,
        DonGia DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (DonGia >= 0),
        TrongPhamViBHYT BIT NOT NULL DEFAULT 0,
        DaXoa BIT NOT NULL DEFAULT 0,
        DaXoaVaoThoiDiem DATETIME2 NULL,
        NgayTao DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        NgaySua DATETIME2 NULL
    );
END;
GO

IF OBJECT_ID(N'LoaiDoiTuongThanhToan', N'U') IS NULL
BEGIN
    CREATE TABLE LoaiDoiTuongThanhToan (
        MaLoai INT IDENTITY(1,1) PRIMARY KEY,
        TenLoai NVARCHAR(200) NOT NULL,
        TyLeHuong DECIMAL(5,4) NOT NULL DEFAULT 0 CHECK (TyLeHuong >= 0 AND TyLeHuong <= 1),
        LaBHYT BIT NOT NULL DEFAULT 0,
        MoTa NVARCHAR(500) NULL,
        DaXoa BIT NOT NULL DEFAULT 0,
        DaXoaVaoThoiDiem DATETIME2 NULL,
        NgayTao DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        NgaySua DATETIME2 NULL
    );
END;
GO

IF OBJECT_ID(N'BenhNhan', N'U') IS NULL
BEGIN
    CREATE TABLE BenhNhan (
        MaBenhNhan INT IDENTITY(1,1) PRIMARY KEY,
        HoTen NVARCHAR(150) NOT NULL,
        NgaySinh DATE NOT NULL,
        GioiTinh NVARCHAR(10) NULL CHECK (GioiTinh IN (N'Nam', N'Nữ', N'Khác')),
        SoCCCD NVARCHAR(20) NOT NULL UNIQUE,
        SoBHYT NVARCHAR(20) NULL,
        DiaChi NVARCHAR(300) NULL,
        SoDienThoai NVARCHAR(20) NULL,
        NgheNghiep NVARCHAR(150) NULL,
        DanToc NVARCHAR(50) NULL,
        NguoiThanLienHe NVARCHAR(150) NULL,
        SDTNguoiThan NVARCHAR(20) NULL,
        DaXoa BIT NOT NULL DEFAULT 0,
        DaXoaVaoThoiDiem DATETIME2 NULL,
        NgayTao DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        NgaySua DATETIME2 NULL
    );
END;
GO
