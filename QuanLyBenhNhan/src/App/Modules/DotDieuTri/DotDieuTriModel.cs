using QuanLyBenhNhan.src.App.Modules.BenhNhan;
using QuanLyBenhNhan.src.App.Modules.Giuong;
using System;

namespace QuanLyBenhNhan.src.App.Modules.DotDieuTri
{
    internal class DotDieuTriModel
    {
        public int? MaDotDieuTri { get; set; }
        public BenhNhanModel? BenhNhan { get; set; }
        public int? MaPhieuNhap { get; set; }
        public int? MaPhieuXuat { get; set; }
        public DateTime? NgayVao { get; set; }
        public DateTime? NgayRa { get; set; }
        public DateTime? NgayXuatVien { get; set; }
        public string? TrangThai { get; set; }
        public GiuongModel? GiuongHienTai { get; set; }
        public DateTime? NgayTao { get; set; }
        public DateTime? NgaySua { get; set; }
    }
}
