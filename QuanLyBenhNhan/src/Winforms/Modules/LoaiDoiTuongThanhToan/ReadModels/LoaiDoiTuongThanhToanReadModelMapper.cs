using QuanLyBenhNhan.src.App.Modules.LoaiDoiTuongThanhToan;

namespace QuanLyBenhNhan.Winforms.Modules.LoaiDoiTuongThanhToan.ReadModels
{
    internal static class LoaiDoiTuongThanhToanReadModelMapper
    {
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

        public static ChiTietLoaiDoiTuongThanhToanReadModel ToChiTietLoaiDoiTuongThanhToanReadModel(this QuanLyLoaiDoiTuongThanhToanReadModel model) => new()
        {
            MaLoai = model.MaLoai,
            TenLoai = model.TenLoai,
            TyLeHuong = model.TyLeHuong,
            LaBHYT = model.LaBHYT,
            MoTa = model.MoTa
        };
    }
}