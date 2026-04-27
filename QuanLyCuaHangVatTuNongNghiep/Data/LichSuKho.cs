using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangVatTuNongNghiep.Data
{
    public class LichSuKho
    {
        [Key]
        public int colId { get; set; }
        
        public int SanPhamID { get; set; }
        public string LoaiGiaoDich { get; set; } = null!;
        public int SoLuong { get; set; }
        public DateTime NgayGiaoDich { get; set; }
        public string? GhiChu { get; set; }

        public virtual SanPham SanPham { get; set; } = null!;
    }
}
