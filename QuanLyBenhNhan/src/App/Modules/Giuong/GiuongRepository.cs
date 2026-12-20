using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.App.Database;
using QuanLyBenhNhan.App.Modules.Giuong.Dtos;
using System;
using System.Collections.Generic;

namespace QuanLyBenhNhan.App.Modules.Giuong
{
    internal class GiuongRepository
    {
        private readonly DatabaseConnection _databaseConnection;

        public GiuongRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        public List<GiuongModel> GetAll(string? tuKhoa = null)
        {
            bool coTuKhoa = !string.IsNullOrWhiteSpace(tuKhoa);

            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                $"""
                SELECT G.MaGiuong, G.MaPhong, P.TenPhong, K.TenKhoa, G.TenGiuong, G.LoaiGiuong,
                       G.GiaGiuong, G.TrangThai, G.DaXoa, G.DaXoaVaoThoiDiem, G.NgayTao, G.NgaySua
                FROM Giuong G
                INNER JOIN Phong P ON P.MaPhong = G.MaPhong
                INNER JOIN Khoa K ON K.MaKhoa = P.MaKhoa
                WHERE G.DaXoa = 0 AND P.DaXoa = 0 AND K.DaXoa = 0
                {(coTuKhoa ? "AND (CAST(G.MaGiuong AS NVARCHAR(20)) LIKE @TuKhoa OR G.TenGiuong LIKE @TuKhoa OR P.TenPhong LIKE @TuKhoa)" : "")}
                ORDER BY G.MaGiuong DESC
                """,
                conn
            );

            if (coTuKhoa)
            {
                sqlCommand.Parameters.Add("@TuKhoa", System.Data.SqlDbType.NVarChar).Value = $"%{tuKhoa!.Trim()}%";
            }

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            List<GiuongModel> list = new List<GiuongModel>();
            while (reader.Read())
            {
                list.Add(Map(reader));
            }

            return list;
        }

        public GiuongModel? GetByMaGiuong(int maGiuong)
        {
            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT G.MaGiuong, G.MaPhong, P.TenPhong, K.TenKhoa, G.TenGiuong, G.LoaiGiuong,
                       G.GiaGiuong, G.TrangThai, G.DaXoa, G.DaXoaVaoThoiDiem, G.NgayTao, G.NgaySua
                FROM Giuong G
                INNER JOIN Phong P ON P.MaPhong = G.MaPhong
                INNER JOIN Khoa K ON K.MaKhoa = P.MaKhoa
                WHERE G.MaGiuong = @MaGiuong AND G.DaXoa = 0 AND P.DaXoa = 0 AND K.DaXoa = 0
                """,
                conn
            );

            sqlCommand.Parameters.Add("@MaGiuong", System.Data.SqlDbType.Int).Value = maGiuong;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            return Map(reader);
        }

        public (int MaGiuong, DateTime NgayTao) Create(CreateGiuongDto dto)
        {
            KiemTraSucChua(dto.MaPhong, 0);
            KiemTraTrungTen(dto.MaPhong, dto.TenGiuong, 0);

            DateTime now = DateTime.UtcNow;

            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO Giuong(MaPhong, TenGiuong, LoaiGiuong, GiaGiuong, TrangThai, NgayTao)
                OUTPUT INSERTED.MaGiuong
                VALUES (@MaPhong, @TenGiuong, @LoaiGiuong, @GiaGiuong, @TrangThai, @NgayTao)
                """,
                conn
            );

            sqlCommand.Parameters.Add("@MaPhong", System.Data.SqlDbType.Int).Value = dto.MaPhong;
            sqlCommand.Parameters.Add("@TenGiuong", System.Data.SqlDbType.NVarChar).Value = dto.TenGiuong;
            sqlCommand.Parameters.Add("@LoaiGiuong", System.Data.SqlDbType.NVarChar).Value = string.IsNullOrWhiteSpace(dto.LoaiGiuong)
                ? DBNull.Value
                : dto.LoaiGiuong;
            sqlCommand.Parameters.Add("@GiaGiuong", System.Data.SqlDbType.Decimal).Value = dto.GiaGiuong;
            sqlCommand.Parameters.Add("@TrangThai", System.Data.SqlDbType.NVarChar).Value = dto.TrangThai;
            sqlCommand.Parameters.Add("@NgayTao", System.Data.SqlDbType.DateTime2).Value = now;

            int maGiuong = (int)sqlCommand.ExecuteScalar()!;

            return (maGiuong, now);
        }

        public DateTime Update(UpdateGiuongDto dto)
        {
            GiuongModel? giuongModel = GetByMaGiuong(dto.MaGiuong);

            if (giuongModel is null)
            {
                throw new ArgumentException($"Giường {dto.MaGiuong} không tồn tại");
            }

            KiemTraSucChua(dto.MaPhong, dto.MaGiuong);
            KiemTraTrungTen(dto.MaPhong, dto.TenGiuong, dto.MaGiuong);

            DateTime now = DateTime.UtcNow;

            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE Giuong
                SET MaPhong = @MaPhong,
                    TenGiuong = @TenGiuong,
                    LoaiGiuong = @LoaiGiuong,
                    GiaGiuong = @GiaGiuong,
                    TrangThai = @TrangThai,
                    NgaySua = @NgaySua
                WHERE MaGiuong = @MaGiuong AND DaXoa = 0
                """,
                conn
            );

            sqlCommand.Parameters.Add("@MaGiuong", System.Data.SqlDbType.Int).Value = giuongModel.MaGiuong;
            sqlCommand.Parameters.Add("@MaPhong", System.Data.SqlDbType.Int).Value = dto.MaPhong;
            sqlCommand.Parameters.Add("@TenGiuong", System.Data.SqlDbType.NVarChar).Value = dto.TenGiuong;
            sqlCommand.Parameters.Add("@LoaiGiuong", System.Data.SqlDbType.NVarChar).Value = string.IsNullOrWhiteSpace(dto.LoaiGiuong)
                ? DBNull.Value
                : dto.LoaiGiuong;
            sqlCommand.Parameters.Add("@GiaGiuong", System.Data.SqlDbType.Decimal).Value = dto.GiaGiuong;
            sqlCommand.Parameters.Add("@TrangThai", System.Data.SqlDbType.NVarChar).Value = dto.TrangThai;
            sqlCommand.Parameters.Add("@NgaySua", System.Data.SqlDbType.DateTime2).Value = now;

            sqlCommand.ExecuteNonQuery();

            return now;
        }

        public DateTime Delete(int maGiuong)
        {
            GiuongModel? giuongModel = GetByMaGiuong(maGiuong);

            if (giuongModel is null)
            {
                throw new ArgumentException($"Giường {maGiuong} không tồn tại");
            }

            DateTime now = DateTime.UtcNow;

            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE Giuong
                SET DaXoa = 1,
                    DaXoaVaoThoiDiem = @DaXoaVaoThoiDiem,
                    NgaySua = @NgaySua
                WHERE MaGiuong = @MaGiuong AND DaXoa = 0
                """,
                conn
            );

            sqlCommand.Parameters.Add("@MaGiuong", System.Data.SqlDbType.Int).Value = giuongModel.MaGiuong;
            sqlCommand.Parameters.Add("@DaXoaVaoThoiDiem", System.Data.SqlDbType.DateTime2).Value = now;
            sqlCommand.Parameters.Add("@NgaySua", System.Data.SqlDbType.DateTime2).Value = now;

            sqlCommand.ExecuteNonQuery();

            return now;
        }

        private void KiemTraSucChua(int maPhong, int maGiuongLoaiTru)
        {
            int sucChua;

            using (SqlConnection conn = _databaseConnection.GetConnection())
            {
                conn.Open();

                using SqlCommand sqlCommand = new SqlCommand(
                    """
                    SELECT SucChua FROM Phong
                    WHERE MaPhong = @MaPhong AND DaXoa = 0
                    """,
                    conn
                );

                sqlCommand.Parameters.Add("@MaPhong", System.Data.SqlDbType.Int).Value = maPhong;

                object? ketQua = sqlCommand.ExecuteScalar();

                if (ketQua is null)
                {
                    throw new ArgumentException($"Phòng {maPhong} không tồn tại hoặc đã bị xóa");
                }

                sucChua = Convert.ToInt32(ketQua);
            }

            using (SqlConnection conn = _databaseConnection.GetConnection())
            {
                conn.Open();

                using SqlCommand sqlCommand = new SqlCommand(
                    """
                    SELECT COUNT(1) FROM Giuong
                    WHERE MaPhong = @MaPhong AND DaXoa = 0 AND MaGiuong <> @MaGiuongLoaiTru
                    """,
                    conn
                );

                sqlCommand.Parameters.Add("@MaPhong", System.Data.SqlDbType.Int).Value = maPhong;
                sqlCommand.Parameters.Add("@MaGiuongLoaiTru", System.Data.SqlDbType.Int).Value = maGiuongLoaiTru;

                if ((int)sqlCommand.ExecuteScalar()! >= sucChua)
                {
                    throw new ArgumentException($"Phòng đã đầy, sức chứa tối đa {sucChua} giường");
                }
            }
        }

        private void KiemTraTrungTen(int maPhong, string tenGiuong, int maGiuongLoaiTru)
        {
            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT COUNT(1) FROM Giuong
                WHERE MaPhong = @MaPhong
                  AND TenGiuong = @TenGiuong
                  AND DaXoa = 0
                  AND MaGiuong <> @MaGiuongLoaiTru
                """,
                conn
            );

            sqlCommand.Parameters.Add("@MaPhong", System.Data.SqlDbType.Int).Value = maPhong;
            sqlCommand.Parameters.Add("@TenGiuong", System.Data.SqlDbType.NVarChar).Value = tenGiuong;
            sqlCommand.Parameters.Add("@MaGiuongLoaiTru", System.Data.SqlDbType.Int).Value = maGiuongLoaiTru;

            if ((int)sqlCommand.ExecuteScalar()! > 0)
            {
                throw new ArgumentException($"Giường \"{tenGiuong}\" đã tồn tại trong phòng này");
            }
        }

        private static GiuongModel Map(SqlDataReader reader)
        {
            return new GiuongModel
            {
                MaGiuong = reader.GetInt32(reader.GetOrdinal("MaGiuong")),
                MaPhong = reader.GetInt32(reader.GetOrdinal("MaPhong")),
                TenPhong = reader.GetString(reader.GetOrdinal("TenPhong")),
                TenKhoa = reader.GetString(reader.GetOrdinal("TenKhoa")),
                TenGiuong = reader.GetString(reader.GetOrdinal("TenGiuong")),
                LoaiGiuong = reader.IsDBNull(reader.GetOrdinal("LoaiGiuong")) ? null : reader.GetString(reader.GetOrdinal("LoaiGiuong")),
                GiaGiuong = reader.GetDecimal(reader.GetOrdinal("GiaGiuong")),
                TrangThai = reader.GetString(reader.GetOrdinal("TrangThai")),
                DaXoa = reader.GetBoolean(reader.GetOrdinal("DaXoa")),
                DaXoaVaoThoiDiem = reader.IsDBNull(reader.GetOrdinal("DaXoaVaoThoiDiem"))
                    ? null
                    : reader.GetDateTime(reader.GetOrdinal("DaXoaVaoThoiDiem")),
                NgayTao = reader.GetDateTime(reader.GetOrdinal("NgayTao")),
                NgaySua = reader.IsDBNull(reader.GetOrdinal("NgaySua")) ? null : reader.GetDateTime(reader.GetOrdinal("NgaySua"))
            };
        }
    }
}
