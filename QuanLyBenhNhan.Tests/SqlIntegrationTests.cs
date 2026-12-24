using System;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Database;
using QuanLyBenhNhan.src.App.Modules.BaoCaoThongKe;
using QuanLyBenhNhan.src.App.Modules.XacThucNguoiDung;
using QuanLyBenhNhan.src.App.Modules.XacThucNguoiDung.Dtos;

namespace QuanLyBenhNhan.Tests;

/// <summary>
/// Kiểm thử tích hợp với SQL Server local. Chỉ chạy khi đặt biến môi trường
/// QLBN_RUN_INTEGRATION=1 (mặc định bỏ qua để CI không cần DB).
/// Mỗi test tự tạo một tài khoản Thu ngân tạm và xóa khi kết thúc.
/// </summary>
public class SqlIntegrationTests : IDisposable
{
    private static bool CoChayTichHop =>
        string.Equals(Environment.GetEnvironmentVariable("QLBN_RUN_INTEGRATION"), "1", StringComparison.Ordinal);

    private readonly string _tenDangNhap = "test_tn_" + Guid.NewGuid().ToString("N")[..12];
    private readonly string _email = "test_" + Guid.NewGuid().ToString("N")[..12] + "@local.test";
    private const string MatKhauTest = "Test@123";

    public SqlIntegrationTests()
    {
        if (!CoChayTichHop)
        {
            return;
        }

        using SqlConnection connection = new DatabaseConnection().GetConnection();
        connection.Open();
        using SqlCommand command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO NguoiDung (HoTenNguoiDung, TenDangNhap, MatKhau, Email, MaVaiTro, DaXoa, DoiMatKhauLanDauSauKhiDangNhap)
            VALUES (@HoTen, @TenDangNhap, @MatKhau, @Email, @MaVaiTro, 0, 0);";
        command.Parameters.AddWithValue("@HoTen", "Nhân viên thu ngân kiểm thử");
        command.Parameters.AddWithValue("@TenDangNhap", _tenDangNhap);
        command.Parameters.AddWithValue("@MatKhau", BcryptPasswordHasher.Hash(MatKhauTest));
        command.Parameters.AddWithValue("@Email", _email);
        command.Parameters.AddWithValue("@MaVaiTro", (int)Role.ThuNgan);
        command.ExecuteNonQuery();
    }

    public void Dispose()
    {
        if (!CoChayTichHop)
        {
            return;
        }

        try
        {
            XacThucNguoiDungFactory.CreateController().Logout();
        }
        catch
        {
            // Bỏ qua.
        }

        try
        {
            using SqlConnection connection = new DatabaseConnection().GetConnection();
            connection.Open();
            using SqlCommand command = connection.CreateCommand();
            command.CommandText = "DELETE FROM NguoiDung WHERE TenDangNhap = @TenDangNhap;";
            command.Parameters.AddWithValue("@TenDangNhap", _tenDangNhap);
            command.ExecuteNonQuery();
        }
        catch
        {
            // Bỏ qua lỗi dọn dữ liệu để không che lỗi test chính.
        }
    }

    [Fact]
    public void DangNhap_SaiMatKhau_ThrowsArgumentException()
    {
        if (!CoChayTichHop)
        {
            return;
        }

        var controller = XacThucNguoiDungFactory.CreateController();
        Assert.Throws<ArgumentException>(() =>
            controller.Login(new LoginDto(_tenDangNhap, "sai-mat-khau")));
    }

    [Fact]
    public void DangNhap_ThuNganTest_ThanhCong_VaLayDuocBaoCao()
    {
        if (!CoChayTichHop)
        {
            return;
        }

        var auth = XacThucNguoiDungFactory.CreateController();
        auth.Login(new LoginDto(_tenDangNhap, MatKhauTest));
        Assert.Equal((int)Role.ThuNgan, LoginSession.Current.MaVaiTro);

        var baoCao = BaoCaoThongKeFactory.CreateController();
        DateTime from = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        DateTime to = DateTime.Today;

        var nhapVien = baoCao.GetBaoCaoNhapVien(new BaoCaoKhoaFilterDto(from, to, null));
        var xuatVien = baoCao.GetBaoCaoXuatVien(new BaoCaoKhoaFilterDto(from, to, null));
        var thuVienPhi = baoCao.GetBaoCaoThuVienPhi(new BaoCaoThoiGianFilterDto(from, to));
        var congSuat = baoCao.GetBaoCaoCongSuatGiuong(new BaoCaoKhoaFilterDto(from, to, null));

        Assert.NotNull(nhapVien);
        Assert.NotNull(xuatVien);
        Assert.NotNull(thuVienPhi);
        Assert.NotNull(congSuat);
    }

    [Fact]
    public void QuyenThuNgan_KhongDuocQuanLyNguoiDung()
    {
        if (!CoChayTichHop)
        {
            return;
        }

        var auth = XacThucNguoiDungFactory.CreateController();
        auth.Login(new LoginDto(_tenDangNhap, MatKhauTest));

        Assert.Throws<ArgumentException>(() =>
            QuanLyBenhNhan.src.App.Modules.NguoiDung.NguoiDungFactory.CreateController().GetAll());
    }
}
