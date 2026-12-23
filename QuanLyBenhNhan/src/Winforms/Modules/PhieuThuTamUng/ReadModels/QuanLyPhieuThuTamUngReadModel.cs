using System;

namespace QuanLyBenhNhan.Winforms.Modules.PhieuThuTamUng.ReadModels
{
    public class QuanLyPhieuThuTamUngReadModel
    {
        public int? MaPhieuThu { get; set; }
        public int? MaDotDieuTri { get; set; }
        public string? HoTenBenhNhan { get; set; }
        public decimal? SoTien { get; set; }
        public string? HinhThucThanhToan { get; set; }
        public DateTime? NgayThu { get; set; }
        public string? HoTenNguoiThu { get; set; }
        public string? TrangThai { get; set; }
        public bool? DaHuy { get; set; }
    }
}
