-- Migration cho M16 (Hoa don vien phi): bo sung theo doi thanh toan tung phan + trang thai.
-- Chay an toan nhieu lan: sqlcmd -S .\SQLEXPRESS -d QuanLyBenhNhan -E -C -f 65001 -i migration-m16.sql

USE QuanLyBenhNhan;
GO
SET QUOTED_IDENTIFIER ON;
GO

IF COL_LENGTH('dbo.HoaDonVienPhi', 'SoTienDaThanhToan') IS NULL
BEGIN
    ALTER TABLE dbo.HoaDonVienPhi
        ADD SoTienDaThanhToan DECIMAL(18,2) NOT NULL
            CONSTRAINT DF_HoaDonVienPhi_SoTienDaThanhToan DEFAULT (0);
END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_HoaDonVienPhi_SoTienDaThanhToan')
BEGIN
    ALTER TABLE dbo.HoaDonVienPhi
        ADD CONSTRAINT CK_HoaDonVienPhi_SoTienDaThanhToan CHECK (SoTienDaThanhToan >= 0);
END;
GO

IF COL_LENGTH('dbo.HoaDonVienPhi', 'TrangThai') IS NULL
BEGIN
    ALTER TABLE dbo.HoaDonVienPhi
        ADD TrangThai NVARCHAR(30) NOT NULL
            CONSTRAINT DF_HoaDonVienPhi_TrangThai DEFAULT (N'ChuaThanhToan');
END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_HoaDonVienPhi_TrangThai')
BEGIN
    ALTER TABLE dbo.HoaDonVienPhi
        ADD CONSTRAINT CK_HoaDonVienPhi_TrangThai
            CHECK (TrangThai IN (N'ChuaThanhToan', N'ThanhToanMotPhan', N'DaThanhToan'));
END;
GO

-- Dong bo du lieu cu (neu co) theo DaThanhToan/ConNo
UPDATE dbo.HoaDonVienPhi
SET TrangThai = CASE
        WHEN DaThanhToan = 1 OR ConNo = 0 THEN N'DaThanhToan'
        WHEN SoTienDaThanhToan > 0 THEN N'ThanhToanMotPhan'
        ELSE N'ChuaThanhToan'
    END
WHERE TrangThai IS NULL OR TrangThai = N'ChuaThanhToan';
GO
