using QuanLyBenhNhan.App.Database;

namespace QuanLyBenhNhan.App.Modules.PhanQuyenNguoiDung
{
    internal static class PhanQuyenNguoiDungFactory
    {
        public static VaiTroController CreateController()
        {
            return new VaiTroController(CreateService());
        }

        public static VaiTroService CreateService()
        {
            return new VaiTroService(CreateRepository());
        }

        public static VaiTroRepository CreateRepository()
        {
            return new VaiTroRepository(new DatabaseConnection());
        }
    }
}
