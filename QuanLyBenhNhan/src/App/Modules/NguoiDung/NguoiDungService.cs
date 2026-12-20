using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Modules.NguoiDung.Dtos;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong.Dtos;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text.Json;

namespace QuanLyBenhNhan.App.Modules.NguoiDung
{
    internal class NguoiDungService
    {
        readonly NguoiDungRepository _nguoiDungRepository;
        readonly NhatKyHoatDongRepository _nhatKyHoatDongRepository;

        public NguoiDungService(
            NguoiDungRepository nguoiDungRepository,
            NhatKyHoatDongRepository nhatKyHoatDongRepository
        )
        {
            _nguoiDungRepository = nguoiDungRepository;
            _nhatKyHoatDongRepository = nhatKyHoatDongRepository;
        }

        public List<NguoiDungModel> GetAll(string? tuKhoa = null)
        {
            return _nguoiDungRepository.GetAll(tuKhoa);
        }

        public NguoiDungModel GetByMaNguoiDung(int maNguoiDung)
        {
            return _nguoiDungRepository.GetByMaNguoiDung(maNguoiDung)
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

            var (maNguoiDungMoi, ngayTao) = _nguoiDungRepository.Create(normalized);

            GhiNhatKy(
                ngayTao,
                "Thêm người dùng",
                "NguoiDung",
                $"Người dùng {TenTacNhan()} đã thêm người dùng mới (mã người dùng: {maNguoiDungMoi}, tên đăng nhập: {normalized.TenDangNhap}, họ tên: {normalized.HoTenNguoiDung})",
                new { MaNguoiDung = maNguoiDungMoi, normalized.TenDangNhap, normalized.HoTenNguoiDung, normalized.Email, normalized.MaVaiTro }
            );
        }

        public void Update(UpdateNguoiDungDto dto)
        {
            UpdateNguoiDungDto normalized = new UpdateNguoiDungDto(
                dto.MaNguoiDung,
                RequireText(dto.HoTenNguoiDung, "Họ tên người dùng"),
                RequireEmail(dto.Email),
                RequireMaVaiTro(dto.MaVaiTro)
            );

            DateTime ngaySua = _nguoiDungRepository.Update(normalized);

            GhiNhatKy(
                ngaySua,
                "Sửa người dùng",
                "NguoiDung",
                $"Người dùng {TenTacNhan()} đã sửa người dùng (mã người dùng: {normalized.MaNguoiDung}, họ tên: {normalized.HoTenNguoiDung})",
                new { normalized.MaNguoiDung, normalized.HoTenNguoiDung, normalized.Email, normalized.MaVaiTro }
            );
        }

        public void Delete(int maNguoiDung)
        {
            DateTime ngaySua = _nguoiDungRepository.Delete(maNguoiDung);

            GhiNhatKy(
                ngaySua,
                "Xóa người dùng",
                "NguoiDung",
                $"Người dùng {TenTacNhan()} đã xóa người dùng (mã người dùng: {maNguoiDung})",
                new { MaNguoiDung = maNguoiDung }
            );
        }

        private void GhiNhatKy(DateTime thoiDiem, string hanhDong, string doiTuong, string moTa, object? metadata)
        {
            _nhatKyHoatDongRepository.Create(new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = thoiDiem,
                HanhDong = hanhDong,
                TacNhan = MaTacNhan(),
                DoiTuongBiTacDong = doiTuong,
                Metadata = JsonSerializer.Serialize(new { MoTa = moTa, ChiTiet = metadata }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });
        }

        private static string TenTacNhan()
        {
            if (LoginSession.Current.MaNguoiDung == 0)
            {
                return "Hệ thống";
            }

            return $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
        }

        private static string MaTacNhan()
        {
            return LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";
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
