USE QuanLyBenhNhan;
GO
SET QUOTED_IDENTIFIER ON;
GO

-- M14: Bỏ MaGiuong khỏi PhieuNhapVien.
-- Vị trí hiện tại của bệnh nhân (giường / phòng / khoa) được suy từ
-- PhanGiuong đang mở (NgayKetThuc IS NULL) -> Giuong -> Phong -> Khoa.
-- Chạy lặp lại được.

-- 1. Kiểm tra backfill: mọi phiếu nhập còn hiệu lực phải có đúng 1 PhanGiuong đang mở
IF EXISTS (
    SELECT 1
    FROM PhieuNhapVien PN
    WHERE PN.DaHuy = 0
      AND (SELECT COUNT(1)
           FROM DotDieuTri D
           INNER JOIN PhanGiuong PG ON PG.MaDotDieuTri = D.MaDotDieuTri
           WHERE D.MaPhieuNhap = PN.MaPhieuNhapVien
             AND D.DaXoa = 0 AND PG.DaXoa = 0 AND PG.NgayKetThuc IS NULL) <> 1
)
BEGIN
    THROW 50014, N'Backfill chưa đầy đủ: có phiếu nhập hiệu lực chưa có đúng 1 PhanGiuong đang mở', 1;
END;
GO

-- 2. Bỏ index lọc trên MaGiuong
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.PhieuNhapVien') AND name = N'UQ_PhieuNhapVien_GiuongHieuLuc')
BEGIN
    DROP INDEX UQ_PhieuNhapVien_GiuongHieuLuc ON dbo.PhieuNhapVien;
END;
GO

-- 3. Bỏ FK trên MaGiuong (tên constraint tự sinh, tìm theo cột)
DECLARE @TenFk NVARCHAR(128);
DECLARE @Sql NVARCHAR(MAX);
SELECT @TenFk = fk.name
FROM sys.foreign_keys fk
INNER JOIN sys.foreign_key_columns fkc ON fkc.constraint_object_id = fk.object_id
INNER JOIN sys.tables t ON t.object_id = fk.parent_object_id
INNER JOIN sys.columns c ON c.object_id = t.object_id AND c.column_id = fkc.parent_column_id
WHERE t.name = N'PhieuNhapVien' AND c.name = N'MaGiuong';
IF @TenFk IS NOT NULL
BEGIN
    SET @Sql = N'ALTER TABLE dbo.PhieuNhapVien DROP CONSTRAINT ' + QUOTENAME(@TenFk);
    EXEC sp_executesql @Sql;
END;
GO

-- 4. Bỏ cột MaGiuong
IF COL_LENGTH(N'dbo.PhieuNhapVien', N'MaGiuong') IS NOT NULL
BEGIN
    ALTER TABLE dbo.PhieuNhapVien DROP COLUMN MaGiuong;
END;
GO

-- 5. Chuẩn hoá Giuong.TrangThai: chỉ lưu Trống / Bảo trì; "Đang dùng" suy từ PhanGiuong đang mở
UPDATE dbo.Giuong
SET TrangThai = N'Trống', NgaySua = SYSDATETIME()
WHERE TrangThai = N'Đang dùng';
GO

-- 6. Kiểm tra sau migration
SELECT
    (SELECT COUNT(1) FROM dbo.PhieuNhapVien WHERE DaHuy = 0) AS PhieuNhapHieuLuc,
    (SELECT COUNT(1) FROM dbo.PhanGiuong WHERE DaXoa = 0 AND NgayKetThuc IS NULL) AS PhanGiuongDangMo,
    (SELECT COUNT(1) FROM dbo.Giuong WHERE TrangThai = N'Đang dùng') AS GiuongCoTrangThaiDangDung;
GO
