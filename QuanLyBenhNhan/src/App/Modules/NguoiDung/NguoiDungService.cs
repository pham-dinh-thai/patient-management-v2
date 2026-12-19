using QuanLyBenhNhan.App.Modules.NguoiDung.Dtos;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;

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
            return _nguoiDungRepository.GetAll(tuKhoa);
        }

        public NguoiDungModel GetByMaNguoiDung(int maNguoiDung)
        {
            return _nguoiDungRepository.GetByMaNguoiDung(maNguoiDung)
                ?? throw new ArgumentException($"Người dùng {maNguoiDung} không tồn tại");
        }

        public void Create(CreateNguoiDungDto dto)
        {
            _nguoiDungRepository.Create(new CreateNguoiDungDto(
                RequireText(dto.HoTenNguoiDung, "Họ tên người dùng"),
                RequireText(dto.TenDangNhap, "Tên đăng nhập"),
                RequirePassword(dto.MatKhau),
                RequireEmail(dto.Email),
                RequireMaVaiTro(dto.MaVaiTro)
            ));
        }

        public void Update(UpdateNguoiDungDto dto)
        {
            _nguoiDungRepository.Update(new UpdateNguoiDungDto(
                dto.MaNguoiDung,
                RequireText(dto.HoTenNguoiDung, "Họ tên người dùng"),
                RequireEmail(dto.Email),
                RequireMaVaiTro(dto.MaVaiTro)
            ));
        }

        public void Delete(int maNguoiDung)
        {
            _nguoiDungRepository.Delete(maNguoiDung);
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
