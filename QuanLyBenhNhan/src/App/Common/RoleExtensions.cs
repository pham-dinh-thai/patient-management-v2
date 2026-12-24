namespace QuanLyBenhNhan.App.Common
{
    internal static class RoleExtensions
    {
        public static string LayTenHienThi(this Role role)
        {
            return role switch
            {
                Role.QuanTri => "QUẢN TRỊ VIÊN",
                Role.NhanVienTiepNhan => "NHÂN VIÊN TIẾP NHẬN",
                Role.BacSi => "BÁC SĨ",
                Role.ThuNgan => "THU NGÂN",
                Role.BanQuanLy => "BAN QUẢN LÝ",
                _ => "KHÁCH"
            };
        }

        public static string LayTenHienThi(int maVaiTro)
        {
            return ((Role)maVaiTro).LayTenHienThi();
        }
    }
}
