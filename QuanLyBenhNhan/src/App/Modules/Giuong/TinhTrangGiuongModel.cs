using System;

namespace QuanLyBenhNhan.src.App.Modules.Giuong
{
    internal class TinhTrangGiuongModel
    {
        public int MaGiuong { get; set; }
        public string TenKhoa { get; set; } = string.Empty;
        public string TenPhong { get; set; } = string.Empty;
        public string TenGiuong { get; set; } = string.Empty;
        public string? LoaiGiuong { get; set; }
        public decimal GiaGiuong { get; set; }
        public string TinhTrang { get; set; } = string.Empty;
        public int? MaPhieuNhapVien { get; set; }
        public string? HoTenBenhNhan { get; set; }
        public DateTime? NgayNhapVien { get; set; }
    }
}
