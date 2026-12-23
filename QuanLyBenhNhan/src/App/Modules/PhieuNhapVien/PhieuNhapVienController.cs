using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.PhieuNhapVien.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.src.App.Modules.PhieuNhapVien
{
    internal class PhieuNhapVienController
    {
        private readonly PhieuNhapVienService _phieuNhapVienService;

        public PhieuNhapVienController(PhieuNhapVienService phieuNhapVienService)
        {
            _phieuNhapVienService = phieuNhapVienService;
        }

        public List<PhieuNhapVienModel> GetAll(string? tuKhoa = null)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.NhanVienTiepNhan);

            return _phieuNhapVienService.GetAll(tuKhoa);
        }

        public void Create(CreatePhieuNhapVienDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.NhanVienTiepNhan);

            _phieuNhapVienService.Create(dto);
        }

        public PhieuNhapVienModel? GetById(int maPhieuNhapVien)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.NhanVienTiepNhan);

            return _phieuNhapVienService.GetById(maPhieuNhapVien);
        }

        public void Delete(DeletePhieuNhapVienDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.NhanVienTiepNhan);

            _phieuNhapVienService.Delete(dto);
        }
    }
}
