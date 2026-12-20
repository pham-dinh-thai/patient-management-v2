using QuanLyBenhNhan.App.Database;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong;

namespace QuanLyBenhNhan.App.Modules.BenhNhan
{
    internal static class BenhNhanFactory
    {
        public static BenhNhanController CreateController()
        {
            return new BenhNhanController(CreateService());
        }

        public static BenhNhanService CreateService()
        {
            return new BenhNhanService(CreateRepository(), NhatKyHoatDongFactory.CreateService());
        }

        public static BenhNhanRepository CreateRepository()
        {
            return new BenhNhanRepository(new DatabaseConnection());
        }
    }
}
