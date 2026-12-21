using QuanLyBenhNhan.App.Common;

namespace QuanLyBenhNhan.src.App.Modules.Khoa.Dtos
{
    internal class UpdateKhoaDto
    {
        public int MaKhoa { get; set; }
        public string TenKhoa { get; set; } = null!;
        public string? MoTa { get; set; }

        public UpdateKhoaDto(int maKhoa, string tenKhoa, string? moTa)
        {
            StringValidator.NotNullOrEmpty(tenKhoa);
            StringValidator.MaxLength(tenKhoa, 100);

            MaKhoa = maKhoa;
            TenKhoa = tenKhoa.Trim();
            MoTa = moTa;
        }
    }
}
