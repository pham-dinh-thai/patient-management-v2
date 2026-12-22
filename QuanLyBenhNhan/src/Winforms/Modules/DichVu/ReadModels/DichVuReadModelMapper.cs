using QuanLyBenhNhan.src.App.Modules.DichVu;

namespace QuanLyBenhNhan.Winforms.Modules.DichVu.ReadModels
{
    internal static class DichVuReadModelMapper
    {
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

        public static ChiTietDichVuReadModel ToChiTietDichVuReadModel(this QuanLyDichVuReadModel model) => new()
        {
            MaDichVu = model.MaDichVu,
            TenDichVu = model.TenDichVu,
            NhomDichVu = model.NhomDichVu,
            DonViTinh = model.DonViTinh,
            DonGia = model.DonGia,
            TrongPhamViBHYT = model.TrongPhamViBHYT
        };
    }
}