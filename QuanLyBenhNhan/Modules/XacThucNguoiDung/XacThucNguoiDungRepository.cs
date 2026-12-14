using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.Database;
using QuanLyBenhNhan.Modules.NguoiDung;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.Modules.XacThucNguoiDung
{
    internal class XacThucNguoiDungRepository
    {
        private readonly DatabaseConnection _databaseConnection;

        public XacThucNguoiDungRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        public NguoiDungModel? GetByTenDangNhap(string tenDangNhap)
        {
            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();
            
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT * FROM NguoiDung
                WHERE TenDangNhap = @TenDangNhap
                """, 
                conn
            );

            sqlCommand.Parameters.Add("@TenDangNhap", System.Data.SqlDbType.NVarChar).Value = tenDangNhap;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            return Map(reader);
        }

        private NguoiDungModel Map(SqlDataReader reader)
        {
            return new NguoiDungModel(
                reader.GetInt32(reader.GetOrdinal("MaNguoiDung")),
                reader.GetString(reader.GetOrdinal("HoTenNguoiDung")),
                reader.GetString(reader.GetOrdinal("TenDangNhap")),
                reader.GetString(reader.GetOrdinal("MatKhau")),
                reader.GetString(reader.GetOrdinal("Email")),
                reader.GetBoolean(reader.GetOrdinal("DaXoa")),
                reader.IsDBNull(reader.GetOrdinal("DaXoaVaoThoiDiem")) ? null : reader.GetDateTime(reader.GetOrdinal("DaXoaVaoThoiDiem")),
                reader.GetBoolean(reader.GetOrdinal("DoiMatKhauLanDauSauKhiDangNhap")),
                reader.GetInt32(reader.GetOrdinal("MaVaiTro")),
                reader.GetDateTime(reader.GetOrdinal("NgayTao")),
                reader.IsDBNull(reader.GetOrdinal("NgaySua")) ? null : reader.GetDateTime(reader.GetOrdinal("NgaySua"))
            );
        }
    }
}
