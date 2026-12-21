using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.src.App.Modules.NguoiDung.Dtos
{
    internal sealed record UpdateNguoiDungDto(
        int MaNguoiDung,
        string HoTenNguoiDung,
        string Email,
        int MaVaiTro
    );
}
