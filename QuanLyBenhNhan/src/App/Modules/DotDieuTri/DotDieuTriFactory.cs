namespace QuanLyBenhNhan.src.App.Modules.DotDieuTri
{
    internal static class DotDieuTriFactory
    {
        public static DotDieuTriController CreateController()
        {
            return new DotDieuTriController(CreateService());
        }

        public static DotDieuTriService CreateService()
        {
            return new DotDieuTriService(CreateRepository());
        }

        public static DotDieuTriRepository CreateRepository()
        {
            return new DotDieuTriRepository();
        }
    }
}
