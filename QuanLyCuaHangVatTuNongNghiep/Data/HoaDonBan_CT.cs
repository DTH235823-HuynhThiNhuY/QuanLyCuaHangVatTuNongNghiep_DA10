using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangVatTuNongNghiep.Data
{
    public class HoaDonBan_CT
    {
        [Key]
        public int colId { get; set; }
        public int HoaDonID { get; set; }
        public int SanPhamID { get; set; }
        public int SoLuongBan { get; set; }
        public decimal DonGiaBan { get; set; }
        

        public virtual HoaDonBan HoaDonBan { get; set; } = null!;
        public virtual SanPham SanPham { get; set; } = null!;
        [NotMapped]
        public class DanhSachHoaDon_ChiTiet
        {
            public int colId { get; set; }
            public int HoaDonID { get; set; }
            public int SanPhamID { get; set; }

            public string TenSanPham { get; set; }

            public int SoLuongBan { get; set; }        
            public decimal DonGiaBan { get; set; }     
            public decimal ThanhTien { get; set; }     
        }
    }
}
