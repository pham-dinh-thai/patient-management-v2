using QuanLyBenhNhan.src.App.Modules.Phong;
using System;

namespace QuanLyBenhNhan.src.App.Modules.Giuong
{
    internal class GiuongModel
    {
        public int? MaGiuong { get; set; }
        public PhongModel? Phong { get; set; }
        public string? TenGiuong { get; set; }
        public string? LoaiGiuong { get; set; }
        public decimal? GiaGiuong { get; set; }
        public string? TrangThai { get; set; }
        public bool? DaXoa { get; set; }
        public DateTime? DaXoaVaoThoiDiem { get; set; }
        public DateTime? NgayTao { get; set; }
        public DateTime? NgaySua { get; set; }

        public int? MaPhong => Phong?.MaPhong;
        public string? TenPhong => Phong?.TenPhong;
        public string? TenKhoa => Phong?.Khoa?.TenKhoa;
    }
}
