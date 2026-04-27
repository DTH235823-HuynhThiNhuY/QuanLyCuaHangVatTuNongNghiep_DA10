using QuanLyCuaHangVatTuNongNghiep.Data;

namespace QuanLyCuaHangVatTuNongNghiep
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                using (var context = new QuanLyVatTuContext())
                {
                    if (!context.NhanViens.Any())
                    {
                        var admin = new NhanVien
                        {
                            HoVaTen = "Admin",
                            DienThoai = "012345678",
                            DiaChi = "System",
                            TenDangNhap = "admin",
                            MatKhau = BCrypt.Net.BCrypt.HashPassword("123456"),
                            QuyenHan = "QuanLy",
                        };

                        context.NhanViens.Add(admin);
                        context.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("L?i k?t n?i DB: " + ex.Message);
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new DangNhapForm());
        }

    }
}