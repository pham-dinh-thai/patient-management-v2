using System;

namespace QuanLyBenhNhan.Winforms.Modules.DotDieuTri.ReadModels
{
    public class QuanLyDotDieuTriReadModel
    {
        public int? MaDotDieuTri { get; set; }
        public int? MaPhieuNhap { get; set; }
        public string? HoTenBenhNhan { get; set; }
        public DateTime? NgayVao { get; set; }
        public DateTime? NgayXuatVien { get; set; }
        public string? TenKhoa { get; set; }
        public string? TenPhong { get; set; }
        public int? MaGiuongHienTai { get; set; }
        public string? TenGiuong { get; set; }
        public string? TrangThai { get; set; }
    }
}
