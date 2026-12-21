using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong.Dtos;
using QuanLyBenhNhan.src.App.Common;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong
{
    internal class NhatKyHoatDongService
    {
        private readonly NhatKyHoatDongRepository _nhatKyHoatDongRepository;

        public NhatKyHoatDongService(NhatKyHoatDongRepository nhatKyHoatDongRepository)
        {
            _nhatKyHoatDongRepository = nhatKyHoatDongRepository;
        }

        public List<NhatKyHoatDongModel> GetAll(string? tuKhoa)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _nhatKyHoatDongRepository.GetAll(uow, tuKhoa);
        }

        public void Create(CreateNhatKyHoatDongDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();
            _nhatKyHoatDongRepository.Create(uow, dto);
            uow.Commit();
        }
    }
}
