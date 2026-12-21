using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Modules.Giuong.Dtos;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong.Dtos;
using QuanLyBenhNhan.src.App.Common;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace QuanLyBenhNhan.App.Modules.Giuong
{
    internal class GiuongService
    {
        private readonly GiuongRepository _giuongRepository;

        public GiuongService(GiuongRepository giuongRepository)
        {
            _giuongRepository = giuongRepository;
        }

        public List<GiuongModel> GetAll(string? tuKhoa = null)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _giuongRepository.GetAll(uow, tuKhoa);
        }

        public GiuongModel GetByMaGiuong(int maGiuong)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _giuongRepository.GetByMaGiuong(uow, maGiuong)
                ?? throw new ArgumentException($"Giường {maGiuong} không tồn tại");
        }

        public void Create(CreateGiuongDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            var (maGiuongMoi, ngayTao) = _giuongRepository.Create(uow, dto);

            string tenTacNhan = LoginSession.Current.MaNguoiDung == 0
                ? "Hệ thống"
                : $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
            string maTacNhan = LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";

            new NhatKyHoatDongRepository().Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngayTao,
                HanhDong = "Thêm giường",
                TacNhan = maTacNhan,
                DoiTuongBiTacDong = "Giuong",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenTacNhan} đã thêm giường (mã giường: {maGiuongMoi}, tên giường: {dto.TenGiuong})",
                    ChiTiet = new { MaGiuong = maGiuongMoi, dto.MaPhong, dto.TenGiuong, dto.LoaiGiuong, dto.GiaGiuong, dto.TrangThai }
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }

        public void Update(UpdateGiuongDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            DateTime ngaySua = _giuongRepository.Update(uow, dto);

            string tenTacNhan = LoginSession.Current.MaNguoiDung == 0
                ? "Hệ thống"
                : $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
            string maTacNhan = LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";

            new NhatKyHoatDongRepository().Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngaySua,
                HanhDong = "Sửa giường",
                TacNhan = maTacNhan,
                DoiTuongBiTacDong = "Giuong",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenTacNhan} đã sửa giường (mã giường: {dto.MaGiuong}, tên giường: {dto.TenGiuong})",
                    ChiTiet = new { dto.MaGiuong, dto.MaPhong, dto.TenGiuong, dto.LoaiGiuong, dto.GiaGiuong, dto.TrangThai }
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }

        public void Delete(int maGiuong)
        {
            using UnitOfWork uow = new UnitOfWork();

            DateTime ngayXoa = _giuongRepository.Delete(uow, maGiuong);

            string tenTacNhan = LoginSession.Current.MaNguoiDung == 0
                ? "Hệ thống"
                : $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
            string maTacNhan = LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";

            new NhatKyHoatDongRepository().Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngayXoa,
                HanhDong = "Xóa giường",
                TacNhan = maTacNhan,
                DoiTuongBiTacDong = "Giuong",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenTacNhan} đã xóa giường (mã giường: {maGiuong})",
                    ChiTiet = new { MaGiuong = maGiuong }
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }
    }
}
