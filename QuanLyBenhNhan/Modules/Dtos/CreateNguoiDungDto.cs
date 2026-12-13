using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.Modules.Dtos
{
    internal sealed record CreateNguoiDungDto(
        string HoTenNguoiDung,
        string TenDangNhap,
        string MatKhau,
        string Email,
        int MaVaiTro
    );
}
