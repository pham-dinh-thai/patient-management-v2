using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.App.Database;
using QuanLyBenhNhan.App.Modules.BenhNhan.Dtos;
using System;
using System.Collections.Generic;

namespace QuanLyBenhNhan.App.Modules.BenhNhan
{
    internal class BenhNhanRepository
    {
        private readonly DatabaseConnection _databaseConnection;

        public BenhNhanRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        public List<BenhNhanModel> GetAll(string? tuKhoa = null)
        {
            bool coTuKhoa = !string.IsNullOrWhiteSpace(tuKhoa);

            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                $"""
                SELECT MaBenhNhan, HoTen, NgaySinh, GioiTinh, SoCCCD, SoBHYT, DiaChi,
                       SoDienThoai, NgheNghiep, DanToc, NguoiThanLienHe, SDTNguoiThan,
                       DaXoa, DaXoaVaoThoiDiem, NgayTao, NgaySua
                FROM BenhNhan
                WHERE DaXoa = 0
                {(coTuKhoa ? "AND (CAST(MaBenhNhan AS NVARCHAR(20)) LIKE @TuKhoa OR HoTen LIKE @TuKhoa OR SoCCCD LIKE @TuKhoa OR SoDienThoai LIKE @TuKhoa)" : "")}
                ORDER BY MaBenhNhan DESC
                """,
                conn
            );

            if (coTuKhoa)
            {
                sqlCommand.Parameters.Add("@TuKhoa", System.Data.SqlDbType.NVarChar).Value = $"%{tuKhoa!.Trim()}%";
            }

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            List<BenhNhanModel> list = new List<BenhNhanModel>();
            while (reader.Read())
            {
                list.Add(Map(reader));
            }

            return list;
        }

        public BenhNhanModel? GetByMaBenhNhan(int maBenhNhan)
        {
            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT MaBenhNhan, HoTen, NgaySinh, GioiTinh, SoCCCD, SoBHYT, DiaChi,
                       SoDienThoai, NgheNghiep, DanToc, NguoiThanLienHe, SDTNguoiThan,
                       DaXoa, DaXoaVaoThoiDiem, NgayTao, NgaySua
                FROM BenhNhan
                WHERE MaBenhNhan = @MaBenhNhan AND DaXoa = 0
                """,
                conn
            );

            sqlCommand.Parameters.Add("@MaBenhNhan", System.Data.SqlDbType.Int).Value = maBenhNhan;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            return Map(reader);
        }

        public (int MaBenhNhan, DateTime NgayTao) Create(CreateBenhNhanDto dto)
        {
            KiemTraTrungSoCCCD(dto.SoCCCD, 0);

            DateTime now = DateTime.UtcNow;

            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO BenhNhan(
                    HoTen, NgaySinh, GioiTinh, SoCCCD, SoBHYT, DiaChi, SoDienThoai,
                    NgheNghiep, DanToc, NguoiThanLienHe, SDTNguoiThan, NgayTao
                )
                OUTPUT INSERTED.MaBenhNhan
                VALUES (
                    @HoTen, @NgaySinh, @GioiTinh, @SoCCCD, @SoBHYT, @DiaChi, @SoDienThoai,
                    @NgheNghiep, @DanToc, @NguoiThanLienHe, @SDTNguoiThan, @NgayTao
                )
                """,
                conn
            );

            ThemLoaiChuoi(sqlCommand, "@HoTen", dto.HoTen);
            sqlCommand.Parameters.Add("@NgaySinh", System.Data.SqlDbType.Date).Value = dto.NgaySinh;
            ThemLoaiChuoi(sqlCommand, "@GioiTinh", dto.GioiTinh);
            ThemLoaiChuoi(sqlCommand, "@SoCCCD", dto.SoCCCD);
            ThemLoaiChuoi(sqlCommand, "@SoBHYT", dto.SoBHYT);
            ThemLoaiChuoi(sqlCommand, "@DiaChi", dto.DiaChi);
            ThemLoaiChuoi(sqlCommand, "@SoDienThoai", dto.SoDienThoai);
            ThemLoaiChuoi(sqlCommand, "@NgheNghiep", dto.NgheNghiep);
            ThemLoaiChuoi(sqlCommand, "@DanToc", dto.DanToc);
            ThemLoaiChuoi(sqlCommand, "@NguoiThanLienHe", dto.NguoiThanLienHe);
            ThemLoaiChuoi(sqlCommand, "@SDTNguoiThan", dto.SDTNguoiThan);
            sqlCommand.Parameters.Add("@NgayTao", System.Data.SqlDbType.DateTime2).Value = now;

            int maBenhNhan = (int)sqlCommand.ExecuteScalar()!;

            return (maBenhNhan, now);
        }

        public DateTime Update(UpdateBenhNhanDto dto)
        {
            BenhNhanModel? benhNhanModel = GetByMaBenhNhan(dto.MaBenhNhan);

            if (benhNhanModel is null)
            {
                throw new ArgumentException($"Bệnh nhân {dto.MaBenhNhan} không tồn tại");
            }

            KiemTraTrungSoCCCD(dto.SoCCCD, dto.MaBenhNhan);

            DateTime now = DateTime.UtcNow;

            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE BenhNhan
                SET HoTen = @HoTen,
                    NgaySinh = @NgaySinh,
                    GioiTinh = @GioiTinh,
                    SoCCCD = @SoCCCD,
                    SoBHYT = @SoBHYT,
                    DiaChi = @DiaChi,
                    SoDienThoai = @SoDienThoai,
                    NgheNghiep = @NgheNghiep,
                    DanToc = @DanToc,
                    NguoiThanLienHe = @NguoiThanLienHe,
                    SDTNguoiThan = @SDTNguoiThan,
                    NgaySua = @NgaySua
                WHERE MaBenhNhan = @MaBenhNhan AND DaXoa = 0
                """,
                conn
            );

            sqlCommand.Parameters.Add("@MaBenhNhan", System.Data.SqlDbType.Int).Value = benhNhanModel.MaBenhNhan;
            ThemLoaiChuoi(sqlCommand, "@HoTen", dto.HoTen);
            sqlCommand.Parameters.Add("@NgaySinh", System.Data.SqlDbType.Date).Value = dto.NgaySinh;
            ThemLoaiChuoi(sqlCommand, "@GioiTinh", dto.GioiTinh);
            ThemLoaiChuoi(sqlCommand, "@SoCCCD", dto.SoCCCD);
            ThemLoaiChuoi(sqlCommand, "@SoBHYT", dto.SoBHYT);
            ThemLoaiChuoi(sqlCommand, "@DiaChi", dto.DiaChi);
            ThemLoaiChuoi(sqlCommand, "@SoDienThoai", dto.SoDienThoai);
            ThemLoaiChuoi(sqlCommand, "@NgheNghiep", dto.NgheNghiep);
            ThemLoaiChuoi(sqlCommand, "@DanToc", dto.DanToc);
            ThemLoaiChuoi(sqlCommand, "@NguoiThanLienHe", dto.NguoiThanLienHe);
            ThemLoaiChuoi(sqlCommand, "@SDTNguoiThan", dto.SDTNguoiThan);
            sqlCommand.Parameters.Add("@NgaySua", System.Data.SqlDbType.DateTime2).Value = now;

            sqlCommand.ExecuteNonQuery();

            return now;
        }

        public DateTime Delete(int maBenhNhan)
        {
            BenhNhanModel? benhNhanModel = GetByMaBenhNhan(maBenhNhan);

            if (benhNhanModel is null)
            {
                throw new ArgumentException($"Bệnh nhân {maBenhNhan} không tồn tại");
            }

            DateTime now = DateTime.UtcNow;

            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE BenhNhan
                SET DaXoa = 1,
                    DaXoaVaoThoiDiem = @DaXoaVaoThoiDiem,
                    NgaySua = @NgaySua
                WHERE MaBenhNhan = @MaBenhNhan AND DaXoa = 0
                """,
                conn
            );

            sqlCommand.Parameters.Add("@MaBenhNhan", System.Data.SqlDbType.Int).Value = benhNhanModel.MaBenhNhan;
            sqlCommand.Parameters.Add("@DaXoaVaoThoiDiem", System.Data.SqlDbType.DateTime2).Value = now;
            sqlCommand.Parameters.Add("@NgaySua", System.Data.SqlDbType.DateTime2).Value = now;

            sqlCommand.ExecuteNonQuery();

            return now;
        }

        private void KiemTraTrungSoCCCD(string soCCCD, int maBenhNhanLoaiTru)
        {
            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT COUNT(1) FROM BenhNhan
                WHERE SoCCCD = @SoCCCD AND DaXoa = 0 AND MaBenhNhan <> @MaBenhNhanLoaiTru
                """,
                conn
            );

            sqlCommand.Parameters.Add("@SoCCCD", System.Data.SqlDbType.NVarChar).Value = soCCCD;
            sqlCommand.Parameters.Add("@MaBenhNhanLoaiTru", System.Data.SqlDbType.Int).Value = maBenhNhanLoaiTru;

            if ((int)sqlCommand.ExecuteScalar()! > 0)
            {
                throw new ArgumentException($"Số CCCD {soCCCD} đã tồn tại");
            }
        }

        private static void ThemLoaiChuoi(SqlCommand sqlCommand, string tenThamSo, string? giaTri)
        {
            sqlCommand.Parameters.Add(tenThamSo, System.Data.SqlDbType.NVarChar).Value =
                string.IsNullOrWhiteSpace(giaTri) ? DBNull.Value : giaTri;
        }

        private static BenhNhanModel Map(SqlDataReader reader)
        {
            return new BenhNhanModel
            {
                MaBenhNhan = reader.GetInt32(reader.GetOrdinal("MaBenhNhan")),
                HoTen = reader.GetString(reader.GetOrdinal("HoTen")),
                NgaySinh = reader.GetDateTime(reader.GetOrdinal("NgaySinh")),
                GioiTinh = reader.IsDBNull(reader.GetOrdinal("GioiTinh")) ? null : reader.GetString(reader.GetOrdinal("GioiTinh")),
                SoCCCD = reader.GetString(reader.GetOrdinal("SoCCCD")),
                SoBHYT = reader.IsDBNull(reader.GetOrdinal("SoBHYT")) ? null : reader.GetString(reader.GetOrdinal("SoBHYT")),
                DiaChi = reader.IsDBNull(reader.GetOrdinal("DiaChi")) ? null : reader.GetString(reader.GetOrdinal("DiaChi")),
                SoDienThoai = reader.IsDBNull(reader.GetOrdinal("SoDienThoai")) ? null : reader.GetString(reader.GetOrdinal("SoDienThoai")),
                NgheNghiep = reader.IsDBNull(reader.GetOrdinal("NgheNghiep")) ? null : reader.GetString(reader.GetOrdinal("NgheNghiep")),
                DanToc = reader.IsDBNull(reader.GetOrdinal("DanToc")) ? null : reader.GetString(reader.GetOrdinal("DanToc")),
                NguoiThanLienHe = reader.IsDBNull(reader.GetOrdinal("NguoiThanLienHe")) ? null : reader.GetString(reader.GetOrdinal("NguoiThanLienHe")),
                SDTNguoiThan = reader.IsDBNull(reader.GetOrdinal("SDTNguoiThan")) ? null : reader.GetString(reader.GetOrdinal("SDTNguoiThan")),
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
