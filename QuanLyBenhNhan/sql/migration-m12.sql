USE QuanLyBenhNhan;
GO
SET QUOTED_IDENTIFIER ON;
GO

-- Migration M12: dong bo Giuong.TrangThai voi PhieuNhapVien va khoa phieu hieu luc khong trung.
-- Chay 1 lan tren database da tao tu schema.sql/seed-data.sql cu (có the chay lai).
-- Chay: sqlcmd -S .\SQLEXPRESS -d QuanLyBenhNhan -E -C -f 65001 -i QuanLyBenhNhan\sql\migration-m12.sql
-- Luu y: khi dung sqlcmd thao tac truc tiep (INSERT/UPDATE/DELETE) tren PhieuNhapVien
-- (co filtered unique index) can SET QUOTED_IDENTIFIER ON; truoc lenh.

-- 1. Dong bo TrangThai giuong theo phieu nhap vien con hieu luc, giu nguyen giuong Bao tri.
UPDATE G
SET G.TrangThai = CASE WHEN PN.MaPhieuNhapVien IS NOT NULL THEN N'Đang dùng' ELSE N'Trống' END,
    G.NgaySua = CASE WHEN G.TrangThai <> CASE WHEN PN.MaPhieuNhapVien IS NOT NULL THEN N'Đang dùng' ELSE N'Trống' END
                     THEN SYSDATETIME() ELSE G.NgaySua END
FROM Giuong G
OUTER APPLY (
    SELECT TOP (1) P.MaPhieuNhapVien
    FROM PhieuNhapVien P
    WHERE P.MaGiuong = G.MaGiuong AND P.DaHuy = 0
) PN
WHERE G.TrangThai <> N'Bảo trì';
GO

-- 2. Moi benh nhan chi co 1 phieu nhap vien con hieu luc.
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UQ_PhieuNhapVien_BenhNhanHieuLuc')
BEGIN
    CREATE UNIQUE INDEX UQ_PhieuNhapVien_BenhNhanHieuLuc
        ON PhieuNhapVien(MaBenhNhan) WHERE DaHuy = 0;
END
GO

-- 3. Moi giuong chi co 1 phieu nhap vien con hieu luc.
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UQ_PhieuNhapVien_GiuongHieuLuc')
BEGIN
    CREATE UNIQUE INDEX UQ_PhieuNhapVien_GiuongHieuLuc
        ON PhieuNhapVien(MaGiuong) WHERE DaHuy = 0;
END
GO
