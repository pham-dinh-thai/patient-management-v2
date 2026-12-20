using QuanLyBenhNhan.App.Database;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong;

namespace QuanLyBenhNhan.App.Modules.Giuong
{
    internal static class GiuongFactory
    {
        public static GiuongController CreateController()
        {
            return new GiuongController(CreateService());
        }

        public static GiuongService CreateService()
        {
            return new GiuongService(CreateRepository(), NhatKyHoatDongFactory.CreateService());
        }

        public static GiuongRepository CreateRepository()
        {
            return new GiuongRepository(new DatabaseConnection());
        }
    }
}
