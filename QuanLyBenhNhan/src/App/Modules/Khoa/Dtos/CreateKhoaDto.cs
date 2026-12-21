using QuanLyBenhNhan.App.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.src.App.Modules.Khoa.Dtos
{
    internal class CreateKhoaDto
    {
        public string TenKhoa { get; set; } = null!;
        public string? MoTa { get; set; }

        public CreateKhoaDto(string tenKhoa, string? moTa)
        {
            StringValidator.NotNullOrEmpty(tenKhoa);
            StringValidator.MaxLength(tenKhoa, 100);

            TenKhoa = tenKhoa;
            MoTa = moTa;
        }
    }
}
