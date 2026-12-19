using QuanLyBenhNhan.App.Modules.PhanQuyenNguoiDung.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.App.Modules.PhanQuyenNguoiDung
{
    internal class VaiTroService
    {
        readonly VaiTroRepository _vaiTroRepository;

        public VaiTroService(VaiTroRepository vaiTroRepository)
        {
            _vaiTroRepository = vaiTroRepository;
        }

        public List<VaiTroModel> GetAll()
        {
            return _vaiTroRepository.GetAll();
        }

        public void Create(CreateVaiTroDto dto)
        {
            _vaiTroRepository.Create(dto);
        }

        public void Update(UpdateVaiTroDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.TenVaiTro))
            {
                throw new ArgumentException("Tên vai trò không được để trống");
            }

            _vaiTroRepository.Update(new UpdateVaiTroDto(dto.MaVaiTro, dto.TenVaiTro.Trim()));
        }

        public void Delete(int maVaiTro)
        {
            _vaiTroRepository.Delete(maVaiTro);
        }
    }
}
