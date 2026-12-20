using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Modules.BenhNhan.Dtos;
using System.Collections.Generic;

namespace QuanLyBenhNhan.App.Modules.BenhNhan
{
    internal class BenhNhanController
    {
        private readonly BenhNhanService _benhNhanService;

        public BenhNhanController(BenhNhanService benhNhanService)
        {
            _benhNhanService = benhNhanService;
        }

        public List<BenhNhanModel> GetAll(string? tuKhoa = null)
        {
            PermissionChecker.EnsureQuanTri();

            return _benhNhanService.GetAll(tuKhoa);
        }

        public BenhNhanModel GetByMaBenhNhan(int maBenhNhan)
        {
            PermissionChecker.EnsureQuanTri();

            return _benhNhanService.GetByMaBenhNhan(maBenhNhan);
        }

        public void Create(CreateBenhNhanDto dto)
        {
            PermissionChecker.EnsureQuanTri();

            _benhNhanService.Create(dto);
        }

        public void Update(UpdateBenhNhanDto dto)
        {
            PermissionChecker.EnsureQuanTri();

            _benhNhanService.Update(dto);
        }

        public void Delete(int maBenhNhan)
        {
            PermissionChecker.EnsureQuanTri();

            _benhNhanService.Delete(maBenhNhan);
        }
    }
}
