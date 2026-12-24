using QuanLyBenhNhan.src.App.Modules.BenhNhan;
using QuanLyBenhNhan.src.App.Modules.LoaiDoiTuongThanhToan;
using QuanLyBenhNhan.src.App.Modules.NguoiDung;
using System;

namespace QuanLyBenhNhan.src.App.Modules.PhieuNhapVien
{
    internal class PhieuNhapVienModel
    {
        public int? MaPhieuNhapVien { get; set; }
        public BenhNhanModel? BenhNhan { get; set; }
        public LoaiDoiTuongThanhToanModel? LoaiDoiTuongThanhToan { get; set; }
        public NguoiDungModel? BacSi { get; set; }
        public DateTime? NgayNhapVien { get; set; }
        public string? LyDoNhapVien { get; set; }
        public string? ChanDoanSoBo { get; set; }
        public string? GhiChu { get; set; }
        public bool? DaHuy { get; set; }
        public DateTime? DaHuyVaoThoiDiem { get; set; }
        public string? LyDoHuy { get; set; }
        public DateTime? NgayTao { get; set; }
        public DateTime? NgaySua { get; set; }

        public string? TenKhoa { get; set; }
        public string? TenPhong { get; set; }
        public string? TenGiuong { get; set; }
    }
}
