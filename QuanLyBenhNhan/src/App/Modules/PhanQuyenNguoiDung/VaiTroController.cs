using QuanLyBenhNhan.App.Modules.PhanQuyenNguoiDung.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.App.Modules.PhanQuyenNguoiDung
{
    internal class VaiTroController
    {
        readonly VaiTroService _vaiTroService;

        public VaiTroController(VaiTroService vaiTroService)
        {
            _vaiTroService = vaiTroService;
        }

        public List<VaiTroModel> GetAll()
        {
            return _vaiTroService.GetAll();
        }

        public void Create(CreateVaiTroDto dto)
        {
            _vaiTroService.Create(dto);
        }

        public void Update(UpdateVaiTroDto dto)
        {
            _vaiTroService.Update(dto);
        }

        public void Delete(int maVaiTro)
        {
            _vaiTroService.Delete(maVaiTro);
        }
    }
}
