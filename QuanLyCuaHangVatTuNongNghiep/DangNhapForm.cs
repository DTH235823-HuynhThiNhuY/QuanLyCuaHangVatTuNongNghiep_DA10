using QuanLyCuaHangVatTuNongNghiep.Data;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using BC = BCrypt.Net.BCrypt;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class DangNhapForm : Form
    {
        // Khởi tạo context ngay tại đây hoặc trong Constructor
        QuanLyVatTuContext context = new QuanLyVatTuContext();

        public DangNhapForm()
        {
            InitializeComponent();
            txtPassWord.UseSystemPasswordChar = true;
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string password = txtPassWord.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 1. Tìm nhân viên (Sử dụng ToLower để tránh lỗi hoa thường khi đăng nhập)
                var nv = context.NhanViens.FirstOrDefault(x => x.TenDangNhap.ToLower() == username.ToLower());

                if (nv == null)
                {
                    MessageBox.Show("Tài khoản không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 2. Kiểm tra mật khẩu
                if (!BC.Verify(password, nv.MatKhau))
                {
                    MessageBox.Show("Mật khẩu không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 3. Lưu thông tin vào AuthHelper (Đã thêm hàm Login ở trên)
                AuthHelper.Login(nv);

                // 4. Mở MainForm
                MainForm main = new MainForm(nv);
                main.Show();

                // Ẩn form đăng nhập và thoát ứng dụng khi đóng main
                main.FormClosed += (s, args) => Application.Exit();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DangNhapForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Tự động tạo tài khoản admin mẫu nếu DB trống
                if (!context.NhanViens.Any(x => x.TenDangNhap == "admin1"))
                {
                    NhanVien admin = new NhanVien
                    {
                        HoVaTen = "Admin Hệ Thống",
                        TenDangNhap = "admin1",
                        DienThoai = "0123456789",
                        DiaChi = "Hệ thống",
                        MatKhau = BC.HashPassword("1234"), // Mật khẩu mặc định là 123
                        QuyenHan = "Quản lý",
                        LoaiNhanVien = "Quản lý"
                    };

                    context.NhanViens.Add(admin);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                // Không hiện thông báo lỗi ở đây để tránh làm phiền người dùng lúc mở app, 
                // chỉ log nếu cần thiết.
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtPassWord_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnDangNhap_Click(sender, e);
            }
        }

        private void chkHienMatKhau_CheckedChanged_1(object sender, EventArgs e)
        {
            txtPassWord.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }
    }
}