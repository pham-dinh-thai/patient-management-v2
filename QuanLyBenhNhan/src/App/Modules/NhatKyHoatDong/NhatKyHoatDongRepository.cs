using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.App.Database;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.App.Modules.NhatKyHoatDong
{
    internal class NhatKyHoatDongRepository
    {
        readonly DatabaseConnection _databaseConnection; 

        public NhatKyHoatDongRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        public List<NhatKyHoatDongModel> GetAll(string? tuKhoa)
        {
            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            string search = "";

            if (!string.IsNullOrEmpty(tuKhoa))
            {
                search +=
                    """
                    WHERE CAST(MaNhatKy AS NVARCHAR) LIKE @TuKhoa
                    OR HanhDong LIKE @TuKhoa
                    OR TacNhan LIKE @TuKhoa
                    OR DoiTuongBiTacDong LIKE @TuKhoa
                    OR METADATA LIKE @TuKhoa
                    OR DiaChiIp LIKE @TuKhoa
                    """;
            }

            string orderBy =
                """
                ORDER BY ThoiDiemXayRa DESC
                """;

            using SqlCommand sqlCommand = new SqlCommand(
                $"""
                SELECT * FROM NhatKyHoatDong
                {search}
                {orderBy}
                """,
                conn
            );

            if (!string.IsNullOrEmpty(tuKhoa))
            {
                sqlCommand.Parameters.Add("@TuKhoa", System.Data.SqlDbType.NVarChar).Value = $"%{tuKhoa}%";
            }

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            List<NhatKyHoatDongModel> list = new List<NhatKyHoatDongModel>();
            while (reader.Read())
            {
                NhatKyHoatDongModel nhatKyHoatDongModel = new NhatKyHoatDongModel
                {
                    MaNhatKy = reader.GetInt32(reader.GetOrdinal("MaNhatKy")),
                    ThoiDiemXayRa = reader.GetDateTime(reader.GetOrdinal("ThoiDiemXayRa")),
                    HanhDong = reader.GetString(reader.GetOrdinal("HanhDong")),
                    TacNhan = reader.GetString(reader.GetOrdinal("TacNhan")),
                    DoiTuongBiTacDong = reader.GetString(reader.GetOrdinal("DoiTuongBiTacDong")),
                    Metadata = reader.IsDBNull(reader.GetOrdinal("Metadata"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("Metadata")),
                    DiaChiIp = reader.GetString(reader.GetOrdinal("DiaChiIp"))
                };

                list.Add(nhatKyHoatDongModel);
            }

            return list;
        }

        public void Create(CreateNhatKyHoatDongDto dto)
        {
            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO NhatKyHoatDong(ThoiDiemXayRa, HanhDong, TacNhan, DoiTuongBiTacDong, Metadata, DiaChiIp)
                VALUES (@ThoiDiemXayRa, @HanhDong, @TacNhan, @DoiTuongBiTacDong, @Metadata, @DiaChiIp)
                """, 
                conn
            );

            sqlCommand.Parameters.Add("@ThoiDiemXayRa", System.Data.SqlDbType.DateTime2).Value = dto.ThoiDiemXayRa;
            sqlCommand.Parameters.Add("@HanhDong", System.Data.SqlDbType.NVarChar).Value = dto.HanhDong;
            sqlCommand.Parameters.Add("@TacNhan", System.Data.SqlDbType.NVarChar).Value = dto.TacNhan;
            sqlCommand.Parameters.Add("@DoiTuongBiTacDong", System.Data.SqlDbType.NVarChar).Value = dto.DoiTuongBiTacDong;
            sqlCommand.Parameters.Add("@Metadata", System.Data.SqlDbType.NVarChar).Value = string.IsNullOrWhiteSpace(dto.Metadata) ? DBNull.Value : dto.Metadata;
            sqlCommand.Parameters.Add("@DiaChiIp", System.Data.SqlDbType.NVarChar).Value = dto.DiaChiIp;

            sqlCommand.ExecuteNonQuery();
        }
    }
}
