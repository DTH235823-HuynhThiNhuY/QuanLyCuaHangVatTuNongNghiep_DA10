using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangVatTuNongNghiep.Data
{
    public class HoaDonMua_CT
    {
        [Key]
        public int colId { get; set; }
        public int HoaDonMuaID { get; set; }
        public int SanPhamID { get; set; }
        public int SoLuongMua { get; set; }
        public decimal DonGiaMua { get; set; }
        public decimal ThanhTien { get; set; }

        public virtual HoaDonMua HoaDonMua { get; set; } = null!;
        public virtual SanPham SanPham { get; set; } = null!;

        [NotMapped]
        public class DanhSachHoaDonMua_ChiTiet
        {
            public int colId { get; set; }

            public int HoaDonMuaID { get; set; }

            public int SanPhamID { get; set; }
            public string TenSanPham { get; set; }

            public int SoLuongMua { get; set; }
            public decimal DonGiaMua { get; set; }

            public decimal ThanhTien { get; set; }
        }
    }
}

