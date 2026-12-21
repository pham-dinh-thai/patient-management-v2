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
            return new DichVuService(CreateRepository());
        }

        public static DichVuRepository CreateRepository()
        {
            return new DichVuRepository();
        }
    }
}
