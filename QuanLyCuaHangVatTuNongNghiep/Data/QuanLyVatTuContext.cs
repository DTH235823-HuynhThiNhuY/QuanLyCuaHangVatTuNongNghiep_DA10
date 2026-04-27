using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangVatTuNongNghiep.Data;
using System.Configuration;
namespace QuanLyCuaHangVatTuNongNghiep.Data
{
    public class QuanLyVatTuContext : DbContext
    {
        public QuanLyVatTuContext(DbContextOptions<QuanLyVatTuContext> options)
             : base(options)
        {
        }

        // Thêm constructor này cho design-time
        public QuanLyVatTuContext()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Lấy chuỗi kết nối đã khai báo trong App.config
                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["QLCHVTNNConnection"].ConnectionString;
                optionsBuilder.UseSqlServer(connectionString);
            }
        }

        // ===== DbSet =====

        public DbSet<User> Users { get; set; }

        public DbSet<KhachHang> KhachHangs { get; set; }

        public DbSet<NhaCungCap> NhaCungCaps { get; set; }

        public DbSet<LoaiSanPham> LoaiSanPhams { get; set; }

        public DbSet<SanPham> SanPhams { get; set; }

        public DbSet<NhanVien> NhanViens { get; set; }

        public DbSet<HoaDonBan> HoaDonBans { get; set; }

        public DbSet<HoaDonBan_CT> HoaDonBan_CTs { get; set; }

        public DbSet<HoaDonMua> HoaDonMuas { get; set; }

        public DbSet<HoaDonMua_CT> HoaDonMua_CTs { get; set; }

        public DbSet<KhoHang> KhoHangs { get; set; }

        public DbSet<LichSuKho> LichSuKhos { get; set; }
        public DbSet<CongNo> CongNos { get; set; }
        public DbSet<PhieuThanhToan> PhieuThanhToans { get; set; }

        



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasKey(x => x.Username);

            modelBuilder.Entity<KhachHang>()
                .HasKey(x => x.ID);

            modelBuilder.Entity<NhanVien>()
                .HasKey(x => x.ID);

            modelBuilder.Entity<LoaiSanPham>()
                .HasKey(x => x.colId);

            modelBuilder.Entity<LoaiSanPham>()
                .HasMany(x => x.SanPhams)
                .WithOne(x => x.LoaiSanPham)
                .HasForeignKey(x => x.LoaiSanPhamID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<NhaCungCap>()
                .HasKey(x => x.NhaCungCapID);

            modelBuilder.Entity<NhaCungCap>()
                .HasMany(x => x.SanPhams)
                .WithOne(x => x.NhaCungCap)
                .HasForeignKey(x => x.NhaCungCapID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<NhaCungCap>()
                .HasMany(x => x.HoaDonMuas)
                .WithOne(x => x.NhaCungCap)
                .HasForeignKey(x => x.NhaCungCapID);

            modelBuilder.Entity<SanPham>()
                .HasKey(x => x.colId);

            modelBuilder.Entity<SanPham>()
                .HasOne(x => x.LoaiSanPham)
                .WithMany(x => x.SanPhams)
                .HasForeignKey(x => x.LoaiSanPhamID);

            modelBuilder.Entity<SanPham>()
                .HasOne(x => x.NhaCungCap)
                .WithMany(x => x.SanPhams)
                .HasForeignKey(x => x.NhaCungCapID);

            modelBuilder.Entity<HoaDonBan>()
                .HasKey(x => x.colId);

            modelBuilder.Entity<HoaDonBan>()
                .HasOne(x => x.KhachHang)
                .WithMany(x => x.HoaDonBans)
                .HasForeignKey(x => x.KhachHangID);

            modelBuilder.Entity<HoaDonBan>()
                .HasOne(x => x.NhanVien)
                .WithMany(x => x.HoaDonBans)
                .HasForeignKey(x => x.NhanVienID);

            modelBuilder.Entity<HoaDonBan_CT>()
                .HasKey(x => x.colId);

            modelBuilder.Entity<HoaDonBan_CT>()
                .HasOne(x => x.HoaDonBan)
                .WithMany(x => x.HoaDonBan_CTs)
                .HasForeignKey(x => x.HoaDonID);

            modelBuilder.Entity<HoaDonBan_CT>()
                .HasOne(x => x.SanPham)
                .WithMany(x => x.HoaDonBan_CTs)
                .HasForeignKey(x => x.SanPhamID);

            modelBuilder.Entity<HoaDonMua>()
                .HasKey(x => x.HoaDonMuaID);

            modelBuilder.Entity<HoaDonMua>()
                .HasOne(x => x.NhaCungCap)
                .WithMany(x => x.HoaDonMuas)
                .HasForeignKey(x => x.NhaCungCapID);

            modelBuilder.Entity<HoaDonMua>()
                .HasOne(x => x.NhanVien)
                .WithMany(x => x.HoaDonMuas)
                .HasForeignKey(x => x.NhanVienID);

            modelBuilder.Entity<HoaDonMua_CT>()
                .HasKey(x => x.colId);

            modelBuilder.Entity<HoaDonMua_CT>()
                .HasOne(x => x.HoaDonMua)
                .WithMany(x => x.HoaDonMua_CTs)
                .HasForeignKey(x => x.HoaDonMuaID);

            modelBuilder.Entity<HoaDonMua_CT>()
                .HasOne(x => x.SanPham)
                .WithMany(x => x.HoaDonMua_CTs)
                .HasForeignKey(x => x.SanPhamID);

            modelBuilder.Entity<KhoHang>()
                .HasKey(x => x.colId);

            modelBuilder.Entity<KhoHang>()
                .HasOne(x => x.SanPham)
                .WithMany()
                .HasForeignKey(x => x.SanPhamID);

            modelBuilder.Entity<LichSuKho>()
                .HasKey(x => x.colId);

            modelBuilder.Entity<LichSuKho>()
                .HasOne(x => x.SanPham)
                .WithMany()
                .HasForeignKey(x => x.SanPhamID);

            modelBuilder.Entity<PhieuThanhToan>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<PhieuThanhToan>()
                .HasOne(x => x.HoaDonBan)
                .WithMany()
                .HasForeignKey(x => x.HoaDonID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CongNo>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<CongNo>()
                .HasOne(x => x.HoaDonBan)
                .WithOne()
                .HasForeignKey<CongNo>(x => x.HoaDonID)
                .OnDelete(DeleteBehavior.Cascade);

            
        }
    }
}
