using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCuaHangVatTuNongNghiep.Data
{
    public class SanPham
    {
        [Key]
        public int colId { get; set; }
        
        public string TenSanPham { get; set; } = null!;
        
        public int LoaiSanPhamID { get; set; }
        public string DonViTinh { get; set; } = null!;

        [Column(TypeName = "decimal(18, 0)")]
        public decimal GiaNhap { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        public decimal GiaBan { get; set; }
        public DateTime? HanSuDung { get; set; }
        public string? HinhAnh { get; set; }
        public int NhaCungCapID { get; set; }
        public int SoLuongTon { get; set; }

        public virtual LoaiSanPham LoaiSanPham { get; set; } = null!;
        public virtual NhaCungCap NhaCungCap { get; set; } = null!;
        public virtual ObservableCollectionListSource<HoaDonBan_CT> HoaDonBan_CTs { get; } = new();
        public virtual ObservableCollectionListSource<HoaDonMua_CT> HoaDonMua_CTs { get; } = new();

        
    }
}
