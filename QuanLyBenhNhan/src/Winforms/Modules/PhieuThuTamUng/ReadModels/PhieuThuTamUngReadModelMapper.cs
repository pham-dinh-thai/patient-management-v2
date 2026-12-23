using QuanLyBenhNhan.src.App.Modules.PhieuThuTamUng;

namespace QuanLyBenhNhan.Winforms.Modules.PhieuThuTamUng.ReadModels
{
    internal static class PhieuThuTamUngReadModelMapper
    {
        public static QuanLyPhieuThuTamUngReadModel ToQuanLyPhieuThuTamUngReadModel(this PhieuThuTamUngModel model) => new()
        {
            MaPhieuThu = model.MaPhieuThu,
            MaDotDieuTri = model.DotDieuTri?.MaDotDieuTri,
            HoTenBenhNhan = model.DotDieuTri?.BenhNhan?.HoTen,
            SoTien = model.SoTien,
            HinhThucThanhToan = model.HinhThucThanhToan,
            NgayThu = model.NgayThu,
            HoTenNguoiThu = model.NguoiThu?.HoTenNguoiDung,
            TrangThai = model.DaHuy == true ? "Đã huỷ" : "Còn hiệu lực",
            DaHuy = model.DaHuy
        };

        public static ChiTietPhieuThuTamUngReadModel ToChiTietPhieuThuTamUngReadModel(this PhieuThuTamUngModel model) => new()
        {
            MaPhieuThu = model.MaPhieuThu,
            MaDotDieuTri = model.DotDieuTri?.MaDotDieuTri,
            MaPhieuNhap = model.DotDieuTri?.MaPhieuNhap,
            HoTenBenhNhan = model.DotDieuTri?.BenhNhan?.HoTen,
            SoCCCD = model.DotDieuTri?.BenhNhan?.SoCCCD,
            NgayVao = model.DotDieuTri?.NgayVao,
            SoTien = model.SoTien,
            HinhThucThanhToan = model.HinhThucThanhToan,
            NgayThu = model.NgayThu,
            HoTenNguoiThu = model.NguoiThu?.HoTenNguoiDung,
            GhiChu = model.GhiChu,
            DaHuy = model.DaHuy,
            DaHuyVaoThoiDiem = model.DaHuyVaoThoiDiem,
            LyDoHuy = model.LyDoHuy,
            NgayTao = model.NgayTao
        };
    }
}
