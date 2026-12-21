using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Modules.NguoiDung.Dtos;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong.Dtos;
using QuanLyBenhNhan.src.App.Common;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text.Json;

namespace QuanLyBenhNhan.App.Modules.NguoiDung
{
    internal class NguoiDungService
    {
        readonly NguoiDungRepository _nguoiDungRepository;

        public NguoiDungService(NguoiDungRepository nguoiDungRepository)
        {
            _nguoiDungRepository = nguoiDungRepository;
        }

        public List<NguoiDungModel> GetAll(string? tuKhoa = null)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _nguoiDungRepository.GetAll(uow, tuKhoa);
        }

        public NguoiDungModel GetByMaNguoiDung(int maNguoiDung)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _nguoiDungRepository.GetByMaNguoiDung(uow, maNguoiDung)
                ?? throw new ArgumentException($"Người dùng {maNguoiDung} không tồn tại");
        }

        public void Create(CreateNguoiDungDto dto)
        {
            CreateNguoiDungDto normalized = new CreateNguoiDungDto(
                RequireText(dto.HoTenNguoiDung, "Họ tên người dùng"),
                RequireText(dto.TenDangNhap, "Tên đăng nhập"),
                RequirePassword(dto.MatKhau),
                RequireEmail(dto.Email),
                RequireMaVaiTro(dto.MaVaiTro)
            );

            using UnitOfWork uow = new UnitOfWork();

            var (maNguoiDungMoi, ngayTao) = _nguoiDungRepository.Create(uow, normalized);

            string tenTacNhan = LoginSession.Current.MaNguoiDung == 0
                ? "Hệ thống"
                : $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
            string maTacNhan = LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";

            new NhatKyHoatDongRepository().Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngayTao,
                HanhDong = "Thêm người dùng",
                TacNhan = maTacNhan,
                DoiTuongBiTacDong = "NguoiDung",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenTacNhan} đã thêm người dùng mới (mã người dùng: {maNguoiDungMoi}, tên đăng nhập: {normalized.TenDangNhap}, họ tên: {normalized.HoTenNguoiDung})",
                    ChiTiet = new { MaNguoiDung = maNguoiDungMoi, normalized.TenDangNhap, normalized.HoTenNguoiDung, normalized.Email, normalized.MaVaiTro }
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }

        public void Update(UpdateNguoiDungDto dto)
        {
            UpdateNguoiDungDto normalized = new UpdateNguoiDungDto(
                dto.MaNguoiDung,
                RequireText(dto.HoTenNguoiDung, "Họ tên người dùng"),
                RequireEmail(dto.Email),
                RequireMaVaiTro(dto.MaVaiTro)
            );

            using UnitOfWork uow = new UnitOfWork();

            DateTime ngaySua = _nguoiDungRepository.Update(uow, normalized);

            string tenTacNhan = LoginSession.Current.MaNguoiDung == 0
                ? "Hệ thống"
                : $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
            string maTacNhan = LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";

            new NhatKyHoatDongRepository().Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngaySua,
                HanhDong = "Sửa người dùng",
                TacNhan = maTacNhan,
                DoiTuongBiTacDong = "NguoiDung",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenTacNhan} đã sửa người dùng (mã người dùng: {normalized.MaNguoiDung}, họ tên: {normalized.HoTenNguoiDung})",
                    ChiTiet = new { normalized.MaNguoiDung, normalized.HoTenNguoiDung, normalized.Email, normalized.MaVaiTro }
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }

        public void Delete(int maNguoiDung)
        {
            using UnitOfWork uow = new UnitOfWork();

            DateTime ngayXoa = _nguoiDungRepository.Delete(uow, maNguoiDung);

            string tenTacNhan = LoginSession.Current.MaNguoiDung == 0
                ? "Hệ thống"
                : $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
            string maTacNhan = LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";

            new NhatKyHoatDongRepository().Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngayXoa,
                HanhDong = "Xóa người dùng",
                TacNhan = maTacNhan,
                DoiTuongBiTacDong = "NguoiDung",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenTacNhan} đã xóa người dùng (mã người dùng: {maNguoiDung})",
                    ChiTiet = new { MaNguoiDung = maNguoiDung }
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }

        private static string RequireText(string value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException($"{fieldName} không được để trống");
            }

            return value.Trim();
        }

        private static string RequirePassword(string matKhau)
        {
            if (string.IsNullOrWhiteSpace(matKhau))
            {
                throw new ArgumentException("Mật khẩu không được để trống");
            }

            if (matKhau.Length < 6)
            {
                throw new ArgumentException("Mật khẩu phải có ít nhất 6 ký tự");
            }

            return matKhau;
        }

        private static string RequireEmail(string email)
        {
            string trimmedEmail = RequireText(email, "Email");

            if (!MailAddress.TryCreate(trimmedEmail, out _))
            {
                throw new ArgumentException("Email không hợp lệ");
            }

            return trimmedEmail;
        }

        private static int RequireMaVaiTro(int maVaiTro)
        {
            if (maVaiTro <= 0)
            {
                throw new ArgumentException("Mã vai trò không hợp lệ");
            }

            return maVaiTro;
        }
    }
}
