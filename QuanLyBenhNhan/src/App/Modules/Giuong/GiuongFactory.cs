using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;

namespace QuanLyBenhNhan.src.App.Modules.Giuong
{
    internal static class GiuongFactory
    {
        public static GiuongController CreateController()
        {
            return new GiuongController(CreateService());
        }

        public static GiuongService CreateService()
        {
            return new GiuongService(CreateRepository(), NhatKyHoatDongFactory.CreateRepository());
        }

        public static GiuongRepository CreateRepository()
        {
            return new GiuongRepository();
        }
    }
}
