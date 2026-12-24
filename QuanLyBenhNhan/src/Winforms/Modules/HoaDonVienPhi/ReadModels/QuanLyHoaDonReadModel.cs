using System;

namespace QuanLyBenhNhan.Winforms.Modules.HoaDonVienPhi.ReadModels
{
    public class QuanLyHoaDonReadModel
    {
        public int? MaHoaDon { get; set; }
        public int? MaDotDieuTri { get; set; }
        public int? MaBangKe { get; set; }
        public string? HoTenBenhNhan { get; set; }
        public string? SoCCCD { get; set; }
        public DateTime? NgayVao { get; set; }
        public DateTime? NgayRa { get; set; }
        public string? TrangThaiDotDieuTri { get; set; }
        public DateTime? NgayTao { get; set; }
        public decimal TongChiPhi { get; set; }
        public decimal TienBHYTTra { get; set; }
        public decimal BenhNhanTra { get; set; }
        public decimal DaTamUng { get; set; }
        public decimal ConNo { get; set; }
        public decimal SoTienDaThanhToan { get; set; }
        public string TrangThai { get; set; } = "ChuaThanhToan";
        public string TrangThaiHienThi { get; set; } = "";
        public bool DaThanhToan { get; set; }
        public DateTime? NgayThanhToan { get; set; }
        public bool DaHuy { get; set; }
        public string? LyDoHuy { get; set; }
        public string? TenLoaiDoiTuongThanhToan { get; set; }
        public decimal? TyLeHuong { get; set; }
    }
}
