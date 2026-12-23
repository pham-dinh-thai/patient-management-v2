using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.src.App.Common;
using QuanLyBenhNhan.src.App.Modules.BangKeChiPhi.Dtos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace QuanLyBenhNhan.src.App.Modules.BangKeChiPhi
{
    internal class BangKeChiPhiRepository
    {
        public (DateTime ngayTao, int MaBangKe) Create(UnitOfWork uow, CreateBangKeChiPhiDto dto)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO BangKeChiPhi(MaDotDieuTri)
                OUTPUT INSERTED.NgayTao, INSERTED.MaBangKe
                VALUES(@MaDotDieuTri)
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaDotDieuTri", System.Data.SqlDbType.Int).Value = dto.MaDotDieuTri;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (!reader.Read())
            {
                throw new ArgumentException("Không thể thêm bảng kê chi phí");
            }

            return (reader.GetDateTime(reader.GetOrdinal("NgayTao")), reader.GetInt32(reader.GetOrdinal("MaDotDieuTri")));
        }

        public (DateTime ngayThem, int? maChiTiet) AddChiTiet(UnitOfWork uow, AddChiTiettBangKeDto dto)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO ChiTietBangKe(MaBangKe, MaDichVu, TenKhoanMuc, DonViTinh, SoLuong, DonGia, TrongPhamViBHYT, GiaTranBHYT)
                OUTPUT INSERTED.NgayTao, INSERTED.MaChiTiet
                VALUES (@MaBangKe, @MaDichVu, @TenKhoanMuc, @DonViTinh, @SoLuong, @DonGia, @TrongPhamViBHYT, @GiaTranBHYT)
                """, 
                uow.Connection, 
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaBangKe", SqlDbType.Int).Value = dto.MaBangKe;
            sqlCommand.Parameters.Add("@MaDichVu", SqlDbType.Int).Value = (object?)dto.MaDichVu ?? DBNull.Value;
            sqlCommand.Parameters.Add("@TenKhoanMuc", SqlDbType.NVarChar).Value = dto.TenKhoanMuc;
            sqlCommand.Parameters.Add("@DonViTinh", SqlDbType.NVarChar).Value = (object?)dto.DonViTinh ?? DBNull.Value;
            sqlCommand.Parameters.Add("@SoLuong", SqlDbType.Int).Value = dto.SoLuong;
            sqlCommand.Parameters.Add("@TrongPhamViBHYT", SqlDbType.Bit).Value = dto.TrongPhamViBHYT;

            var donGia = sqlCommand.Parameters.Add("@DonGia", SqlDbType.Decimal);
            donGia.Precision = 18;
            donGia.Scale = 2;
            donGia.Value = dto.DonGia;

            var giaTran = sqlCommand.Parameters.Add("@GiaTranBHYT", SqlDbType.Decimal);
            giaTran.Precision = 18;
            giaTran.Scale = 2;
            giaTran.Value = (object?)dto.GiaTranBHYT ?? DBNull.Value;

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            if (!reader.Read())
            {
                throw new InvalidOperationException("Không thêm được chi tiết bảng kê");
            }

            return (reader.GetDateTime(reader.GetOrdinal("NgayTao")), reader.GetInt32(reader.GetOrdinal("MaChiTiet")));
        }
    }
}
