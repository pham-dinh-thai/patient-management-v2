using System;
using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.NguoiDung;
using QuanLyBenhNhan.src.App.Modules.PhanQuyenNguoiDung;

namespace QuanLyBenhNhan.Tests;

public class GuardCheckerTests : IDisposable
{
    public GuardCheckerTests()
    {
        LoginSession.Current.Close();
    }

    public void Dispose()
    {
        LoginSession.Current.Close();
    }

    private static NguoiDungModel TaoNguoiDung(int maVaiTro)
    {
        return new NguoiDungModel
        {
            MaNguoiDung = 1,
            HoTenNguoiDung = "Test User",
            TenDangNhap = "test.user",
            Email = "test@local",
            VaiTro = new VaiTroModel
            {
                MaVaiTro = maVaiTro,
                TenVaiTro = "Test"
            }
        };
    }

    [Fact]
    public void RequireAuth_WhenNotLoggedIn_Throws()
    {
        Assert.Throws<ArgumentException>(() => GuardChecker.RequireAuth());
    }

    [Fact]
    public void RequireRoles_WhenRoleAllowed_DoesNotThrow()
    {
        LoginSession.Current.Open(TaoNguoiDung((int)Role.ThuNgan));

        GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);
    }

    [Fact]
    public void RequireRoles_WhenRoleNotAllowed_Throws()
    {
        LoginSession.Current.Open(TaoNguoiDung((int)Role.ThuNgan));

        Assert.Throws<ArgumentException>(() => GuardChecker.RequireRoles(Role.QuanTri));
    }

    [Fact]
    public void RequireRoles_WhenNotLoggedIn_Throws()
    {
        Assert.Throws<ArgumentException>(() => GuardChecker.RequireRoles(Role.QuanTri));
    }
}
