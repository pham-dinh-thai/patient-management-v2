using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.PhanQuyenNguoiDung.Dtos;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.PhanQuyenNguoiDung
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
            GuardChecker.RequireRoles(Role.QuanTri);

            return _vaiTroService.GetAll();
        }

        public void Create(CreateVaiTroDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri);

            _vaiTroService.Create(dto);
        }

        public void Update(UpdateVaiTroDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri);

            _vaiTroService.Update(dto);
        }

        public void Delete(int maVaiTro)
        {
            GuardChecker.RequireRoles(Role.QuanTri);

            _vaiTroService.Delete(maVaiTro);
        }
    }
}
