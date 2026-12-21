using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.src.App.Modules.XacThucNguoiDung.Dtos
{
    internal sealed record LoginDto(
        string TenDangNhap,
        string MatKhau
    );
}
