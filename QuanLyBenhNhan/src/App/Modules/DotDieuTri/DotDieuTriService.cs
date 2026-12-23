using QuanLyBenhNhan.src.App.Common;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.DotDieuTri
{
    internal class DotDieuTriService
    {
        private readonly DotDieuTriRepository _dotDieuTriRepository;

        public DotDieuTriService(DotDieuTriRepository dotDieuTriRepository)
        {
            _dotDieuTriRepository = dotDieuTriRepository;
        }

        public List<DotDieuTriModel> GetAll(string? tuKhoa = null)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _dotDieuTriRepository.GetAll(uow, tuKhoa);
        }

        public List<DotDieuTriModel> GetDangDieuTri(string? tuKhoa = null)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _dotDieuTriRepository.GetDangDieuTri(uow, tuKhoa);
        }

        public List<DotDieuTriModel> GetDangDieuTriChuaXuat(string? tuKhoa = null)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _dotDieuTriRepository.GetDangDieuTriChuaXuat(uow, tuKhoa);
        }
    }
}
