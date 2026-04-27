using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangVatTuNongNghiep.Data
{
    public class CongNo
    {
        [Key]
        public int Id { get; set; }

        
        public int HoaDonID { get; set; }
        public virtual HoaDonBan HoaDonBan { get; set; } = null!;

       
        public decimal TongTien { get; set; }

       
        public decimal DaThanhToan { get; set; }

        
        public decimal ConNo { get; set; }

        
        public DateTime NgayPhatSinh { get; set; } = DateTime.Now;

        public string? GhiChu { get; set; }
        public int? PhieuThanhToanId { get; set; }
        public PhieuThanhToan? PhieuThanhToan { get; set; }
    }
}
