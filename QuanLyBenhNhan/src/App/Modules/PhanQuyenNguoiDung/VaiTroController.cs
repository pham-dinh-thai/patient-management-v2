using QuanLyBenhNhan.App.Modules.PhanQuyenNguoiDung.Dtos;
using QuanLyBenhNhan.src.App.Common;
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
            PermissionChecker.EnsureQuanTri();

            return _vaiTroService.GetAll();
        }

        public void Create(CreateVaiTroDto dto)
        {
            PermissionChecker.EnsureQuanTri();

            _vaiTroService.Create(dto);
        }

        public void Update(UpdateVaiTroDto dto)
        {
            PermissionChecker.EnsureQuanTri();

            _vaiTroService.Update(dto);
        }

        public void Delete(int maVaiTro)
        {
            PermissionChecker.EnsureQuanTri();

            _vaiTroService.Delete(maVaiTro);
        }
    }
}
