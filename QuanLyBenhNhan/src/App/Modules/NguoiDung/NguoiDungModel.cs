using System;

namespace QuanLyBenhNhan.App.Modules.NguoiDung
{
    internal class NguoiDungModel
    {
        public int? MaNguoiDung { get; set; }
        public string? HoTenNguoiDung { get; set; }
        public string? TenDangNhap { get; set; }
        public string? MatKhau { get; set; }
        public string? Email { get; set; }
        public bool? DaXoa { get; set; }
        public DateTime? DaXoaVaoThoiDiem { get; set; }
        public bool? DoiMatKhauLanDauSauKhiDangNhap { get; set; }
        public int? MaVaiTro { get; set; }
        public string? TenVaiTro { get; set; }
        public DateTime? NgayTao { get; set; }
        public DateTime? NgaySua { get; set; }
    }
}
