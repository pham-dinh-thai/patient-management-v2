using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.NguoiDung;
using QuanLyBenhNhan.src.App.Modules.XacThucNguoiDung.Dtos;
using QuanLyBenhNhan.src.App.Common;
using System;

namespace QuanLyBenhNhan.src.App.Modules.XacThucNguoiDung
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
            using UnitOfWork uow = new UnitOfWork();

            NguoiDungModel? nguoiDungModel = _xacThucNguoiDungRepository.GetByTenDangNhap(uow, dto.TenDangNhap);

            if (nguoiDungModel is null)
            {
                throw new ArgumentException("Tên đăng nhập hoặc mật khẩu không đúng");
            }

            if (!BcryptPasswordHasher.Verify(dto.MatKhau, nguoiDungModel.MatKhau ?? ""))
            {
                throw new ArgumentException("Tên đăng nhập hoặc mật khẩu không đúng");
            }

            if (nguoiDungModel.DaXoa == true)
            {
                throw new ArgumentException("Người dùng đã bị xóa");
            }

            LoginSession.Current.Open(nguoiDungModel);
        }

        public void Logout()
        {
            LoginSession.Current.Close();
        }
    }
}
