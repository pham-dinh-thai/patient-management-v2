using System;

namespace QuanLyBenhNhan.Winforms.Modules.PhanGiuong.ReadModels
{
    public class QuanLyPhanGiuongReadModel
    {
        public int? MaPhanGiuong { get; set; }
        public int? MaDotDieuTri { get; set; }
        public string? HoTenBenhNhan { get; set; }
        public string? SoCCCD { get; set; }
        public string? TenKhoa { get; set; }
        public string? TenPhong { get; set; }
        public string? TenGiuong { get; set; }
        public DateTime? NgayBatDau { get; set; }
        public DateTime? NgayKetThuc { get; set; }
        public string? TrangThai { get; set; }
        public string? GhiChu { get; set; }
    }
}
