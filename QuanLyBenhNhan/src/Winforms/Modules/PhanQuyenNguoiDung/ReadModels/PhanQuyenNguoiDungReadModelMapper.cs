using QuanLyBenhNhan.src.App.Modules.PhanQuyenNguoiDung;

namespace QuanLyBenhNhan.Winforms.Modules.PhanQuyenNguoiDung.ReadModels
{
    internal static class PhanQuyenNguoiDungReadModelMapper
    {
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

        public static ChiTietVaiTroReadModel ToChiTietVaiTroReadModel(this QuanLyVaiTroReadModel model) => new()
        {
            MaVaiTro = model.MaVaiTro,
            TenVaiTro = model.TenVaiTro
        };
    }
}