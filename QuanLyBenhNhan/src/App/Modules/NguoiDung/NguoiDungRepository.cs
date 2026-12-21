using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.NguoiDung.Dtos;
using QuanLyBenhNhan.src.App.Modules.PhanQuyenNguoiDung;
using QuanLyBenhNhan.src.App.Common;
using System;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.NguoiDung
{
    internal class NguoiDungRepository
    {
        public List<NguoiDungModel> GetAll(UnitOfWork uow, string? tuKhoa = null)
        {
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
                uow.Connection,
                uow.Transaction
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
                    VaiTro = new VaiTroModel
                    {
                        MaVaiTro = reader.GetInt32(reader.GetOrdinal("MaVaiTro")),
                        TenVaiTro = reader.GetString(reader.GetOrdinal("TenVaiTro"))
                    },
                    NgayTao = reader.GetDateTime(reader.GetOrdinal("NgayTao")),
                    NgaySua = reader.IsDBNull(reader.GetOrdinal("NgaySua")) ? null : reader.GetDateTime(reader.GetOrdinal("NgaySua"))
                });
            }

            return list;
        }

        public (int MaNguoiDung, DateTime NgayTao) Create(UnitOfWork uow, CreateNguoiDungDto dto)
        {
            DateTime now = DateTime.UtcNow;

            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO NguoiDung(HoTenNguoiDung, TenDangNhap, MatKhau, Email, MaVaiTro, NgayTao)
                OUTPUT INSERTED.MaNguoiDung
                VALUES (@HoTenNguoiDung, @TenDangNhap, @MatKhau, @Email, @MaVaiTro, @NgayTao)
                """,
                uow.Connection,
                uow.Transaction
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

        public DateTime Update(UnitOfWork uow, UpdateNguoiDungDto dto)
        {
            DateTime now = DateTime.UtcNow;

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE NguoiDung
                SET HoTenNguoiDung = @HoTenNguoiDung,
                    Email = @Email,
                    MaVaiTro = @MaVaiTro,
                    NgaySua = @NgaySua
                WHERE MaNguoiDung = @MaNguoiDung AND DaXoa = 0
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaNguoiDung", System.Data.SqlDbType.Int).Value = dto.MaNguoiDung;
            sqlCommand.Parameters.Add("@HoTenNguoiDung", System.Data.SqlDbType.NVarChar).Value = dto.HoTenNguoiDung;
            sqlCommand.Parameters.Add("@Email", System.Data.SqlDbType.NVarChar).Value = dto.Email;
            sqlCommand.Parameters.Add("@MaVaiTro", System.Data.SqlDbType.Int).Value = dto.MaVaiTro;
            sqlCommand.Parameters.Add("@NgaySua", System.Data.SqlDbType.DateTime2).Value = now;

            if (sqlCommand.ExecuteNonQuery() == 0)
            {
                throw new ArgumentException($"Người dùng {dto.MaNguoiDung} không tồn tại");
            }

            return now;
        }

        public DateTime Delete(UnitOfWork uow, int maNguoiDung)
        {
            DateTime now = DateTime.UtcNow;

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE NguoiDung
                SET DaXoa = 1,
                    DaXoaVaoThoiDiem = @DaXoaVaoThoiDiem,
                    NgaySua = @NgaySua
                WHERE MaNguoiDung = @MaNguoiDung AND DaXoa = 0
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaNguoiDung", System.Data.SqlDbType.Int).Value = maNguoiDung;
            sqlCommand.Parameters.Add("@DaXoaVaoThoiDiem", System.Data.SqlDbType.DateTime2).Value = now;
            sqlCommand.Parameters.Add("@NgaySua", System.Data.SqlDbType.DateTime2).Value = now;

            if (sqlCommand.ExecuteNonQuery() == 0)
            {
                throw new ArgumentException($"Người dùng {maNguoiDung} không tồn tại");
            }

            return now;
        }
    }
}
