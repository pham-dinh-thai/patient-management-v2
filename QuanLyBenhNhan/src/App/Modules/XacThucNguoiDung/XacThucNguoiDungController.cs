using QuanLyBenhNhan.src.App.Modules.XacThucNguoiDung.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.src.App.Modules.XacThucNguoiDung
{
    internal class XacThucNguoiDungController
    {
        private readonly XacThucNguoiDungService _xacThucNguoiDungService;

        public XacThucNguoiDungController(XacThucNguoiDungService xacThucNguoiDungService)
        {
            _xacThucNguoiDungService = xacThucNguoiDungService;
        }

        public void Login(LoginDto dto)
        {
            _xacThucNguoiDungService.Login(dto);
        }

        public void Logout()
        {
            _xacThucNguoiDungService.Logout();
        }
    }
}
