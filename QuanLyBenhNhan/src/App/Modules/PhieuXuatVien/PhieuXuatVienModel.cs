using QuanLyBenhNhan.src.App.Modules.DotDieuTri;
using QuanLyBenhNhan.src.App.Modules.NguoiDung;
using System;

namespace QuanLyBenhNhan.src.App.Modules.PhieuXuatVien
{
    internal class PhieuXuatVienModel
    {
        public int? MaPhieuXuatVien { get; set; }
        public DotDieuTriModel? DotDieuTri { get; set; }
        public NguoiDungModel? BacSi { get; set; }
        public DateTime? NgayXuatVien { get; set; }
        public string? ChanDoanRaVien { get; set; }
        public string? TinhTrangRaVien { get; set; }
        public string? HinhThucRaVien { get; set; }
        public string? LoiDan { get; set; }
        public bool? DaHuy { get; set; }
        public DateTime? DaHuyVaoThoiDiem { get; set; }
        public string? LyDoHuy { get; set; }
        public DateTime? NgayTao { get; set; }
        public DateTime? NgaySua { get; set; }
    }
}
