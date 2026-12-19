using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.App.Database;
using QuanLyBenhNhan.App.Modules.NguoiDung;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.App.Modules.XacThucNguoiDung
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
            return new NguoiDungModel
            {
                MaNguoiDung = reader.GetInt32(reader.GetOrdinal("MaNguoiDung")),
                HoTenNguoiDung = reader.GetString(reader.GetOrdinal("HoTenNguoiDung")),
                TenDangNhap = reader.GetString(reader.GetOrdinal("TenDangNhap")),
                MatKhau = reader.GetString(reader.GetOrdinal("MatKhau")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                DaXoa = reader.GetBoolean(reader.GetOrdinal("DaXoa")),
                DaXoaVaoThoiDiem = reader.IsDBNull(reader.GetOrdinal("DaXoaVaoThoiDiem")) ? null : reader.GetDateTime(reader.GetOrdinal("DaXoaVaoThoiDiem")),
                DoiMatKhauLanDauSauKhiDangNhap = reader.GetBoolean(reader.GetOrdinal("DoiMatKhauLanDauSauKhiDangNhap")),
                MaVaiTro = reader.GetInt32(reader.GetOrdinal("MaVaiTro")),
                NgayTao = reader.GetDateTime(reader.GetOrdinal("NgayTao")),
                NgaySua = reader.IsDBNull(reader.GetOrdinal("NgaySua")) ? null : reader.GetDateTime(reader.GetOrdinal("NgaySua"))
            };
        }
    }
}
