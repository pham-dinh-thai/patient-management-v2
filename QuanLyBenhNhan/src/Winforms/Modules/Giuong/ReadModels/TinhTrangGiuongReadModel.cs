using System;

namespace QuanLyBenhNhan.Winforms.Modules.Giuong.ReadModels
{
    public class TinhTrangGiuongReadModel
    {
        public int MaGiuong { get; set; }
        public string? TenKhoa { get; set; }
        public string? TenPhong { get; set; }
        public string? TenGiuong { get; set; }
        public string? LoaiGiuong { get; set; }
        public decimal GiaGiuong { get; set; }
        public string? TinhTrang { get; set; }
        public int? MaPhieuNhapVien { get; set; }
        public string? HoTenBenhNhan { get; set; }
        public DateTime? NgayNhapVien { get; set; }
    }
}
