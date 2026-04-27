using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace QuanLyCuaHangVatTuNongNghiep.Data
{
    public class QuanLyVatTuContextFactory : IDesignTimeDbContextFactory<QuanLyVatTuContext>
    {
        public QuanLyVatTuContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<QuanLyVatTuContext>();

            // Dùng chuỗi kết nối trực tiếp để Migrations hiểu file nằm ở đâu
            optionsBuilder.UseSqlServer(
    @"Data Source=localhost;Database=QLCHVTNN;Trusted_Connection=True;TrustServerCertificate=True");

            return new QuanLyVatTuContext(optionsBuilder.Options);
        }
    }
}