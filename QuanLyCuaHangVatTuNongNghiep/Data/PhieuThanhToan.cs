using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangVatTuNongNghiep.Data
{
    public class PhieuThanhToan
    {
        [Key]
        public int Id { get; set; }

        public int HoaDonID { get; set; }
        public virtual HoaDonBan HoaDonBan { get; set; } = null!;

        public DateTime NgayThanhToan { get; set; }
        public decimal SoTien { get; set; }

        public string PhuongThuc { get; set; } = null!;
        public string TrangThai { get; set; } = null!;
    }
}
