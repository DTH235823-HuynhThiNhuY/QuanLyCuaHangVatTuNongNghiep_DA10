using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangVatTuNongNghiep.Data
{
    public class DanhSachSanPham
    {
        public int ID { get; set; }
        public string TenSanPham { get; set; }
        public string LoaiSanPham { get; set; }   
        public string DonViTinh { get; set; }
        public string NhaCungCap { get; set; }    
        public int SoLuongTon { get; set; }
        public decimal GiaNhap { get; set; }
        public decimal GiaBan { get; set; }
        public DateTime? HanSuDung { get; set; }
        public string HinhAnh { get; set; }
        public Image AnhHienThi { get; set; }
    }
}
