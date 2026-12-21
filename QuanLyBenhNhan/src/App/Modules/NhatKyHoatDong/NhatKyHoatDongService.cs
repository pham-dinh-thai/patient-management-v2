using QuanLyBenhNhan.App.Modules.NhatKyHoatDong.Dtos;
using QuanLyBenhNhan.src.App.Common;
using System.Collections.Generic;

namespace QuanLyBenhNhan.App.Modules.NhatKyHoatDong
{
    internal class NhatKyHoatDongService
    {
        public List<NhatKyHoatDongModel> GetAll(string? tuKhoa)
        {
            using UnitOfWork uow = new UnitOfWork();
            return new NhatKyHoatDongRepository().GetAll(uow, tuKhoa);
        }

        public void Create(CreateNhatKyHoatDongDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();
            new NhatKyHoatDongRepository().Create(uow, dto);
            uow.Commit();
        }
    }
}
