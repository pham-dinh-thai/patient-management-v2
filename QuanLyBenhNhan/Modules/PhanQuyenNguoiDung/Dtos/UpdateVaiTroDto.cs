using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.Modules.PhanQuyenNguoiDung.Dtos
{
    internal sealed record UpdateVaiTroDto(
        int MaVaiTro,
        string TenVaiTro
    );
}
