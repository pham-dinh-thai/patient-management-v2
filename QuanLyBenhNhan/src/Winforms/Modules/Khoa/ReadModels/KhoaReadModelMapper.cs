using QuanLyBenhNhan.src.App.Modules.Khoa;

namespace QuanLyBenhNhan.Winforms.Modules.Khoa.ReadModels
{
    internal static class KhoaReadModelMapper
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

        public static ChiTietKhoaReadModel ToChiTietKhoaReadModel(this QuanLyKhoaReadModel model) => new()
        {
            MaKhoa = model.MaKhoa,
            TenKhoa = model.TenKhoa,
            MoTa = model.MoTa
        };
    }
}