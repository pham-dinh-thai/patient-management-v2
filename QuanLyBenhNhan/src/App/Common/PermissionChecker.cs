using System;

namespace QuanLyBenhNhan.App.Common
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
