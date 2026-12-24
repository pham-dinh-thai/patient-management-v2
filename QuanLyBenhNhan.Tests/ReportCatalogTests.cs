using System;
using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.Winforms.Reports;
using Xunit;

namespace QuanLyBenhNhan.Tests;

public class ReportCatalogTests
{
    [Fact]
    public void TatCa_ShouldContainNineTemplates()
    {
        Assert.Equal(9, ReportCatalog.TatCa.Count);
    }

    [Theory]
    [InlineData(ReportCatalog.PhieuNhapVien)]
    [InlineData(ReportCatalog.PhieuXuatVien)]
    [InlineData(ReportCatalog.PhieuThuTamUng)]
    [InlineData(ReportCatalog.BangKeChiPhi)]
    [InlineData(ReportCatalog.HoaDonVienPhi)]
    [InlineData(ReportCatalog.BaoCaoNhapVien)]
    [InlineData(ReportCatalog.BaoCaoXuatVien)]
    [InlineData(ReportCatalog.BaoCaoThuVienPhi)]
    [InlineData(ReportCatalog.BaoCaoCongSuatGiuong)]
    public void Lay_WithKnownCode_ReturnsDefinition(string maBaoCao)
    {
        var definition = ReportCatalog.Lay(maBaoCao);

        Assert.Equal(maBaoCao, definition.MaBaoCao);
        Assert.False(string.IsNullOrWhiteSpace(definition.TenBaoCao));
        Assert.True(definition.VaiTroChoPhep.Length > 0);
    }

    [Fact]
    public void Lay_WithUnknownCode_Throws()
    {
        Assert.Throws<ArgumentException>(() => ReportCatalog.Lay("KHONG_TON_TAI"));
    }

    [Fact]
    public void RoleGrants_ThuNganCanPrintReportsButNotClinicalForms()
    {
        var baoCaoNhapVien = ReportCatalog.Lay(ReportCatalog.BaoCaoNhapVien);
        Assert.Contains(Role.ThuNgan, baoCaoNhapVien.VaiTroChoPhep);

        var phieuNhapVien = ReportCatalog.Lay(ReportCatalog.PhieuNhapVien);
        Assert.DoesNotContain(Role.ThuNgan, phieuNhapVien.VaiTroChoPhep);
        Assert.Contains(Role.QuanTri, phieuNhapVien.VaiTroChoPhep);
        Assert.Contains(Role.NhanVienTiepNhan, phieuNhapVien.VaiTroChoPhep);
    }

    [Theory]
    [InlineData(ReportCatalog.BaoCaoNhapVien)]
    [InlineData(ReportCatalog.BaoCaoXuatVien)]
    [InlineData(ReportCatalog.BaoCaoThuVienPhi)]
    [InlineData(ReportCatalog.BaoCaoCongSuatGiuong)]
    public void RoleGrants_BanQuanLyCanPrintAllStatisticalReports(string maBaoCao)
    {
        var baoCao = ReportCatalog.Lay(maBaoCao);
        Assert.Contains(Role.BanQuanLy, baoCao.VaiTroChoPhep);
    }
}
