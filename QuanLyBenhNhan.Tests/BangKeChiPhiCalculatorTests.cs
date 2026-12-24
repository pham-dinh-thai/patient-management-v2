using System;
using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.BangKeChiPhi;

namespace QuanLyBenhNhan.Tests;

public class BangKeChiPhiCalculatorTests
{
    [Fact]
    public void TinhSoNgayGiuong_UuTienNgayKetThuc()
    {
        int soNgay = BangKeChiPhiCalculator.TinhSoNgayGiuong(
            new DateTime(2026, 12, 1),
            new DateTime(2026, 12, 4),
            new DateTime(2026, 12, 10),
            new DateTime(2026, 12, 24));

        Assert.Equal(3, soNgay);
    }

    [Fact]
    public void TinhSoNgayGiuong_KhongCoNgayKetThuc_DungNgayRa()
    {
        int soNgay = BangKeChiPhiCalculator.TinhSoNgayGiuong(
            new DateTime(2026, 12, 1),
            null,
            new DateTime(2026, 12, 6),
            new DateTime(2026, 12, 24));

        Assert.Equal(5, soNgay);
    }

    [Fact]
    public void TinhSoNgayGiuong_CungNgay_TinhToiThieuMotNgay()
    {
        int soNgay = BangKeChiPhiCalculator.TinhSoNgayGiuong(
            new DateTime(2026, 12, 1),
            new DateTime(2026, 12, 1),
            null,
            new DateTime(2026, 12, 24));

        Assert.Equal(1, soNgay);
    }
}

public class RoleExtensionsTests
{
    [Theory]
    [InlineData((int)Role.QuanTri, "QUẢN TRỊ VIÊN")]
    [InlineData((int)Role.NhanVienTiepNhan, "NHÂN VIÊN TIẾP NHẬN")]
    [InlineData((int)Role.BacSi, "BÁC SĨ")]
    [InlineData((int)Role.ThuNgan, "THU NGÂN")]
    [InlineData((int)Role.BanQuanLy, "BAN QUẢN LÝ")]
    public void LayTenHienThi_TheoVaiTro(int maVaiTro, string mongDoi)
    {
        Role role = (Role)maVaiTro;
        Assert.Equal(mongDoi, role.LayTenHienThi());
        Assert.Equal(mongDoi, RoleExtensions.LayTenHienThi(maVaiTro));
    }

    [Fact]
    public void LayTenHienThi_MaVaiTroKhongHopLe_TraVeKhach()
    {
        Assert.Equal("KHÁCH", RoleExtensions.LayTenHienThi(99));
    }
}
