using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.src.App.Common;
using QuanLyBenhNhan.src.App.Modules.BenhNhan;
using QuanLyBenhNhan.src.App.Modules.Giuong;
using QuanLyBenhNhan.src.App.Modules.Khoa;
using QuanLyBenhNhan.src.App.Modules.PhanGiuong.Dtos;
using QuanLyBenhNhan.src.App.Modules.Phong;
using System;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.PhanGiuong
{
    internal class PhanGiuongRepository
    {
        public List<PhanGiuongModel> GetAll(UnitOfWork uow, string? tuKhoa = null)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT PG.MaPhanGiuong, PG.MaDotDieuTri, PG.NgayBatDau, PG.NgayKetThuc, PG.GhiChu,
                       BN.MaBenhNhan, BN.HoTen, BN.SoCCCD,
                       G.MaGiuong, G.TenGiuong, G.LoaiGiuong, G.GiaGiuong, G.TrangThai AS TrangThaiGiuong,
                       P.MaPhong, P.TenPhong, P.LoaiPhong, P.SucChua,
                       K.MaKhoa, K.TenKhoa
                FROM PhanGiuong PG
                INNER JOIN DotDieuTri D ON D.MaDotDieuTri = PG.MaDotDieuTri
                INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
                LEFT JOIN Giuong G ON G.MaGiuong = PG.MaGiuong
                LEFT JOIN Phong P ON P.MaPhong = G.MaPhong
                LEFT JOIN Khoa K ON K.MaKhoa = P.MaKhoa
                WHERE PG.DaXoa = 0
                  AND (@TuKhoa IS NULL OR @TuKhoa = N'' OR
                       CAST(PG.MaPhanGiuong AS NVARCHAR(20)) LIKE N'%' + @TuKhoa + N'%' OR
                       CAST(PG.MaDotDieuTri AS NVARCHAR(20)) LIKE N'%' + @TuKhoa + N'%' OR
                       BN.HoTen LIKE N'%' + @TuKhoa + N'%' OR
                       BN.SoCCCD LIKE N'%' + @TuKhoa + N'%' OR
                       G.TenGiuong LIKE N'%' + @TuKhoa + N'%' OR
                       P.TenPhong LIKE N'%' + @TuKhoa + N'%' OR
                       K.TenKhoa LIKE N'%' + @TuKhoa + N'%')
                ORDER BY PG.MaPhanGiuong DESC
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@TuKhoa", System.Data.SqlDbType.NVarChar).Value =
                string.IsNullOrWhiteSpace(tuKhoa) ? DBNull.Value : tuKhoa.Trim();

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            List<PhanGiuongModel> list = new List<PhanGiuongModel>();
            while (reader.Read())
            {
                list.Add(new PhanGiuongModel
                {
                    MaPhanGiuong = reader.GetInt32(reader.GetOrdinal("MaPhanGiuong")),
                    MaDotDieuTri = reader.GetInt32(reader.GetOrdinal("MaDotDieuTri")),
                    NgayBatDau = reader.GetDateTime(reader.GetOrdinal("NgayBatDau")),
                    NgayKetThuc = reader.IsDBNull(reader.GetOrdinal("NgayKetThuc"))
                        ? null : reader.GetDateTime(reader.GetOrdinal("NgayKetThuc")),
                    GhiChu = reader.IsDBNull(reader.GetOrdinal("GhiChu"))
                        ? null : reader.GetString(reader.GetOrdinal("GhiChu")),
                    BenhNhan = new BenhNhanModel
                    {
                        MaBenhNhan = reader.GetInt32(reader.GetOrdinal("MaBenhNhan")),
                        HoTen = reader.GetString(reader.GetOrdinal("HoTen")),
                        SoCCCD = reader.GetString(reader.GetOrdinal("SoCCCD"))
                    },
                    Giuong = reader.IsDBNull(reader.GetOrdinal("MaGiuong")) ? null : new GiuongModel
                    {
                        MaGiuong = reader.GetInt32(reader.GetOrdinal("MaGiuong")),
                        TenGiuong = reader.IsDBNull(reader.GetOrdinal("TenGiuong"))
                            ? null : reader.GetString(reader.GetOrdinal("TenGiuong")),
                        LoaiGiuong = reader.IsDBNull(reader.GetOrdinal("LoaiGiuong"))
                            ? null : reader.GetString(reader.GetOrdinal("LoaiGiuong")),
                        GiaGiuong = reader.IsDBNull(reader.GetOrdinal("GiaGiuong"))
                            ? null : reader.GetDecimal(reader.GetOrdinal("GiaGiuong")),
                        TrangThai = reader.IsDBNull(reader.GetOrdinal("TrangThaiGiuong"))
                            ? null : reader.GetString(reader.GetOrdinal("TrangThaiGiuong")),
                        Phong = reader.IsDBNull(reader.GetOrdinal("MaPhong")) ? null : new PhongModel
                        {
                            MaPhong = reader.GetInt32(reader.GetOrdinal("MaPhong")),
                            TenPhong = reader.IsDBNull(reader.GetOrdinal("TenPhong"))
                                ? null : reader.GetString(reader.GetOrdinal("TenPhong")),
                            LoaiPhong = reader.IsDBNull(reader.GetOrdinal("LoaiPhong"))
                                ? null : reader.GetString(reader.GetOrdinal("LoaiPhong")),
                            SucChua = reader.IsDBNull(reader.GetOrdinal("SucChua"))
                                ? null : reader.GetInt32(reader.GetOrdinal("SucChua")),
                            Khoa = reader.IsDBNull(reader.GetOrdinal("MaKhoa")) ? null : new KhoaModel
                            {
                                MaKhoa = reader.GetInt32(reader.GetOrdinal("MaKhoa")),
                                TenKhoa = reader.IsDBNull(reader.GetOrdinal("TenKhoa"))
                                    ? null : reader.GetString(reader.GetOrdinal("TenKhoa"))
                            }
                        }
                    }
                });
            }

            return list;
        }

        public (int maPhanGiuongMoi, int? maGiuongCu, DateTime thoiDiem) ChonHoacChuyenGiuong(
            UnitOfWork uow, PhanGiuongDto dto)
        {
            using (SqlCommand sqlCheckDot = new SqlCommand(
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
                sqlCheckDot.Parameters.Add("@MaDotDieuTri", System.Data.SqlDbType.Int).Value = dto.MaDotDieuTri;
                using SqlDataReader reader = sqlCheckDot.ExecuteReader();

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

            string? trangThaiGiuong = LayGiaTri(uow,
                """
                SELECT G.TrangThai
                FROM Giuong G
                INNER JOIN Phong P ON P.MaPhong = G.MaPhong
                INNER JOIN Khoa K ON K.MaKhoa = P.MaKhoa
                WHERE G.MaGiuong = @Ma AND G.DaXoa = 0 AND P.DaXoa = 0 AND K.DaXoa = 0
                """, dto.MaGiuong) as string;

            if (trangThaiGiuong is null)
            {
                throw new ArgumentException($"Giường mã {dto.MaGiuong} không tồn tại hoặc thuộc phòng/khoa đã bị xoá");
            }

            if (trangThaiGiuong == "Bảo trì")
            {
                throw new ArgumentException($"Giường mã {dto.MaGiuong} đang bảo trì, không thể phân giường");
            }

            object? maGiuongCuObj = LayGiaTri(uow,
                """
                SELECT TOP (1) MaGiuong
                FROM PhanGiuong
                WHERE MaDotDieuTri = @Ma AND DaXoa = 0 AND NgayKetThuc IS NULL
                ORDER BY MaPhanGiuong DESC
                """, dto.MaDotDieuTri);

            int? maGiuongCu = maGiuongCuObj is null ? null : Convert.ToInt32(maGiuongCuObj);

            if (maGiuongCu == dto.MaGiuong)
            {
                throw new ArgumentException("Bệnh nhân hiện đang nằm ở giường này");
            }

            object? maDotDangDung = LayGiaTri(uow,
                """
                SELECT TOP (1) PG.MaDotDieuTri
                FROM PhanGiuong PG
                INNER JOIN DotDieuTri D ON D.MaDotDieuTri = PG.MaDotDieuTri
                WHERE PG.MaGiuong = @Ma AND PG.DaXoa = 0 AND PG.NgayKetThuc IS NULL AND D.DaXoa = 0
                """, dto.MaGiuong);

            if (maDotDangDung is not null)
            {
                throw new ArgumentException($"Giường mã {dto.MaGiuong} đang được sử dụng bởi đợt điều trị #{maDotDangDung}");
            }

            DateTime thoiDiem;
            using (SqlCommand sqlTime = new SqlCommand("SELECT SYSDATETIME()", uow.Connection, uow.Transaction))
            {
                thoiDiem = Convert.ToDateTime(sqlTime.ExecuteScalar());
            }

            if (maGiuongCu.HasValue)
            {
                KetThucDangMo(uow, dto.MaDotDieuTri, thoiDiem);
            }

            int maPhanGiuongMoi;
            using (SqlCommand sqlInsert = new SqlCommand(
                """
                INSERT INTO PhanGiuong(MaDotDieuTri, MaGiuong, NgayBatDau, GhiChu)
                OUTPUT INSERTED.MaPhanGiuong
                VALUES(@MaDotDieuTri, @MaGiuong, @NgayBatDau, @GhiChu)
                """,
                uow.Connection,
                uow.Transaction))
            {
                sqlInsert.Parameters.Add("@MaDotDieuTri", System.Data.SqlDbType.Int).Value = dto.MaDotDieuTri;
                sqlInsert.Parameters.Add("@MaGiuong", System.Data.SqlDbType.Int).Value = dto.MaGiuong;
                sqlInsert.Parameters.Add("@NgayBatDau", System.Data.SqlDbType.DateTime2).Value = thoiDiem;
                sqlInsert.Parameters.Add("@GhiChu", System.Data.SqlDbType.NVarChar).Value =
                    string.IsNullOrEmpty(dto.GhiChu) ? DBNull.Value : dto.GhiChu;

                maPhanGiuongMoi = Convert.ToInt32(sqlInsert.ExecuteScalar());
            }

            return (maPhanGiuongMoi, maGiuongCu, thoiDiem);
        }

        public void Create(UnitOfWork uow, int maDotDieuTri, int maGiuong, DateTime ngayBatDau)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO PhanGiuong(MaDotDieuTri, MaGiuong, NgayBatDau)
                VALUES(@MaDotDieuTri, @MaGiuong, @NgayBatDau)
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaDotDieuTri", System.Data.SqlDbType.Int).Value = maDotDieuTri;
            sqlCommand.Parameters.Add("@MaGiuong", System.Data.SqlDbType.Int).Value = maGiuong;
            sqlCommand.Parameters.Add("@NgayBatDau", System.Data.SqlDbType.DateTime2).Value = ngayBatDau;
            sqlCommand.ExecuteNonQuery();
        }

        public void KetThucDangMo(UnitOfWork uow, int maDotDieuTri, DateTime ngayKetThuc)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE PhanGiuong
                SET NgayKetThuc = @NgayKetThuc,
                    NgaySua = @NgayKetThuc
                WHERE MaDotDieuTri = @MaDotDieuTri AND DaXoa = 0 AND NgayKetThuc IS NULL
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaDotDieuTri", System.Data.SqlDbType.Int).Value = maDotDieuTri;
            sqlCommand.Parameters.Add("@NgayKetThuc", System.Data.SqlDbType.DateTime2).Value = ngayKetThuc;
            sqlCommand.ExecuteNonQuery();
        }

        private static object? LayGiaTri(UnitOfWork uow, string sql, int ma)
        {
            using SqlCommand sqlCommand = new SqlCommand(sql, uow.Connection, uow.Transaction);
            sqlCommand.Parameters.Add("@Ma", System.Data.SqlDbType.Int).Value = ma;
            return sqlCommand.ExecuteScalar();
        }
    }
}
