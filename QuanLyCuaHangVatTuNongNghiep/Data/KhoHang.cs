using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangVatTuNongNghiep.Data
{
    public class KhoHang
    {
        [Key]
        public int colId { get; set; }
        public int SanPhamID { get; set; }
        public int SoLuongTon { get; set; }
        public DateTime NgayCapNhat { get; set; }

        public virtual SanPham SanPham { get; set; } = null!;
    }
}
