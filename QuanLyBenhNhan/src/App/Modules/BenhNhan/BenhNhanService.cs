using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Modules.BenhNhan.Dtos;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong.Dtos;
using QuanLyBenhNhan.src.App.Common;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace QuanLyBenhNhan.App.Modules.BenhNhan
{
    internal class BenhNhanService
    {
        private readonly BenhNhanRepository _benhNhanRepository;

        public BenhNhanService(BenhNhanRepository benhNhanRepository)
        {
            _benhNhanRepository = benhNhanRepository;
        }

        public List<BenhNhanModel> GetAll(string? tuKhoa = null)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _benhNhanRepository.GetAll(uow, tuKhoa);
        }

        public BenhNhanModel GetByMaBenhNhan(int maBenhNhan)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _benhNhanRepository.GetByMaBenhNhan(uow, maBenhNhan)
                ?? throw new ArgumentException($"Bệnh nhân {maBenhNhan} không tồn tại");
        }

        public void Create(CreateBenhNhanDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            var (maBenhNhanMoi, ngayTao) = _benhNhanRepository.Create(uow, dto);

            string tenTacNhan = LoginSession.Current.MaNguoiDung == 0
                ? "Hệ thống"
                : $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
            string maTacNhan = LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";

            new NhatKyHoatDongRepository().Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngayTao,
                HanhDong = "Thêm bệnh nhân",
                TacNhan = maTacNhan,
                DoiTuongBiTacDong = "BenhNhan",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenTacNhan} đã thêm bệnh nhân (mã: {maBenhNhanMoi}, họ tên: {dto.HoTen})",
                    ChiTiet = new { MaBenhNhan = maBenhNhanMoi, dto.HoTen, dto.NgaySinh, dto.GioiTinh, dto.SoCCCD, dto.SoBHYT }
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }

        public void Update(UpdateBenhNhanDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            DateTime ngaySua = _benhNhanRepository.Update(uow, dto);

            string tenTacNhan = LoginSession.Current.MaNguoiDung == 0
                ? "Hệ thống"
                : $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
            string maTacNhan = LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";

            new NhatKyHoatDongRepository().Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngaySua,
                HanhDong = "Sửa bệnh nhân",
                TacNhan = maTacNhan,
                DoiTuongBiTacDong = "BenhNhan",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenTacNhan} đã sửa bệnh nhân (mã: {dto.MaBenhNhan}, họ tên: {dto.HoTen})",
                    ChiTiet = new { dto.MaBenhNhan, dto.HoTen, dto.NgaySinh, dto.GioiTinh, dto.SoCCCD, dto.SoBHYT }
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }

        public void Delete(int maBenhNhan)
        {
            using UnitOfWork uow = new UnitOfWork();

            DateTime ngayXoa = _benhNhanRepository.Delete(uow, maBenhNhan);

            string tenTacNhan = LoginSession.Current.MaNguoiDung == 0
                ? "Hệ thống"
                : $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
            string maTacNhan = LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";

            new NhatKyHoatDongRepository().Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngayXoa,
                HanhDong = "Xóa bệnh nhân",
                TacNhan = maTacNhan,
                DoiTuongBiTacDong = "BenhNhan",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenTacNhan} đã xóa bệnh nhân (mã: {maBenhNhan})",
                    ChiTiet = new { MaBenhNhan = maBenhNhan }
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }
    }
}
