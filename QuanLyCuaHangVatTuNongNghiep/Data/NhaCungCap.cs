using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangVatTuNongNghiep.Data
{
    public class NhaCungCap
    {
        [Key]
        public int Id { get; set; }
        public int NhaCungCapID { get; set; }
        
        public string TenNhaCungCap { get; set; } = null!;
        
        public string SoDienThoai { get; set; } = null!;
        
        public string? DiaChi { get; set; }
        
        public string Email { get; set; } = null!;
        
        public string? GhiChu { get; set; }
        public virtual ObservableCollectionListSource<SanPham> SanPhams { get; } = new();
        public virtual ObservableCollectionListSource<HoaDonMua> HoaDonMuas { get; } = new();
    }
}
