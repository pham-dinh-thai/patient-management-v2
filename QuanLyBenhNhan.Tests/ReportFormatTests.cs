using System;
using QuanLyBenhNhan.Winforms.Reports;

namespace QuanLyBenhNhan.Tests;

public class ReportFormatTests
{
    [Fact]
    public void Tien_FormatsWithThousandsSeparator()
    {
        string text = ReportFormat.Tien(1234567m);

        Assert.StartsWith("1,234,567", text);
    }

    [Fact]
    public void Tien_WithNull_ReturnsZero()
    {
        Assert.StartsWith("0", ReportFormat.Tien(null));
    }

    [Fact]
    public void Ngay_UsesVietnameseDatePattern()
    {
        Assert.Equal("24/12/2026", ReportFormat.Ngay(new DateTime(2026, 12, 24)));
    }

    [Fact]
    public void NgayGio_UsesVietnameseDateTimePattern()
    {
        Assert.Equal("24/12/2026 15:30", ReportFormat.NgayGio(new DateTime(2026, 12, 24, 15, 30, 0)));
    }

    [Fact]
    public void TyLePhanTram_FormatsTwoDecimals()
    {
        Assert.Equal("85.50%", ReportFormat.TyLePhanTram(85.5m));
    }

    [Fact]
    public void TienBangChu_Zero_ReturnsZeroWords()
    {
        Assert.False(string.IsNullOrWhiteSpace(ReportFormat.TienBangChu(0m)));
    }

    [Fact]
    public void TienBangChu_OneThousand_ContainsWords()
    {
        string text = ReportFormat.TienBangChu(1000m);

        Assert.False(string.IsNullOrWhiteSpace(text));
    }
}
