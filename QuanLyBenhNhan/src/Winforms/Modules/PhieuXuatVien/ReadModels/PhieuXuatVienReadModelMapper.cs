using QuanLyBenhNhan.src.App.Modules.PhieuXuatVien;

namespace QuanLyBenhNhan.Winforms.Modules.PhieuXuatVien.ReadModels
{
    internal static class PhieuXuatVienReadModelMapper
    {
        public static QuanLyPhieuXuatVienReadModel ToQuanLyPhieuXuatVienReadModel(this PhieuXuatVienModel model) => new()
        {
            MaPhieuXuatVien = model.MaPhieuXuatVien,
            MaDotDieuTri = model.DotDieuTri?.MaDotDieuTri,
            HoTenBenhNhan = model.DotDieuTri?.BenhNhan?.HoTen,
            NgayXuatVien = model.NgayXuatVien,
            ChanDoanRaVien = model.ChanDoanRaVien,
            TinhTrangRaVien = model.TinhTrangRaVien,
            HinhThucRaVien = model.HinhThucRaVien,
            HoTenBacSi = model.BacSi?.HoTenNguoiDung,
            DaHuy = model.DaHuy
        };

        public static ChiTietPhieuXuatVienReadModel ToChiTietPhieuXuatVienReadModel(this PhieuXuatVienModel model) => new()
        {
            MaPhieuXuatVien = model.MaPhieuXuatVien,
            MaDotDieuTri = model.DotDieuTri?.MaDotDieuTri,
            MaPhieuNhap = model.DotDieuTri?.MaPhieuNhap,
            HoTenBenhNhan = model.DotDieuTri?.BenhNhan?.HoTen,
            SoCCCD = model.DotDieuTri?.BenhNhan?.SoCCCD,
            NgayVao = model.DotDieuTri?.NgayVao,
            NgayXuatVien = model.NgayXuatVien,
            ChanDoanRaVien = model.ChanDoanRaVien,
            TinhTrangRaVien = model.TinhTrangRaVien,
            HinhThucRaVien = model.HinhThucRaVien,
            LoiDan = model.LoiDan,
            HoTenBacSi = model.BacSi?.HoTenNguoiDung,
            DaHuy = model.DaHuy,
            DaHuyVaoThoiDiem = model.DaHuyVaoThoiDiem,
            LyDoHuy = model.LyDoHuy,
            NgayTao = model.NgayTao
        };
    }
}
