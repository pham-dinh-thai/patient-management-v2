using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.PhieuThuTamUng.Dtos;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.PhieuThuTamUng
{
    internal class PhieuThuTamUngController
    {
        private readonly PhieuThuTamUngService _phieuThuTamUngService;

        public PhieuThuTamUngController(PhieuThuTamUngService phieuThuTamUngService)
        {
            _phieuThuTamUngService = phieuThuTamUngService;
        }

        public List<PhieuThuTamUngModel> GetAll(string? tuKhoa = null)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);

            return _phieuThuTamUngService.GetAll(tuKhoa);
        }

        public PhieuThuTamUngModel? GetById(int maPhieuThu)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);

            return _phieuThuTamUngService.GetById(maPhieuThu);
        }

        public decimal GetTongTamUng(int maDotDieuTri)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);

            return _phieuThuTamUngService.GetTongTamUng(maDotDieuTri);
        }

        public void Create(CreatePhieuThuTamUngDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);

            _phieuThuTamUngService.Create(dto);
        }

        public void Delete(DeletePhieuThuTamUngDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);

            _phieuThuTamUngService.Delete(dto);
        }
    }
}
