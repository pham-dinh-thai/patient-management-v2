using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.NguoiDung.Dtos;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.NguoiDung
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
            GuardChecker.RequireRoles(Role.QuanTri, Role.NhanVienTiepNhan);
            return _nguoiDungService.GetAll(tuKhoa);
        }

        public void Create(CreateNguoiDungDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri);
            _nguoiDungService.Create(dto);
        }

        public void Update(UpdateNguoiDungDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri);
            _nguoiDungService.Update(dto);
        }

        public void Delete(int maNguoiDung)
        {
            GuardChecker.RequireRoles(Role.QuanTri);
            _nguoiDungService.Delete(maNguoiDung);
        }
    }
}
