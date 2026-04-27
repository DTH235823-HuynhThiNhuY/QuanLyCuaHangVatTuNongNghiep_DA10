using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangVatTuNongNghiep.Data
{
    public class LoaiSanPham
    {
        [Key]
        public int colId { get; set; }
        
        public string TenLoai { get; set; } = null!;
     
        public virtual ObservableCollectionListSource<SanPham> SanPhams { get; } = new();
    }
}
