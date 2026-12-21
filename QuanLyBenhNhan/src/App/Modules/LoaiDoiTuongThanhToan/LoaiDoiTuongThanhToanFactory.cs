using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;

namespace QuanLyBenhNhan.src.App.Modules.LoaiDoiTuongThanhToan
{
    internal static class LoaiDoiTuongThanhToanFactory
    {
        public static LoaiDoiTuongThanhToanController CreateController()
        {
            return new LoaiDoiTuongThanhToanController(CreateService());
        }

        public static LoaiDoiTuongThanhToanService CreateService()
        {
            return new LoaiDoiTuongThanhToanService(CreateRepository(), NhatKyHoatDongFactory.CreateRepository());
        }

        public static LoaiDoiTuongThanhToanRepository CreateRepository()
        {
            return new LoaiDoiTuongThanhToanRepository();
        }
    }
}
