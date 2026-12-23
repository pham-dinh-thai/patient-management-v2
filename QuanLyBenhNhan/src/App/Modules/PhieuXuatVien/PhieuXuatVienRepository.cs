using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Common;
using QuanLyBenhNhan.src.App.Modules.BenhNhan;
using QuanLyBenhNhan.src.App.Modules.DotDieuTri;
using QuanLyBenhNhan.src.App.Modules.NguoiDung;
using QuanLyBenhNhan.src.App.Modules.PhieuXuatVien.Dtos;
using System;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.PhieuXuatVien
{
    internal class PhieuXuatVienRepository
    {
        public List<PhieuXuatVienModel> GetAll(UnitOfWork uow, string? tuKhoa = null)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT PX.MaPhieuXuatVien, PX.NgayXuatVien, PX.ChanDoanRaVien,
                       PX.TinhTrangRaVien, PX.HinhThucRaVien, PX.DaHuy,
                       D.MaDotDieuTri, D.MaPhieuNhap, D.NgayVao,
                       BN.MaBenhNhan, BN.HoTen, BN.SoCCCD,
                       ND.MaNguoiDung, ND.HoTenNguoiDung
                FROM PhieuXuatVien PX
                INNER JOIN DotDieuTri D ON D.MaDotDieuTri = PX.MaDotDieuTri
                INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
                INNER JOIN NguoiDung ND ON ND.MaNguoiDung = PX.MaBacSi
                WHERE (@TuKhoa IS NULL OR @TuKhoa = N'' OR
                       CAST(PX.MaPhieuXuatVien AS NVARCHAR(20)) LIKE N'%' + @TuKhoa + N'%' OR
                       CAST(D.MaDotDieuTri AS NVARCHAR(20)) LIKE N'%' + @TuKhoa + N'%' OR
                       BN.HoTen LIKE N'%' + @TuKhoa + N'%' OR
                       BN.SoCCCD LIKE N'%' + @TuKhoa + N'%' OR
                       PX.ChanDoanRaVien LIKE N'%' + @TuKhoa + N'%')
                ORDER BY PX.MaPhieuXuatVien DESC
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@TuKhoa", System.Data.SqlDbType.NVarChar).Value =
                string.IsNullOrWhiteSpace(tuKhoa) ? DBNull.Value : tuKhoa.Trim();

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            List<PhieuXuatVienModel> list = new List<PhieuXuatVienModel>();
            while (reader.Read())
            {
                list.Add(new PhieuXuatVienModel
                {
                    MaPhieuXuatVien = reader.GetInt32(reader.GetOrdinal("MaPhieuXuatVien")),
                    NgayXuatVien = reader.GetDateTime(reader.GetOrdinal("NgayXuatVien")),
                    ChanDoanRaVien = reader.GetString(reader.GetOrdinal("ChanDoanRaVien")),
                    TinhTrangRaVien = reader.GetString(reader.GetOrdinal("TinhTrangRaVien")),
                    HinhThucRaVien = reader.GetString(reader.GetOrdinal("HinhThucRaVien")),
                    DaHuy = reader.GetBoolean(reader.GetOrdinal("DaHuy")),
                    DotDieuTri = new DotDieuTriModel
                    {
                        MaDotDieuTri = reader.GetInt32(reader.GetOrdinal("MaDotDieuTri")),
                        MaPhieuNhap = reader.GetInt32(reader.GetOrdinal("MaPhieuNhap")),
                        NgayVao = reader.GetDateTime(reader.GetOrdinal("NgayVao")),
                        BenhNhan = new BenhNhanModel
                        {
                            MaBenhNhan = reader.GetInt32(reader.GetOrdinal("MaBenhNhan")),
                            HoTen = reader.GetString(reader.GetOrdinal("HoTen")),
                            SoCCCD = reader.GetString(reader.GetOrdinal("SoCCCD"))
                        }
                    },
                    BacSi = new NguoiDungModel
                    {
                        MaNguoiDung = reader.GetInt32(reader.GetOrdinal("MaNguoiDung")),
                        HoTenNguoiDung = reader.GetString(reader.GetOrdinal("HoTenNguoiDung"))
                    }
                });
            }

            return list;
        }

        public PhieuXuatVienModel? GetById(UnitOfWork uow, int maPhieuXuatVien)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT PX.MaPhieuXuatVien, PX.MaDotDieuTri, PX.MaBacSi, PX.NgayXuatVien,
                       PX.ChanDoanRaVien, PX.TinhTrangRaVien, PX.HinhThucRaVien, PX.LoiDan,
                       PX.DaHuy, PX.DaHuyVaoThoiDiem, PX.LyDoHuy, PX.NgayTao, PX.NgaySua,
                       D.MaPhieuNhap, D.NgayVao,
                       BN.MaBenhNhan, BN.HoTen, BN.SoCCCD,
                       ND.HoTenNguoiDung
                FROM PhieuXuatVien PX
                INNER JOIN DotDieuTri D ON D.MaDotDieuTri = PX.MaDotDieuTri
                INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
                INNER JOIN NguoiDung ND ON ND.MaNguoiDung = PX.MaBacSi
                WHERE PX.MaPhieuXuatVien = @MaPhieuXuatVien
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaPhieuXuatVien", System.Data.SqlDbType.Int).Value = maPhieuXuatVien;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            return new PhieuXuatVienModel
            {
                MaPhieuXuatVien = reader.GetInt32(reader.GetOrdinal("MaPhieuXuatVien")),
                NgayXuatVien = reader.GetDateTime(reader.GetOrdinal("NgayXuatVien")),
                ChanDoanRaVien = reader.GetString(reader.GetOrdinal("ChanDoanRaVien")),
                TinhTrangRaVien = reader.GetString(reader.GetOrdinal("TinhTrangRaVien")),
                HinhThucRaVien = reader.GetString(reader.GetOrdinal("HinhThucRaVien")),
                LoiDan = reader.IsDBNull(reader.GetOrdinal("LoiDan"))
                    ? null : reader.GetString(reader.GetOrdinal("LoiDan")),
                DaHuy = reader.GetBoolean(reader.GetOrdinal("DaHuy")),
                DaHuyVaoThoiDiem = reader.IsDBNull(reader.GetOrdinal("DaHuyVaoThoiDiem"))
                    ? null : reader.GetDateTime(reader.GetOrdinal("DaHuyVaoThoiDiem")),
                LyDoHuy = reader.IsDBNull(reader.GetOrdinal("LyDoHuy"))
                    ? null : reader.GetString(reader.GetOrdinal("LyDoHuy")),
                NgayTao = reader.GetDateTime(reader.GetOrdinal("NgayTao")),
                NgaySua = reader.IsDBNull(reader.GetOrdinal("NgaySua"))
                    ? null : reader.GetDateTime(reader.GetOrdinal("NgaySua")),
                DotDieuTri = new DotDieuTriModel
                {
                    MaDotDieuTri = reader.GetInt32(reader.GetOrdinal("MaDotDieuTri")),
                    MaPhieuNhap = reader.GetInt32(reader.GetOrdinal("MaPhieuNhap")),
                    NgayVao = reader.GetDateTime(reader.GetOrdinal("NgayVao")),
                    BenhNhan = new BenhNhanModel
                    {
                        MaBenhNhan = reader.GetInt32(reader.GetOrdinal("MaBenhNhan")),
                        HoTen = reader.GetString(reader.GetOrdinal("HoTen")),
                        SoCCCD = reader.GetString(reader.GetOrdinal("SoCCCD"))
                    }
                },
                BacSi = new NguoiDungModel
                {
                    MaNguoiDung = reader.GetInt32(reader.GetOrdinal("MaBacSi")),
                    HoTenNguoiDung = reader.GetString(reader.GetOrdinal("HoTenNguoiDung"))
                }
            };
        }

        public (int MaPhieuXuatVien, int MaDotDieuTri, DateTime NgayTao, DateTime NgayXuatVien) Create(
            UnitOfWork uow, CreatePhieuXuatVienDto dto)
        {
            KiemTraDuLieuLapPhieu(uow, dto);

            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO PhieuXuatVien(MaDotDieuTri, MaBacSi, NgayXuatVien,
                                          ChanDoanRaVien, TinhTrangRaVien, HinhThucRaVien, LoiDan)
                OUTPUT INSERTED.MaPhieuXuatVien, INSERTED.NgayTao, INSERTED.NgayXuatVien
                VALUES(@MaDotDieuTri, @MaBacSi, @NgayXuatVien,
                       @ChanDoanRaVien, @TinhTrangRaVien, @HinhThucRaVien, @LoiDan)
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaDotDieuTri", System.Data.SqlDbType.Int).Value = dto.MaDotDieuTri;
            sqlCommand.Parameters.Add("@MaBacSi", System.Data.SqlDbType.Int).Value = dto.MaBacSi;
            sqlCommand.Parameters.Add("@NgayXuatVien", System.Data.SqlDbType.DateTime2).Value = dto.NgayXuatVien;
            sqlCommand.Parameters.Add("@ChanDoanRaVien", System.Data.SqlDbType.NVarChar).Value = dto.ChanDoanRaVien;
            sqlCommand.Parameters.Add("@TinhTrangRaVien", System.Data.SqlDbType.NVarChar).Value = dto.TinhTrangRaVien;
            sqlCommand.Parameters.Add("@HinhThucRaVien", System.Data.SqlDbType.NVarChar).Value = dto.HinhThucRaVien;
            sqlCommand.Parameters.Add("@LoiDan", System.Data.SqlDbType.NVarChar).Value =
                string.IsNullOrEmpty(dto.LoiDan) ? DBNull.Value : dto.LoiDan;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (!reader.Read())
            {
                throw new ArgumentException("Không thể lập phiếu xuất viện");
            }

            return (reader.GetInt32(reader.GetOrdinal("MaPhieuXuatVien")),
                    dto.MaDotDieuTri,
                    reader.GetDateTime(reader.GetOrdinal("NgayTao")),
                    reader.GetDateTime(reader.GetOrdinal("NgayXuatVien")));
        }

        public (DateTime ngayHuy, int maDotDieuTri, int maPhieuXuatVien) Delete(
            UnitOfWork uow, int maPhieuXuatVien, string lyDoHuy)
        {
            object? maDot = LayGiaTri(uow,
                """
                SELECT TOP (1) MaDotDieuTri FROM PhieuXuatVien
                WHERE MaPhieuXuatVien = @Ma AND DaHuy = 0
                """, maPhieuXuatVien);

            if (maDot is null)
            {
                throw new ArgumentException($"Phiếu xuất viện {maPhieuXuatVien} không tồn tại hoặc đã bị huỷ");
            }

            int maDotDieuTri = Convert.ToInt32(maDot);

            object? maBangKe = LayGiaTri(uow,
                """
                SELECT TOP (1) MaBangKe FROM BangKeChiPhi
                WHERE MaDotDieuTri = @Ma AND DaHuy = 0 AND DaChot = 1
                """, maDotDieuTri);
            if (maBangKe is not null)
            {
                throw new ArgumentException($"Không thể huỷ phiếu xuất viện vì bảng kê chi phí #{maBangKe} đã được chốt");
            }

            object? maHoaDon = LayGiaTri(uow,
                """
                SELECT TOP (1) MaHoaDon FROM HoaDonVienPhi
                WHERE MaDotDieuTri = @Ma AND DaHuy = 0
                """, maDotDieuTri);
            if (maHoaDon is not null)
            {
                throw new ArgumentException($"Không thể huỷ phiếu xuất viện vì đã lập hoá đơn viện phí #{maHoaDon}");
            }

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE PhieuXuatVien
                SET DaHuy = 1,
                    DaHuyVaoThoiDiem = SYSDATETIME(),
                    LyDoHuy = @LyDoHuy,
                    NgaySua = SYSDATETIME()
                OUTPUT INSERTED.MaDotDieuTri, INSERTED.DaHuyVaoThoiDiem
                WHERE MaPhieuXuatVien = @MaPhieuXuatVien AND DaHuy = 0
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaPhieuXuatVien", System.Data.SqlDbType.Int).Value = maPhieuXuatVien;
            sqlCommand.Parameters.Add("@LyDoHuy", System.Data.SqlDbType.NVarChar).Value = lyDoHuy;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (!reader.Read())
            {
                throw new ArgumentException($"Phiếu xuất viện {maPhieuXuatVien} không tồn tại hoặc đã bị huỷ");
            }

            return (reader.GetDateTime(reader.GetOrdinal("DaHuyVaoThoiDiem")),
                    reader.GetInt32(reader.GetOrdinal("MaDotDieuTri")),
                    maPhieuXuatVien);
        }

        private static void KiemTraDuLieuLapPhieu(UnitOfWork uow, CreatePhieuXuatVienDto dto)
        {
            if (Dem(uow,
                """
                SELECT COUNT(1)
                FROM NguoiDung ND
                INNER JOIN VaiTro VT ON VT.MaVaiTro = ND.MaVaiTro
                WHERE ND.MaNguoiDung = @Ma AND ND.MaVaiTro = @MaVaiTroBacSi
                  AND ND.DaXoa = 0 AND VT.DaXoa = 0
                """, dto.MaBacSi, (int)Role.BacSi) == 0)
            {
                throw new ArgumentException("Bác sĩ lập phiếu không hợp lệ (phải là tài khoản có vai trò Bác sĩ còn hoạt động)");
            }

            using (SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT D.TrangThai, D.NgayVao, PN.DaHuy AS PhieuNhapDaHuy
                FROM DotDieuTri D
                INNER JOIN PhieuNhapVien PN ON PN.MaPhieuNhapVien = D.MaPhieuNhap
                INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
                WHERE D.MaDotDieuTri = @MaDotDieuTri AND D.DaXoa = 0 AND BN.DaXoa = 0
                """,
                uow.Connection,
                uow.Transaction))
            {
                sqlCommand.Parameters.Add("@MaDotDieuTri", System.Data.SqlDbType.Int).Value = dto.MaDotDieuTri;
                using SqlDataReader reader = sqlCommand.ExecuteReader();

                if (!reader.Read())
                {
                    throw new ArgumentException($"Đợt điều trị #{dto.MaDotDieuTri} không tồn tại hoặc bệnh nhân đã bị xoá");
                }

                string trangThai = reader.GetString(reader.GetOrdinal("TrangThai"));
                DateTime ngayVao = reader.GetDateTime(reader.GetOrdinal("NgayVao"));
                bool phieuNhapDaHuy = reader.GetBoolean(reader.GetOrdinal("PhieuNhapDaHuy"));

                if (phieuNhapDaHuy)
                {
                    throw new ArgumentException($"Đợt điều trị #{dto.MaDotDieuTri} đã bị đóng do phiếu nhập viện bị huỷ");
                }

                if (trangThai != "Đang điều trị")
                {
                    throw new ArgumentException($"Đợt điều trị #{dto.MaDotDieuTri} không ở trạng thái Đang điều trị (hiện tại: {trangThai})");
                }

                if (dto.NgayXuatVien.Date < ngayVao.Date)
                {
                    throw new ArgumentException($"Ngày xuất viện không được trước ngày vào viện ({ngayVao:dd/MM/yyyy})");
                }
            }

            object? maPhieuXuatCu = LayGiaTri(uow,
                """
                SELECT TOP (1) MaPhieuXuatVien FROM PhieuXuatVien
                WHERE MaDotDieuTri = @Ma AND DaHuy = 0
                """, dto.MaDotDieuTri);
            if (maPhieuXuatCu is not null)
            {
                throw new ArgumentException($"Đợt điều trị #{dto.MaDotDieuTri} đã có phiếu xuất viện #{maPhieuXuatCu} còn hiệu lực, vui lòng huỷ phiếu cũ trước khi lập phiếu mới");
            }
        }

        private static int Dem(UnitOfWork uow, string sql, int ma, int? maThem = null)
        {
            return Convert.ToInt32(LayGiaTri(uow, sql, ma, maThem));
        }

        private static object? LayGiaTri(UnitOfWork uow, string sql, int ma, int? maThem = null)
        {
            using SqlCommand sqlCommand = new SqlCommand(sql, uow.Connection, uow.Transaction);
            sqlCommand.Parameters.Add("@Ma", System.Data.SqlDbType.Int).Value = ma;

            if (maThem.HasValue)
            {
                sqlCommand.Parameters.Add("@MaVaiTroBacSi", System.Data.SqlDbType.Int).Value = maThem.Value;
            }

            return sqlCommand.ExecuteScalar();
        }
    }
}
