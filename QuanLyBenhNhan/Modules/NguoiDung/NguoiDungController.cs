using QuanLyBenhNhan.Modules.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.Modules.NguoiDung
{
    internal class NguoiDungController
    {
        readonly NguoiDungService _nguoiDungService;

        public NguoiDungController(NguoiDungService nguoiDungService)
        {
            _nguoiDungService = nguoiDungService;
        }

        public List<NguoiDungModel> GetAll()
        {
            return _nguoiDungService.GetAll();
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
