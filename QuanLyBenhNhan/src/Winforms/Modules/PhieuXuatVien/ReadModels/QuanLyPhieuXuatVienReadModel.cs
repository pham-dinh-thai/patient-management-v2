using System;

namespace QuanLyBenhNhan.Winforms.Modules.PhieuXuatVien.ReadModels
{
    public class QuanLyPhieuXuatVienReadModel
    {
        public int? MaPhieuXuatVien { get; set; }
        public int? MaDotDieuTri { get; set; }
        public string? HoTenBenhNhan { get; set; }
        public DateTime? NgayXuatVien { get; set; }
        public string? ChanDoanRaVien { get; set; }
        public string? TinhTrangRaVien { get; set; }
        public string? HinhThucRaVien { get; set; }
        public string? HoTenBacSi { get; set; }
        public bool? DaHuy { get; set; }
    }
}
