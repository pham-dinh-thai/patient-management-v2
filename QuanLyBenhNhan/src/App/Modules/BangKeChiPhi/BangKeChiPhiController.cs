using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.BangKeChiPhi.Dtos;
using QuanLyBenhNhan.src.App.Modules.DotDieuTri;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.BangKeChiPhi
{
    internal class BangKeChiPhiController
    {
        private readonly BangKeChiPhiService _bangKeChiPhiService;

        public BangKeChiPhiController(BangKeChiPhiService bangKeChiPhiService)
        {
            _bangKeChiPhiService = bangKeChiPhiService;
        }

        public List<BangKeChiPhiModel> GetAll(int? maDotDieuTri = null)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);
            return _bangKeChiPhiService.GetAll(maDotDieuTri);
        }

        public BangKeChiPhiModel? GetById(int maBangKe)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);
            return _bangKeChiPhiService.GetById(maBangKe);
        }

        public List<DotDieuTriModel> GetDanhSachDotCoTheLapBangKe()
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);
            return _bangKeChiPhiService.GetDanhSachDotCoTheLapBangKe();
        }

        public void Create(CreateBangKeChiPhiDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);
            _bangKeChiPhiService.Create(dto);
        }

        public void AddChiTiet(AddChiTiettBangKeDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);
            _bangKeChiPhiService.AddChiTiet(dto);
        }

        public void UpdateChiTiet(int maBangKe, UpdateChiTietBangKeDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);
            _bangKeChiPhiService.UpdateChiTiet(maBangKe, dto);
        }

        public void DeleteChiTiet(DeleteChiTietBangKeDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);
            _bangKeChiPhiService.DeleteChiTiet(dto);
        }

        public void Chot(int maBangKe)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);
            _bangKeChiPhiService.Chot(maBangKe);
        }

        public void Delete(DeleteBangKeChiPhiDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);
            _bangKeChiPhiService.Delete(dto);
        }
    }
}
