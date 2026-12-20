using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Modules.Khoa.Dtos;
using System.Collections.Generic;

namespace QuanLyBenhNhan.App.Modules.Khoa
{
    internal class KhoaController
    {
        private readonly KhoaService _khoaService;

        public KhoaController(KhoaService khoaService)
        {
            _khoaService = khoaService;
        }

        public List<KhoaModel> GetAll(string? tuKhoa = null)
        {
            PermissionChecker.EnsureQuanTri();

            return _khoaService.GetAll(tuKhoa);
        }

        public KhoaModel GetByMaKhoa(int maKhoa)
        {
            PermissionChecker.EnsureQuanTri();

            return _khoaService.GetByMaKhoa(maKhoa);
        }

        public void Create(CreateKhoaDto dto)
        {
            PermissionChecker.EnsureQuanTri();

            _khoaService.Create(dto);
        }

        public void Update(UpdateKhoaDto dto)
        {
            PermissionChecker.EnsureQuanTri();

            _khoaService.Update(dto);
        }

        public void Delete(int maKhoa)
        {
            PermissionChecker.EnsureQuanTri();

            _khoaService.Delete(maKhoa);
        }
    }
}
