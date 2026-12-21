using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.Phong.Dtos;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.Phong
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
            GuardChecker.RequireRoles(Role.QuanTri);

            return _phongService.GetAll(tuKhoa);
        }

        public void Create(CreatePhongDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri);

            _phongService.Create(dto);
        }

        public void Update(UpdatePhongDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri);

            _phongService.Update(dto);
        }

        public void Delete(int maPhong)
        {
            GuardChecker.RequireRoles(Role.QuanTri);

            _phongService.Delete(maPhong);
        }
    }
}
