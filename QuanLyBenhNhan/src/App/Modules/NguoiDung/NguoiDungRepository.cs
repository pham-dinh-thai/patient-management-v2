using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Database;
using QuanLyBenhNhan.App.Modules.NguoiDung.Dtos;
using System;
using System.Collections.Generic;

namespace QuanLyBenhNhan.App.Modules.NguoiDung
{
    internal class NguoiDungRepository
    {
        readonly DatabaseConnection _databaseConnection;

        public NguoiDungRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        public List<NguoiDungModel> GetAll(string? tuKhoa = null)
        {
            using SqlConnection conn = _databaseConnection.GetConnection();
            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT 
                    nd.MaNguoiDung,
                    nd.HoTenNguoiDung,
                    nd.TenDangNhap,
                    nd.Email,
                    nd.MaVaiTro,
                    vt.TenVaiTro,
                    nd.NgayTao, 
                    nd.NgaySua
                FROM NguoiDung nd
                JOIN VaiTro vt ON nd.MaVaiTro = vt.MaVaiTro
                WHERE nd.DaXoa = 0
                  AND (@TuKhoa IS NULL OR @TuKhoa = N'' OR
                       nd.HoTenNguoiDung LIKE N'%' + @TuKhoa + N'%' OR
                       nd.TenDangNhap LIKE N'%' + @TuKhoa + N'%' OR
                       nd.Email LIKE N'%' + @TuKhoa + N'%' OR
                       CAST(nd.MaNguoiDung AS NVARCHAR(20)) LIKE N'%' + @TuKhoa + N'%')
                ORDER BY nd.MaNguoiDung DESC
                """,
                conn
            );

            sqlCommand.Parameters.Add("@TuKhoa", System.Data.SqlDbType.NVarChar).Value =
                string.IsNullOrWhiteSpace(tuKhoa) ? DBNull.Value : tuKhoa.Trim();

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            List<NguoiDungModel> list = new List<NguoiDungModel>();
            while (reader.Read())
            {
                list.Add(new NguoiDungModel
                {
                    MaNguoiDung = reader.GetInt32(reader.GetOrdinal("MaNguoiDung")),
                    HoTenNguoiDung = reader.GetString(reader.GetOrdinal("HoTenNguoiDung")),
                    TenDangNhap = reader.GetString(reader.GetOrdinal("TenDangNhap")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                    MaVaiTro = reader.GetInt32(reader.GetOrdinal("MaVaiTro")),
                    TenVaiTro = reader.GetString(reader.GetOrdinal("TenVaiTro")),
                    NgayTao = reader.GetDateTime(reader.GetOrdinal("NgayTao")),
                    NgaySua = reader.IsDBNull(reader.GetOrdinal("NgaySua")) ? null : reader.GetDateTime(reader.GetOrdinal("NgaySua"))
                });
            }

            return list;
        }

        public NguoiDungModel? GetByMaNguoiDung(int maNguoiDung)
        {
            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT * FROM NguoiDung WHERE DaXoa = 0 AND MaNguoiDung = @MaNguoiDung
                """,
                conn
            );

            sqlCommand.Parameters.Add("@MaNguoiDung", System.Data.SqlDbType.Int).Value = maNguoiDung;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            return Map(reader);
        }

        public (int MaNguoiDung, DateTime NgayTao) Create(CreateNguoiDungDto dto)
        {
            DateTime now = DateTime.UtcNow;

            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO NguoiDung(HoTenNguoiDung, TenDangNhap, MatKhau, Email, MaVaiTro, NgayTao)
                OUTPUT INSERTED.MaNguoiDung
                VALUES (@HoTenNguoiDung, @TenDangNhap, @MatKhau, @Email, @MaVaiTro, @NgayTao)
                """, 
                conn
            );

            sqlCommand.Parameters.Add("@HoTenNguoiDung", System.Data.SqlDbType.NVarChar).Value = dto.HoTenNguoiDung;
            sqlCommand.Parameters.Add("@TenDangNhap", System.Data.SqlDbType.NVarChar).Value = dto.TenDangNhap;
            sqlCommand.Parameters.Add("@MatKhau", System.Data.SqlDbType.NVarChar).Value = BcryptPasswordHasher.Hash(dto.MatKhau);
            sqlCommand.Parameters.Add("@Email", System.Data.SqlDbType.NVarChar).Value = dto.Email;
            sqlCommand.Parameters.Add("@MaVaiTro", System.Data.SqlDbType.Int).Value = dto.MaVaiTro;
            sqlCommand.Parameters.Add("@NgayTao", System.Data.SqlDbType.DateTime2).Value = now;

            int maNguoiDung = (int)sqlCommand.ExecuteScalar()!;

            return (maNguoiDung, now);
        }

        public DateTime Update(UpdateNguoiDungDto dto)
        {
            DateTime now = DateTime.UtcNow;

            NguoiDungModel? nguoiDungModel = GetByMaNguoiDung(dto.MaNguoiDung);

            if (nguoiDungModel is null)
            {
                throw new ArgumentException($"Người dùng {dto.MaNguoiDung} không tồn tại");
            }

            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE NguoiDung
                SET HoTenNguoiDung = @HoTenNguoiDung,
                    Email = @Email,
                    MaVaiTro = @MaVaiTro,
                    NgaySua = @NgaySua
                WHERE MaNguoiDung = @MaNguoiDung
                """,
                conn
            );

            sqlCommand.Parameters.Add("@MaNguoiDung", System.Data.SqlDbType.Int).Value = nguoiDungModel.MaNguoiDung;
            sqlCommand.Parameters.Add("@HoTenNguoiDung", System.Data.SqlDbType.NVarChar).Value = dto.HoTenNguoiDung;
            sqlCommand.Parameters.Add("@Email", System.Data.SqlDbType.NVarChar).Value = dto.Email;
            sqlCommand.Parameters.Add("@MaVaiTro", System.Data.SqlDbType.Int).Value = dto.MaVaiTro;
            sqlCommand.Parameters.Add("@NgaySua", System.Data.SqlDbType.DateTime2).Value = now;

            sqlCommand.ExecuteNonQuery();

            return now;
        }

        public DateTime Delete(int maNguoiDung)
        {
            DateTime now = DateTime.UtcNow;

            NguoiDungModel? nguoiDungModel = GetByMaNguoiDung(maNguoiDung);

            if (nguoiDungModel is null)
            {
                throw new ArgumentException($"Người dùng {maNguoiDung} không tồn tại");
            }

            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE NguoiDung
                SET DaXoa = 1,
                    DaXoaVaoThoiDiem = SYSDATETIME(),
                    NgaySua = @NgaySua
                WHERE MaNguoiDung = @MaNguoiDung
                """,
                conn
            );

            sqlCommand.Parameters.Add("@MaNguoiDung", System.Data.SqlDbType.Int).Value = nguoiDungModel.MaNguoiDung;
            sqlCommand.Parameters.Add("@NgaySua", System.Data.SqlDbType.DateTime2).Value = now;

            sqlCommand.ExecuteNonQuery();

            return now;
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
