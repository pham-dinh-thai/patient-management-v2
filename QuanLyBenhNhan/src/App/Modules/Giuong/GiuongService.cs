using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.Giuong.Dtos;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong.Dtos;
using QuanLyBenhNhan.src.App.Common;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace QuanLyBenhNhan.src.App.Modules.Giuong
{
    internal class GiuongService
    {
        private readonly GiuongRepository _giuongRepository;
        private readonly NhatKyHoatDongRepository _nhatKyHoatDongRepository;

        public GiuongService(GiuongRepository giuongRepository, NhatKyHoatDongRepository nhatKyHoatDongRepository)
        {
            _giuongRepository = giuongRepository;
            _nhatKyHoatDongRepository = nhatKyHoatDongRepository;
        }

        public List<GiuongModel> GetAll(string? tuKhoa = null)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _giuongRepository.GetAll(uow, tuKhoa);
        }

        public List<TinhTrangGiuongModel> GetTinhTrang(string? tuKhoa = null, string? tinhTrang = null)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _giuongRepository.GetTinhTrang(uow, tuKhoa, tinhTrang);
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

            _nhatKyHoatDongRepository.Create(uow, new CreateNhatKyHoatDongDto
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

            _nhatKyHoatDongRepository.Create(uow, new CreateNhatKyHoatDongDto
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

            _nhatKyHoatDongRepository.Create(uow, new CreateNhatKyHoatDongDto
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
