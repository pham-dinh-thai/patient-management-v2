using QuanLyBenhNhan.App.Database;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.App.Modules.XacThucNguoiDung
{
    internal static class XacThucNguoiDungFactory
    {
        public static XacThucNguoiDungController CreateController()
        {
            return new XacThucNguoiDungController(CreateService());
        }

        public static XacThucNguoiDungService CreateService()
        {
            return new XacThucNguoiDungService(CreateRepository());
        }

        public static XacThucNguoiDungRepository CreateRepository()
        {
            return new XacThucNguoiDungRepository(new DatabaseConnection());
        }
    }
}
