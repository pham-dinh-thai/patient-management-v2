using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.DichVu.Dtos;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.DichVu
{
    internal class DichVuController
    {
        private readonly DichVuService _dichVuService;

        public DichVuController(DichVuService dichVuService)
        {
            _dichVuService = dichVuService;
        }

        public List<DichVuModel> GetAll(string? tuKhoa = null)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);

            return _dichVuService.GetAll(tuKhoa);
        }

        public void Create(CreateDichVuDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri);

            _dichVuService.Create(dto);
        }

        public void Update(UpdateDichVuDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri);

            _dichVuService.Update(dto);
        }

        public void Delete(int maDichVu)
        {
            GuardChecker.RequireRoles(Role.QuanTri);

            _dichVuService.Delete(maDichVu);
        }
    }
}
