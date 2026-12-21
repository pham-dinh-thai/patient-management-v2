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
            return new GiuongService(CreateRepository());
        }

        public static GiuongRepository CreateRepository()
        {
            return new GiuongRepository();
        }
    }
}
