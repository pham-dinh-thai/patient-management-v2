using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.App.Database;
using QuanLyBenhNhan.App.Modules.Phong.Dtos;
using System;
using System.Collections.Generic;

namespace QuanLyBenhNhan.App.Modules.Phong
{
    internal class PhongRepository
    {
        private readonly DatabaseConnection _databaseConnection;

        public PhongRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        public List<PhongModel> GetAll(string? tuKhoa = null)
        {
            bool coTuKhoa = !string.IsNullOrWhiteSpace(tuKhoa);

            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                $"""
                SELECT P.MaPhong, P.MaKhoa, K.TenKhoa, P.TenPhong, P.LoaiPhong, P.SucChua,
                       P.DaXoa, P.DaXoaVaoThoiDiem, P.NgayTao, P.NgaySua
                FROM Phong P
                INNER JOIN Khoa K ON K.MaKhoa = P.MaKhoa
                WHERE P.DaXoa = 0 AND K.DaXoa = 0
                {(coTuKhoa ? "AND (CAST(P.MaPhong AS NVARCHAR(20)) LIKE @TuKhoa OR P.TenPhong LIKE @TuKhoa OR K.TenKhoa LIKE @TuKhoa)" : "")}
                ORDER BY P.MaPhong DESC
                """,
                conn
            );

            if (coTuKhoa)
            {
                sqlCommand.Parameters.Add("@TuKhoa", System.Data.SqlDbType.NVarChar).Value = $"%{tuKhoa!.Trim()}%";
            }

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            List<PhongModel> list = new List<PhongModel>();
            while (reader.Read())
            {
                list.Add(Map(reader));
            }

            return list;
        }

        public PhongModel? GetByMaPhong(int maPhong)
        {
            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT P.MaPhong, P.MaKhoa, K.TenKhoa, P.TenPhong, P.LoaiPhong, P.SucChua,
                       P.DaXoa, P.DaXoaVaoThoiDiem, P.NgayTao, P.NgaySua
                FROM Phong P
                INNER JOIN Khoa K ON K.MaKhoa = P.MaKhoa
                WHERE P.MaPhong = @MaPhong AND P.DaXoa = 0 AND K.DaXoa = 0
                """,
                conn
            );

            sqlCommand.Parameters.Add("@MaPhong", System.Data.SqlDbType.Int).Value = maPhong;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            return Map(reader);
        }

        public (int MaPhong, DateTime NgayTao) Create(CreatePhongDto dto)
        {
            KiemTraKhoa(dto.MaKhoa);

            DateTime now = DateTime.UtcNow;

            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO Phong(MaKhoa, TenPhong, LoaiPhong, SucChua, NgayTao)
                OUTPUT INSERTED.MaPhong
                VALUES (@MaKhoa, @TenPhong, @LoaiPhong, @SucChua, @NgayTao)
                """,
                conn
            );

            sqlCommand.Parameters.Add("@MaKhoa", System.Data.SqlDbType.Int).Value = dto.MaKhoa;
            sqlCommand.Parameters.Add("@TenPhong", System.Data.SqlDbType.NVarChar).Value = dto.TenPhong;
            sqlCommand.Parameters.Add("@LoaiPhong", System.Data.SqlDbType.NVarChar).Value = string.IsNullOrWhiteSpace(dto.LoaiPhong)
                ? DBNull.Value
                : dto.LoaiPhong;
            sqlCommand.Parameters.Add("@SucChua", System.Data.SqlDbType.Int).Value = dto.SucChua;
            sqlCommand.Parameters.Add("@NgayTao", System.Data.SqlDbType.DateTime2).Value = now;

            int maPhong = (int)sqlCommand.ExecuteScalar()!;

            return (maPhong, now);
        }

        public DateTime Update(UpdatePhongDto dto)
        {
            KiemTraKhoa(dto.MaKhoa);

            PhongModel? phongModel = GetByMaPhong(dto.MaPhong);

            if (phongModel is null)
            {
                throw new ArgumentException($"Phòng {dto.MaPhong} không tồn tại");
            }

            DateTime now = DateTime.UtcNow;

            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE Phong
                SET MaKhoa = @MaKhoa,
                    TenPhong = @TenPhong,
                    LoaiPhong = @LoaiPhong,
                    SucChua = @SucChua,
                    NgaySua = @NgaySua
                WHERE MaPhong = @MaPhong AND DaXoa = 0
                """,
                conn
            );

            sqlCommand.Parameters.Add("@MaPhong", System.Data.SqlDbType.Int).Value = phongModel.MaPhong;
            sqlCommand.Parameters.Add("@MaKhoa", System.Data.SqlDbType.Int).Value = dto.MaKhoa;
            sqlCommand.Parameters.Add("@TenPhong", System.Data.SqlDbType.NVarChar).Value = dto.TenPhong;
            sqlCommand.Parameters.Add("@LoaiPhong", System.Data.SqlDbType.NVarChar).Value = string.IsNullOrWhiteSpace(dto.LoaiPhong)
                ? DBNull.Value
                : dto.LoaiPhong;
            sqlCommand.Parameters.Add("@SucChua", System.Data.SqlDbType.Int).Value = dto.SucChua;
            sqlCommand.Parameters.Add("@NgaySua", System.Data.SqlDbType.DateTime2).Value = now;

            sqlCommand.ExecuteNonQuery();

            return now;
        }

        public DateTime Delete(int maPhong)
        {
            PhongModel? phongModel = GetByMaPhong(maPhong);

            if (phongModel is null)
            {
                throw new ArgumentException($"Phòng {maPhong} không tồn tại");
            }

            DateTime now = DateTime.UtcNow;

            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE Phong
                SET DaXoa = 1,
                    DaXoaVaoThoiDiem = @DaXoaVaoThoiDiem,
                    NgaySua = @NgaySua
                WHERE MaPhong = @MaPhong AND DaXoa = 0
                """,
                conn
            );

            sqlCommand.Parameters.Add("@MaPhong", System.Data.SqlDbType.Int).Value = phongModel.MaPhong;
            sqlCommand.Parameters.Add("@DaXoaVaoThoiDiem", System.Data.SqlDbType.DateTime2).Value = now;
            sqlCommand.Parameters.Add("@NgaySua", System.Data.SqlDbType.DateTime2).Value = now;

            sqlCommand.ExecuteNonQuery();

            return now;
        }

        private void KiemTraKhoa(int maKhoa)
        {
            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT COUNT(1) FROM Khoa
                WHERE MaKhoa = @MaKhoa AND DaXoa = 0
                """,
                conn
            );

            sqlCommand.Parameters.Add("@MaKhoa", System.Data.SqlDbType.Int).Value = maKhoa;

            if ((int)sqlCommand.ExecuteScalar()! == 0)
            {
                throw new ArgumentException($"Khoa {maKhoa} không tồn tại hoặc đã bị xóa");
            }
        }

        private static PhongModel Map(SqlDataReader reader)
        {
            return new PhongModel
            {
                MaPhong = reader.GetInt32(reader.GetOrdinal("MaPhong")),
                MaKhoa = reader.GetInt32(reader.GetOrdinal("MaKhoa")),
                TenKhoa = reader.GetString(reader.GetOrdinal("TenKhoa")),
                TenPhong = reader.GetString(reader.GetOrdinal("TenPhong")),
                LoaiPhong = reader.IsDBNull(reader.GetOrdinal("LoaiPhong")) ? null : reader.GetString(reader.GetOrdinal("LoaiPhong")),
                SucChua = reader.GetInt32(reader.GetOrdinal("SucChua")),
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
