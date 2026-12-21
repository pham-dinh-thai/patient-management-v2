using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong.Dtos;
using QuanLyBenhNhan.src.App.Common;
using System;
using System.Collections.Generic;
using System.Data;

namespace QuanLyBenhNhan.App.Modules.NhatKyHoatDong
{
    internal class NhatKyHoatDongRepository
    {
        public List<NhatKyHoatDongModel> GetAll(UnitOfWork uow, string? tuKhoa)
        {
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

            string sql = $"""
                SELECT * FROM NhatKyHoatDong
                {search}
                ORDER BY ThoiDiemXayRa DESC
                """;

            using SqlCommand sqlCommand = new SqlCommand(sql, uow.Connection, uow.Transaction);

            if (!string.IsNullOrEmpty(tuKhoa))
            {
                sqlCommand.Parameters.Add("@TuKhoa", SqlDbType.NVarChar).Value = $"%{tuKhoa}%";
            }

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            List<NhatKyHoatDongModel> list = new List<NhatKyHoatDongModel>();
            while (reader.Read())
            {
                list.Add(Map(reader));
            }

            return list;
        }

        public void Create(UnitOfWork uow, CreateNhatKyHoatDongDto dto)
        {
            const string sql = """
                INSERT INTO NhatKyHoatDong(ThoiDiemXayRa, HanhDong, TacNhan, DoiTuongBiTacDong, Metadata, DiaChiIp)
                VALUES (@ThoiDiemXayRa, @HanhDong, @TacNhan, @DoiTuongBiTacDong, @Metadata, @DiaChiIp)
                """;

            using SqlCommand sqlCommand = new SqlCommand(sql, uow.Connection, uow.Transaction);

            sqlCommand.Parameters.Add("@ThoiDiemXayRa", SqlDbType.DateTime2).Value = dto.ThoiDiemXayRa;
            sqlCommand.Parameters.Add("@HanhDong", SqlDbType.NVarChar).Value = dto.HanhDong;
            sqlCommand.Parameters.Add("@TacNhan", SqlDbType.NVarChar).Value = dto.TacNhan;
            sqlCommand.Parameters.Add("@DoiTuongBiTacDong", SqlDbType.NVarChar).Value = dto.DoiTuongBiTacDong;
            sqlCommand.Parameters.Add("@Metadata", SqlDbType.NVarChar).Value = string.IsNullOrWhiteSpace(dto.Metadata) ? DBNull.Value : dto.Metadata;
            sqlCommand.Parameters.Add("@DiaChiIp", SqlDbType.NVarChar).Value = dto.DiaChiIp;

            sqlCommand.ExecuteNonQuery();
        }

        private static NhatKyHoatDongModel Map(SqlDataReader reader)
        {
            return new NhatKyHoatDongModel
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
        }
    }
}
