using System;

namespace QuanLyBenhNhan.Winforms.Modules.NguoiDung.ReadModels
{
    public class QuanLyNguoiDungReadModel
    {
        public int? MaNguoiDung { get; set; }
        public string? HoTenNguoiDung { get; set; }
        public string? TenDangNhap { get; set; }
        public string? Email { get; set; }
        public int? MaVaiTro { get; set; }
        public string? TenVaiTro { get; set; }
        public DateTime? NgayTao { get; set; }
        public DateTime? NgaySua { get; set; }
    }
}
