using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.Modules.Dtos
{
    internal sealed record UpdateNguoiDungDto(
        int MaNguoiDung,
        string HoTenNguoiDung,
        string Email,
        int MaVaiTro
    );
}
