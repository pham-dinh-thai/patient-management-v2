using QuanLyBenhNhan.App.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.src.App.Common
{
    internal static class PermissionChecker
    {
        public static void EnsureQuanTri()
        {
            if ((Role)LoginSession.Current.MaVaiTro != Role.QuanTri)
            {
                throw new ArgumentException("Người dùng không có quyền truy cập");
            }
        }
    }
}
