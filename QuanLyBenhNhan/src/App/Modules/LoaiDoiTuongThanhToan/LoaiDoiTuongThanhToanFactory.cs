using QuanLyBenhNhan.App.Database;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong;

namespace QuanLyBenhNhan.App.Modules.LoaiDoiTuongThanhToan
{
    internal static class LoaiDoiTuongThanhToanFactory
    {
        public static LoaiDoiTuongThanhToanController CreateController()
        {
            return new LoaiDoiTuongThanhToanController(CreateService());
        }

        public static LoaiDoiTuongThanhToanService CreateService()
        {
            return new LoaiDoiTuongThanhToanService(
                CreateRepository(),
                NhatKyHoatDongFactory.CreateService()
            );
        }

        public static LoaiDoiTuongThanhToanRepository CreateRepository()
        {
            return new LoaiDoiTuongThanhToanRepository(new DatabaseConnection());
        }
    }
}
