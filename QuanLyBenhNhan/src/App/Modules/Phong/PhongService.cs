using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong.Dtos;
using QuanLyBenhNhan.App.Modules.Phong.Dtos;
using QuanLyBenhNhan.src.App.Common;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace QuanLyBenhNhan.App.Modules.Phong
{
    internal class PhongService
    {
        private readonly PhongRepository _phongRepository;

        public PhongService(PhongRepository phongRepository)
        {
            _phongRepository = phongRepository;
        }

        public List<PhongModel> GetAll(string? tuKhoa = null)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _phongRepository.GetAll(uow, tuKhoa);
        }

        public PhongModel GetByMaPhong(int maPhong)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _phongRepository.GetByMaPhong(uow, maPhong)
                ?? throw new ArgumentException($"Phòng {maPhong} không tồn tại");
        }

        public void Create(CreatePhongDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            var (maPhongMoi, ngayTao) = _phongRepository.Create(uow, dto);

            string tenTacNhan = LoginSession.Current.MaNguoiDung == 0
                ? "Hệ thống"
                : $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
            string maTacNhan = LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";

            new NhatKyHoatDongRepository().Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngayTao,
                HanhDong = "Thêm phòng",
                TacNhan = maTacNhan,
                DoiTuongBiTacDong = "Phong",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenTacNhan} đã thêm phòng (mã phòng: {maPhongMoi}, tên phòng: {dto.TenPhong})",
                    ChiTiet = new { MaPhong = maPhongMoi, dto.MaKhoa, dto.TenPhong, dto.LoaiPhong, dto.SucChua }
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }

        public void Update(UpdatePhongDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            DateTime ngaySua = _phongRepository.Update(uow, dto);

            string tenTacNhan = LoginSession.Current.MaNguoiDung == 0
                ? "Hệ thống"
                : $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
            string maTacNhan = LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";

            new NhatKyHoatDongRepository().Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngaySua,
                HanhDong = "Sửa phòng",
                TacNhan = maTacNhan,
                DoiTuongBiTacDong = "Phong",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenTacNhan} đã sửa phòng (mã phòng: {dto.MaPhong}, tên phòng: {dto.TenPhong})",
                    ChiTiet = new { dto.MaPhong, dto.MaKhoa, dto.TenPhong, dto.LoaiPhong, dto.SucChua }
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }

        public void Delete(int maPhong)
        {
            using UnitOfWork uow = new UnitOfWork();

            DateTime ngayXoa = _phongRepository.Delete(uow, maPhong);

            string tenTacNhan = LoginSession.Current.MaNguoiDung == 0
                ? "Hệ thống"
                : $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
            string maTacNhan = LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";

            new NhatKyHoatDongRepository().Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngayXoa,
                HanhDong = "Xóa phòng",
                TacNhan = maTacNhan,
                DoiTuongBiTacDong = "Phong",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenTacNhan} đã xóa phòng (mã phòng: {maPhong})",
                    ChiTiet = new { MaPhong = maPhong }
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }
    }
}
