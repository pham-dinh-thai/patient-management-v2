using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.Giuong.Dtos;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.Giuong
{
    internal class GiuongController
    {
        private readonly GiuongService _giuongService;

        public GiuongController(GiuongService giuongService)
        {
            _giuongService = giuongService;
        }

        public List<GiuongModel> GetAll(string? tuKhoa = null)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.NhanVienTiepNhan);

            return _giuongService.GetAll(tuKhoa);
        }

        public List<TinhTrangGiuongModel> GetTinhTrang(string? tuKhoa = null, string? tinhTrang = null)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.NhanVienTiepNhan);

            return _giuongService.GetTinhTrang(tuKhoa, tinhTrang);
        }

        public void Create(CreateGiuongDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri);

            _giuongService.Create(dto);
        }

        public void Update(UpdateGiuongDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri);

            _giuongService.Update(dto);
        }

        public void Delete(int maGiuong)
        {
            GuardChecker.RequireRoles(Role.QuanTri);

            _giuongService.Delete(maGiuong);
        }
    }
}
