using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangVatTuNongNghiep.Data
{
    public class NhanVien
    {
        [Key]
        public int ID { get; set; }
        public string? HoVaTen { get; set; }
        public string? DienThoai { get; set; }
        public string? DiaChi { get; set; }
        public string? TenDangNhap { get; set; }
        public string? MatKhau { get; set; }
        public string QuyenHan { get; set; }
        public string LoaiNhanVien { get; set; } = "BanHang";

        public virtual ObservableCollectionListSource<HoaDonBan> HoaDonBans { get; } = new();
        public virtual ObservableCollectionListSource<HoaDonMua> HoaDonMuas { get; } = new();
    }
}
