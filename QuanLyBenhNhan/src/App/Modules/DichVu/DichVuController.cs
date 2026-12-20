using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Modules.DichVu.Dtos;
using System.Collections.Generic;

namespace QuanLyBenhNhan.App.Modules.DichVu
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
            PermissionChecker.EnsureQuanTri();

            return _dichVuService.GetAll(tuKhoa);
        }

        public DichVuModel GetByMaDichVu(int maDichVu)
        {
            PermissionChecker.EnsureQuanTri();

            return _dichVuService.GetByMaDichVu(maDichVu);
        }

        public void Create(CreateDichVuDto dto)
        {
            PermissionChecker.EnsureQuanTri();

            _dichVuService.Create(dto);
        }

        public void Update(UpdateDichVuDto dto)
        {
            PermissionChecker.EnsureQuanTri();

            _dichVuService.Update(dto);
        }

        public void Delete(int maDichVu)
        {
            PermissionChecker.EnsureQuanTri();

            _dichVuService.Delete(maDichVu);
        }
    }
}
