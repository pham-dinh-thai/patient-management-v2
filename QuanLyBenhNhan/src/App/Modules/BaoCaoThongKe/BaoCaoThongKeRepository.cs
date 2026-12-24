using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.src.App.Common;
using System;
using System.Collections.Generic;
using System.Data;

namespace QuanLyBenhNhan.src.App.Modules.BaoCaoThongKe
{
    internal class BaoCaoThongKeRepository
    {
        public List<BaoCaoNhapVienItem> GetBaoCaoNhapVien(UnitOfWork uow, BaoCaoKhoaFilterDto filter)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT KF.MaKhoa,
                       COALESCE(KF.TenKhoa, N'Chưa phân khoa') AS TenKhoa,
                       COUNT(DISTINCT D.MaDotDieuTri) AS SoLuotNhapVien,
                       COUNT(DISTINCT D.MaBenhNhan) AS SoBenhNhan
                FROM PhieuNhapVien PN
                INNER JOIN DotDieuTri D ON D.MaPhieuNhap = PN.MaPhieuNhapVien AND D.DaXoa = 0
                INNER JOIN BenhNhan BN ON BN.MaBenhNhan = PN.MaBenhNhan AND BN.DaXoa = 0
                OUTER APPLY (
                    SELECT TOP (1) PG.MaGiuong
                    FROM PhanGiuong PG
                    WHERE PG.MaDotDieuTri = D.MaDotDieuTri AND PG.DaXoa = 0
                    ORDER BY PG.NgayBatDau ASC, PG.MaPhanGiuong ASC
                ) PGF
                LEFT JOIN Giuong GF ON GF.MaGiuong = PGF.MaGiuong
                LEFT JOIN Phong PF ON PF.MaPhong = GF.MaPhong
                LEFT JOIN Khoa KF ON KF.MaKhoa = PF.MaKhoa
                WHERE PN.DaHuy = 0
                  AND PN.NgayNhapVien >= @From
                  AND PN.NgayNhapVien < DATEADD(DAY, 1, @To)
                  AND (@MaKhoa IS NULL OR KF.MaKhoa = @MaKhoa)
                GROUP BY KF.MaKhoa, COALESCE(KF.TenKhoa, N'Chưa phân khoa')
                ORDER BY TenKhoa
                """,
                uow.Connection,
                uow.Transaction
            );

            AddFilterParameters(sqlCommand, filter);

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            List<BaoCaoNhapVienItem> list = new List<BaoCaoNhapVienItem>();
            while (reader.Read())
            {
                list.Add(new BaoCaoNhapVienItem
                {
                    MaKhoa = reader.IsDBNull(reader.GetOrdinal("MaKhoa"))
                        ? null : reader.GetInt32(reader.GetOrdinal("MaKhoa")),
                    TenKhoa = reader.GetString(reader.GetOrdinal("TenKhoa")),
                    SoLuotNhapVien = reader.GetInt32(reader.GetOrdinal("SoLuotNhapVien")),
                    SoBenhNhan = reader.GetInt32(reader.GetOrdinal("SoBenhNhan"))
                });
            }
            return list;
        }

        public List<BaoCaoXuatVienItem> GetBaoCaoXuatVien(UnitOfWork uow, BaoCaoKhoaFilterDto filter)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT KL.MaKhoa,
                       COALESCE(KL.TenKhoa, N'Chưa phân khoa') AS TenKhoa,
                       YEAR(PX.NgayXuatVien) AS Nam,
                       MONTH(PX.NgayXuatVien) AS Thang,
                       COUNT(*) AS SoLuotXuatVien
                FROM PhieuXuatVien PX
                INNER JOIN DotDieuTri D ON D.MaDotDieuTri = PX.MaDotDieuTri AND D.DaXoa = 0
                INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan AND BN.DaXoa = 0
                OUTER APPLY (
                    SELECT TOP (1) PG.MaGiuong
                    FROM PhanGiuong PG
                    WHERE PG.MaDotDieuTri = D.MaDotDieuTri AND PG.DaXoa = 0
                    ORDER BY PG.NgayBatDau DESC, PG.MaPhanGiuong DESC
                ) PGL
                LEFT JOIN Giuong GL ON GL.MaGiuong = PGL.MaGiuong
                LEFT JOIN Phong PL ON PL.MaPhong = GL.MaPhong
                LEFT JOIN Khoa KL ON KL.MaKhoa = PL.MaKhoa
                WHERE PX.DaHuy = 0
                  AND PX.NgayXuatVien >= @From
                  AND PX.NgayXuatVien < DATEADD(DAY, 1, @To)
                  AND (@MaKhoa IS NULL OR KL.MaKhoa = @MaKhoa)
                GROUP BY KL.MaKhoa, COALESCE(KL.TenKhoa, N'Chưa phân khoa'),
                         YEAR(PX.NgayXuatVien), MONTH(PX.NgayXuatVien)
                ORDER BY Nam, Thang, TenKhoa
                """,
                uow.Connection,
                uow.Transaction
            );

            AddFilterParameters(sqlCommand, filter);

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            List<BaoCaoXuatVienItem> list = new List<BaoCaoXuatVienItem>();
            while (reader.Read())
            {
                list.Add(new BaoCaoXuatVienItem
                {
                    MaKhoa = reader.IsDBNull(reader.GetOrdinal("MaKhoa"))
                        ? null : reader.GetInt32(reader.GetOrdinal("MaKhoa")),
                    TenKhoa = reader.GetString(reader.GetOrdinal("TenKhoa")),
                    Nam = reader.GetInt32(reader.GetOrdinal("Nam")),
                    Thang = reader.GetInt32(reader.GetOrdinal("Thang")),
                    SoLuotXuatVien = reader.GetInt32(reader.GetOrdinal("SoLuotXuatVien"))
                });
            }
            return list;
        }

        public List<BaoCaoThuVienPhiItem> GetBaoCaoThuVienPhi(UnitOfWork uow, BaoCaoThoiGianFilterDto filter)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT YEAR(HD.NgayTao) AS Nam,
                       MONTH(HD.NgayTao) AS Thang,
                       COUNT(*) AS SoHoaDon,
                       ISNULL(SUM(HD.TongChiPhi), 0) AS TongChiPhi,
                       ISNULL(SUM(HD.TienBHYTTra), 0) AS TienBHYTTra,
                       ISNULL(SUM(HD.BenhNhanTra), 0) AS BenhNhanTra,
                       ISNULL(SUM(HD.DaTamUng), 0) AS DaTamUng,
                       ISNULL(SUM(HD.SoTienDaThanhToan), 0) AS SoTienDaThanhToan,
                       ISNULL(SUM(HD.ConNo), 0) AS ConNo
                FROM HoaDonVienPhi HD
                WHERE HD.DaHuy = 0
                  AND HD.NgayTao >= @From
                  AND HD.NgayTao < DATEADD(DAY, 1, @To)
                GROUP BY YEAR(HD.NgayTao), MONTH(HD.NgayTao)
                ORDER BY Nam, Thang
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@From", SqlDbType.Date).Value = filter.From;
            sqlCommand.Parameters.Add("@To", SqlDbType.Date).Value = filter.To;

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            List<BaoCaoThuVienPhiItem> list = new List<BaoCaoThuVienPhiItem>();
            while (reader.Read())
            {
                list.Add(new BaoCaoThuVienPhiItem
                {
                    Nam = reader.GetInt32(reader.GetOrdinal("Nam")),
                    Thang = reader.GetInt32(reader.GetOrdinal("Thang")),
                    SoHoaDon = reader.GetInt32(reader.GetOrdinal("SoHoaDon")),
                    TongChiPhi = reader.GetDecimal(reader.GetOrdinal("TongChiPhi")),
                    TienBHYTTra = reader.GetDecimal(reader.GetOrdinal("TienBHYTTra")),
                    BenhNhanTra = reader.GetDecimal(reader.GetOrdinal("BenhNhanTra")),
                    DaTamUng = reader.GetDecimal(reader.GetOrdinal("DaTamUng")),
                    SoTienDaThanhToan = reader.GetDecimal(reader.GetOrdinal("SoTienDaThanhToan")),
                    ConNo = reader.GetDecimal(reader.GetOrdinal("ConNo"))
                });
            }
            return list;
        }

        public List<BaoCaoCongSuatGiuongItem> GetBaoCaoCongSuatGiuong(UnitOfWork uow, BaoCaoKhoaFilterDto filter)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                ;WITH KhoaGiuong AS (
                    SELECT K.MaKhoa, K.TenKhoa, COUNT(DISTINCT G.MaGiuong) AS SoGiuongHoatDong
                    FROM Khoa K
                    INNER JOIN Phong P ON P.MaKhoa = K.MaKhoa AND P.DaXoa = 0
                    INNER JOIN Giuong G ON G.MaPhong = P.MaPhong AND G.DaXoa = 0
                                       AND G.TrangThai <> N'Bảo trì'
                    WHERE K.DaXoa = 0
                      AND (@MaKhoa IS NULL OR K.MaKhoa = @MaKhoa)
                    GROUP BY K.MaKhoa, K.TenKhoa
                ),
                Doan AS (
                    SELECT P.MaKhoa,
                           CAST(PG.NgayBatDau AS DATE) AS NgayBatDau,
                           CASE
                               WHEN PG.NgayKetThuc IS NULL AND D.NgayRa IS NULL
                                   THEN DATEADD(DAY, 1, CAST(SYSDATETIME() AS DATE))
                               WHEN CAST(COALESCE(PG.NgayKetThuc, D.NgayRa) AS DATE) <= CAST(PG.NgayBatDau AS DATE)
                                   THEN DATEADD(DAY, 1, CAST(PG.NgayBatDau AS DATE))
                               ELSE CAST(COALESCE(PG.NgayKetThuc, D.NgayRa) AS DATE)
                           END AS NgayKetThuc
                    FROM PhanGiuong PG
                    INNER JOIN DotDieuTri D ON D.MaDotDieuTri = PG.MaDotDieuTri AND D.DaXoa = 0
                    INNER JOIN Giuong G ON G.MaGiuong = PG.MaGiuong AND G.DaXoa = 0
                    INNER JOIN Phong P ON P.MaPhong = G.MaPhong AND P.DaXoa = 0
                    WHERE PG.DaXoa = 0
                      AND (@MaKhoa IS NULL OR P.MaKhoa = @MaKhoa)
                ),
                NgaySuDung AS (
                    SELECT MaKhoa,
                           SUM(DATEDIFF(DAY,
                               CASE WHEN @From > NgayBatDau THEN @From ELSE NgayBatDau END,
                               CASE WHEN DATEADD(DAY, 1, @To) < NgayKetThuc THEN DATEADD(DAY, 1, @To) ELSE NgayKetThuc END
                           )) AS NgayGiuongSuDung
                    FROM Doan
                    WHERE @From < NgayKetThuc AND DATEADD(DAY, 1, @To) > NgayBatDau
                    GROUP BY MaKhoa
                )
                SELECT KG.MaKhoa, KG.TenKhoa, KG.SoGiuongHoatDong,
                       ISNULL(NS.NgayGiuongSuDung, 0) AS NgayGiuongSuDung,
                       DATEDIFF(DAY, @From, DATEADD(DAY, 1, @To)) AS SoNgay
                FROM KhoaGiuong KG
                LEFT JOIN NgaySuDung NS ON NS.MaKhoa = KG.MaKhoa
                ORDER BY KG.TenKhoa
                """,
                uow.Connection,
                uow.Transaction
            );

            AddFilterParameters(sqlCommand, filter);

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            List<BaoCaoCongSuatGiuongItem> list = new List<BaoCaoCongSuatGiuongItem>();
            while (reader.Read())
            {
                int soGiuong = reader.GetInt32(reader.GetOrdinal("SoGiuongHoatDong"));
                int soNgay = reader.GetInt32(reader.GetOrdinal("SoNgay"));
                int ngaySuDung = Convert.ToInt32(reader.GetValue(reader.GetOrdinal("NgayGiuongSuDung")));
                int tongNgayGiuong = soGiuong * soNgay;
                decimal tyLe = tongNgayGiuong > 0
                    ? Math.Round((decimal)ngaySuDung * 100m / tongNgayGiuong, 2, MidpointRounding.AwayFromZero)
                    : 0m;

                list.Add(new BaoCaoCongSuatGiuongItem
                {
                    MaKhoa = reader.GetInt32(reader.GetOrdinal("MaKhoa")),
                    TenKhoa = reader.GetString(reader.GetOrdinal("TenKhoa")),
                    SoGiuongHoatDong = soGiuong,
                    SoNgay = soNgay,
                    TongNgayGiuong = tongNgayGiuong,
                    NgayGiuongSuDung = ngaySuDung,
                    TyLeSuDung = tyLe
                });
            }
            return list;
        }

        private static void AddFilterParameters(SqlCommand sqlCommand, BaoCaoKhoaFilterDto filter)
        {
            sqlCommand.Parameters.Add("@From", SqlDbType.Date).Value = filter.From;
            sqlCommand.Parameters.Add("@To", SqlDbType.Date).Value = filter.To;
            sqlCommand.Parameters.Add("@MaKhoa", SqlDbType.Int).Value =
                filter.MaKhoa.HasValue ? filter.MaKhoa.Value : DBNull.Value;
        }
    }
}
