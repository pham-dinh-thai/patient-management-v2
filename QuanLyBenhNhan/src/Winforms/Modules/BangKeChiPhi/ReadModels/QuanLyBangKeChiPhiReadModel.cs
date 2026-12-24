using System;

namespace QuanLyBenhNhan.Winforms.Modules.BangKeChiPhi.ReadModels
{
    public class QuanLyBangKeChiPhiReadModel
    {
        public int? MaBangKe { get; set; }
        public int? MaDotDieuTri { get; set; }
        public string? HoTenBenhNhan { get; set; }
        public string? SoCCCD { get; set; }
        public DateTime? NgayVao { get; set; }
        public DateTime? NgayRa { get; set; }
        public string? TrangThaiDotDieuTri { get; set; }
        public DateTime? NgayLap { get; set; }
        public decimal? TongTien { get; set; }
        public bool? DaChot { get; set; }
        public bool? DaHuy { get; set; }
        public string? LyDoHuy { get; set; }
        public string? TrangThaiBangKe { get; set; }
    }
}
