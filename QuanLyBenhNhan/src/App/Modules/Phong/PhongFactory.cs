using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;

namespace QuanLyBenhNhan.src.App.Modules.Phong
{
    internal static class PhongFactory
    {
        public static PhongController CreateController()
        {
            return new PhongController(CreateService());
        }

        public static PhongService CreateService()
        {
            return new PhongService(CreateRepository(), NhatKyHoatDongFactory.CreateRepository());
        }

        public static PhongRepository CreateRepository()
        {
            return new PhongRepository();
        }
    }
}
