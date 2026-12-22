using QuanLyBenhNhan.src.App.Modules.BenhNhan;

namespace QuanLyBenhNhan.Winforms.Modules.BenhNhan.ReadModels
{
    internal static class BenhNhanReadModelMapper
    {
        public static QuanLyBenhNhanReadModel ToQuanLyBenhNhanReadModel(this BenhNhanModel model) => new()
        {
            MaBenhNhan = model.MaBenhNhan,
            HoTen = model.HoTen,
            NgaySinh = model.NgaySinh,
            GioiTinh = model.GioiTinh,
            SoCCCD = model.SoCCCD,
            SoBHYT = model.SoBHYT,
            DiaChi = model.DiaChi,
            SoDienThoai = model.SoDienThoai,
            NgheNghiep = model.NgheNghiep,
            DanToc = model.DanToc,
            NguoiThanLienHe = model.NguoiThanLienHe,
            SDTNguoiThan = model.SDTNguoiThan,
            NgayTao = model.NgayTao,
            NgaySua = model.NgaySua
        };

        public static ChiTietBenhNhanReadModel ToChiTietBenhNhanReadModel(this BenhNhanModel model) => new()
        {
            MaBenhNhan = model.MaBenhNhan,
            HoTen = model.HoTen,
            NgaySinh = model.NgaySinh,
            GioiTinh = model.GioiTinh,
            SoCCCD = model.SoCCCD,
            SoBHYT = model.SoBHYT,
            DiaChi = model.DiaChi,
            SoDienThoai = model.SoDienThoai,
            NgheNghiep = model.NgheNghiep,
            DanToc = model.DanToc,
            NguoiThanLienHe = model.NguoiThanLienHe,
            SDTNguoiThan = model.SDTNguoiThan
        };

        public static ChiTietBenhNhanReadModel ToChiTietBenhNhanReadModel(this QuanLyBenhNhanReadModel model) => new()
        {
            MaBenhNhan = model.MaBenhNhan,
            HoTen = model.HoTen,
            NgaySinh = model.NgaySinh,
            GioiTinh = model.GioiTinh,
            SoCCCD = model.SoCCCD,
            SoBHYT = model.SoBHYT,
            DiaChi = model.DiaChi,
            SoDienThoai = model.SoDienThoai,
            NgheNghiep = model.NgheNghiep,
            DanToc = model.DanToc,
            NguoiThanLienHe = model.NguoiThanLienHe,
            SDTNguoiThan = model.SDTNguoiThan
        };
    }
}