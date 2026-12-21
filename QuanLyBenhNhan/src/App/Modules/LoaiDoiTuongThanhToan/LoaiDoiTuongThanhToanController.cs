using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.LoaiDoiTuongThanhToan.Dtos;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.LoaiDoiTuongThanhToan
{
    internal class LoaiDoiTuongThanhToanController
    {
        private readonly LoaiDoiTuongThanhToanService _loaiService;

        public LoaiDoiTuongThanhToanController(LoaiDoiTuongThanhToanService loaiService)
        {
            _loaiService = loaiService;
        }

        public List<LoaiDoiTuongThanhToanModel> GetAll(string? tuKhoa = null)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.NhanVienTiepNhan);

            return _loaiService.GetAll(tuKhoa);
        }

        public void Create(CreateLoaiDoiTuongThanhToanDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri);

            _loaiService.Create(dto);
        }

        public void Update(UpdateLoaiDoiTuongThanhToanDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri);

            _loaiService.Update(dto);
        }

        public void Delete(int maLoai)
        {
            GuardChecker.RequireRoles(Role.QuanTri);

            _loaiService.Delete(maLoai);
        }
    }
}
