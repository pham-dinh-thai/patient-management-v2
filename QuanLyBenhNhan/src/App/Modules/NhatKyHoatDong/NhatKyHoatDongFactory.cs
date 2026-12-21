namespace QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong
{
    internal static class NhatKyHoatDongFactory
    {
        public static NhatKyHoatDongController CreateController()
        {
            return new NhatKyHoatDongController(CreateService());
        }

        public static NhatKyHoatDongService CreateService()
        {
            return new NhatKyHoatDongService(CreateRepository());
        }

        public static NhatKyHoatDongRepository CreateRepository()
        {
            return new NhatKyHoatDongRepository();
        }
    }
}
