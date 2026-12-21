using System;
using System.Linq;

namespace QuanLyBenhNhan.App.Common
{
    internal static class GuardChecker
    {
        public static void RequireAuth()
        {
            if (LoginSession.Current.MaNguoiDung == 0)
            {
                throw new ArgumentException("Vui lòng đăng nhập để tiếp tục");
            }
        }

        public static void RequireRoles(params Role[] roles)
        {
            RequireAuth();

            if (roles is null || roles.Length == 0)
            {
                throw new ArgumentException("Người dùng không có quyền truy cập");
            }

            if (!roles.Contains((Role)LoginSession.Current.MaVaiTro))
            {
                throw new ArgumentException("Người dùng không có quyền truy cập");
            }
        }
    }
}
