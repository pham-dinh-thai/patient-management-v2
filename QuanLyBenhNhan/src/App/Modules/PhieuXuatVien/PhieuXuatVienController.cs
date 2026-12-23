using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.PhieuXuatVien.Dtos;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.PhieuXuatVien
{
    internal class PhieuXuatVienController
    {
        private readonly PhieuXuatVienService _phieuXuatVienService;

        public PhieuXuatVienController(PhieuXuatVienService phieuXuatVienService)
        {
            _phieuXuatVienService = phieuXuatVienService;
        }

        public List<PhieuXuatVienModel> GetAll(string? tuKhoa = null)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.BacSi);

            return _phieuXuatVienService.GetAll(tuKhoa);
        }

        public PhieuXuatVienModel? GetById(int maPhieuXuatVien)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.BacSi);

            return _phieuXuatVienService.GetById(maPhieuXuatVien);
        }

        public void Create(CreatePhieuXuatVienDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.BacSi);

            _phieuXuatVienService.Create(dto);
        }

        public void Delete(DeletePhieuXuatVienDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.BacSi);

            _phieuXuatVienService.Delete(dto);
        }
    }
}
