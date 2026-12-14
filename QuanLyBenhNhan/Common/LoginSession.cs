using QuanLyBenhNhan.Modules.NguoiDung;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.Common
{
    internal class LoginSession
    {
        public static LoginSession Current = new LoginSession();

        public int MaNguoiDung { get; private set; }
        public string HoTenNguoiDung { get; private set; } = null!;
        public string TenDangNhap { get; private set; } = null!;
        public string Email { get; private set; } = null!;
        public bool DoiMatKhauLanDauSauKhiDangNhap { get; private set; }
        public int MaVaiTro { get; private set; }

        public void Open(NguoiDungModel nguoiDungModel)
        {
            MaNguoiDung = nguoiDungModel.MaNguoiDung;
            HoTenNguoiDung = nguoiDungModel.HoTenNguoiDung;
            TenDangNhap = nguoiDungModel.TenDangNhap;
            Email = nguoiDungModel.Email;
            DoiMatKhauLanDauSauKhiDangNhap = nguoiDungModel.DoiMatKhauLanDauSauKhiDangNhap;
            MaVaiTro = nguoiDungModel.MaVaiTro;
        }

        public void Close()
        {
            MaNguoiDung = 0;
            HoTenNguoiDung = "";
            TenDangNhap = "";
            Email = "";
            DoiMatKhauLanDauSauKhiDangNhap = false;
            MaVaiTro = 0;
        }
    }
}
