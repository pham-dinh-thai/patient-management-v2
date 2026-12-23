using System;

namespace QuanLyBenhNhan.Winforms.Modules.PhieuXuatVien.ReadModels
{
    public class ChiTietPhieuXuatVienReadModel
    {
        public int? MaPhieuXuatVien { get; set; }
        public int? MaDotDieuTri { get; set; }
        public int? MaPhieuNhap { get; set; }
        public string? HoTenBenhNhan { get; set; }
        public string? SoCCCD { get; set; }
        public DateTime? NgayVao { get; set; }
        public DateTime? NgayXuatVien { get; set; }
        public string? ChanDoanRaVien { get; set; }
        public string? TinhTrangRaVien { get; set; }
        public string? HinhThucRaVien { get; set; }
        public string? LoiDan { get; set; }
        public string? HoTenBacSi { get; set; }
        public bool? DaHuy { get; set; }
        public DateTime? DaHuyVaoThoiDiem { get; set; }
        public string? LyDoHuy { get; set; }
        public DateTime? NgayTao { get; set; }
    }
}
