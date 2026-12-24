using QuanLyBenhNhan.src.App.Modules.BangKeChiPhi;

namespace QuanLyBenhNhan.Winforms.Modules.BangKeChiPhi.ReadModels
{
    internal static class BangKeChiPhiReadModelMapper
    {
        public static QuanLyBangKeChiPhiReadModel ToQuanLyBangKeReadModel(this BangKeChiPhiModel model) => new()
        {
            MaBangKe = model.MaBangKe,
            MaDotDieuTri = model.DotDieuTri?.MaDotDieuTri,
            HoTenBenhNhan = model.DotDieuTri?.BenhNhan?.HoTen,
            SoCCCD = model.DotDieuTri?.BenhNhan?.SoCCCD,
            NgayVao = model.DotDieuTri?.NgayVao,
            NgayRa = model.DotDieuTri?.NgayRa,
            TrangThaiDotDieuTri = model.DotDieuTri?.TrangThai,
            NgayLap = model.NgayLap,
            TongTien = model.TongTien,
            DaChot = model.DaChot,
            DaHuy = model.DaHuy,
            LyDoHuy = model.LyDoHuy,
            TrangThaiBangKe = model.DaHuy == true
                ? "Đã hủy"
                : (model.DaChot == true ? "Đã chốt" : "Chưa chốt")
        };

        public static ChiTietBangKeReadModel ToChiTietBangKeReadModel(this ChiTietBangKeModel model) => new()
        {
            MaChiTiet = model.MaChiTiet,
            MaBangKe = model.MaBangKe,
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
