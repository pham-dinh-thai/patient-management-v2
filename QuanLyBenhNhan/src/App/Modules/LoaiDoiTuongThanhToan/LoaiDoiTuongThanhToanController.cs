using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Modules.LoaiDoiTuongThanhToan.Dtos;
using System.Collections.Generic;

namespace QuanLyBenhNhan.App.Modules.LoaiDoiTuongThanhToan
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
            PermissionChecker.EnsureQuanTri();

            return _loaiService.GetAll(tuKhoa);
        }

        public LoaiDoiTuongThanhToanModel GetByMaLoai(int maLoai)
        {
            PermissionChecker.EnsureQuanTri();

            return _loaiService.GetByMaLoai(maLoai);
        }

        public void Create(CreateLoaiDoiTuongThanhToanDto dto)
        {
            PermissionChecker.EnsureQuanTri();

            _loaiService.Create(dto);
        }

        public void Update(UpdateLoaiDoiTuongThanhToanDto dto)
        {
            PermissionChecker.EnsureQuanTri();

            _loaiService.Update(dto);
        }

        public void Delete(int maLoai)
        {
            PermissionChecker.EnsureQuanTri();

            _loaiService.Delete(maLoai);
        }
    }
}
