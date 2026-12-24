using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.src.App.Common;
using QuanLyBenhNhan.src.App.Modules.BangKeChiPhi;
using QuanLyBenhNhan.src.App.Modules.BenhNhan;
using QuanLyBenhNhan.src.App.Modules.DotDieuTri;
using System;
using System.Collections.Generic;
using System.Data;

namespace QuanLyBenhNhan.src.App.Modules.HoaDonVienPhi
{
    internal class HoaDonVienPhiRepository
    {
        private const string SqlColumns = """
            HD.MaHoaDon, HD.MaDotDieuTri, HD.MaBangKe, HD.TongChiPhi, HD.TienBHYTTra,
            HD.BenhNhanTra, HD.DaTamUng, HD.ConNo, HD.SoTienDaThanhToan, HD.TrangThai,
            HD.DaThanhToan, HD.NgayThanhToan, HD.DaHuy, HD.DaHuyVaoThoiDiem, HD.LyDoHuy,
            HD.NgayTao, HD.NgaySua,
            D.MaPhieuNhap, D.NgayVao, D.NgayRa, D.TrangThai AS TrangThaiDot,
            BN.MaBenhNhan, BN.HoTen, BN.SoCCCD
            """;

        public List<HoaDonVienPhiModel> GetAll(
            UnitOfWork uow,
            int? maDotDieuTri = null,
            DateTime? from = null,
            DateTime? to = null,
            string? trangThai = null)
        {
            string? locTrangThai = string.IsNullOrWhiteSpace(trangThai) ? null : trangThai.Trim();

            using SqlCommand sqlCommand = new SqlCommand(
                $"""
                SELECT {SqlColumns}
                FROM HoaDonVienPhi HD
                INNER JOIN DotDieuTri D ON D.MaDotDieuTri = HD.MaDotDieuTri
                INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
                WHERE (@MaDotDieuTri IS NULL OR HD.MaDotDieuTri = @MaDotDieuTri)
                  AND (@From IS NULL OR CAST(HD.NgayTao AS DATE) >= @From)
                  AND (@To IS NULL OR CAST(HD.NgayTao AS DATE) <= @To)
                  AND (
                      @TrangThai IS NULL
                      OR (@TrangThai = N'DaHuy' AND HD.DaHuy = 1)
                      OR (@TrangThai <> N'DaHuy' AND HD.DaHuy = 0 AND HD.TrangThai = @TrangThai)
                  )
                ORDER BY HD.MaHoaDon DESC
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaDotDieuTri", SqlDbType.Int).Value =
                maDotDieuTri.HasValue && maDotDieuTri.Value > 0 ? maDotDieuTri.Value : DBNull.Value;
            sqlCommand.Parameters.Add("@From", SqlDbType.Date).Value =
                from.HasValue ? from.Value.Date : DBNull.Value;
            sqlCommand.Parameters.Add("@To", SqlDbType.Date).Value =
                to.HasValue ? to.Value.Date : DBNull.Value;
            sqlCommand.Parameters.Add("@TrangThai", SqlDbType.NVarChar).Value =
                (object?)locTrangThai ?? DBNull.Value;

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            List<HoaDonVienPhiModel> list = new List<HoaDonVienPhiModel>();
            while (reader.Read())
            {
                list.Add(MapHoaDon(reader));
            }
            return list;
        }

        public HoaDonVienPhiModel? GetById(UnitOfWork uow, int maHoaDon)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                $"""
                SELECT {SqlColumns}
                FROM HoaDonVienPhi HD
                INNER JOIN DotDieuTri D ON D.MaDotDieuTri = HD.MaDotDieuTri
                INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
                WHERE HD.MaHoaDon = @MaHoaDon
                """,
                uow.Connection,
                uow.Transaction
            );
            sqlCommand.Parameters.Add("@MaHoaDon", SqlDbType.Int).Value = maHoaDon;

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            return reader.Read() ? MapHoaDon(reader) : null;
        }

        public List<BangKeChiPhiModel> GetBangKeChoLapHoaDon(UnitOfWork uow)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT B.MaBangKe, B.MaDotDieuTri, B.NgayLap, B.TongTien, B.DaChot,
                       B.DaChotVaoThoiDiem, B.DaHuy, B.DaHuyVaoThoiDiem, B.LyDoHuy,
                       B.NgayTao, B.NgaySua,
                       D.MaPhieuNhap, D.NgayVao, D.NgayRa, D.TrangThai,
                       BN.MaBenhNhan, BN.HoTen, BN.SoCCCD
                FROM BangKeChiPhi B
                INNER JOIN DotDieuTri D ON D.MaDotDieuTri = B.MaDotDieuTri
                INNER JOIN PhieuNhapVien PN ON PN.MaPhieuNhapVien = D.MaPhieuNhap
                INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
                WHERE B.DaChot = 1 AND B.DaHuy = 0
                  AND D.DaXoa = 0 AND BN.DaXoa = 0 AND PN.DaHuy = 0
                  AND D.TrangThai <> N'Đã đóng'
                  AND NOT EXISTS (
                      SELECT 1 FROM HoaDonVienPhi HD
                      WHERE HD.MaDotDieuTri = B.MaDotDieuTri AND HD.DaHuy = 0
                  )
                ORDER BY B.MaBangKe DESC
                """,
                uow.Connection,
                uow.Transaction
            );

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            List<BangKeChiPhiModel> list = new List<BangKeChiPhiModel>();
            while (reader.Read())
            {
                list.Add(new BangKeChiPhiModel
                {
                    MaBangKe = reader.GetInt32(reader.GetOrdinal("MaBangKe")),
                    DotDieuTri = new DotDieuTriModel
                    {
                        MaDotDieuTri = reader.GetInt32(reader.GetOrdinal("MaDotDieuTri")),
                        MaPhieuNhap = reader.GetInt32(reader.GetOrdinal("MaPhieuNhap")),
                        NgayVao = reader.GetDateTime(reader.GetOrdinal("NgayVao")),
                        NgayRa = reader.IsDBNull(reader.GetOrdinal("NgayRa"))
                            ? null : reader.GetDateTime(reader.GetOrdinal("NgayRa")),
                        TrangThai = reader.GetString(reader.GetOrdinal("TrangThai")),
                        BenhNhan = new BenhNhanModel
                        {
                            MaBenhNhan = reader.GetInt32(reader.GetOrdinal("MaBenhNhan")),
                            HoTen = reader.GetString(reader.GetOrdinal("HoTen")),
                            SoCCCD = reader.GetString(reader.GetOrdinal("SoCCCD"))
                        }
                    },
                    NgayLap = reader.GetDateTime(reader.GetOrdinal("NgayLap")),
                    TongTien = reader.GetDecimal(reader.GetOrdinal("TongTien")),
                    DaChot = reader.GetBoolean(reader.GetOrdinal("DaChot")),
                    DaChotVaoThoiDiem = reader.IsDBNull(reader.GetOrdinal("DaChotVaoThoiDiem"))
                        ? null : reader.GetDateTime(reader.GetOrdinal("DaChotVaoThoiDiem")),
                    DaHuy = reader.GetBoolean(reader.GetOrdinal("DaHuy")),
                    DaHuyVaoThoiDiem = reader.IsDBNull(reader.GetOrdinal("DaHuyVaoThoiDiem"))
                        ? null : reader.GetDateTime(reader.GetOrdinal("DaHuyVaoThoiDiem")),
                    LyDoHuy = reader.IsDBNull(reader.GetOrdinal("LyDoHuy"))
                        ? null : reader.GetString(reader.GetOrdinal("LyDoHuy")),
                    NgayTao = reader.GetDateTime(reader.GetOrdinal("NgayTao")),
                    NgaySua = reader.IsDBNull(reader.GetOrdinal("NgaySua"))
                        ? null : reader.GetDateTime(reader.GetOrdinal("NgaySua"))
                });
            }
            return list;
        }

        public LoaiDoiTuongThanhToanTheoDot? GetLoaiDoiTuongThanhToanByDot(UnitOfWork uow, int maDotDieuTri)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT L.MaLoai, L.TenLoai, L.TyLeHuong, L.LaBHYT
                FROM DotDieuTri D
                INNER JOIN PhieuNhapVien PN ON PN.MaPhieuNhapVien = D.MaPhieuNhap
                INNER JOIN LoaiDoiTuongThanhToan L ON L.MaLoai = PN.MaLoaiDoiTuongThanhToan
                WHERE D.MaDotDieuTri = @MaDotDieuTri
                """,
                uow.Connection,
                uow.Transaction
            );
            sqlCommand.Parameters.Add("@MaDotDieuTri", SqlDbType.Int).Value = maDotDieuTri;

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            return new LoaiDoiTuongThanhToanTheoDot
            {
                MaLoai = reader.GetInt32(reader.GetOrdinal("MaLoai")),
                TenLoai = reader.GetString(reader.GetOrdinal("TenLoai")),
                TyLeHuong = reader.GetDecimal(reader.GetOrdinal("TyLeHuong")),
                LaBHYT = reader.GetBoolean(reader.GetOrdinal("LaBHYT"))
            };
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
            sqlCommand.Parameters.Add("@MaDotDieuTri", SqlDbType.Int).Value = maDotDieuTri;
            return Convert.ToDecimal(sqlCommand.ExecuteScalar());
        }

        public (int maHoaDon, DateTime ngayTao) Create(
            UnitOfWork uow,
            int maDotDieuTri,
            int maBangKe,
            decimal tongChiPhi,
            decimal tienBHYTTra,
            decimal benhNhanTra,
            decimal daTamUng,
            decimal conNo,
            string trangThai,
            bool daThanhToan)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO HoaDonVienPhi(
                    MaDotDieuTri, MaBangKe, TongChiPhi, TienBHYTTra, BenhNhanTra,
                    DaTamUng, ConNo, SoTienDaThanhToan, TrangThai, DaThanhToan, NgayThanhToan)
                OUTPUT INSERTED.MaHoaDon, INSERTED.NgayTao
                VALUES(
                    @MaDotDieuTri, @MaBangKe, @TongChiPhi, @TienBHYTTra, @BenhNhanTra,
                    @DaTamUng, @ConNo, 0, @TrangThai, @DaThanhToan,
                    CASE WHEN @DaThanhToan = 1 THEN SYSDATETIME() ELSE NULL END)
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaDotDieuTri", SqlDbType.Int).Value = maDotDieuTri;
            sqlCommand.Parameters.Add("@MaBangKe", SqlDbType.Int).Value = maBangKe;
            AddDecimal(sqlCommand, "@TongChiPhi", tongChiPhi);
            AddDecimal(sqlCommand, "@TienBHYTTra", tienBHYTTra);
            AddDecimal(sqlCommand, "@BenhNhanTra", benhNhanTra);
            AddDecimal(sqlCommand, "@DaTamUng", daTamUng);
            AddDecimal(sqlCommand, "@ConNo", conNo);
            sqlCommand.Parameters.Add("@TrangThai", SqlDbType.NVarChar).Value = trangThai;
            sqlCommand.Parameters.Add("@DaThanhToan", SqlDbType.Bit).Value = daThanhToan;

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            if (!reader.Read())
            {
                throw new InvalidOperationException("Không thể lập hóa đơn viện phí");
            }

            return (reader.GetInt32(reader.GetOrdinal("MaHoaDon")),
                    reader.GetDateTime(reader.GetOrdinal("NgayTao")));
        }

        public (DateTime ngaySua, decimal conNo, decimal soTienDaThanhToan, string trangThai, bool daThanhToan) ThanhToan(
            UnitOfWork uow,
            int maHoaDon,
            decimal soTien,
            string trangThaiMoi,
            bool daThanhToan)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE HoaDonVienPhi
                SET SoTienDaThanhToan = SoTienDaThanhToan + @SoTien,
                    ConNo = ConNo - @SoTien,
                    TrangThai = @TrangThaiMoi,
                    DaThanhToan = @DaThanhToan,
                    NgayThanhToan = CASE WHEN @DaThanhToan = 1 THEN SYSDATETIME() ELSE NgayThanhToan END,
                    NgaySua = SYSDATETIME()
                OUTPUT INSERTED.NgaySua, INSERTED.ConNo, INSERTED.SoTienDaThanhToan,
                       INSERTED.TrangThai, INSERTED.DaThanhToan
                WHERE MaHoaDon = @MaHoaDon AND DaHuy = 0 AND ConNo >= @SoTien
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaHoaDon", SqlDbType.Int).Value = maHoaDon;
            AddDecimal(sqlCommand, "@SoTien", soTien);
            sqlCommand.Parameters.Add("@TrangThaiMoi", SqlDbType.NVarChar).Value = trangThaiMoi;
            sqlCommand.Parameters.Add("@DaThanhToan", SqlDbType.Bit).Value = daThanhToan;

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            if (!reader.Read())
            {
                throw new ArgumentException($"Không thể thanh toán hóa đơn #{maHoaDon}: hóa đơn không tồn tại, đã hủy hoặc số tiền vượt quá công nợ");
            }

            return (reader.GetDateTime(reader.GetOrdinal("NgaySua")),
                    reader.GetDecimal(reader.GetOrdinal("ConNo")),
                    reader.GetDecimal(reader.GetOrdinal("SoTienDaThanhToan")),
                    reader.GetString(reader.GetOrdinal("TrangThai")),
                    reader.GetBoolean(reader.GetOrdinal("DaThanhToan")));
        }

        public (DateTime ngayHuy, int maDotDieuTri) Huy(UnitOfWork uow, int maHoaDon, string lyDoHuy)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE HoaDonVienPhi
                SET DaHuy = 1,
                    DaHuyVaoThoiDiem = SYSDATETIME(),
                    LyDoHuy = @LyDoHuy,
                    NgaySua = SYSDATETIME()
                OUTPUT INSERTED.DaHuyVaoThoiDiem, INSERTED.MaDotDieuTri
                WHERE MaHoaDon = @MaHoaDon AND DaHuy = 0 AND SoTienDaThanhToan = 0
                """,
                uow.Connection,
                uow.Transaction
            );
            sqlCommand.Parameters.Add("@MaHoaDon", SqlDbType.Int).Value = maHoaDon;
            sqlCommand.Parameters.Add("@LyDoHuy", SqlDbType.NVarChar).Value = lyDoHuy;

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            if (!reader.Read())
            {
                throw new ArgumentException($"Không thể hủy hóa đơn #{maHoaDon}: hóa đơn không tồn tại, đã hủy hoặc đã thu tiền");
            }

            return (reader.GetDateTime(reader.GetOrdinal("DaHuyVaoThoiDiem")),
                    reader.GetInt32(reader.GetOrdinal("MaDotDieuTri")));
        }

        private static void AddDecimal(SqlCommand sqlCommand, string tenThamSo, decimal giaTri)
        {
            SqlParameter parameter = sqlCommand.Parameters.Add(tenThamSo, SqlDbType.Decimal);
            parameter.Precision = 18;
            parameter.Scale = 2;
            parameter.Value = giaTri;
        }

        private static HoaDonVienPhiModel MapHoaDon(SqlDataReader reader)
        {
            return new HoaDonVienPhiModel
            {
                MaHoaDon = reader.GetInt32(reader.GetOrdinal("MaHoaDon")),
                MaBangKe = reader.GetInt32(reader.GetOrdinal("MaBangKe")),
                TongChiPhi = reader.GetDecimal(reader.GetOrdinal("TongChiPhi")),
                TienBHYTTra = reader.GetDecimal(reader.GetOrdinal("TienBHYTTra")),
                BenhNhanTra = reader.GetDecimal(reader.GetOrdinal("BenhNhanTra")),
                DaTamUng = reader.GetDecimal(reader.GetOrdinal("DaTamUng")),
                ConNo = reader.GetDecimal(reader.GetOrdinal("ConNo")),
                SoTienDaThanhToan = reader.GetDecimal(reader.GetOrdinal("SoTienDaThanhToan")),
                TrangThai = reader.GetString(reader.GetOrdinal("TrangThai")),
                DaThanhToan = reader.GetBoolean(reader.GetOrdinal("DaThanhToan")),
                NgayThanhToan = reader.IsDBNull(reader.GetOrdinal("NgayThanhToan"))
                    ? null : reader.GetDateTime(reader.GetOrdinal("NgayThanhToan")),
                DaHuy = reader.GetBoolean(reader.GetOrdinal("DaHuy")),
                DaHuyVaoThoiDiem = reader.IsDBNull(reader.GetOrdinal("DaHuyVaoThoiDiem"))
                    ? null : reader.GetDateTime(reader.GetOrdinal("DaHuyVaoThoiDiem")),
                LyDoHuy = reader.IsDBNull(reader.GetOrdinal("LyDoHuy"))
                    ? null : reader.GetString(reader.GetOrdinal("LyDoHuy")),
                NgayTao = reader.GetDateTime(reader.GetOrdinal("NgayTao")),
                NgaySua = reader.IsDBNull(reader.GetOrdinal("NgaySua"))
                    ? null : reader.GetDateTime(reader.GetOrdinal("NgaySua")),
                DotDieuTri = new DotDieuTriModel
                {
                    MaDotDieuTri = reader.GetInt32(reader.GetOrdinal("MaDotDieuTri")),
                    MaPhieuNhap = reader.GetInt32(reader.GetOrdinal("MaPhieuNhap")),
                    NgayVao = reader.GetDateTime(reader.GetOrdinal("NgayVao")),
                    NgayRa = reader.IsDBNull(reader.GetOrdinal("NgayRa"))
                        ? null : reader.GetDateTime(reader.GetOrdinal("NgayRa")),
                    TrangThai = reader.GetString(reader.GetOrdinal("TrangThaiDot")),
                    BenhNhan = new BenhNhanModel
                    {
                        MaBenhNhan = reader.GetInt32(reader.GetOrdinal("MaBenhNhan")),
                        HoTen = reader.GetString(reader.GetOrdinal("HoTen")),
                        SoCCCD = reader.GetString(reader.GetOrdinal("SoCCCD"))
                    }
                }
            };
        }
    }
}
