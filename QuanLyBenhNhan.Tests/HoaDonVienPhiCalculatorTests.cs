using System;
using System.Collections.Generic;
using QuanLyBenhNhan.src.App.Modules.BangKeChiPhi;
using QuanLyBenhNhan.src.App.Modules.HoaDonVienPhi;

namespace QuanLyBenhNhan.Tests;

public class HoaDonVienPhiCalculatorTests
{
    private static ChiTietBangKeModel TaoChiTiet(
        int soLuong,
        decimal donGia,
        bool trongPhamViBHYT,
        decimal? giaTranBHYT = null,
        decimal? thanhTien = null)
    {
        return new ChiTietBangKeModel
        {
            SoLuong = soLuong,
            DonGia = donGia,
            TrongPhamViBHYT = trongPhamViBHYT,
            GiaTranBHYT = giaTranBHYT,
            ThanhTien = thanhTien
        };
    }

    [Fact]
    public void TinhTongChiPhi_CoBHYTVaGiaTran_ChiTinhGiaTran()
    {
        var chiTiets = new List<ChiTietBangKeModel>
        {
            TaoChiTiet(3, 100_000m, true, 80_000m),
            TaoChiTiet(1, 50_000m, false),
            TaoChiTiet(2, 20_000m, true, 30_000m)
        };

        var (tongChiPhi, trongPhamVi) = HoaDonVienPhiCalculator.TinhTongChiPhi(chiTiets);

        Assert.Equal(390_000m, tongChiPhi);
        // 3*80.000 + 2*20.000 (giá bán nhỏ hơn giá trần) = 280.000
        Assert.Equal(280_000m, trongPhamVi);
    }

    [Fact]
    public void TinhTienBHYT_TyLe80PhanTram_LamTronHaiChuSo()
    {
        decimal tien = HoaDonVienPhiCalculator.TinhTienBHYT(280_001m, 0.8m, 390_000m);

        Assert.Equal(224_000.8m, tien);
    }

    [Fact]
    public void TinhTienBHYT_KhongVuotQuaTongChiPhi()
    {
        decimal tien = HoaDonVienPhiCalculator.TinhTienBHYT(500_000m, 1m, 300_000m);

        Assert.Equal(300_000m, tien);
    }

    [Fact]
    public void TinhNghiaVuThanhToan_CoTamUng_ConNoDuong()
    {
        var (benhNhanTra, conNo, trangThai, daThanhToan) =
            HoaDonVienPhiCalculator.TinhNghiaVuThanhToan(1_000_000m, 800_000m, 100_000m);

        Assert.Equal(200_000m, benhNhanTra);
        Assert.Equal(100_000m, conNo);
        Assert.Equal("ChuaThanhToan", trangThai);
        Assert.False(daThanhToan);
    }

    [Fact]
    public void TinhNghiaVuThanhToan_TamUngDu_DaThanhToan()
    {
        var (benhNhanTra, conNo, trangThai, daThanhToan) =
            HoaDonVienPhiCalculator.TinhNghiaVuThanhToan(1_000_000m, 800_000m, 250_000m);

        Assert.Equal(200_000m, benhNhanTra);
        Assert.Equal(0m, conNo);
        Assert.Equal("DaThanhToan", trangThai);
        Assert.True(daThanhToan);
    }

    [Fact]
    public void TinhThanhToanMotPhan_ThuMotPhan_ChuyenThanhToanMotPhan()
    {
        var (conNoMoi, trangThai, daThanhToan) =
            HoaDonVienPhiCalculator.TinhThanhToanMotPhan(100_000m, 40_000m);

        Assert.Equal(60_000m, conNoMoi);
        Assert.Equal("ThanhToanMotPhan", trangThai);
        Assert.False(daThanhToan);
    }

    [Fact]
    public void TinhThanhToanMotPhan_ThuDu_ChuyenDaThanhToan()
    {
        var (conNoMoi, trangThai, daThanhToan) =
            HoaDonVienPhiCalculator.TinhThanhToanMotPhan(100_000m, 100_000m);

        Assert.Equal(0m, conNoMoi);
        Assert.Equal("DaThanhToan", trangThai);
        Assert.True(daThanhToan);
    }

    [Fact]
    public void TinhThanhToanMotPhan_ThuVuotConNo_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            HoaDonVienPhiCalculator.TinhThanhToanMotPhan(100_000m, 120_000m));
    }

    [Fact]
    public void TinhThanhToanMotPhan_SoTienKhongDuong_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            HoaDonVienPhiCalculator.TinhThanhToanMotPhan(100_000m, 0m));
    }
}
