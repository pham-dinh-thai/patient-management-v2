using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.BenhNhan.Dtos;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.BenhNhan
{
    internal class BenhNhanController
    {
        private readonly BenhNhanService _benhNhanService;

        public BenhNhanController(BenhNhanService benhNhanService)
        {
            _benhNhanService = benhNhanService;
        }

        public List<BenhNhanModel> GetAll(string? tuKhoa = null)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.NhanVienTiepNhan);

            return _benhNhanService.GetAll(tuKhoa);
        }

        public void Create(CreateBenhNhanDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.NhanVienTiepNhan);

            _benhNhanService.Create(dto);
        }

        public void Update(UpdateBenhNhanDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.NhanVienTiepNhan);

            _benhNhanService.Update(dto);
        }

        public void Delete(int maBenhNhan)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.NhanVienTiepNhan);

            _benhNhanService.Delete(maBenhNhan);
        }
    }
}
