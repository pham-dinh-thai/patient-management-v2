using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.src.App.Common;
using QuanLyBenhNhan.src.App.Modules.BenhNhan;
using QuanLyBenhNhan.src.App.Modules.Giuong;
using QuanLyBenhNhan.src.App.Modules.LoaiDoiTuongThanhToan;
using QuanLyBenhNhan.src.App.Modules.NguoiDung;
using QuanLyBenhNhan.src.App.Modules.PhieuNhapVien.Dtos;
using QuanLyBenhNhan.src.App.Modules.Phong;
using System;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.PhieuNhapVien
{
    internal class PhieuNhapVienRepository
    {
        public List<PhieuNhapVienModel> GetAll(UnitOfWork uow, string? tuKhoa = null)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT PN.MaPhieuNhapVien, PN.NgayNhapVien, PN.DaHuy,
                       BN.HoTen,
                       L.TenLoai,
                       G.TenGiuong,
                       P.TenPhong,
                       ND.HoTenNguoiDung
                FROM PhieuNhapVien PN
                INNER JOIN BenhNhan BN ON BN.MaBenhNhan = PN.MaBenhNhan
                INNER JOIN LoaiDoiTuongThanhToan L ON L.MaLoai = PN.MaLoaiDoiTuongThanhToan
                INNER JOIN Giuong G ON G.MaGiuong = PN.MaGiuong
                INNER JOIN Phong P ON P.MaPhong = G.MaPhong
                INNER JOIN NguoiDung ND ON ND.MaNguoiDung = PN.MaBacSi
                WHERE (@TuKhoa IS NULL OR @TuKhoa = N'' OR
                       CAST(PN.MaPhieuNhapVien AS NVARCHAR(20)) LIKE N'%' + @TuKhoa + N'%' OR
                       BN.HoTen LIKE N'%' + @TuKhoa + N'%' OR
                       G.TenGiuong LIKE N'%' + @TuKhoa + N'%')
                ORDER BY PN.MaPhieuNhapVien DESC
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@TuKhoa", System.Data.SqlDbType.NVarChar).Value =
                string.IsNullOrWhiteSpace(tuKhoa) ? DBNull.Value : tuKhoa.Trim();

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            List<PhieuNhapVienModel> list = new List<PhieuNhapVienModel>();
            while (reader.Read())
            {
                list.Add(new PhieuNhapVienModel
                {
                    MaPhieuNhapVien = reader.GetInt32(reader.GetOrdinal("MaPhieuNhapVien")),
                    NgayNhapVien = reader.GetDateTime(reader.GetOrdinal("NgayNhapVien")),
                    DaHuy = reader.GetBoolean(reader.GetOrdinal("DaHuy")),
                    BenhNhan = new BenhNhanModel
                    {
                        HoTen = reader.GetString(reader.GetOrdinal("HoTen"))
                    },
                    LoaiDoiTuongThanhToan = new LoaiDoiTuongThanhToanModel
                    {
                        TenLoai = reader.GetString(reader.GetOrdinal("TenLoai"))
                    },
                    GiuongBanDau = new GiuongModel
                    {
                        TenGiuong = reader.GetString(reader.GetOrdinal("TenGiuong")),
                        Phong = new PhongModel
                        {
                            TenPhong = reader.GetString(reader.GetOrdinal("TenPhong"))
                        }
                    },
                    BacSi = new NguoiDungModel
                    {
                        HoTenNguoiDung = reader.GetString(reader.GetOrdinal("HoTenNguoiDung"))
                    }
                });
            }

            return list;
        }

        public (int MaPhieuNhapVien, DateTime NgayTao) Create(UnitOfWork uow, CreatePhieuNhapVienDto dto)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO PhieuNhapVien(MaBenhNhan, MaLoaiDoiTuongThanhToan, MaGiuong, MaBacSi, LyDoNhapVien, ChanDoanSoBo, GhiChu)
                OUTPUT INSERTED.MaPhieuNhapVien, INSERTED.NgayTao
                VALUES(@MaBenhNhan, @MaLoaiDoiTuongThanhToan, @MaGiuong, @MaBacSi, @LyDoNhapVien, @ChanDoanSoBo, @GhiChu)
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaBenhNhan", System.Data.SqlDbType.Int).Value = dto.MaBenhNhan;
            sqlCommand.Parameters.Add("@MaLoaiDoiTuongThanhToan", System.Data.SqlDbType.Int).Value = dto.MaLoaiDoiTuongThanhToan;
            sqlCommand.Parameters.Add("@MaGiuong", System.Data.SqlDbType.Int).Value = dto.MaGiuong;
            sqlCommand.Parameters.Add("@MaBacSi", System.Data.SqlDbType.Int).Value = dto.MaBacSi;
            sqlCommand.Parameters.Add("@LyDoNhapVien", System.Data.SqlDbType.NVarChar).Value = dto.LyDoNhapVien;
            sqlCommand.Parameters.Add("@ChanDoanSoBo", System.Data.SqlDbType.NVarChar).Value = dto.ChanDoanSoBo;
            sqlCommand.Parameters.Add("@GhiChu", System.Data.SqlDbType.NVarChar).Value = string.IsNullOrEmpty(dto.GhiChu)
                ? DBNull.Value
                : dto.GhiChu;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (!reader.Read())
            {
                throw new ArgumentException("Không thể thêm phiếu");
            }

            return (reader.GetInt32(reader.GetOrdinal("MaPhieuNhapVien")), reader.GetDateTime(reader.GetOrdinal("NgayTao")));
        }

        public PhieuNhapVienModel? GetById(UnitOfWork uow, int maPhieuNhapVien)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT MaPhieuNhapVien, MaBenhNhan, MaLoaiDoiTuongThanhToan, MaGiuong, MaBacSi,
                       LyDoNhapVien, ChanDoanSoBo, GhiChu, DaHuy, LyDoHuy
                FROM PhieuNhapVien
                WHERE MaPhieuNhapVien = @MaPhieuNhapVien
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaPhieuNhapVien", System.Data.SqlDbType.Int).Value = maPhieuNhapVien;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            bool daHuy = reader.GetBoolean(reader.GetOrdinal("DaHuy"));

            return new PhieuNhapVienModel
            {
                MaPhieuNhapVien = reader.GetInt32(reader.GetOrdinal("MaPhieuNhapVien")),
                BenhNhan = new BenhNhanModel
                {
                    MaBenhNhan = reader.GetInt32(reader.GetOrdinal("MaBenhNhan"))
                },
                LoaiDoiTuongThanhToan = new LoaiDoiTuongThanhToanModel
                {
                    MaLoai = reader.GetInt32(reader.GetOrdinal("MaLoaiDoiTuongThanhToan"))
                },
                GiuongBanDau = new GiuongModel
                {
                    MaGiuong = reader.GetInt32(reader.GetOrdinal("MaGiuong"))
                },
                BacSi = new NguoiDungModel
                {
                    MaNguoiDung = reader.GetInt32(reader.GetOrdinal("MaBacSi"))
                },
                LyDoNhapVien = reader.GetString(reader.GetOrdinal("LyDoNhapVien")),
                ChanDoanSoBo = reader.GetString(reader.GetOrdinal("ChanDoanSoBo")),
                GhiChu = reader.IsDBNull(reader.GetOrdinal("GhiChu"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("GhiChu")),
                DaHuy = daHuy,
                LyDoHuy = reader.IsDBNull(reader.GetOrdinal("LyDoHuy"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("LyDoHuy"))
            };
        }

        public DateTime Update(UnitOfWork uow, UpdatePhieuNhapVienDto dto)
        {
            DateTime now = DateTime.UtcNow;

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE PhieuNhapVien
                SET MaBenhNhan = @MaBenhNhan,
                    MaLoaiDoiTuongThanhToan = @MaLoaiDoiTuongThanhToan,
                    MaGiuong = @MaGiuong,
                    MaBacSi = @MaBacSi,
                    LyDoNhapVien = @LyDoNhapVien,
                    ChanDoanSoBo = @ChanDoanSoBo,
                    GhiChu = @GhiChu,
                    NgaySua = @NgaySua
                WHERE MaPhieuNhapVien = @MaPhieuNhapVien AND DaHuy = 0
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaPhieuNhapVien", System.Data.SqlDbType.Int).Value = dto.MaPhieuNhapVien;
            sqlCommand.Parameters.Add("@MaBenhNhan", System.Data.SqlDbType.Int).Value = dto.MaBenhNhan;
            sqlCommand.Parameters.Add("@MaLoaiDoiTuongThanhToan", System.Data.SqlDbType.Int).Value = dto.MaLoaiDoiTuongThanhToan;
            sqlCommand.Parameters.Add("@MaGiuong", System.Data.SqlDbType.Int).Value = dto.MaGiuong;
            sqlCommand.Parameters.Add("@MaBacSi", System.Data.SqlDbType.Int).Value = dto.MaBacSi;
            sqlCommand.Parameters.Add("@LyDoNhapVien", System.Data.SqlDbType.NVarChar).Value = dto.LyDoNhapVien;
            sqlCommand.Parameters.Add("@ChanDoanSoBo", System.Data.SqlDbType.NVarChar).Value = dto.ChanDoanSoBo;
            sqlCommand.Parameters.Add("@GhiChu", System.Data.SqlDbType.NVarChar).Value = string.IsNullOrEmpty(dto.GhiChu)
                ? DBNull.Value
                : dto.GhiChu;
            sqlCommand.Parameters.Add("@NgaySua", System.Data.SqlDbType.DateTime2).Value = now;

            if (sqlCommand.ExecuteNonQuery() == 0)
            {
                throw new ArgumentException($"Phiếu {dto.MaPhieuNhapVien} không tồn tại hoặc đã bị huỷ");
            }

            return now;
        }

        public DateTime Huy(UnitOfWork uow, int maPhieuNhapVien, string lyDoHuy)
        {
            DateTime now = DateTime.UtcNow;

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE PhieuNhapVien
                SET DaHuy = 1,
                    DaHuyVaoThoiDiem = @DaHuyVaoThoiDiem,
                    LyDoHuy = @LyDoHuy,
                    NgaySua = @NgaySua
                WHERE MaPhieuNhapVien = @MaPhieuNhapVien AND DaHuy = 0
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaPhieuNhapVien", System.Data.SqlDbType.Int).Value = maPhieuNhapVien;
            sqlCommand.Parameters.Add("@DaHuyVaoThoiDiem", System.Data.SqlDbType.DateTime2).Value = now;
            sqlCommand.Parameters.Add("@LyDoHuy", System.Data.SqlDbType.NVarChar).Value = lyDoHuy;
            sqlCommand.Parameters.Add("@NgaySua", System.Data.SqlDbType.DateTime2).Value = now;

            if (sqlCommand.ExecuteNonQuery() == 0)
            {
                throw new ArgumentException($"Phiếu {maPhieuNhapVien} không tồn tại hoặc đã bị huỷ");
            }

            return now;
        }
    }
}
