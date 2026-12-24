-- Seed data de test ung dung. Chay duoc nhieu lan, khong xoa/sua du lieu cu.
-- Mat khau cua cac tai khoan seed: 123456 (BCrypt hash).
-- Chay: sqlcmd -S .\SQLEXPRESS -d QuanLyBenhNhan -E -C -f 65001 -i seed-data.sql
-- (-f 65001 bat buoc de khong loi tieng Viet)

USE QuanLyBenhNhan;
GO
SET QUOTED_IDENTIFIER ON;
GO

-- 1. Vai tro Bac si = 3, Thu ngan = 4, Ban quan ly = 5 (khop Role trong App/Common/Role.cs)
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
IF NOT EXISTS (SELECT 1 FROM VaiTro WHERE MaVaiTro = 5 OR TenVaiTro = N'Ban quản lý')
BEGIN
    SET IDENTITY_INSERT VaiTro ON;
    INSERT INTO VaiTro (MaVaiTro, TenVaiTro) VALUES (5, N'Ban quản lý');
    SET IDENTITY_INSERT VaiTro OFF;
END;
GO

-- 2. Tai khoan nhan vien tiep nhan, thu ngan va ban quan ly de test phan quyen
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
IF NOT EXISTS (SELECT 1 FROM NguoiDung WHERE TenDangNhap = 'bql.banquanly')
BEGIN
    INSERT INTO NguoiDung (HoTenNguoiDung, TenDangNhap, MatKhau, Email, DoiMatKhauLanDauSauKhiDangNhap, MaVaiTro)
    VALUES (N'Lê Văn Quản Lý', 'bql.banquanly',
            '$2a$11$jqbtlhEbLt5A44ialCd9IubmijGCoy84WuFW1XgStOVDeF2MvEJ1S',
            'bql.banquanly@benhvien.vn', 0, 5);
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

-- 14. Bo sung du lieu mau de moi danh muc/nghiep vu co du lieu demo (chay lai an toan)
-- Vai tro co dinh theo Role: QuanTri=1, NhanVienTiepNhan=2, BacSi=3, ThuNgan=4, BanQuanLy=5.
IF NOT EXISTS (SELECT 1 FROM VaiTro WHERE MaVaiTro = 1 OR TenVaiTro = N'Quản trị viên')
BEGIN
    SET IDENTITY_INSERT VaiTro ON;
    INSERT INTO VaiTro (MaVaiTro, TenVaiTro) VALUES (1, N'Quản trị viên');
    SET IDENTITY_INSERT VaiTro OFF;
END;
IF NOT EXISTS (SELECT 1 FROM VaiTro WHERE MaVaiTro = 2 OR TenVaiTro = N'Nhân viên tiếp nhận')
BEGIN
    SET IDENTITY_INSERT VaiTro ON;
    INSERT INTO VaiTro (MaVaiTro, TenVaiTro) VALUES (2, N'Nhân viên tiếp nhận');
    SET IDENTITY_INSERT VaiTro OFF;
END;

IF NOT EXISTS (SELECT 1 FROM NguoiDung WHERE TenDangNhap = 'admin.quantri')
BEGIN
    INSERT INTO NguoiDung (HoTenNguoiDung, TenDangNhap, MatKhau, Email,
                           DoiMatKhauLanDauSauKhiDangNhap, MaVaiTro)
    VALUES (N'Quản trị viên demo', 'admin.quantri',
            '$2a$11$jqbtlhEbLt5A44ialCd9IubmijGCoy84WuFW1XgStOVDeF2MvEJ1S',
            'admin.quantri@benhvien.vn', 0, 1);
END;

IF NOT EXISTS (SELECT 1 FROM Khoa WHERE TenKhoa = N'Ngoại tổng hợp')
    INSERT INTO Khoa (TenKhoa, MoTa) VALUES (N'Ngoại tổng hợp', N'Khám và điều trị ngoại khoa');
IF NOT EXISTS (SELECT 1 FROM Khoa WHERE TenKhoa = N'Sản phụ khoa')
    INSERT INTO Khoa (TenKhoa, MoTa) VALUES (N'Sản phụ khoa', N'Chăm sóc sức khỏe sản phụ và trẻ sơ sinh');
IF NOT EXISTS (SELECT 1 FROM Khoa WHERE TenKhoa = N'Cấp cứu')
    INSERT INTO Khoa (TenKhoa, MoTa) VALUES (N'Cấp cứu', N'Tiếp nhận và xử trí cấp cứu');

IF NOT EXISTS (SELECT 1 FROM Phong WHERE TenPhong = N'P301')
    INSERT INTO Phong (MaKhoa, TenPhong, LoaiPhong, SucChua)
    SELECT MaKhoa, N'P301', N'Phòng bệnh', 2 FROM Khoa WHERE TenKhoa = N'Ngoại tổng hợp';
IF NOT EXISTS (SELECT 1 FROM Phong WHERE TenPhong = N'P401')
    INSERT INTO Phong (MaKhoa, TenPhong, LoaiPhong, SucChua)
    SELECT MaKhoa, N'P401', N'Phòng bệnh', 2 FROM Khoa WHERE TenKhoa = N'Sản phụ khoa';

IF NOT EXISTS (SELECT 1 FROM Giuong WHERE TenGiuong = N'G101-4')
    INSERT INTO Giuong (MaPhong, TenGiuong, LoaiGiuong, GiaGiuong, TrangThai)
    SELECT MaPhong, N'G101-4', N'Giường tiêu chuẩn', 200000, N'Trống' FROM Phong WHERE TenPhong = N'P101';
IF NOT EXISTS (SELECT 1 FROM Giuong WHERE TenGiuong = N'G102-2')
    INSERT INTO Giuong (MaPhong, TenGiuong, LoaiGiuong, GiaGiuong, TrangThai)
    SELECT MaPhong, N'G102-2', N'Giường tiêu chuẩn', 200000, N'Trống' FROM Phong WHERE TenPhong = N'P102';
IF NOT EXISTS (SELECT 1 FROM Giuong WHERE TenGiuong = N'G201-2')
    INSERT INTO Giuong (MaPhong, TenGiuong, LoaiGiuong, GiaGiuong, TrangThai)
    SELECT MaPhong, N'G201-2', N'Giường trẻ em', 150000, N'Trống' FROM Phong WHERE TenPhong = N'P201';
IF NOT EXISTS (SELECT 1 FROM Giuong WHERE TenGiuong = N'G301-1')
    INSERT INTO Giuong (MaPhong, TenGiuong, LoaiGiuong, GiaGiuong, TrangThai)
    SELECT MaPhong, N'G301-1', N'Giường tiêu chuẩn', 220000, N'Trống' FROM Phong WHERE TenPhong = N'P301';
IF NOT EXISTS (SELECT 1 FROM Giuong WHERE TenGiuong = N'G401-1')
    INSERT INTO Giuong (MaPhong, TenGiuong, LoaiGiuong, GiaGiuong, TrangThai)
    SELECT MaPhong, N'G401-1', N'Giường tiêu chuẩn', 220000, N'Trống' FROM Phong WHERE TenPhong = N'P401';

IF NOT EXISTS (SELECT 1 FROM LoaiDoiTuongThanhToan WHERE TenLoai = N'BHYT 95%')
    INSERT INTO LoaiDoiTuongThanhToan (TenLoai, TyLeHuong, LaBHYT, MoTa)
    VALUES (N'BHYT 95%', 0.95, 1, N'Đối tượng bảo hiểm y tế có mức hưởng 95%');
IF NOT EXISTS (SELECT 1 FROM LoaiDoiTuongThanhToan WHERE TenLoai = N'BHYT 100%')
    INSERT INTO LoaiDoiTuongThanhToan (TenLoai, TyLeHuong, LaBHYT, MoTa)
    VALUES (N'BHYT 100%', 1.00, 1, N'Đối tượng bảo hiểm y tế có mức hưởng 100%');

IF NOT EXISTS (SELECT 1 FROM DichVu WHERE TenDichVu = N'Siêu âm ổ bụng')
    INSERT INTO DichVu (TenDichVu, NhomDichVu, DonViTinh, DonGia, TrongPhamViBHYT)
    VALUES (N'Siêu âm ổ bụng', N'Chẩn đoán hình ảnh', N'Lần', 250000, 1);
IF NOT EXISTS (SELECT 1 FROM DichVu WHERE TenDichVu = N'Chụp X-quang')
    INSERT INTO DichVu (TenDichVu, NhomDichVu, DonViTinh, DonGia, TrongPhamViBHYT)
    VALUES (N'Chụp X-quang', N'Chẩn đoán hình ảnh', N'Lần', 300000, 1);
IF NOT EXISTS (SELECT 1 FROM DichVu WHERE TenDichVu = N'Thuốc điều trị')
    INSERT INTO DichVu (TenDichVu, NhomDichVu, DonViTinh, DonGia, TrongPhamViBHYT)
    VALUES (N'Thuốc điều trị', N'Thuốc', N'Đợt', 120000, 0);

IF NOT EXISTS (SELECT 1 FROM BenhNhan WHERE SoCCCD = '001200000004')
    INSERT INTO BenhNhan (HoTen, NgaySinh, GioiTinh, SoCCCD, SoBHYT, DiaChi, SoDienThoai, NgheNghiep, DanToc)
    VALUES (N'Phạm Thị Hạnh', '1978-02-14', N'Nữ', '001200000004', 'BH0012348', N'Quận 6, TP.HCM', '0909456781', N'Nội trợ', N'Kinh');
IF NOT EXISTS (SELECT 1 FROM BenhNhan WHERE SoCCCD = '001200000005')
    INSERT INTO BenhNhan (HoTen, NgaySinh, GioiTinh, SoCCCD, SoBHYT, DiaChi, SoDienThoai, NgheNghiep, DanToc)
    VALUES (N'Đỗ Minh Quân', '1969-11-08', N'Nam', '001200000005', 'BH0012349', N'Quận 7, TP.HCM', '0909567812', N'Tài xế', N'Kinh');
IF NOT EXISTS (SELECT 1 FROM BenhNhan WHERE SoCCCD = '001200000006')
    INSERT INTO BenhNhan (HoTen, NgaySinh, GioiTinh, SoCCCD, SoBHYT, DiaChi, SoDienThoai, NgheNghiep, DanToc)
    VALUES (N'Nguyễn Thị Mai', '2001-07-19', N'Nữ', '001200000006', 'BH0012350', N'Quận 10, TP.HCM', '0909678123', N'Sinh viên', N'Kinh');
IF NOT EXISTS (SELECT 1 FROM BenhNhan WHERE SoCCCD = '001200000007')
    INSERT INTO BenhNhan (HoTen, NgaySinh, GioiTinh, SoCCCD, SoBHYT, DiaChi, SoDienThoai, NgheNghiep, DanToc)
    VALUES (N'Võ Quốc Bảo', '1988-03-27', N'Nam', '001200000007', 'BH0012351', N'Thủ Đức, TP.HCM', '0909781234', N'Nhân viên văn phòng', N'Kinh');
IF NOT EXISTS (SELECT 1 FROM BenhNhan WHERE SoCCCD = '001200000008')
    INSERT INTO BenhNhan (HoTen, NgaySinh, GioiTinh, SoCCCD, SoBHYT, DiaChi, SoDienThoai, NgheNghiep, DanToc)
    VALUES (N'Bùi Thanh Tâm', '1995-12-01', N'Nữ', '001200000008', 'BH0012352', N'Bình Thạnh, TP.HCM', '0909812345', N'Nhân viên bán hàng', N'Kinh');
IF NOT EXISTS (SELECT 1 FROM BenhNhan WHERE SoCCCD = '001200000009')
    INSERT INTO BenhNhan (HoTen, NgaySinh, GioiTinh, SoCCCD, SoBHYT, DiaChi, SoDienThoai, NgheNghiep, DanToc)
    VALUES (N'Hoàng Gia Huy', '2010-05-16', N'Nam', '001200000009', 'BH0012353', N'Gò Vấp, TP.HCM', '0909923456', N'Học sinh', N'Kinh');
IF NOT EXISTS (SELECT 1 FROM BenhNhan WHERE SoCCCD = '001200000010')
    INSERT INTO BenhNhan (HoTen, NgaySinh, GioiTinh, SoCCCD, SoBHYT, DiaChi, SoDienThoai, NgheNghiep, DanToc)
    VALUES (N'Đặng Thu Hà', '1983-08-25', N'Nữ', '001200000010', 'BH0012354', N'Quận 11, TP.HCM', '0909034567', N'Kế toán', N'Kinh');
GO

-- Them phieu nhap cho cac benh nhan mau con thieu; moi benh nhan chi co mot phieu hieu luc.
DECLARE @HoSoMau TABLE (
    SoCCCD NVARCHAR(20), TenLoai NVARCHAR(200), TenBacSi VARCHAR(100), SoNgayTruoc INT,
    LyDo NVARCHAR(255), ChanDoan NVARCHAR(255)
);
INSERT INTO @HoSoMau VALUES
('001200000003', N'Bảo hiểm y tế', 'bs.lehoang', 13, N'Ho kéo dài', N'Viêm phế quản'),
('001200000004', N'BHYT 95%', 'bs.tranthi', 11, N'Đau khớp', N'Theo dõi viêm khớp'),
('001200000005', N'Viện phí', 'bs.nguyenvan', 9, N'Đau ngực', N'Theo dõi tim mạch'),
('001200000006', N'Bảo hiểm y tế', 'bs.lehoang', 5, N'Đau bụng', N'Rối loạn tiêu hóa'),
('001200000007', N'BHYT 95%', 'bs.tranthi', 4, N'Sốt và mệt', N'Nhiễm siêu vi'),
('001200000008', N'Viện phí', 'bs.nguyenvan', 3, N'Đau đầu', N'Theo dõi đau đầu'),
('001200000009', N'Bảo hiểm y tế', 'bs.lehoang', 2, N'Ho và sốt', N'Viêm đường hô hấp'),
('001200000010', N'BHYT 95%', 'bs.tranthi', 1, N'Đau bụng', N'Theo dõi viêm dạ dày');

INSERT INTO PhieuNhapVien (MaBenhNhan, MaLoaiDoiTuongThanhToan, MaBacSi,
                           NgayNhapVien, LyDoNhapVien, ChanDoanSoBo, GhiChu)
SELECT BN.MaBenhNhan, L.MaLoai, U.MaNguoiDung, DATEADD(DAY, -H.SoNgayTruoc, SYSDATETIME()),
       H.LyDo, H.ChanDoan, N'Dữ liệu mẫu phục vụ trình diễn'
FROM @HoSoMau H
INNER JOIN BenhNhan BN ON BN.SoCCCD = H.SoCCCD
INNER JOIN LoaiDoiTuongThanhToan L ON L.TenLoai = H.TenLoai
INNER JOIN NguoiDung U ON U.TenDangNhap = H.TenBacSi
WHERE NOT EXISTS (
    SELECT 1 FROM PhieuNhapVien PN WHERE PN.MaBenhNhan = BN.MaBenhNhan AND PN.DaHuy = 0
);
GO

-- Bao dam ngay vao cua hai ho so mau dau tien nam trong qua khu de co the xem phieu xuat.
UPDATE PN SET NgayNhapVien = DATEADD(DAY, -16, SYSDATETIME())
FROM PhieuNhapVien PN INNER JOIN BenhNhan BN ON BN.MaBenhNhan = PN.MaBenhNhan
WHERE BN.SoCCCD = '001200000001' AND PN.GhiChu = N'Đã khám và cấp thuốc';
UPDATE PN SET NgayNhapVien = DATEADD(DAY, -14, SYSDATETIME())
FROM PhieuNhapVien PN INNER JOIN BenhNhan BN ON BN.MaBenhNhan = PN.MaBenhNhan
WHERE BN.SoCCCD = '001200000002' AND PN.GhiChu = N'Đã nhận vào phòng điều trị';

-- Dong bo dot dieu tri cho cac phieu nhap moi va cap nhat ngay vao ho so mau cu.
INSERT INTO DotDieuTri (MaBenhNhan, MaPhieuNhap, NgayVao, TrangThai)
SELECT PN.MaBenhNhan, PN.MaPhieuNhapVien, PN.NgayNhapVien,
       CASE WHEN PN.DaHuy = 1 THEN N'Đã đóng' ELSE N'Đang điều trị' END
FROM PhieuNhapVien PN
WHERE NOT EXISTS (SELECT 1 FROM DotDieuTri D WHERE D.MaPhieuNhap = PN.MaPhieuNhapVien);
UPDATE D SET NgayVao = PN.NgayNhapVien
FROM DotDieuTri D
INNER JOIN PhieuNhapVien PN ON PN.MaPhieuNhapVien = D.MaPhieuNhap
INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
WHERE BN.SoCCCD IN ('001200000001', '001200000002')
  AND PN.GhiChu IN (N'Đã khám và cấp thuốc', N'Đã nhận vào phòng điều trị');
GO

-- Tao 5 phieu xuat vien mau de Admin/Bac si co the xem va in.
DECLARE @XuatVienMau TABLE (SoCCCD NVARCHAR(20), ChanDoan NVARCHAR(255), TinhTrang NVARCHAR(100), HinhThuc NVARCHAR(50), TenBacSi VARCHAR(100));
INSERT INTO @XuatVienMau VALUES
('001200000001', N'Viêm dạ dày ổn định', N'Ổn định', N'Ra viện', 'bs.nguyenvan'),
('001200000002', N'Viêm đường hô hấp giảm', N'Đỡ', N'Ra viện', 'bs.tranthi'),
('001200000003', N'Viêm phế quản ổn định', N'Ổn định', N'Ra viện', 'bs.lehoang'),
('001200000004', N'Theo dõi viêm khớp', N'Đỡ', N'Ra viện', 'bs.tranthi'),
('001200000005', N'Theo dõi tim mạch', N'Ổn định', N'Ra viện', 'bs.nguyenvan');

INSERT INTO PhieuXuatVien (MaDotDieuTri, MaBacSi, NgayXuatVien, ChanDoanRaVien,
                           TinhTrangRaVien, HinhThucRaVien, LoiDan)
SELECT D.MaDotDieuTri, U.MaNguoiDung, DATEADD(DAY, 1, D.NgayVao), X.ChanDoan,
       X.TinhTrang, X.HinhThuc, N'Tái khám theo lịch hẹn; sử dụng thuốc theo hướng dẫn.'
FROM @XuatVienMau X
INNER JOIN BenhNhan BN ON BN.SoCCCD = X.SoCCCD
INNER JOIN DotDieuTri D ON D.MaBenhNhan = BN.MaBenhNhan
INNER JOIN NguoiDung U ON U.TenDangNhap = X.TenBacSi
WHERE NOT EXISTS (SELECT 1 FROM PhieuXuatVien PX WHERE PX.MaDotDieuTri = D.MaDotDieuTri AND PX.DaHuy = 0);

UPDATE D SET D.MaPhieuXuat = PX.MaPhieuXuatVien, D.NgayRa = PX.NgayXuatVien,
             D.TrangThai = N'Đã ra viện', D.NgaySua = SYSDATETIME()
FROM DotDieuTri D
INNER JOIN PhieuXuatVien PX ON PX.MaDotDieuTri = D.MaDotDieuTri AND PX.DaHuy = 0
INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
WHERE BN.SoCCCD IN ('001200000001', '001200000002', '001200000003', '001200000004', '001200000005');
GO

-- Phan 10 dot vao 10 giuong rieng; ket thuc doan giuong theo ngay ra vien neu co.
DECLARE @PhanGiuongMau TABLE (SoCCCD NVARCHAR(20), TenGiuong NVARCHAR(50));
INSERT INTO @PhanGiuongMau VALUES
('001200000001', N'G101-1'), ('001200000002', N'G101-2'),
('001200000003', N'G101-3'), ('001200000004', N'G101-4'),
('001200000005', N'G102-1'), ('001200000006', N'G102-2'),
('001200000007', N'G201-1'), ('001200000008', N'G201-2'),
('001200000009', N'G301-1'), ('001200000010', N'G401-1');

UPDATE PG SET PG.MaGiuong = G.MaGiuong, PG.NgayBatDau = D.NgayVao, PG.NgayKetThuc = D.NgayRa
FROM PhanGiuong PG
INNER JOIN DotDieuTri D ON D.MaDotDieuTri = PG.MaDotDieuTri
INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
INNER JOIN @PhanGiuongMau M ON M.SoCCCD = BN.SoCCCD
INNER JOIN Giuong G ON G.TenGiuong = M.TenGiuong
WHERE PG.DaXoa = 0;
INSERT INTO PhanGiuong (MaDotDieuTri, MaGiuong, NgayBatDau, NgayKetThuc, GhiChu)
SELECT D.MaDotDieuTri, G.MaGiuong, D.NgayVao, D.NgayRa, N'Phân giường mẫu'
FROM @PhanGiuongMau M
INNER JOIN BenhNhan BN ON BN.SoCCCD = M.SoCCCD
INNER JOIN DotDieuTri D ON D.MaBenhNhan = BN.MaBenhNhan
INNER JOIN Giuong G ON G.TenGiuong = M.TenGiuong
WHERE NOT EXISTS (SELECT 1 FROM PhanGiuong PG WHERE PG.MaDotDieuTri = D.MaDotDieuTri AND PG.DaXoa = 0);
GO

-- Tao 10 phieu tam ung mau, moi dot dieu tri mot phieu.
INSERT INTO PhieuThuTamUng (MaDotDieuTri, SoTien, NgayThu, HinhThucThanhToan, NguoiThu, GhiChu)
SELECT D.MaDotDieuTri, 20000, DATEADD(DAY, 1, D.NgayVao), N'Tiền mặt', U.MaNguoiDung, N'Phiếu thu tạm ứng mẫu'
FROM DotDieuTri D
INNER JOIN NguoiDung U ON U.TenDangNhap = 'tn.thungan'
INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
WHERE BN.SoCCCD BETWEEN '001200000001' AND '001200000010'
  AND NOT EXISTS (SELECT 1 FROM PhieuThuTamUng PT WHERE PT.MaDotDieuTri = D.MaDotDieuTri AND PT.DaHuy = 0);
GO

-- Tao 5 bang ke da chot cho 5 dot da xuat vien va 10 dong chi tiet.
INSERT INTO BangKeChiPhi (MaDotDieuTri, NgayLap, TongTien, DaChot, DaChotVaoThoiDiem)
SELECT D.MaDotDieuTri, D.NgayRa, 0, 1, D.NgayRa
FROM DotDieuTri D
INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
WHERE BN.SoCCCD IN ('001200000001', '001200000002', '001200000003', '001200000004', '001200000005')
  AND D.TrangThai = N'Đã ra viện'
  AND NOT EXISTS (SELECT 1 FROM BangKeChiPhi BK WHERE BK.MaDotDieuTri = D.MaDotDieuTri AND BK.DaHuy = 0);

INSERT INTO ChiTietBangKe (MaBangKe, MaDichVu, TenKhoanMuc, DonViTinh, SoLuong, DonGia, TrongPhamViBHYT, GiaTranBHYT)
SELECT BK.MaBangKe, NULL, N'Tiền giường', N'Ngày', 7, 100000, 1, 100000
FROM BangKeChiPhi BK INNER JOIN DotDieuTri D ON D.MaDotDieuTri = BK.MaDotDieuTri
INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
WHERE BN.SoCCCD IN ('001200000001', '001200000002', '001200000003', '001200000004', '001200000005')
  AND NOT EXISTS (SELECT 1 FROM ChiTietBangKe CT WHERE CT.MaBangKe = BK.MaBangKe AND CT.TenKhoanMuc = N'Tiền giường' AND CT.DaXoa = 0);
INSERT INTO ChiTietBangKe (MaBangKe, MaDichVu, TenKhoanMuc, DonViTinh, SoLuong, DonGia, TrongPhamViBHYT, GiaTranBHYT)
SELECT BK.MaBangKe, DV.MaDichVu, N'Xét nghiệm máu', N'Lần', 1, DV.DonGia, 1, DV.DonGia
FROM BangKeChiPhi BK INNER JOIN DotDieuTri D ON D.MaDotDieuTri = BK.MaDotDieuTri
INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
INNER JOIN DichVu DV ON DV.TenDichVu = N'Xét nghiệm máu'
WHERE BN.SoCCCD IN ('001200000001', '001200000002', '001200000003', '001200000004', '001200000005')
  AND NOT EXISTS (SELECT 1 FROM ChiTietBangKe CT WHERE CT.MaBangKe = BK.MaBangKe AND CT.TenKhoanMuc = N'Xét nghiệm máu' AND CT.DaXoa = 0);
UPDATE BK SET TongTien = ISNULL((SELECT SUM(CT.SoLuong * CT.DonGia) FROM ChiTietBangKe CT WHERE CT.MaBangKe = BK.MaBangKe AND CT.DaXoa = 0), 0)
FROM BangKeChiPhi BK WHERE BK.DaChot = 1 AND BK.DaHuy = 0;
GO

-- Tao 5 hoa don mau, cong no va trang thai duoc tinh tu BHYT, tam ung va thanh toan mau.
INSERT INTO HoaDonVienPhi (MaDotDieuTri, MaBangKe, TongChiPhi, TienBHYTTra, BenhNhanTra,
                           DaTamUng, ConNo, SoTienDaThanhToan, TrangThai, DaThanhToan, NgayThanhToan)
SELECT D.MaDotDieuTri, BK.MaBangKe, T.TongChiPhi, T.TienBHYTTra, T.TongChiPhi - T.TienBHYTTra,
       A.DaTamUng, N.ConNo, P.SoTienDaThanhToan,
       CASE WHEN N.ConNo = 0 THEN N'DaThanhToan'
            WHEN P.SoTienDaThanhToan > 0 THEN N'ThanhToanMotPhan'
            ELSE N'ChuaThanhToan' END,
       CASE WHEN N.ConNo = 0 THEN 1 ELSE 0 END,
       CASE WHEN N.ConNo = 0 THEN DATEADD(DAY, 3, D.NgayVao) ELSE NULL END
FROM DotDieuTri D
INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
INNER JOIN BangKeChiPhi BK ON BK.MaDotDieuTri = D.MaDotDieuTri AND BK.DaChot = 1 AND BK.DaHuy = 0
INNER JOIN LoaiDoiTuongThanhToan L ON L.MaLoai = (SELECT TOP (1) PN.MaLoaiDoiTuongThanhToan FROM PhieuNhapVien PN WHERE PN.MaPhieuNhapVien = D.MaPhieuNhap)
CROSS APPLY (SELECT ISNULL(SUM(CT.SoLuong * CT.DonGia), 0) AS TongChiPhi,
                    ISNULL(SUM(CASE WHEN CT.TrongPhamViBHYT = 1 THEN CT.SoLuong * CT.DonGia ELSE 0 END), 0) AS ChiPhiBHYT
             FROM ChiTietBangKe CT WHERE CT.MaBangKe = BK.MaBangKe AND CT.DaXoa = 0) T0
CROSS APPLY (SELECT T0.TongChiPhi, CASE WHEN L.LaBHYT = 1 THEN ROUND(T0.ChiPhiBHYT * L.TyLeHuong, 0) ELSE 0 END AS TienBHYTTra) T
CROSS APPLY (SELECT ISNULL(SUM(PT.SoTien), 0) AS DaTamUng FROM PhieuThuTamUng PT WHERE PT.MaDotDieuTri = D.MaDotDieuTri AND PT.DaHuy = 0) A
CROSS APPLY (SELECT CASE BN.SoCCCD WHEN '001200000002' THEN 10000 WHEN '001200000003' THEN 50000 WHEN '001200000004' THEN 10000 WHEN '001200000005' THEN 120000 ELSE 0 END AS SoTienDaThanhToan) P
CROSS APPLY (SELECT CASE WHEN T.TongChiPhi - T.TienBHYTTra - A.DaTamUng - P.SoTienDaThanhToan > 0
                          THEN T.TongChiPhi - T.TienBHYTTra - A.DaTamUng - P.SoTienDaThanhToan ELSE 0 END AS ConNo) N
WHERE BN.SoCCCD IN ('001200000001', '001200000002', '001200000003', '001200000004', '001200000005')
  AND NOT EXISTS (SELECT 1 FROM HoaDonVienPhi H WHERE H.MaDotDieuTri = D.MaDotDieuTri AND H.DaHuy = 0);
GO
