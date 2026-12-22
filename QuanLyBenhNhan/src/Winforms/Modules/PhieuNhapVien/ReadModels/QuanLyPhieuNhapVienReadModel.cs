using System;

namespace QuanLyBenhNhan.Winforms.Modules.PhieuNhapVien.ReadModels
{
    public class QuanLyPhieuNhapVienReadModel
    {
        public int? MaPhieuNhapVien { get; set; }
        public DateTime? NgayNhapVien { get; set; }
        public string? HoTenBenhNhan { get; set; }
        public string? TenLoaiDoiTuongThanhToan { get; set; }
        public string? TenPhong { get; set; }
        public string? TenGiuong { get; set; }
        public string? HoTenBacSi { get; set; }
        public bool? DaHuy { get; set; }
    }
}
