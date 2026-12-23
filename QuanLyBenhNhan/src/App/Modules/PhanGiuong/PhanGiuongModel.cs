using QuanLyBenhNhan.src.App.Modules.BenhNhan;
using QuanLyBenhNhan.src.App.Modules.Giuong;
using QuanLyBenhNhan.src.App.Modules.Khoa;
using QuanLyBenhNhan.src.App.Modules.Phong;
using System;

namespace QuanLyBenhNhan.src.App.Modules.PhanGiuong
{
    internal class PhanGiuongModel
    {
        public int? MaPhanGiuong { get; set; }
        public int? MaDotDieuTri { get; set; }
        public BenhNhanModel? BenhNhan { get; set; }
        public GiuongModel? Giuong { get; set; }
        public DateTime? NgayBatDau { get; set; }
        public DateTime? NgayKetThuc { get; set; }
        public string? GhiChu { get; set; }
        public DateTime? NgayTao { get; set; }
        public DateTime? NgaySua { get; set; }

        public string? TenKhoa => Giuong?.Phong?.Khoa?.TenKhoa;
        public string? TenPhong => Giuong?.Phong?.TenPhong;
        public string? TenGiuong => Giuong?.TenGiuong;
    }
}
