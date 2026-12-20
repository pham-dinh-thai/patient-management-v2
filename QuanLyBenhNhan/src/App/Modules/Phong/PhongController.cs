using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Modules.Phong.Dtos;
using System.Collections.Generic;

namespace QuanLyBenhNhan.App.Modules.Phong
{
    internal class PhongController
    {
        private readonly PhongService _phongService;

        public PhongController(PhongService phongService)
        {
            _phongService = phongService;
        }

        public List<PhongModel> GetAll(string? tuKhoa = null)
        {
            PermissionChecker.EnsureQuanTri();

            return _phongService.GetAll(tuKhoa);
        }

        public PhongModel GetByMaPhong(int maPhong)
        {
            PermissionChecker.EnsureQuanTri();

            return _phongService.GetByMaPhong(maPhong);
        }

        public void Create(CreatePhongDto dto)
        {
            PermissionChecker.EnsureQuanTri();

            _phongService.Create(dto);
        }

        public void Update(UpdatePhongDto dto)
        {
            PermissionChecker.EnsureQuanTri();

            _phongService.Update(dto);
        }

        public void Delete(int maPhong)
        {
            PermissionChecker.EnsureQuanTri();

            _phongService.Delete(maPhong);
        }
    }
}
