using QuanLyBenhNhan.App.Database;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong;

namespace QuanLyBenhNhan.App.Modules.Khoa
{
    internal static class KhoaFactory
    {
        public static KhoaController CreateController()
        {
            return new KhoaController(CreateService());
        }

        public static KhoaService CreateService()
        {
            return new KhoaService(CreateRepository(), NhatKyHoatDongFactory.CreateService());
        }

        public static KhoaRepository CreateRepository()
        {
            return new KhoaRepository(new DatabaseConnection());
        }
    }
}
