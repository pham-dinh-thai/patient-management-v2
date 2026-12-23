using QuanLyBenhNhan.src.App.Modules.Giuong;

namespace QuanLyBenhNhan.Winforms.Modules.Giuong.ReadModels
{
    internal static class GiuongReadModelMapper
    {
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

        public static ChiTietGiuongReadModel ToChiTietGiuongReadModel(this QuanLyGiuongReadModel model) => new()
        {
            MaGiuong = model.MaGiuong,
            MaPhong = model.MaPhong,
            TenGiuong = model.TenGiuong,
            LoaiGiuong = model.LoaiGiuong,
            GiaGiuong = model.GiaGiuong,
            TrangThai = model.TrangThai
        };

        public static TinhTrangGiuongReadModel ToTinhTrangGiuongReadModel(this TinhTrangGiuongModel model) => new()
        {
            MaGiuong = model.MaGiuong,
            TenKhoa = model.TenKhoa,
            TenPhong = model.TenPhong,
            TenGiuong = model.TenGiuong,
            LoaiGiuong = model.LoaiGiuong,
            GiaGiuong = model.GiaGiuong,
            TinhTrang = model.TinhTrang,
            MaPhieuNhapVien = model.MaPhieuNhapVien,
            HoTenBenhNhan = model.HoTenBenhNhan,
            NgayNhapVien = model.NgayNhapVien
        };
    }
}