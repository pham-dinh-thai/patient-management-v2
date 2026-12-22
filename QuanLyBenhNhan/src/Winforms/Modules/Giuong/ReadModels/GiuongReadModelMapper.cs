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
    }
}