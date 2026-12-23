USE QuanLyBenhNhan;
GO
SET QUOTED_IDENTIFIER ON;
GO

-- Migration M13: them DotDieuTri, PhanGiuong, PhieuXuatVien va cac bang chung tu vien phí
-- cho M14-M16; dong bo du lieu cu tu PhieuNhapVien. Co the chay lai nhieu lan.
-- Chay: sqlcmd -S .\SQLEXPRESS -d QuanLyBenhNhan -E -C -f 65001 -i QuanLyBenhNhan\sql\migration-m13.sql
-- Luu y: khi dung sqlcmd thao tac truc tiep tren cac bang co filtered unique index
-- can SET QUOTED_IDENTIFIER ON; truoc lenh.

IF OBJECT_ID('DotDieuTri', 'U') IS NULL
BEGIN
    CREATE TABLE DotDieuTri (
        MaDotDieuTri INT IDENTITY(1,1) PRIMARY KEY,
        MaBenhNhan INT NOT NULL FOREIGN KEY REFERENCES BenhNhan(MaBenhNhan),
        MaPhieuNhap INT NOT NULL FOREIGN KEY REFERENCES PhieuNhapVien(MaPhieuNhapVien),
        MaPhieuXuat INT NULL,
        NgayVao DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        NgayRa DATETIME2 NULL,
        TrangThai NVARCHAR(30) NOT NULL DEFAULT N'Đang điều trị'
            CHECK (TrangThai IN (N'Đang điều trị', N'Đã ra viện', N'Đã đóng')),
        DaXoa BIT NOT NULL DEFAULT 0,
        DaXoaVaoThoiDiem DATETIME2 NULL,
        NgayTao DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        NgaySua DATETIME2 NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UQ_DotDieuTri_PhieuNhap')
BEGIN
    CREATE UNIQUE INDEX UQ_DotDieuTri_PhieuNhap
        ON DotDieuTri(MaPhieuNhap) WHERE DaXoa = 0;
END
GO

IF OBJECT_ID('PhanGiuong', 'U') IS NULL
BEGIN
    CREATE TABLE PhanGiuong (
        MaPhanGiuong INT IDENTITY(1,1) PRIMARY KEY,
        MaDotDieuTri INT NOT NULL FOREIGN KEY REFERENCES DotDieuTri(MaDotDieuTri),
        MaGiuong INT NOT NULL FOREIGN KEY REFERENCES Giuong(MaGiuong),
        NgayBatDau DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        NgayKetThuc DATETIME2 NULL,
        GhiChu NVARCHAR(MAX) NULL,
        DaXoa BIT NOT NULL DEFAULT 0,
        DaXoaVaoThoiDiem DATETIME2 NULL,
        NgayTao DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        NgaySua DATETIME2 NULL
    );
END
GO

IF OBJECT_ID('PhieuXuatVien', 'U') IS NULL
BEGIN
    CREATE TABLE PhieuXuatVien (
        MaPhieuXuatVien INT IDENTITY(1,1) PRIMARY KEY,
        MaDotDieuTri INT NOT NULL FOREIGN KEY REFERENCES DotDieuTri(MaDotDieuTri),
        MaBacSi INT NOT NULL FOREIGN KEY REFERENCES NguoiDung(MaNguoiDung),
        NgayXuatVien DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        ChanDoanRaVien NVARCHAR(255) NOT NULL,
        TinhTrangRaVien NVARCHAR(100) NOT NULL,
        HinhThucRaVien NVARCHAR(50) NOT NULL
            CHECK (HinhThucRaVien IN (N'Ra viện', N'Chuyển viện', N'Xin về', N'Tử vong')),
        LoiDan NVARCHAR(MAX) NULL,
        DaHuy BIT NOT NULL DEFAULT 0,
        DaHuyVaoThoiDiem DATETIME2 NULL,
        LyDoHuy NVARCHAR(255) NULL,
        NgayTao DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        NgaySua DATETIME2 NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UQ_PhieuXuatVien_DotDieuTriHieuLuc')
BEGIN
    CREATE UNIQUE INDEX UQ_PhieuXuatVien_DotDieuTriHieuLuc
        ON PhieuXuatVien(MaDotDieuTri) WHERE DaHuy = 0;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_DotDieuTri_PhieuXuat')
BEGIN
    ALTER TABLE DotDieuTri ADD CONSTRAINT FK_DotDieuTri_PhieuXuat
        FOREIGN KEY (MaPhieuXuat) REFERENCES PhieuXuatVien(MaPhieuXuatVien);
END
GO

IF OBJECT_ID('PhieuThuTamUng', 'U') IS NULL
BEGIN
    CREATE TABLE PhieuThuTamUng (
        MaPhieuThu INT IDENTITY(1,1) PRIMARY KEY,
        MaDotDieuTri INT NOT NULL FOREIGN KEY REFERENCES DotDieuTri(MaDotDieuTri),
        SoTien DECIMAL(18,2) NOT NULL CHECK (SoTien > 0),
        NgayThu DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        HinhThucThanhToan NVARCHAR(50) NOT NULL DEFAULT N'Tiền mặt',
        NguoiThu INT NOT NULL FOREIGN KEY REFERENCES NguoiDung(MaNguoiDung),
        GhiChu NVARCHAR(MAX) NULL,
        DaHuy BIT NOT NULL DEFAULT 0,
        DaHuyVaoThoiDiem DATETIME2 NULL,
        LyDoHuy NVARCHAR(255) NULL,
        NgayTao DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        NgaySua DATETIME2 NULL
    );
END
GO

IF OBJECT_ID('BangKeChiPhi', 'U') IS NULL
BEGIN
    CREATE TABLE BangKeChiPhi (
        MaBangKe INT IDENTITY(1,1) PRIMARY KEY,
        MaDotDieuTri INT NOT NULL FOREIGN KEY REFERENCES DotDieuTri(MaDotDieuTri),
        NgayLap DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        TongTien DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (TongTien >= 0),
        DaChot BIT NOT NULL DEFAULT 0,
        DaChotVaoThoiDiem DATETIME2 NULL,
        DaHuy BIT NOT NULL DEFAULT 0,
        DaHuyVaoThoiDiem DATETIME2 NULL,
        LyDoHuy NVARCHAR(255) NULL,
        NgayTao DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        NgaySua DATETIME2 NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UQ_BangKeChiPhi_DotDieuTriHieuLuc')
BEGIN
    CREATE UNIQUE INDEX UQ_BangKeChiPhi_DotDieuTriHieuLuc
        ON BangKeChiPhi(MaDotDieuTri) WHERE DaHuy = 0;
END
GO

IF OBJECT_ID('ChiTietBangKe', 'U') IS NULL
BEGIN
    CREATE TABLE ChiTietBangKe (
        MaChiTiet INT IDENTITY(1,1) PRIMARY KEY,
        MaBangKe INT NOT NULL FOREIGN KEY REFERENCES BangKeChiPhi(MaBangKe),
        MaDichVu INT NULL FOREIGN KEY REFERENCES DichVu(MaDichVu),
        TenKhoanMuc NVARCHAR(200) NOT NULL,
        DonViTinh NVARCHAR(50) NULL,
        SoLuong INT NOT NULL CHECK (SoLuong > 0),
        DonGia DECIMAL(18,2) NOT NULL CHECK (DonGia >= 0),
        ThanhTien AS (SoLuong * DonGia) PERSISTED,
        TrongPhamViBHYT BIT NOT NULL DEFAULT 0,
        GiaTranBHYT DECIMAL(18,2) NULL,
        DaXoa BIT NOT NULL DEFAULT 0,
        DaXoaVaoThoiDiem DATETIME2 NULL,
        NgayTao DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        NgaySua DATETIME2 NULL
    );
END
GO

IF OBJECT_ID('HoaDonVienPhi', 'U') IS NULL
BEGIN
    CREATE TABLE HoaDonVienPhi (
        MaHoaDon INT IDENTITY(1,1) PRIMARY KEY,
        MaDotDieuTri INT NOT NULL FOREIGN KEY REFERENCES DotDieuTri(MaDotDieuTri),
        MaBangKe INT NOT NULL FOREIGN KEY REFERENCES BangKeChiPhi(MaBangKe),
        TongChiPhi DECIMAL(18,2) NOT NULL CHECK (TongChiPhi >= 0),
        TienBHYTTra DECIMAL(18,2) NOT NULL CHECK (TienBHYTTra >= 0),
        BenhNhanTra DECIMAL(18,2) NOT NULL CHECK (BenhNhanTra >= 0),
        DaTamUng DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (DaTamUng >= 0),
        ConNo DECIMAL(18,2) NOT NULL CHECK (ConNo >= 0),
        DaThanhToan BIT NOT NULL DEFAULT 0,
        NgayThanhToan DATETIME2 NULL,
        DaHuy BIT NOT NULL DEFAULT 0,
        DaHuyVaoThoiDiem DATETIME2 NULL,
        LyDoHuy NVARCHAR(255) NULL,
        NgayTao DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        NgaySua DATETIME2 NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UQ_HoaDonVienPhi_DotDieuTriHieuLuc')
BEGIN
    CREATE UNIQUE INDEX UQ_HoaDonVienPhi_DotDieuTriHieuLuc
        ON HoaDonVienPhi(MaDotDieuTri) WHERE DaHuy = 0;
END
GO

-- 12. Backfill DotDieuTri + PhanGiuong cho cac phieu nhap vien da co trong CSDL
INSERT INTO DotDieuTri (MaBenhNhan, MaPhieuNhap, NgayVao, TrangThai)
SELECT PN.MaBenhNhan, PN.MaPhieuNhapVien, PN.NgayNhapVien,
       CASE WHEN PN.DaHuy = 1 THEN N'Đã đóng' ELSE N'Đang điều trị' END
FROM PhieuNhapVien PN
WHERE NOT EXISTS (SELECT 1 FROM DotDieuTri D WHERE D.MaPhieuNhap = PN.MaPhieuNhapVien);
GO

INSERT INTO PhanGiuong (MaDotDieuTri, MaGiuong, NgayBatDau, NgayKetThuc)
SELECT D.MaDotDieuTri, PN.MaGiuong, PN.NgayNhapVien,
       CASE WHEN PN.DaHuy = 1 THEN PN.DaHuyVaoThoiDiem ELSE NULL END
FROM DotDieuTri D
INNER JOIN PhieuNhapVien PN ON PN.MaPhieuNhapVien = D.MaPhieuNhap
WHERE NOT EXISTS (SELECT 1 FROM PhanGiuong PG WHERE PG.MaDotDieuTri = D.MaDotDieuTri);
GO
