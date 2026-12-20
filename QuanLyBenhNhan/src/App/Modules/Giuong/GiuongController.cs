using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Modules.Giuong.Dtos;
using System.Collections.Generic;

namespace QuanLyBenhNhan.App.Modules.Giuong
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
            PermissionChecker.EnsureQuanTri();

            return _giuongService.GetAll(tuKhoa);
        }

        public GiuongModel GetByMaGiuong(int maGiuong)
        {
            PermissionChecker.EnsureQuanTri();

            return _giuongService.GetByMaGiuong(maGiuong);
        }

        public void Create(CreateGiuongDto dto)
        {
            PermissionChecker.EnsureQuanTri();

            _giuongService.Create(dto);
        }

        public void Update(UpdateGiuongDto dto)
        {
            PermissionChecker.EnsureQuanTri();

            _giuongService.Update(dto);
        }

        public void Delete(int maGiuong)
        {
            PermissionChecker.EnsureQuanTri();

            _giuongService.Delete(maGiuong);
        }
    }
}
