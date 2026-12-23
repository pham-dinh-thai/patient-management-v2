using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.src.App.Common;
using QuanLyBenhNhan.src.App.Modules.BenhNhan;
using QuanLyBenhNhan.src.App.Modules.DotDieuTri;
using QuanLyBenhNhan.src.App.Modules.NguoiDung;
using QuanLyBenhNhan.src.App.Modules.PhieuThuTamUng.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.src.App.Modules.PhieuThuTamUng
{
    internal class PhieuThuTamUngRepository
    {
        public List<PhieuThuTamUngModel> GetAll(UnitOfWork uow, string? tuKhoa = null)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT PT.MaPhieuThu, PT.SoTien, PT.NgayThu, PT.HinhThucThanhToan,
                       PT.GhiChu, PT.DaHuy, PT.DaHuyVaoThoiDiem, PT.LyDoHuy, PT.NgayTao,
                       D.MaDotDieuTri, D.MaPhieuNhap, D.NgayVao, D.TrangThai,
                       BN.MaBenhNhan, BN.HoTen, BN.SoCCCD,
                       ND.MaNguoiDung, ND.HoTenNguoiDung
                FROM PhieuThuTamUng PT
                INNER JOIN DotDieuTri D ON D.MaDotDieuTri = PT.MaDotDieuTri
                INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
                INNER JOIN NguoiDung ND ON ND.MaNguoiDung = PT.NguoiThu
                WHERE (@TuKhoa IS NULL OR @TuKhoa = N'' OR
                       CAST(PT.MaPhieuThu AS NVARCHAR(20)) LIKE N'%' + @TuKhoa + N'%' OR
                       CAST(D.MaDotDieuTri AS NVARCHAR(20)) LIKE N'%' + @TuKhoa + N'%' OR
                       BN.HoTen LIKE N'%' + @TuKhoa + N'%' OR
                       BN.SoCCCD LIKE N'%' + @TuKhoa + N'%' OR
                       PT.HinhThucThanhToan LIKE N'%' + @TuKhoa + N'%')
                ORDER BY PT.MaPhieuThu DESC
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@TuKhoa", System.Data.SqlDbType.NVarChar).Value =
                string.IsNullOrWhiteSpace(tuKhoa) ? DBNull.Value : tuKhoa.Trim();

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            List<PhieuThuTamUngModel> list = new List<PhieuThuTamUngModel>();
            while (reader.Read())
            {
                list.Add(MapRow(reader));
            }

            return list;
        }

        public PhieuThuTamUngModel? GetById(UnitOfWork uow, int maPhieuThu)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT PT.MaPhieuThu, PT.SoTien, PT.NgayThu, PT.HinhThucThanhToan,
                       PT.GhiChu, PT.DaHuy, PT.DaHuyVaoThoiDiem, PT.LyDoHuy, PT.NgayTao,
                       D.MaDotDieuTri, D.MaPhieuNhap, D.NgayVao, D.TrangThai,
                       BN.MaBenhNhan, BN.HoTen, BN.SoCCCD,
                       ND.MaNguoiDung, ND.HoTenNguoiDung
                FROM PhieuThuTamUng PT
                INNER JOIN DotDieuTri D ON D.MaDotDieuTri = PT.MaDotDieuTri
                INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
                INNER JOIN NguoiDung ND ON ND.MaNguoiDung = PT.NguoiThu
                WHERE PT.MaPhieuThu = @MaPhieuThu
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaPhieuThu", System.Data.SqlDbType.Int).Value = maPhieuThu;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            return MapRow(reader);
        }

        public decimal GetTongTamUng(UnitOfWork uow, int maDotDieuTri)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT ISNULL(SUM(SoTien), 0)
                FROM PhieuThuTamUng
                WHERE MaDotDieuTri = @MaDotDieuTri AND DaHuy = 0
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaDotDieuTri", System.Data.SqlDbType.Int).Value = maDotDieuTri;
            return Convert.ToDecimal(sqlCommand.ExecuteScalar());
        }

        public (DateTime ngayTao, int maPhieuThu) Create(UnitOfWork uow, CreatePhieuThuTamUngDto dto)
        {
            KiemTraDuLieuLapPhieu(uow, dto);

            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO PhieuThuTamUng(MaDotDieuTri, SoTien, HinhThucThanhToan, NguoiThu, GhiChu)
                OUTPUT INSERTED.NgayTao, INSERTED.MaPhieuThu
                VALUES(@MaDotDieuTri, @SoTien, @HinhThucThanhToan, @NguoiThu, @GhiChu)
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaDotDieuTri", System.Data.SqlDbType.Int).Value = dto.MaDotDieuTri;
            sqlCommand.Parameters.Add("@SoTien", System.Data.SqlDbType.Decimal).Value = dto.SoTien;
            sqlCommand.Parameters.Add("@HinhThucThanhToan", System.Data.SqlDbType.NVarChar).Value = dto.HinhThucThanhToan;
            sqlCommand.Parameters.Add("@NguoiThu", System.Data.SqlDbType.Int).Value = dto.MaNguoiThu;
            sqlCommand.Parameters.Add("@GhiChu", System.Data.SqlDbType.NVarChar).Value = string.IsNullOrEmpty(dto.GhiChu)
                ? DBNull.Value
                : dto.GhiChu;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (!reader.Read())
            {
                throw new InvalidOperationException("Không tạo được phiếu thu tạm ứng");
            }

            return (reader.GetDateTime(reader.GetOrdinal("NgayTao")), reader.GetInt32(reader.GetOrdinal("MaPhieuThu")));
        }

        public (DateTime ngayHuy, int maDotDieuTri, decimal soTien) Delete(
            UnitOfWork uow, int maPhieuThu, string lyDoHuy)
        {
            object? maDot = LayGiaTri(uow,
                """
                SELECT TOP (1) MaDotDieuTri FROM PhieuThuTamUng
                WHERE MaPhieuThu = @Ma AND DaHuy = 0
                """, maPhieuThu);

            if (maDot is null)
            {
                throw new ArgumentException($"Phiếu thu tạm ứng {maPhieuThu} không tồn tại hoặc đã bị huỷ");
            }

            int maDotDieuTri = Convert.ToInt32(maDot);

            object? maHoaDon = LayGiaTri(uow,
                """
                SELECT TOP (1) MaHoaDon FROM HoaDonVienPhi
                WHERE MaDotDieuTri = @Ma AND DaHuy = 0
                """, maDotDieuTri);

            if (maHoaDon is not null)
            {
                throw new ArgumentException($"Không thể huỷ phiếu thu tạm ứng vì đợt điều trị đã lập hoá đơn viện phí #{maHoaDon}");
            }

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE PhieuThuTamUng
                SET DaHuy = 1,
                    DaHuyVaoThoiDiem = SYSDATETIME(),
                    LyDoHuy = @LyDoHuy,
                    NgaySua = SYSDATETIME()
                OUTPUT INSERTED.DaHuyVaoThoiDiem, INSERTED.MaDotDieuTri, INSERTED.SoTien
                WHERE MaPhieuThu = @MaPhieuThu AND DaHuy = 0
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaPhieuThu", System.Data.SqlDbType.Int).Value = maPhieuThu;
            sqlCommand.Parameters.Add("@LyDoHuy", System.Data.SqlDbType.NVarChar).Value = lyDoHuy;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (!reader.Read())
            {
                throw new ArgumentException($"Phiếu thu tạm ứng {maPhieuThu} không tồn tại hoặc đã bị huỷ");
            }

            return (reader.GetDateTime(reader.GetOrdinal("DaHuyVaoThoiDiem")),
                    reader.GetInt32(reader.GetOrdinal("MaDotDieuTri")),
                    reader.GetDecimal(reader.GetOrdinal("SoTien")));
        }

        private static void KiemTraDuLieuLapPhieu(UnitOfWork uow, CreatePhieuThuTamUngDto dto)
        {
            using (SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT D.TrangThai, PN.DaHuy AS PhieuNhapDaHuy
                FROM DotDieuTri D
                INNER JOIN PhieuNhapVien PN ON PN.MaPhieuNhapVien = D.MaPhieuNhap
                INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
                WHERE D.MaDotDieuTri = @MaDotDieuTri AND D.DaXoa = 0 AND BN.DaXoa = 0
                """,
                uow.Connection,
                uow.Transaction))
            {
                sqlCommand.Parameters.Add("@MaDotDieuTri", System.Data.SqlDbType.Int).Value = dto.MaDotDieuTri;
                using SqlDataReader reader = sqlCommand.ExecuteReader();

                if (!reader.Read())
                {
                    throw new ArgumentException($"Đợt điều trị #{dto.MaDotDieuTri} không tồn tại hoặc bệnh nhân đã bị xoá");
                }

                string trangThai = reader.GetString(reader.GetOrdinal("TrangThai"));
                bool phieuNhapDaHuy = reader.GetBoolean(reader.GetOrdinal("PhieuNhapDaHuy"));

                if (phieuNhapDaHuy)
                {
                    throw new ArgumentException($"Đợt điều trị #{dto.MaDotDieuTri} đã bị đóng do phiếu nhập viện bị huỷ");
                }

                if (trangThai != "Đang điều trị")
                {
                    throw new ArgumentException($"Đợt điều trị #{dto.MaDotDieuTri} không ở trạng thái Đang điều trị (hiện tại: {trangThai})");
                }
            }

            object? maHoaDon = LayGiaTri(uow,
                """
                SELECT TOP (1) MaHoaDon FROM HoaDonVienPhi
                WHERE MaDotDieuTri = @Ma AND DaHuy = 0
                """, dto.MaDotDieuTri);

            if (maHoaDon is not null)
            {
                throw new ArgumentException($"Không thể thu thêm tạm ứng vì đợt điều trị đã lập hoá đơn viện phí #{maHoaDon}");
            }

            int nguoiThuHopLe = Convert.ToInt32(LayGiaTri(uow,
                """
                SELECT COUNT(1) FROM NguoiDung
                WHERE MaNguoiDung = @Ma AND DaXoa = 0
                """, dto.MaNguoiThu));

            if (nguoiThuHopLe == 0)
            {
                throw new ArgumentException("Người thu không tồn tại hoặc đã bị khoá");
            }
        }

        private static PhieuThuTamUngModel MapRow(SqlDataReader reader) => new PhieuThuTamUngModel
        {
            MaPhieuThu = reader.GetInt32(reader.GetOrdinal("MaPhieuThu")),
            SoTien = reader.GetDecimal(reader.GetOrdinal("SoTien")),
            NgayThu = reader.GetDateTime(reader.GetOrdinal("NgayThu")),
            HinhThucThanhToan = reader.GetString(reader.GetOrdinal("HinhThucThanhToan")),
            GhiChu = reader.IsDBNull(reader.GetOrdinal("GhiChu"))
                ? null
                : reader.GetString(reader.GetOrdinal("GhiChu")),
            DaHuy = reader.GetBoolean(reader.GetOrdinal("DaHuy")),
            DaHuyVaoThoiDiem = reader.IsDBNull(reader.GetOrdinal("DaHuyVaoThoiDiem"))
                ? null
                : reader.GetDateTime(reader.GetOrdinal("DaHuyVaoThoiDiem")),
            LyDoHuy = reader.IsDBNull(reader.GetOrdinal("LyDoHuy"))
                ? null
                : reader.GetString(reader.GetOrdinal("LyDoHuy")),
            NgayTao = reader.GetDateTime(reader.GetOrdinal("NgayTao")),
            DotDieuTri = new DotDieuTriModel
            {
                MaDotDieuTri = reader.GetInt32(reader.GetOrdinal("MaDotDieuTri")),
                MaPhieuNhap = reader.GetInt32(reader.GetOrdinal("MaPhieuNhap")),
                NgayVao = reader.GetDateTime(reader.GetOrdinal("NgayVao")),
                TrangThai = reader.GetString(reader.GetOrdinal("TrangThai")),
                BenhNhan = new BenhNhanModel
                {
                    MaBenhNhan = reader.GetInt32(reader.GetOrdinal("MaBenhNhan")),
                    HoTen = reader.GetString(reader.GetOrdinal("HoTen")),
                    SoCCCD = reader.GetString(reader.GetOrdinal("SoCCCD"))
                }
            },
            NguoiThu = new NguoiDungModel
            {
                MaNguoiDung = reader.GetInt32(reader.GetOrdinal("MaNguoiDung")),
                HoTenNguoiDung = reader.GetString(reader.GetOrdinal("HoTenNguoiDung"))
            }
        };

        private static object? LayGiaTri(UnitOfWork uow, string sql, int ma)
        {
            using SqlCommand sqlCommand = new SqlCommand(sql, uow.Connection, uow.Transaction);
            sqlCommand.Parameters.Add("@Ma", System.Data.SqlDbType.Int).Value = ma;
            return sqlCommand.ExecuteScalar();
        }
    }
}
