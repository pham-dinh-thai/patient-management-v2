-- Seed data de test ung dung. Chay duoc nhieu lan, khong xoa/sua du lieu cu.
-- Mat khau cua cac tai khoan seed: 123456 (BCrypt hash).
-- Chay: sqlcmd -S .\SQLEXPRESS -d QuanLyBenhNhan -E -C -f 65001 -i seed-data.sql
-- (-f 65001 bat buoc de khong loi tieng Viet)

USE QuanLyBenhNhan;
GO
SET QUOTED_IDENTIFIER ON;
GO

-- 1. Vai tro Bac si = 3, Thu ngan = 4 (khop Role trong App/Common/Role.cs)
IF NOT EXISTS (SELECT 1 FROM VaiTro WHERE MaVaiTro = 3 OR TenVaiTro = N'Bác sĩ')
BEGIN
    SET IDENTITY_INSERT VaiTro ON;
    INSERT INTO VaiTro (MaVaiTro, TenVaiTro) VALUES (3, N'Bác sĩ');
    SET IDENTITY_INSERT VaiTro OFF;
END;
IF NOT EXISTS (SELECT 1 FROM VaiTro WHERE MaVaiTro = 4 OR TenVaiTro = N'Thu ngân')
BEGIN
    SET IDENTITY_INSERT VaiTro ON;
    INSERT INTO VaiTro (MaVaiTro, TenVaiTro) VALUES (4, N'Thu ngân');
    SET IDENTITY_INSERT VaiTro OFF;
END;
GO

-- 2. Mot tai khoan nhan vien tiep nhan va thu ngan de test phan quyen
IF NOT EXISTS (SELECT 1 FROM NguoiDung WHERE TenDangNhap = 'nv.tiepnhan')
BEGIN
    INSERT INTO NguoiDung (HoTenNguoiDung, TenDangNhap, MatKhau, Email, DoiMatKhauLanDauSauKhiDangNhap, MaVaiTro)
    VALUES (N'Nguyễn Văn Tiếp Nhận', 'nv.tiepnhan',
            '$2a$11$jqbtlhEbLt5A44ialCd9IubmijGCoy84WuFW1XgStOVDeF2MvEJ1S',
            'nv.tiepnhan@benhvien.vn', 0, 2);
END;
IF NOT EXISTS (SELECT 1 FROM NguoiDung WHERE TenDangNhap = 'tn.thungan')
BEGIN
    INSERT INTO NguoiDung (HoTenNguoiDung, TenDangNhap, MatKhau, Email, DoiMatKhauLanDauSauKhiDangNhap, MaVaiTro)
    VALUES (N'Trần Thị Thu Ngân', 'tn.thungan',
            '$2a$11$jqbtlhEbLt5A44ialCd9IubmijGCoy84WuFW1XgStOVDeF2MvEJ1S',
            'tn.thungan@benhvien.vn', 0, 4);
END;
GO

-- 3. Bac si (chi nhung nguoi nay duoc chon khi lap phieu nhap vien)
IF NOT EXISTS (SELECT 1 FROM NguoiDung WHERE TenDangNhap = 'bs.nguyenvan')
BEGIN
    INSERT INTO NguoiDung (HoTenNguoiDung, TenDangNhap, MatKhau, Email, DoiMatKhauLanDauSauKhiDangNhap, MaVaiTro)
    VALUES (N'BS. Nguyễn Văn A', 'bs.nguyenvan',
            '$2a$11$jqbtlhEbLt5A44ialCd9IubmijGCoy84WuFW1XgStOVDeF2MvEJ1S',
            'bs.nguyenvan@benhvien.vn', 0, 3);
END;
IF NOT EXISTS (SELECT 1 FROM NguoiDung WHERE TenDangNhap = 'bs.tranthi')
BEGIN
    INSERT INTO NguoiDung (HoTenNguoiDung, TenDangNhap, MatKhau, Email, DoiMatKhauLanDauSauKhiDangNhap, MaVaiTro)
    VALUES (N'BS. Trần Thị B', 'bs.tranthi',
            '$2a$11$jqbtlhEbLt5A44ialCd9IubmijGCoy84WuFW1XgStOVDeF2MvEJ1S',
            'bs.tranthi@benhvien.vn', 0, 3);
END;
IF NOT EXISTS (SELECT 1 FROM NguoiDung WHERE TenDangNhap = 'bs.lehoang')
BEGIN
    INSERT INTO NguoiDung (HoTenNguoiDung, TenDangNhap, MatKhau, Email, DoiMatKhauLanDauSauKhiDangNhap, MaVaiTro)
    VALUES (N'BS. Lê Hoàng C', 'bs.lehoang',
            '$2a$11$jqbtlhEbLt5A44ialCd9IubmijGCoy84WuFW1XgStOVDeF2MvEJ1S',
            'bs.lehoang@benhvien.vn', 0, 3);
END;
GO

-- 4. Khoa mau (khong xoa 3 khoa cu)
IF NOT EXISTS (SELECT 1 FROM Khoa WHERE TenKhoa = N'Nội tổng quát')
BEGIN
    INSERT INTO Khoa (TenKhoa, MoTa) VALUES (N'Nội tổng quát', N'Khám và điều trị các bệnh nội khoa');
END;
IF NOT EXISTS (SELECT 1 FROM Khoa WHERE TenKhoa = N'Nhi khoa')
BEGIN
    INSERT INTO Khoa (TenKhoa, MoTa) VALUES (N'Nhi khoa', N'Khám và điều trị trẻ em');
END;
GO

-- 5. Phong mau
IF NOT EXISTS (SELECT 1 FROM Phong WHERE TenPhong = N'P101')
BEGIN
    INSERT INTO Phong (MaKhoa, TenPhong, LoaiPhong, SucChua)
    VALUES ((SELECT MaKhoa FROM Khoa WHERE TenKhoa = N'Nội tổng quát'), N'P101', N'Phòng bệnh', 4);
END;
IF NOT EXISTS (SELECT 1 FROM Phong WHERE TenPhong = N'P102')
BEGIN
    INSERT INTO Phong (MaKhoa, TenPhong, LoaiPhong, SucChua)
    VALUES ((SELECT MaKhoa FROM Khoa WHERE TenKhoa = N'Nội tổng quát'), N'P102', N'Phòng bệnh', 4);
END;
IF NOT EXISTS (SELECT 1 FROM Phong WHERE TenPhong = N'P201')
BEGIN
    INSERT INTO Phong (MaKhoa, TenPhong, LoaiPhong, SucChua)
    VALUES ((SELECT MaKhoa FROM Khoa WHERE TenKhoa = N'Nhi khoa'), N'P201', N'Phòng bệnh', 3);
END;
GO

-- 6. Giuong mau: G101-1 / G201-1 se duoc dong bo theo phieu o buoc 11
IF NOT EXISTS (SELECT 1 FROM Giuong WHERE TenGiuong = N'G101-1')
BEGIN
    INSERT INTO Giuong (MaPhong, TenGiuong, LoaiGiuong, GiaGiuong, TrangThai)
    VALUES ((SELECT MaPhong FROM Phong WHERE TenPhong = N'P101'), N'G101-1', N'Giường tiêu chuẩn', 200000, N'Trống');
END;
IF NOT EXISTS (SELECT 1 FROM Giuong WHERE TenGiuong = N'G101-2')
BEGIN
    INSERT INTO Giuong (MaPhong, TenGiuong, LoaiGiuong, GiaGiuong, TrangThai)
    VALUES ((SELECT MaPhong FROM Phong WHERE TenPhong = N'P101'), N'G101-2', N'Giường tiêu chuẩn', 200000, N'Trống');
END;
IF NOT EXISTS (SELECT 1 FROM Giuong WHERE TenGiuong = N'G101-3')
BEGIN
    INSERT INTO Giuong (MaPhong, TenGiuong, LoaiGiuong, GiaGiuong, TrangThai)
    VALUES ((SELECT MaPhong FROM Phong WHERE TenPhong = N'P101'), N'G101-3', N'Giường tiêu chuẩn', 200000, N'Trống');
END;
IF NOT EXISTS (SELECT 1 FROM Giuong WHERE TenGiuong = N'G102-1')
BEGIN
    INSERT INTO Giuong (MaPhong, TenGiuong, LoaiGiuong, GiaGiuong, TrangThai)
    VALUES ((SELECT MaPhong FROM Phong WHERE TenPhong = N'P102'), N'G102-1', N'Giường tiêu chuẩn', 200000, N'Trống');
END;
IF NOT EXISTS (SELECT 1 FROM Giuong WHERE TenGiuong = N'G201-1')
BEGIN
    INSERT INTO Giuong (MaPhong, TenGiuong, LoaiGiuong, GiaGiuong, TrangThai)
    VALUES ((SELECT MaPhong FROM Phong WHERE TenPhong = N'P201'), N'G201-1', N'Giường trẻ em', 150000, N'Trống');
END;
GO

-- 7. Loai doi tuong thanh toan
IF NOT EXISTS (SELECT 1 FROM LoaiDoiTuongThanhToan WHERE TenLoai = N'Bảo hiểm y tế')
BEGIN
    INSERT INTO LoaiDoiTuongThanhToan (TenLoai, TyLeHuong, LaBHYT, MoTa)
    VALUES (N'Bảo hiểm y tế', 0.80, 1, N'Thanh toán theo quy định bảo hiểm y tế');
END;
IF NOT EXISTS (SELECT 1 FROM LoaiDoiTuongThanhToan WHERE TenLoai = N'Viện phí')
BEGIN
    INSERT INTO LoaiDoiTuongThanhToan (TenLoai, TyLeHuong, LaBHYT, MoTa)
    VALUES (N'Viện phí', 0.00, 0, N'Bệnh nhân tự thanh toán');
END;
IF NOT EXISTS (SELECT 1 FROM LoaiDoiTuongThanhToan WHERE TenLoai = N'Dịch vụ')
BEGIN
    INSERT INTO LoaiDoiTuongThanhToan (TenLoai, TyLeHuong, LaBHYT, MoTa)
    VALUES (N'Dịch vụ', 0.00, 0, N'Thanh toán dịch vụ theo yêu cầu');
END;
GO

-- 8. Dich vu mau
IF NOT EXISTS (SELECT 1 FROM DichVu WHERE TenDichVu = N'Khám bệnh ngoại trú')
BEGIN
    INSERT INTO DichVu (TenDichVu, NhomDichVu, DonViTinh, DonGia, TrongPhamViBHYT)
    VALUES (N'Khám bệnh ngoại trú', N'Khám bệnh', N'Lần', 100000, 1);
END;
IF NOT EXISTS (SELECT 1 FROM DichVu WHERE TenDichVu = N'Xét nghiệm máu')
BEGIN
    INSERT INTO DichVu (TenDichVu, NhomDichVu, DonViTinh, DonGia, TrongPhamViBHYT)
    VALUES (N'Xét nghiệm máu', N'Cận lâm sàng', N'Lần', 150000, 1);
END;
GO

-- 9. Benh nhan mau
IF NOT EXISTS (SELECT 1 FROM BenhNhan WHERE SoCCCD = '001200000001')
BEGIN
    INSERT INTO BenhNhan (HoTen, NgaySinh, GioiTinh, SoCCCD, SoBHYT, DiaChi, SoDienThoai, NgheNghiep, DanToc)
    VALUES (N'Nguyễn Văn Minh', '1985-04-12', N'Nam', '001200000001', 'BH0012345',
            N'12 Nguyễn Du, Quận 1, TP.HCM', '0909123456', N'Kỹ sư', N'Kinh');
END;
IF NOT EXISTS (SELECT 1 FROM BenhNhan WHERE SoCCCD = '001200000002')
BEGIN
    INSERT INTO BenhNhan (HoTen, NgaySinh, GioiTinh, SoCCCD, SoBHYT, DiaChi, SoDienThoai, NgheNghiep, DanToc)
    VALUES (N'Trần Thị Lan', '1992-09-03', N'Nữ', '001200000002', 'BH0012346',
            N'34 Lê Lợi, Quận 3, TP.HCM', '0909234567', N'Giáo viên', N'Kinh');
END;
IF NOT EXISTS (SELECT 1 FROM BenhNhan WHERE SoCCCD = '001200000003')
BEGIN
    INSERT INTO BenhNhan (HoTen, NgaySinh, GioiTinh, SoCCCD, SoBHYT, DiaChi, SoDienThoai, NgheNghiep, DanToc)
    VALUES (N'Lê Văn Khôi', '2015-06-21', N'Nam', '001200000003', 'BH0012347',
            N'56 Trần Hưng Đạo, Quận 5, TP.HCM', '0909345678', N'Học sinh', N'Kinh');
END;
GO

-- 10. Mot so phieu mau de grid co du lieu (chi tao khi chua co phieu nao)
-- Giường không lưu trên PhieuNhapVien; phân giường được lưu ở bảng PhanGiuong (bước 12)
IF NOT EXISTS (SELECT 1 FROM PhieuNhapVien)
BEGIN
    INSERT INTO PhieuNhapVien (MaBenhNhan, MaLoaiDoiTuongThanhToan, MaBacSi,
                               NgayNhapVien, LyDoNhapVien, ChanDoanSoBo, GhiChu)
    SELECT (SELECT MaBenhNhan FROM BenhNhan WHERE SoCCCD = '001200000001'),
           (SELECT MaLoai FROM LoaiDoiTuongThanhToan WHERE TenLoai = N'Bảo hiểm y tế'),
           (SELECT MaNguoiDung FROM NguoiDung WHERE TenDangNhap = 'bs.nguyenvan'),
           SYSDATETIME(), N'Đau bụng', N'Viêm dạ dày', N'Đã khám và cấp thuốc';

    INSERT INTO PhieuNhapVien (MaBenhNhan, MaLoaiDoiTuongThanhToan, MaBacSi,
                               NgayNhapVien, LyDoNhapVien, ChanDoanSoBo, GhiChu)
    SELECT (SELECT MaBenhNhan FROM BenhNhan WHERE SoCCCD = '001200000002'),
           (SELECT MaLoai FROM LoaiDoiTuongThanhToan WHERE TenLoai = N'Bảo hiểm y tế'),
           (SELECT MaNguoiDung FROM NguoiDung WHERE TenDangNhap = 'bs.tranthi'),
           SYSDATETIME(), N'Sốt cao', N'Viêm đường hô hấp', N'Đã nhận vào phòng điều trị';
END;
GO

-- 11. Dong bo DotDieuTri tu PhieuNhapVien (chay lai duoc)
INSERT INTO DotDieuTri (MaBenhNhan, MaPhieuNhap, NgayVao, TrangThai)
SELECT PN.MaBenhNhan, PN.MaPhieuNhapVien, PN.NgayNhapVien,
       CASE WHEN PN.DaHuy = 1 THEN N'Đã đóng' ELSE N'Đang điều trị' END
FROM PhieuNhapVien PN
WHERE NOT EXISTS (SELECT 1 FROM DotDieuTri D WHERE D.MaPhieuNhap = PN.MaPhieuNhapVien);
GO

-- 12. Dong bo PhanGiuong tu DotDieuTri (chay lai duoc)
INSERT INTO PhanGiuong (MaDotDieuTri, MaGiuong, NgayBatDau, NgayKetThuc)
SELECT D.MaDotDieuTri,
       CASE BN.SoCCCD
            WHEN '001200000002' THEN (SELECT MaGiuong FROM Giuong WHERE TenGiuong = N'G201-1')
            ELSE (SELECT MaGiuong FROM Giuong WHERE TenGiuong = N'G101-1')
       END,
       D.NgayVao,
       CASE WHEN D.TrangThai = N'Đã đóng' THEN D.NgayRa ELSE NULL END
FROM DotDieuTri D
INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
WHERE NOT EXISTS (SELECT 1 FROM PhanGiuong PG WHERE PG.MaDotDieuTri = D.MaDotDieuTri);
GO

-- 13. Giuong.TrangThai chi luu Trong/Bao tri; "Dang dung" duoc suy tu PhanGiuong dang mo
UPDATE Giuong SET TrangThai = N'Trống', NgaySua = SYSDATETIME()
WHERE TrangThai = N'Đang dùng';
GO
