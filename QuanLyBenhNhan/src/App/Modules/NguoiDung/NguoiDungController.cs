using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Modules.NguoiDung.Dtos;
using System.Collections.Generic;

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
            return _nguoiDungService.GetByMaNguoiDung(maNguoiDung);
        }

        public void Create(CreateNguoiDungDto dto)
        {
            _nguoiDungService.Create(dto);
        }

        public void Update(UpdateNguoiDungDto dto)
        {
            _nguoiDungService.Update(dto);
        }

        public void Delete(int maNguoiDung)
        {
            _nguoiDungService.Delete(maNguoiDung);
        }
    }
}
