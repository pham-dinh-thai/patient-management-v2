using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.App.Modules.NguoiDung.Dtos
{
    internal sealed record CreateNguoiDungDto(
        string HoTenNguoiDung,
        string TenDangNhap,
        string MatKhau,
        string Email,
        int MaVaiTro
    );
}
