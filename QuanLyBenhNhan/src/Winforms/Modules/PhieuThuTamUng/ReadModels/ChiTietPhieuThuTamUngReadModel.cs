using System;

namespace QuanLyBenhNhan.Winforms.Modules.PhieuThuTamUng.ReadModels
{
    public class ChiTietPhieuThuTamUngReadModel
    {
        public int? MaPhieuThu { get; set; }
        public int? MaDotDieuTri { get; set; }
        public int? MaPhieuNhap { get; set; }
        public string? HoTenBenhNhan { get; set; }
        public string? SoCCCD { get; set; }
        public DateTime? NgayVao { get; set; }
        public decimal? SoTien { get; set; }
        public string? HinhThucThanhToan { get; set; }
        public DateTime? NgayThu { get; set; }
        public string? HoTenNguoiThu { get; set; }
        public string? GhiChu { get; set; }
        public bool? DaHuy { get; set; }
        public DateTime? DaHuyVaoThoiDiem { get; set; }
        public string? LyDoHuy { get; set; }
        public DateTime? NgayTao { get; set; }
    }
}
