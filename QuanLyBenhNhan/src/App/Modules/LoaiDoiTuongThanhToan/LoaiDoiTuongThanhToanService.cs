using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Modules.LoaiDoiTuongThanhToan.Dtos;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong.Dtos;
using QuanLyBenhNhan.src.App.Common;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace QuanLyBenhNhan.App.Modules.LoaiDoiTuongThanhToan
{
    internal class LoaiDoiTuongThanhToanService
    {
        private readonly LoaiDoiTuongThanhToanRepository _loaiRepository;

        public LoaiDoiTuongThanhToanService(LoaiDoiTuongThanhToanRepository loaiRepository)
        {
            _loaiRepository = loaiRepository;
        }

        public List<LoaiDoiTuongThanhToanModel> GetAll(string? tuKhoa = null)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _loaiRepository.GetAll(uow, tuKhoa);
        }

        public LoaiDoiTuongThanhToanModel GetByMaLoai(int maLoai)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _loaiRepository.GetByMaLoai(uow, maLoai)
                ?? throw new ArgumentException($"Loại đối tượng thanh toán {maLoai} không tồn tại");
        }

        public void Create(CreateLoaiDoiTuongThanhToanDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            var (maLoaiMoi, ngayTao) = _loaiRepository.Create(uow, dto);

            string tenTacNhan = LoginSession.Current.MaNguoiDung == 0
                ? "Hệ thống"
                : $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
            string maTacNhan = LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";

            new NhatKyHoatDongRepository().Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngayTao,
                HanhDong = "Thêm loại đối tượng thanh toán",
                TacNhan = maTacNhan,
                DoiTuongBiTacDong = "LoaiDoiTuongThanhToan",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenTacNhan} đã thêm loại đối tượng thanh toán (mã: {maLoaiMoi}, tên: {dto.TenLoai})",
                    ChiTiet = new { MaLoai = maLoaiMoi, dto.TenLoai, dto.TyLeHuong, dto.LaBHYT, dto.MoTa }
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }

        public void Update(UpdateLoaiDoiTuongThanhToanDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            DateTime ngaySua = _loaiRepository.Update(uow, dto);

            string tenTacNhan = LoginSession.Current.MaNguoiDung == 0
                ? "Hệ thống"
                : $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
            string maTacNhan = LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";

            new NhatKyHoatDongRepository().Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngaySua,
                HanhDong = "Sửa loại đối tượng thanh toán",
                TacNhan = maTacNhan,
                DoiTuongBiTacDong = "LoaiDoiTuongThanhToan",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenTacNhan} đã sửa loại đối tượng thanh toán (mã: {dto.MaLoai}, tên: {dto.TenLoai})",
                    ChiTiet = new { dto.MaLoai, dto.TenLoai, dto.TyLeHuong, dto.LaBHYT, dto.MoTa }
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }

        public void Delete(int maLoai)
        {
            using UnitOfWork uow = new UnitOfWork();

            DateTime ngayXoa = _loaiRepository.Delete(uow, maLoai);

            string tenTacNhan = LoginSession.Current.MaNguoiDung == 0
                ? "Hệ thống"
                : $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
            string maTacNhan = LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";

            new NhatKyHoatDongRepository().Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngayXoa,
                HanhDong = "Xóa loại đối tượng thanh toán",
                TacNhan = maTacNhan,
                DoiTuongBiTacDong = "LoaiDoiTuongThanhToan",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenTacNhan} đã xóa loại đối tượng thanh toán (mã: {maLoai})",
                    ChiTiet = new { MaLoai = maLoai }
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }
    }
}
