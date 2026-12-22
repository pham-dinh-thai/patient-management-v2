using QuanLyBenhNhan.src.App.Modules.Phong;

namespace QuanLyBenhNhan.Winforms.Modules.Phong.ReadModels
{
    internal static class PhongReadModelMapper
    {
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

        public static ChiTietPhongReadModel ToChiTietPhongReadModel(this QuanLyPhongReadModel model) => new()
        {
            MaPhong = model.MaPhong,
            MaKhoa = model.MaKhoa,
            TenPhong = model.TenPhong,
            LoaiPhong = model.LoaiPhong,
            SucChua = model.SucChua
        };
    }
}