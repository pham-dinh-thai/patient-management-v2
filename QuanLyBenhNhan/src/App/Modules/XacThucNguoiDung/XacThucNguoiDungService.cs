using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Modules.NguoiDung;
using QuanLyBenhNhan.App.Modules.XacThucNguoiDung.Dtos;
using QuanLyBenhNhan.src.App.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.App.Modules.XacThucNguoiDung
{
    internal class XacThucNguoiDungService
    {
        private readonly XacThucNguoiDungRepository _xacThucNguoiDungRepository;

        public XacThucNguoiDungService(XacThucNguoiDungRepository xacThucNguoiDungRepository)
        {
            _xacThucNguoiDungRepository = xacThucNguoiDungRepository;
        }

        public void Login(LoginDto dto)
        {
            NguoiDungModel? nguoiDungModel = _xacThucNguoiDungRepository.GetByTenDangNhap(dto.TenDangNhap);

            if (nguoiDungModel is null)
            {
                throw new ArgumentException("Tên đăng nhập hoặc mật khẩu không đúng");
            }

            if (nguoiDungModel.DaXoa == true)
            {
                throw new ArgumentException("Người dùng đã bị xoá");
            }

            if (!BcryptPasswordHasher.Verify(dto.MatKhau, nguoiDungModel.MatKhau ?? ""))
            {
                throw new ArgumentException("Tên đăng nhập hoặc mật khẩu không đúng");
            }

            LoginSession.Current.Open(nguoiDungModel);
        }

        public void Logout()
        {
            LoginSession.Current.Close();
        }
    }
}
