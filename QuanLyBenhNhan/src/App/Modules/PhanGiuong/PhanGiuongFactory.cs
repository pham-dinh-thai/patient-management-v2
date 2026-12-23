namespace QuanLyBenhNhan.src.App.Modules.PhanGiuong
{
    internal static class PhanGiuongFactory
    {
        public static PhanGiuongRepository CreateRepository()
        {
            return new PhanGiuongRepository();
        }
    }
}
