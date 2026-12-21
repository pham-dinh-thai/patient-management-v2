using QuanLyBenhNhan.App.Common;
using System;

namespace QuanLyBenhNhan.src.App.Modules.LoaiDoiTuongThanhToan.Dtos
{
    internal class UpdateLoaiDoiTuongThanhToanDto
    {
        public int MaLoai { get; set; }
        public string TenLoai { get; set; } = null!;
        public decimal TyLeHuong { get; set; }
        public bool LaBHYT { get; set; }
        public string? MoTa { get; set; }

        public UpdateLoaiDoiTuongThanhToanDto(int maLoai, string tenLoai, decimal tyLeHuong, bool laBHYT, string? moTa)
        {
            if (maLoai <= 0)
            {
                throw new ArgumentException("Loại đối tượng thanh toán không hợp lệ");
            }

            StringValidator.NotNullOrEmpty(tenLoai);
            StringValidator.MaxLength(tenLoai, 200);

            if (tyLeHuong < 0 || tyLeHuong > 1)
            {
                throw new ArgumentException("Tỷ lệ hưởng phải từ 0 đến 1");
            }

            if (moTa is not null)
            {
                StringValidator.MaxLength(moTa, 500);
            }

            MaLoai = maLoai;
            TenLoai = tenLoai.Trim();
            TyLeHuong = tyLeHuong;
            LaBHYT = laBHYT;
            MoTa = string.IsNullOrWhiteSpace(moTa) ? null : moTa.Trim();
        }
    }
}
