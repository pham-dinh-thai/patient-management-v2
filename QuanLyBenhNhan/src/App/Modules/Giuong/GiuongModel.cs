using System;

namespace QuanLyBenhNhan.App.Modules.Giuong
{
    internal class GiuongModel
    {
        public int? MaGiuong { get; set; }
        public int? MaPhong { get; set; }
        public string? TenPhong { get; set; }
        public string? TenKhoa { get; set; }
        public string? TenGiuong { get; set; }
        public string? LoaiGiuong { get; set; }
        public decimal? GiaGiuong { get; set; }
        public string? TrangThai { get; set; }
        public bool? DaXoa { get; set; }
        public DateTime? DaXoaVaoThoiDiem { get; set; }
        public DateTime? NgayTao { get; set; }
        public DateTime? NgaySua { get; set; }
    }
}
