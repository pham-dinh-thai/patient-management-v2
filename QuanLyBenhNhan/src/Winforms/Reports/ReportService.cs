using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.BaoCaoThongKe;
using System;
using System.IO;

namespace QuanLyBenhNhan.Winforms.Reports
{
    internal class ReportService
    {
        private readonly BaoCaoThongKeController _baoCaoThongKeController;

        public ReportService(BaoCaoThongKeController baoCaoThongKeController)
        {
            _baoCaoThongKeController = baoCaoThongKeController;
        }

        public ReportData BuildData(ReportRequest request)
        {
            var definition = ReportCatalog.Lay(request.MaBaoCao);
            GuardChecker.RequireRoles(definition.VaiTroChoPhep);
            return ReportDataBuilder.Build(request, definition);
        }

        public void ExportPdf(ReportRequest request, string filePath)
        {
            var data = BuildData(request);
            EnsureDirectory(filePath);
            ReportDocumentRenderer.GeneratePdf(data, filePath);
            GhiNhatKyIn(request, "PDF", filePath);
        }

        public void ExportExcel(ReportRequest request, string filePath)
        {
            var data = BuildData(request);
            EnsureDirectory(filePath);
            ReportDocumentRenderer.GenerateExcel(data, filePath);
            GhiNhatKyIn(request, "EXCEL", filePath);
        }

        public void GhiNhatKyIn(ReportRequest request, string hinhThuc, string? filePath = null)
        {
            var definition = ReportCatalog.Lay(request.MaBaoCao);
            GuardChecker.RequireRoles(definition.VaiTroChoPhep);

            string hanhDongMoTa = hinhThuc switch
            {
                "IN" => "in",
                "PDF" => "xuất PDF",
                "EXCEL" => "xuất Excel",
                _ => $"xuất {hinhThuc}"
            };

            string nguoiThucHien = string.IsNullOrWhiteSpace(LoginSession.Current.HoTenNguoiDung)
                ? LoginSession.Current.TenDangNhap ?? "Hệ thống"
                : LoginSession.Current.HoTenNguoiDung;

            string moTa = $"Người dùng {nguoiThucHien} đã {hanhDongMoTa} mẫu {definition.TenBaoCao}";
            object thamSo = new
            {
                definition.MaBaoCao,
                definition.TenBaoCao,
                request.MaChungTu,
                From = request.From?.ToString("yyyy-MM-dd"),
                To = request.To?.ToString("yyyy-MM-dd"),
                request.MaKhoa,
                request.TenKhoa,
                HinhThuc = hinhThuc,
                FilePath = filePath
            };

            _baoCaoThongKeController.GhiNhatKyIn(definition.MaBaoCao, moTa, thamSo);
        }

        private static void EnsureDirectory(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Đường dẫn file xuất không được bỏ trống");
            }

            string? directory = Path.GetDirectoryName(Path.GetFullPath(filePath));
            if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }
    }
}
