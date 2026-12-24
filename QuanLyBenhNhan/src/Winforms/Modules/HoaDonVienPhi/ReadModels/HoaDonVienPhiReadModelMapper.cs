using QuanLyBenhNhan.src.App.Modules.BangKeChiPhi;
using QuanLyBenhNhan.src.App.Modules.HoaDonVienPhi;

namespace QuanLyBenhNhan.Winforms.Modules.HoaDonVienPhi.ReadModels
{
    internal static class HoaDonVienPhiReadModelMapper
    {
        public static QuanLyHoaDonReadModel ToQuanLyHoaDonReadModel(this HoaDonVienPhiModel model) => new()
        {
            MaHoaDon = model.MaHoaDon,
            MaDotDieuTri = model.DotDieuTri?.MaDotDieuTri,
            MaBangKe = model.MaBangKe,
            HoTenBenhNhan = model.DotDieuTri?.BenhNhan?.HoTen,
            SoCCCD = model.DotDieuTri?.BenhNhan?.SoCCCD,
            NgayVao = model.DotDieuTri?.NgayVao,
            NgayRa = model.DotDieuTri?.NgayRa,
            TrangThaiDotDieuTri = model.DotDieuTri?.TrangThai,
            NgayTao = model.NgayTao,
            TongChiPhi = model.TongChiPhi,
            TienBHYTTra = model.TienBHYTTra,
            BenhNhanTra = model.BenhNhanTra,
            DaTamUng = model.DaTamUng,
            ConNo = model.ConNo,
            SoTienDaThanhToan = model.SoTienDaThanhToan,
            TrangThai = model.TrangThai,
            TrangThaiHienThi = model.TrangThaiHienThi,
            DaThanhToan = model.DaThanhToan,
            NgayThanhToan = model.NgayThanhToan,
            DaHuy = model.DaHuy,
            LyDoHuy = model.LyDoHuy,
            TenLoaiDoiTuongThanhToan = model.TenLoaiDoiTuongThanhToan,
            TyLeHuong = model.TyLeHuong
        };

        public static ChiTietHoaDonReadModel ToChiTietHoaDonReadModel(this ChiTietBangKeModel model) => new()
        {
            MaChiTiet = model.MaChiTiet,
            MaDichVu = model.MaDichVu,
            TenKhoanMuc = model.TenKhoanMuc,
            DonViTinh = model.DonViTinh,
            SoLuong = model.SoLuong,
            DonGia = model.DonGia,
            ThanhTien = model.ThanhTien,
            TrongPhamViBHYT = model.TrongPhamViBHYT,
            GiaTranBHYT = model.GiaTranBHYT,
            TrongPhamViBHYTHienThi = model.TrongPhamViBHYT == true ? "Có" : "Không"
        };
    }
}
