using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.App.Database;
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

        public void Create()
        {
            using SqlConnection conn = _databaseConnection.GetConnection();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO NhatKyHoatDong(ThoiDiemXayRa, HanhDong, TacNhan, DoiTuongBiTacDong, Metadata, DiaChiIp)
                VALUES (@ThoiDiemXayRa, @HanhDong, @TacNhan, @DoiTuongBiTacDong, @Metadata, @DiaChiIp)
                """, 
                conn
            );
        }
    }
}
