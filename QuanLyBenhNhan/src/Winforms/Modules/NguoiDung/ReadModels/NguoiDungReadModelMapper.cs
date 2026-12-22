using QuanLyBenhNhan.src.App.Modules.NguoiDung;

namespace QuanLyBenhNhan.Winforms.Modules.NguoiDung.ReadModels
{
    internal static class NguoiDungReadModelMapper
    {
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

        public static ChiTietNguoiDungReadModel ToChiTietNguoiDungReadModel(this QuanLyNguoiDungReadModel model) => new()
        {
            MaNguoiDung = model.MaNguoiDung,
            HoTenNguoiDung = model.HoTenNguoiDung,
            TenDangNhap = model.TenDangNhap,
            Email = model.Email,
            MaVaiTro = model.MaVaiTro
        };
    }
}