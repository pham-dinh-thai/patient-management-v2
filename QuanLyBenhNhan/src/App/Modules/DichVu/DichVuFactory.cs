using QuanLyBenhNhan.App.Database;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong;

namespace QuanLyBenhNhan.App.Modules.DichVu
{
    internal static class DichVuFactory
    {
        public static DichVuController CreateController()
        {
            return new DichVuController(CreateService());
        }

        public static DichVuService CreateService()
        {
            return new DichVuService(CreateRepository(), NhatKyHoatDongFactory.CreateService());
        }

        public static DichVuRepository CreateRepository()
        {
            return new DichVuRepository(new DatabaseConnection());
        }
    }
}
