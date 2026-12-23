using QuanLyBenhNhan.src.App.Modules.DotDieuTri;

namespace QuanLyBenhNhan.Winforms.Modules.DotDieuTri.ReadModels
{
    internal static class DotDieuTriReadModelMapper
    {
        public static QuanLyDotDieuTriReadModel ToQuanLyDotDieuTriReadModel(this DotDieuTriModel model) => new()
        {
            MaDotDieuTri = model.MaDotDieuTri,
            MaPhieuNhap = model.MaPhieuNhap,
            HoTenBenhNhan = model.BenhNhan?.HoTen,
            NgayVao = model.NgayVao,
            NgayXuatVien = model.NgayXuatVien ?? (model.TrangThai == "Đã ra viện" ? model.NgayRa : null),
            TenKhoa = model.GiuongHienTai?.Phong?.Khoa?.TenKhoa ?? "Chưa phân giường",
            TenPhong = model.GiuongHienTai?.Phong?.TenPhong ?? "—",
            MaGiuongHienTai = model.GiuongHienTai?.MaGiuong,
            TenGiuong = model.GiuongHienTai?.TenGiuong ?? "Chưa phân giường",
            TrangThai = model.TrangThai
        };
    }
}
