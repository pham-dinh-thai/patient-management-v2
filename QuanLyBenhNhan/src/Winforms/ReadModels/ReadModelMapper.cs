using QuanLyBenhNhan.src.App.Modules.BenhNhan;
using QuanLyBenhNhan.src.App.Modules.DichVu;
using QuanLyBenhNhan.src.App.Modules.Giuong;
using QuanLyBenhNhan.src.App.Modules.Khoa;
using QuanLyBenhNhan.src.App.Modules.LoaiDoiTuongThanhToan;
using QuanLyBenhNhan.src.App.Modules.NguoiDung;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.src.App.Modules.PhanQuyenNguoiDung;
using QuanLyBenhNhan.src.App.Modules.PhieuNhapVien;
using QuanLyBenhNhan.src.App.Modules.Phong;

namespace QuanLyBenhNhan.Winforms.ReadModels
{
    internal static class ReadModelMapper
    {
        public static QuanLyKhoaReadModel ToQuanLyKhoaReadModel(this KhoaModel model) => new()
        {
            MaKhoa = model.MaKhoa,
            TenKhoa = model.TenKhoa,
            MoTa = model.MoTa,
            NgayTao = model.NgayTao,
            NgaySua = model.NgaySua
        };

        public static ChiTietKhoaReadModel ToChiTietKhoaReadModel(this KhoaModel model) => new()
        {
            MaKhoa = model.MaKhoa,
            TenKhoa = model.TenKhoa,
            MoTa = model.MoTa
        };

        public static QuanLyPhongReadModel ToQuanLyPhongReadModel(this PhongModel model) => new()
        {
            MaPhong = model.MaPhong,
            MaKhoa = model.MaKhoa,
            TenKhoa = model.TenKhoa,
            TenPhong = model.TenPhong,
            LoaiPhong = model.LoaiPhong,
            SucChua = model.SucChua,
            NgayTao = model.NgayTao,
            NgaySua = model.NgaySua
        };

        public static ChiTietPhongReadModel ToChiTietPhongReadModel(this PhongModel model) => new()
        {
            MaPhong = model.MaPhong,
            MaKhoa = model.MaKhoa,
            TenPhong = model.TenPhong,
            LoaiPhong = model.LoaiPhong,
            SucChua = model.SucChua
        };

        public static QuanLyGiuongReadModel ToQuanLyGiuongReadModel(this GiuongModel model) => new()
        {
            MaGiuong = model.MaGiuong,
            MaPhong = model.MaPhong,
            TenPhong = model.TenPhong,
            TenKhoa = model.TenKhoa,
            TenGiuong = model.TenGiuong,
            LoaiGiuong = model.LoaiGiuong,
            GiaGiuong = model.GiaGiuong,
            TrangThai = model.TrangThai,
            NgayTao = model.NgayTao,
            NgaySua = model.NgaySua
        };

        public static ChiTietGiuongReadModel ToChiTietGiuongReadModel(this GiuongModel model) => new()
        {
            MaGiuong = model.MaGiuong,
            MaPhong = model.MaPhong,
            TenGiuong = model.TenGiuong,
            LoaiGiuong = model.LoaiGiuong,
            GiaGiuong = model.GiaGiuong,
            TrangThai = model.TrangThai
        };

        public static QuanLyDichVuReadModel ToQuanLyDichVuReadModel(this DichVuModel model) => new()
        {
            MaDichVu = model.MaDichVu,
            TenDichVu = model.TenDichVu,
            NhomDichVu = model.NhomDichVu,
            DonViTinh = model.DonViTinh,
            DonGia = model.DonGia,
            TrongPhamViBHYT = model.TrongPhamViBHYT,
            NgayTao = model.NgayTao,
            NgaySua = model.NgaySua
        };

        public static ChiTietDichVuReadModel ToChiTietDichVuReadModel(this DichVuModel model) => new()
        {
            MaDichVu = model.MaDichVu,
            TenDichVu = model.TenDichVu,
            NhomDichVu = model.NhomDichVu,
            DonViTinh = model.DonViTinh,
            DonGia = model.DonGia,
            TrongPhamViBHYT = model.TrongPhamViBHYT
        };

        public static QuanLyLoaiDoiTuongThanhToanReadModel ToQuanLyLoaiDoiTuongThanhToanReadModel(this LoaiDoiTuongThanhToanModel model) => new()
        {
            MaLoai = model.MaLoai,
            TenLoai = model.TenLoai,
            TyLeHuong = model.TyLeHuong,
            LaBHYT = model.LaBHYT,
            MoTa = model.MoTa,
            NgayTao = model.NgayTao,
            NgaySua = model.NgaySua
        };

        public static ChiTietLoaiDoiTuongThanhToanReadModel ToChiTietLoaiDoiTuongThanhToanReadModel(this LoaiDoiTuongThanhToanModel model) => new()
        {
            MaLoai = model.MaLoai,
            TenLoai = model.TenLoai,
            TyLeHuong = model.TyLeHuong,
            LaBHYT = model.LaBHYT,
            MoTa = model.MoTa
        };

        public static QuanLyBenhNhanReadModel ToQuanLyBenhNhanReadModel(this BenhNhanModel model) => new()
        {
            MaBenhNhan = model.MaBenhNhan,
            HoTen = model.HoTen,
            NgaySinh = model.NgaySinh,
            GioiTinh = model.GioiTinh,
            SoCCCD = model.SoCCCD,
            SoBHYT = model.SoBHYT,
            DiaChi = model.DiaChi,
            SoDienThoai = model.SoDienThoai,
            NgheNghiep = model.NgheNghiep,
            DanToc = model.DanToc,
            NguoiThanLienHe = model.NguoiThanLienHe,
            SDTNguoiThan = model.SDTNguoiThan,
            NgayTao = model.NgayTao,
            NgaySua = model.NgaySua
        };

        public static ChiTietBenhNhanReadModel ToChiTietBenhNhanReadModel(this BenhNhanModel model) => new()
        {
            MaBenhNhan = model.MaBenhNhan,
            HoTen = model.HoTen,
            NgaySinh = model.NgaySinh,
            GioiTinh = model.GioiTinh,
            SoCCCD = model.SoCCCD,
            SoBHYT = model.SoBHYT,
            DiaChi = model.DiaChi,
            SoDienThoai = model.SoDienThoai,
            NgheNghiep = model.NgheNghiep,
            DanToc = model.DanToc,
            NguoiThanLienHe = model.NguoiThanLienHe,
            SDTNguoiThan = model.SDTNguoiThan
        };

        public static QuanLyNguoiDungReadModel ToQuanLyNguoiDungReadModel(this NguoiDungModel model) => new()
        {
            MaNguoiDung = model.MaNguoiDung,
            HoTenNguoiDung = model.HoTenNguoiDung,
            TenDangNhap = model.TenDangNhap,
            Email = model.Email,
            MaVaiTro = model.MaVaiTro,
            TenVaiTro = model.TenVaiTro,
            NgayTao = model.NgayTao,
            NgaySua = model.NgaySua
        };

        public static ChiTietNguoiDungReadModel ToChiTietNguoiDungReadModel(this NguoiDungModel model) => new()
        {
            MaNguoiDung = model.MaNguoiDung,
            HoTenNguoiDung = model.HoTenNguoiDung,
            TenDangNhap = model.TenDangNhap,
            Email = model.Email,
            MaVaiTro = model.MaVaiTro
        };

        public static QuanLyVaiTroReadModel ToQuanLyVaiTroReadModel(this VaiTroModel model) => new()
        {
            MaVaiTro = model.MaVaiTro,
            TenVaiTro = model.TenVaiTro,
            NgayTao = model.NgayTao,
            NgaySua = model.NgaySua
        };

        public static ChiTietVaiTroReadModel ToChiTietVaiTroReadModel(this VaiTroModel model) => new()
        {
            MaVaiTro = model.MaVaiTro,
            TenVaiTro = model.TenVaiTro
        };

        public static ChiTietKhoaReadModel ToChiTietKhoaReadModel(this QuanLyKhoaReadModel model) => new()
        {
            MaKhoa = model.MaKhoa,
            TenKhoa = model.TenKhoa,
            MoTa = model.MoTa
        };

        public static ChiTietPhongReadModel ToChiTietPhongReadModel(this QuanLyPhongReadModel model) => new()
        {
            MaPhong = model.MaPhong,
            MaKhoa = model.MaKhoa,
            TenPhong = model.TenPhong,
            LoaiPhong = model.LoaiPhong,
            SucChua = model.SucChua
        };

        public static ChiTietGiuongReadModel ToChiTietGiuongReadModel(this QuanLyGiuongReadModel model) => new()
        {
            MaGiuong = model.MaGiuong,
            MaPhong = model.MaPhong,
            TenGiuong = model.TenGiuong,
            LoaiGiuong = model.LoaiGiuong,
            GiaGiuong = model.GiaGiuong,
            TrangThai = model.TrangThai
        };

        public static ChiTietDichVuReadModel ToChiTietDichVuReadModel(this QuanLyDichVuReadModel model) => new()
        {
            MaDichVu = model.MaDichVu,
            TenDichVu = model.TenDichVu,
            NhomDichVu = model.NhomDichVu,
            DonViTinh = model.DonViTinh,
            DonGia = model.DonGia,
            TrongPhamViBHYT = model.TrongPhamViBHYT
        };

        public static ChiTietLoaiDoiTuongThanhToanReadModel ToChiTietLoaiDoiTuongThanhToanReadModel(this QuanLyLoaiDoiTuongThanhToanReadModel model) => new()
        {
            MaLoai = model.MaLoai,
            TenLoai = model.TenLoai,
            TyLeHuong = model.TyLeHuong,
            LaBHYT = model.LaBHYT,
            MoTa = model.MoTa
        };

        public static ChiTietBenhNhanReadModel ToChiTietBenhNhanReadModel(this QuanLyBenhNhanReadModel model) => new()
        {
            MaBenhNhan = model.MaBenhNhan,
            HoTen = model.HoTen,
            NgaySinh = model.NgaySinh,
            GioiTinh = model.GioiTinh,
            SoCCCD = model.SoCCCD,
            SoBHYT = model.SoBHYT,
            DiaChi = model.DiaChi,
            SoDienThoai = model.SoDienThoai,
            NgheNghiep = model.NgheNghiep,
            DanToc = model.DanToc,
            NguoiThanLienHe = model.NguoiThanLienHe,
            SDTNguoiThan = model.SDTNguoiThan
        };

        public static ChiTietNguoiDungReadModel ToChiTietNguoiDungReadModel(this QuanLyNguoiDungReadModel model) => new()
        {
            MaNguoiDung = model.MaNguoiDung,
            HoTenNguoiDung = model.HoTenNguoiDung,
            TenDangNhap = model.TenDangNhap,
            Email = model.Email,
            MaVaiTro = model.MaVaiTro
        };

        public static ChiTietVaiTroReadModel ToChiTietVaiTroReadModel(this QuanLyVaiTroReadModel model) => new()
        {
            MaVaiTro = model.MaVaiTro,
            TenVaiTro = model.TenVaiTro
        };

        public static QuanLyPhieuNhapVienReadModel ToQuanLyPhieuNhapVienReadModel(this PhieuNhapVienModel model) => new()
        {
            MaPhieuNhapVien = model.MaPhieuNhapVien,
            NgayNhapVien = model.NgayNhapVien,
            HoTenBenhNhan = model.BenhNhan?.HoTen,
            TenLoaiDoiTuongThanhToan = model.LoaiDoiTuongThanhToan?.TenLoai,
            TenPhong = model.GiuongBanDau?.Phong?.TenPhong,
            TenGiuong = model.GiuongBanDau?.TenGiuong,
            HoTenBacSi = model.BacSi?.HoTenNguoiDung,
            DaHuy = model.DaHuy
        };

        public static ChiTietPhieuNhapVienReadModel ToChiTietPhieuNhapVienReadModel(this PhieuNhapVienModel model) => new()
        {
            MaPhieuNhapVien = model.MaPhieuNhapVien,
            MaBenhNhan = model.BenhNhan?.MaBenhNhan,
            MaLoaiDoiTuongThanhToan = model.LoaiDoiTuongThanhToan?.MaLoai,
            MaGiuong = model.GiuongBanDau?.MaGiuong,
            MaBacSi = model.BacSi?.MaNguoiDung,
            LyDoNhapVien = model.LyDoNhapVien,
            ChanDoanSoBo = model.ChanDoanSoBo,
            GhiChu = model.GhiChu,
            DaHuy = model.DaHuy,
            LyDoHuy = model.LyDoHuy
        };

        public static QuanLyNhatKyHoatDongReadModel ToQuanLyNhatKyHoatDongReadModel(this NhatKyHoatDongModel model) => new()
        {
            MaNhatKy = model.MaNhatKy,
            ThoiDiemXayRa = model.ThoiDiemXayRa,
            HanhDong = model.HanhDong,
            TacNhan = model.TacNhan,
            DoiTuongBiTacDong = model.DoiTuongBiTacDong,
            Metadata = model.Metadata,
            DiaChiIp = model.DiaChiIp
        };
    }
}
