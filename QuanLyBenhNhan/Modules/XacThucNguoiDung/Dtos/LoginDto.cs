using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.Modules.XacThucNguoiDung.Dtos
{
    internal sealed record LoginDto(
        string TenDangNhap,
        string MatKhau
    );
}
