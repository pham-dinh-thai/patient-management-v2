using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.Modules.NguoiDung
{
    internal class NguoiDungModel
    {
        public int MaNguoiDung { get; }
        public string HoTenNguoiDung { get; }
        public string TenDangNhap { get; }
        public string MatKhau { get; }
        public string Email { get; }
        public bool DaXoa { get; }
        public DateTime? DaXoaVaoThoiDiem { get; }
        public bool DoiMatKhauLanDauSauKhiDangNhap { get; }
        public int MaVaiTro { get; }
        public DateTime NgayTao { get; }
        public DateTime? NgaySua { get; }

        public NguoiDungModel(int maNguoiDung, string hoTenNguoiDung, string tenDangNhap, string matKhau, string email, bool daXoa, DateTime? daXoaVaoThoiDiem, bool doiMatKhauLanDauSauKhiDangNhap, int maVaiTro, DateTime ngayTao, DateTime? ngaySua = null)
        {
            MaNguoiDung = maNguoiDung;
            HoTenNguoiDung = hoTenNguoiDung;
            TenDangNhap = tenDangNhap;
            MatKhau = matKhau;
            Email = email;
            DaXoa = daXoa;
            DaXoaVaoThoiDiem = daXoaVaoThoiDiem;
            DoiMatKhauLanDauSauKhiDangNhap = doiMatKhauLanDauSauKhiDangNhap;
            MaVaiTro = maVaiTro;
            NgayTao = ngayTao;
            NgaySua = ngaySua;
        }
    }
}
