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
            return new BenhNhanService(CreateRepository());
        }

        public static BenhNhanRepository CreateRepository()
        {
            return new BenhNhanRepository();
        }
    }
}
