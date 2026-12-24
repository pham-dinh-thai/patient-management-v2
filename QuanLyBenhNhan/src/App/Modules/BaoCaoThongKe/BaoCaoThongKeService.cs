using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Common;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong.Dtos;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace QuanLyBenhNhan.src.App.Modules.BaoCaoThongKe
{
    internal class BaoCaoThongKeService
    {
        private readonly BaoCaoThongKeRepository _baoCaoThongKeRepository;
        private readonly NhatKyHoatDongRepository _nhatKyHoatDongRepository;

        public BaoCaoThongKeService(
            BaoCaoThongKeRepository baoCaoThongKeRepository,
            NhatKyHoatDongRepository nhatKyHoatDongRepository)
        {
            _baoCaoThongKeRepository = baoCaoThongKeRepository;
            _nhatKyHoatDongRepository = nhatKyHoatDongRepository;
        }

        public List<BaoCaoNhapVienItem> GetBaoCaoNhapVien(BaoCaoKhoaFilterDto filter)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _baoCaoThongKeRepository.GetBaoCaoNhapVien(uow, filter);
        }

        public List<BaoCaoXuatVienItem> GetBaoCaoXuatVien(BaoCaoKhoaFilterDto filter)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _baoCaoThongKeRepository.GetBaoCaoXuatVien(uow, filter);
        }

        public List<BaoCaoThuVienPhiItem> GetBaoCaoThuVienPhi(BaoCaoThoiGianFilterDto filter)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _baoCaoThongKeRepository.GetBaoCaoThuVienPhi(uow, filter);
        }

        public List<BaoCaoCongSuatGiuongItem> GetBaoCaoCongSuatGiuong(BaoCaoKhoaFilterDto filter)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _baoCaoThongKeRepository.GetBaoCaoCongSuatGiuong(uow, filter);
        }

        public void GhiNhatKyIn(string maBaoCao, string moTa, object? thamSo)
        {
            if (string.IsNullOrWhiteSpace(maBaoCao))
            {
                throw new ArgumentException("Mã báo cáo không được bỏ trống");
            }

            DateTime thoiDiem = DateTime.Now;
            string tacNhan = LoginSession.Current.MaNguoiDung == 0
                ? "Hệ thống"
                : $"{LoginSession.Current.MaNguoiDung}";

            var dto = new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = thoiDiem,
                HanhDong = "IN",
                TacNhan = tacNhan,
                DoiTuongBiTacDong = "BaoCao",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = moTa,
                    MaBaoCao = maBaoCao,
                    ThamSo = thamSo,
                    NguoiThucHien = LoginSession.Current.TenDangNhap,
                    ThoiGian = thoiDiem
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            };

            using UnitOfWork uow = new UnitOfWork();
            _nhatKyHoatDongRepository.Create(uow, dto);
            uow.Commit();
        }
    }
}
