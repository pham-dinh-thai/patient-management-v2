using QuanLyBenhNhan.src.App.Modules.BaoCaoThongKe;

namespace QuanLyBenhNhan.Winforms.Reports
{
    internal static class ReportFactory
    {
        public static ReportService CreateService()
        {
            return new ReportService(BaoCaoThongKeFactory.CreateController());
        }
    }
}
