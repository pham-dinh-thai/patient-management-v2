using QuanLyBenhNhan.src.App.Modules.PhieuNhapVien;

namespace QuanLyBenhNhan.Winforms.Modules.PhieuNhapVien.ReadModels
{
    internal static class PhieuNhapVienReadModelMapper
    {
        public static QuanLyPhieuNhapVienReadModel ToQuanLyPhieuNhapVienReadModel(this PhieuNhapVienModel model) => new()
        {
            MaPhieuNhapVien = model.MaPhieuNhapVien,
            NgayNhapVien = model.NgayNhapVien,
            HoTenBenhNhan = model.BenhNhan?.HoTen,
            TenLoaiDoiTuongThanhToan = model.LoaiDoiTuongThanhToan?.TenLoai,
            TenPhong = model.GiuongBanDau?.Phong?.TenPhong,
            TenGiuong = model.GiuongBanDau?.TenGiuong,
            HoTenBacSi = model.BacSi?.HoTenNguoiDung,
            DaHuy = model.DaHuy
        };

        public static ChiTietPhieuNhapVienReadModel ToChiTietPhieuNhapVienReadModel(this PhieuNhapVienModel model) => new()
        {
            MaPhieuNhapVien = model.MaPhieuNhapVien,
            MaBenhNhan = model.BenhNhan?.MaBenhNhan,
            MaLoaiDoiTuongThanhToan = model.LoaiDoiTuongThanhToan?.MaLoai,
            MaGiuong = model.GiuongBanDau?.MaGiuong,
            MaBacSi = model.BacSi?.MaNguoiDung,
            LyDoNhapVien = model.LyDoNhapVien,
            ChanDoanSoBo = model.ChanDoanSoBo,
            GhiChu = model.GhiChu,
            DaHuy = model.DaHuy,
            LyDoHuy = model.LyDoHuy
        };
    }
}