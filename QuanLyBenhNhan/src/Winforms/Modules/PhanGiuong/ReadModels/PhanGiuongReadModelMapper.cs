using QuanLyBenhNhan.src.App.Modules.PhanGiuong;

namespace QuanLyBenhNhan.Winforms.Modules.PhanGiuong.ReadModels
{
    internal static class PhanGiuongReadModelMapper
    {
        public static QuanLyPhanGiuongReadModel ToQuanLyPhanGiuongReadModel(this PhanGiuongModel model) => new()
        {
            MaPhanGiuong = model.MaPhanGiuong,
            MaDotDieuTri = model.MaDotDieuTri,
            HoTenBenhNhan = model.BenhNhan?.HoTen,
            SoCCCD = model.BenhNhan?.SoCCCD,
            TenKhoa = model.TenKhoa,
            TenPhong = model.TenPhong,
            TenGiuong = model.TenGiuong,
            NgayBatDau = model.NgayBatDau,
            NgayKetThuc = model.NgayKetThuc,
            TrangThai = model.NgayKetThuc is null ? "Đang phân giường" : "Đã kết thúc",
            GhiChu = model.GhiChu
        };
    }
}
