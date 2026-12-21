using QuanLyBenhNhan.src.App.Modules.PhanQuyenNguoiDung;
using System;

namespace QuanLyBenhNhan.src.App.Modules.NguoiDung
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
        public VaiTroModel? VaiTro { get; set; }
        public DateTime? NgayTao { get; set; }
        public DateTime? NgaySua { get; set; }

        public int? MaVaiTro => VaiTro?.MaVaiTro;
        public string? TenVaiTro => VaiTro?.TenVaiTro;
    }
}
