USE QUANLYBENHNHAN;
GO

-- Chuyển cột trạng thái của bảng Khoa sang xoá mềm (DaXoa / DaXoaVaoThoiDiem).
-- Chạy script này nếu database đã được tạo bằng schema.sql cũ.

IF COL_LENGTH('Khoa', 'DaXoa') IS NULL
BEGIN
    ALTER TABLE Khoa ADD DaXoa BIT NOT NULL DEFAULT 0;
END
GO

IF COL_LENGTH('Khoa', 'DaXoaVaoThoiDiem') IS NULL
BEGIN
    ALTER TABLE Khoa ADD DaXoaVaoThoiDiem DATETIME2 NULL;
END
GO

IF COL_LENGTH('Khoa', 'TrangThaiHoatDong') IS NOT NULL
BEGIN
    UPDATE Khoa
    SET DaXoa = 1,
        DaXoaVaoThoiDiem = SYSDATETIME()
    WHERE TrangThaiHoatDong = 0;

    ALTER TABLE Khoa DROP COLUMN TrangThaiHoatDong;
END
GO
