using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Modules.NguoiDung.Dtos;
using QuanLyBenhNhan.src.App.Common;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace QuanLyBenhNhan.App.Modules.NguoiDung
{
    internal class NguoiDungController
    {
        readonly NguoiDungService _nguoiDungService;

        public NguoiDungController(NguoiDungService nguoiDungService)
        {
            _nguoiDungService = nguoiDungService;
        }

        public List<NguoiDungModel> GetAll(string? tuKhoa = null)
        {
            PermissionChecker.EnsureQuanTri();

            return _nguoiDungService.GetAll(tuKhoa);
        }

        public NguoiDungModel GetByMaNguoiDung(int maNguoiDung)
        {
            PermissionChecker.EnsureQuanTri();

            return _nguoiDungService.GetByMaNguoiDung(maNguoiDung);
        }

        public void Create(CreateNguoiDungDto dto)
        {
            PermissionChecker.EnsureQuanTri();

            _nguoiDungService.Create(dto);
        }

        public void Update(UpdateNguoiDungDto dto)
        {
            PermissionChecker.EnsureQuanTri();

            _nguoiDungService.Update(dto);
        }

        public void Delete(int maNguoiDung)
        {
            PermissionChecker.EnsureQuanTri();

            _nguoiDungService.Delete(maNguoiDung);
        }
    }
}
