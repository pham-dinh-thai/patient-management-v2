using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.App.Modules.NhatKyHoatDong
{
    internal class NhatKyHoatDongService
    {
        readonly NhatKyHoatDongRepository _nhatKyHoatDongRepository;

        public NhatKyHoatDongService(NhatKyHoatDongRepository nhatKyHoatDongRepository)
        {
            _nhatKyHoatDongRepository = nhatKyHoatDongRepository;
        }

        public List<NhatKyHoatDongModel> GetAll(string? tuKhoa)
        {
            return _nhatKyHoatDongRepository.GetAll(tuKhoa);
        }

        public void Create(CreateNhatKyHoatDongDto dto)
        {
            _nhatKyHoatDongRepository.Create(dto);
        }
    }
}
