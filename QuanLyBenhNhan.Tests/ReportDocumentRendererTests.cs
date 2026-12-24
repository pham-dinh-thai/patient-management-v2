using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using QuanLyBenhNhan.Winforms.Reports;

namespace QuanLyBenhNhan.Tests;

public class ReportDocumentRendererTests : IDisposable
{
    private readonly string _thuMuc = Path.Combine(Path.GetTempPath(), "qlbn-tests-" + Guid.NewGuid().ToString("N"));

    public ReportDocumentRendererTests()
    {
        Directory.CreateDirectory(_thuMuc);
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_thuMuc))
            {
                Directory.Delete(_thuMuc, recursive: true);
            }
        }
        catch
        {
            // Bỏ qua lỗi dọn thư mục tạm.
        }
    }

    private static ReportData TaoDuLieu(bool rong = false)
    {
        ReportData data = new ReportData
        {
            MaBaoCao = ReportCatalog.BaoCaoNhapVien,
            TieuDe = "BÁO CÁO NHẬP VIỆN",
            NgayIn = new DateTime(2026, 12, 24, 15, 30, 0),
            NguoiLap = "Nguyễn Văn Test",
            ThongTinLoc = "Từ ngày 01/12/2026 đến ngày 24/12/2026 - Khoa: Nội tổng quát"
        };
        data.ThongTin.Add(new ReportThongTin { Nhan = "Bệnh viện", GiaTri = "Bệnh viện Đa khoa" });
        data.GhiChu.Add("Ghi chú kiểm thử tiếng Việt: ă â đ ê ô ơ ư.");

        ReportTable table = new ReportTable
        {
            TieuDe = "Tổng hợp theo khoa",
            CanPhai = new[] { false, true, true }
        };
        table.Cot.AddRange(new[] { "Khoa", "Số lượt", "Số bệnh nhân" });
        if (!rong)
        {
            for (int i = 1; i <= 40; i++)
            {
                table.Dong.Add(new[] { $"Khoa {i}", (i * 3).ToString(), (i * 2).ToString() });
            }
            table.DongTong = new[] { "Tổng cộng", "2460", "1640" };
        }
        data.Bang.Add(table);
        return data;
    }

    [Fact]
    public void GeneratePdf_WithData_ProducesValidPdf()
    {
        string path = Path.Combine(_thuMuc, "bao-cao.pdf");

        ReportDocumentRenderer.GeneratePdf(TaoDuLieu(), path);

        byte[] bytes = File.ReadAllBytes(path);
        Assert.True(bytes.Length > 1000);
        Assert.Equal("%PDF", Encoding.ASCII.GetString(bytes, 0, 4));
    }

    [Fact]
    public void GeneratePdf_WithEmptyTable_StillProducesValidPdf()
    {
        string path = Path.Combine(_thuMuc, "bao-cao-rong.pdf");

        ReportDocumentRenderer.GeneratePdf(TaoDuLieu(rong: true), path);

        byte[] bytes = File.ReadAllBytes(path);
        Assert.True(bytes.Length > 1000);
        Assert.Equal("%PDF", Encoding.ASCII.GetString(bytes, 0, 4));
    }

    [Fact]
    public void GenerateExcel_WithData_ProducesValidXlsx()
    {
        string path = Path.Combine(_thuMuc, "bao-cao.xlsx");

        ReportDocumentRenderer.GenerateExcel(TaoDuLieu(), path);

        byte[] bytes = File.ReadAllBytes(path);
        Assert.True(bytes.Length > 1000);
        Assert.Equal(new byte[] { 0x50, 0x4B }, new[] { bytes[0], bytes[1] });
    }

    [Fact]
    public void GenerateExcel_WithEmptyTable_StillProducesValidXlsx()
    {
        string path = Path.Combine(_thuMuc, "bao-cao-rong.xlsx");

        ReportDocumentRenderer.GenerateExcel(TaoDuLieu(rong: true), path);

        byte[] bytes = File.ReadAllBytes(path);
        Assert.True(bytes.Length > 1000);
        Assert.Equal(new byte[] { 0x50, 0x4B }, new[] { bytes[0], bytes[1] });
    }

    [Fact]
    public void BuildPlainText_WithEmptyData_DoesNotThrow()
    {
        ReportData data = new ReportData
        {
            MaBaoCao = ReportCatalog.PhieuNhapVien,
            TieuDe = "PHIẾU NHẬP VIỆN",
            NguoiLap = "Test"
        };

        string text = ReportDocumentRenderer.BuildPlainText(data, forPrint: true);

        Assert.Contains("PHIẾU NHẬP VIỆN", text);
    }

    [Fact]
    public void GeneratePdf_WithEmptyPath_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => ReportDocumentRenderer.GeneratePdf(TaoDuLieu(), " "));
    }

    [Fact]
    public void GenerateExcel_WithNullData_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            ReportDocumentRenderer.GenerateExcel(null!, Path.Combine(_thuMuc, "x.xlsx")));
    }
}
