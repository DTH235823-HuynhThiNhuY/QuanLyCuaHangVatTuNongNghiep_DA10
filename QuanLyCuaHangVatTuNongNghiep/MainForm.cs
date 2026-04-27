using QuanLyCuaHangVatTuNongNghiep.Data;
using QuanLyCuaHangVatTuNongNghiep.Reports;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class MainForm : Form
    {
        // --- KHAI BÁO CÁC PANEL CHỨA GIAO DIỆN---
        Panel pnlSidebar; // Thanh menu bên trái
        Panel pnlHeader; // Thanh tiêu đề phía trên (chứa hệ thống, user)
        Panel pnlMain; // Vùng trung tâm hiển thị các form con

        // --- BIẾN ĐIỀU KHIỂN---
        Form currentForm = null;// Lưu trữ form đang mở hiển thị để đóng lại khi mở form mới
        Button currentBtn = null;// Lưu nút menu đang được nhấn(để đổi màu làm nổi bật)
        private NhanVien currentUser;// Thông tin nhân viên đã đăng nhập thành công

        // Khai báo các nút bấm menu để có thể truy cập toàn cục trong class(phục vụ phân quyền)
        Button btnDashboard, btnNhanVien, btnKhachHang, btnNhaCungCap;
        Button btnSanPham, btnLoaiSanPham, btnKhoHang, btnLichSuKho;
        Button btnHoaDonMua, btnHoaDonBan, btnCongNo, btnThanhToan, btnDangXuat;
        Button btnTroGiup;

        public MainForm(NhanVien nv)
        {
            InitializeComponent();
            currentUser = nv;// Nhận dữ liệu nhân viên từ form Đăng nhập truyền sang
            // Đăng ký các sự kiện cơ bản của form chính
            this.Load += MainForm_Load;
            this.WindowState = FormWindowState.Maximized;// luôn mở toàn màn hình
            this.FormBorderStyle = FormBorderStyle.None;// Bỏ thanh tiêu đề mặc định
            this.FormClosed += MainForm_FormClosed;// thoát toàn bộ ứng dụng khi đóng form 
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            TaoLayout();// Vẽ khung (3 panel chính)
            TaoHeader();// Vẽ thanh trên cùng(tên phần mềm, user)
            TaoSidebar(); // Vẽ danh sách menu bên trái
            PhanQuyen();  // Kiểm tra user là ai để ẩn/hiện menu tương ứng

            // Mặc định mở Dashboard khi vừa đăng nhập
            btnDashboard.PerformClick();
        }

        // ================== PHÂN QUYỀN (RBAC) ==================
        void PhanQuyen()
        {
            // Kiểm tra thuộc tính QuyenHan của nhân viên đang đăng nhập
            if (currentUser.QuyenHan == "BanHang")
            {
                // Bán hàng: Không xem Nhân sự, Nhà cung cấp, Lịch sử kho chi tiết
                btnNhanVien.Visible = false;
                btnNhaCungCap.Visible = false;
                btnLichSuKho.Visible = false;
            }
            else if (currentUser.QuyenHan == "ThuNgan")
            {
                // Thu ngân: Trực quầy, chỉ quan tâm Khách hàng, Hóa đơn, Công nợ, Thanh toán
                btnNhanVien.Visible = false;
                btnNhaCungCap.Visible = false;
                btnSanPham.Visible = false;
                btnLoaiSanPham.Visible = false;
                btnKhoHang.Visible = false;
                btnLichSuKho.Visible = false;
                btnHoaDonMua.Visible = false;
            }
            // Quản lý: Thấy tất cả (Không cần ẩn gì thêm)
        }

        // ================== LAYOUT ==================
        void TaoLayout()
        {
            pnlSidebar = new Panel()
            {
                Width = 240,
                Dock = DockStyle.Left,
                BackColor = Color.FromArgb(33, 43, 54)
            };

            pnlHeader = new Panel()
            {
                Height = 60,
                Dock = DockStyle.Top,
                BackColor = Color.White
            };

            pnlMain = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 246, 250) // Màu nền xám nhạt hiện đại
            };

            this.Controls.Add(pnlMain);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlSidebar);
        }

        // ================== HEADER ==================
        void TaoHeader()
        {
            Label lblTitle = new Label()
            {
                Text = "HỆ THỐNG QUẢN LÝ VẬT TƯ NÔNG NGHIỆP",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 43, 54),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Button btnClose = new Button()
            {
                Text = "✕",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Dock = DockStyle.Right,
                Width = 60,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(231, 76, 60), // Đỏ
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();

            Label lblUser = new Label()
            {
                Text = $"👤 {currentUser.HoVaTen} ({currentUser.QuyenHan})",
                Dock = DockStyle.Left,
                Width = 250,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 120, 215),
                Padding = new Padding(15, 0, 0, 0)
            };

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblUser);
            pnlHeader.Controls.Add(btnClose);

            // Đổ bóng nhẹ cho header (Tạo line dưới)
            Panel pnlLine = new Panel() { Height = 1, Dock = DockStyle.Bottom, BackColor = Color.LightGray };
            pnlHeader.Controls.Add(pnlLine);
        }

        // ================== SIDEBAR ==================
        void TaoSidebar()
        {
            // Thêm Logo ở trên cùng Sidebar
            Label lblLogo = new Label()
            {
                Text = "🌿 AGRI STORE",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 80,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlSidebar.Controls.Add(lblLogo);

            // Khởi tạo các nút Menu
            // Lưu ý: Control.Add(Dock.Top) sẽ đẩy các nút thêm sau xuống dưới
            btnDashboard = TaoMenu("📊 Dashboard", () => MoDashboard());
            // Thêm vào trong hàm TaoSidebar(), bên dưới nút btnCongNo
            btnNhanVien = TaoMenu("👥 Quản lý nhân viên", () => MoForm(new NhanVienForm(currentUser)));
            btnKhachHang = TaoMenu("🤝 Khách hàng", () => MoForm(new KhachHangForm(currentUser)));
            btnNhaCungCap = TaoMenu("🏢 Nhà cung cấp", () => MoForm(new NhaCungCapForm(currentUser)));
            btnLoaiSanPham = TaoMenu("📑 Loại sản phẩm", () => MoForm(new LoaiSanPhamForm(currentUser)));
            btnSanPham = TaoMenu("📦 Sản phẩm", () => MoForm(new SanPhamForm(currentUser)));
            btnKhoHang = TaoMenu("🏠 Tồn kho", () => MoForm(new KhoHangForm(currentUser)));
            btnLichSuKho = TaoMenu("⏳ Lịch sử kho", () => MoForm(new LichSuKhoForm(currentUser)));
            btnHoaDonMua = TaoMenu("📥 Nhập hàng (Mua)", () => MoForm(new HoaDonMuaForm(currentUser)));
            btnHoaDonBan = TaoMenu("📤 Bán hàng (Xuất)", () => MoForm(new HoaDonBanForm(currentUser)));
            btnCongNo = TaoMenu("📒 Công nợ", () => MoForm(new CongNoForm(currentUser)));
            btnThanhToan = TaoMenu("💳 Phiếu thanh toán", () => MoForm(new PhieuThanhToanForm(currentUser)));
            btnTroGiup = TaoMenu("❓ Trợ giúp & Hướng dẫn", () => MoHuongDan());
            btnDangXuat = TaoMenu("🚪 Đăng xuất", () => this.Close());
            btnDangXuat.Dock = DockStyle.Bottom; // Neo nút đăng xuất xuống đáy
        }

        Button TaoMenu(string text, Action clickAction)
        {
            Button btn = new Button()
            {
                Text = "  " + text,
                Dock = DockStyle.Top,
                Height = 50,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.WhiteSmoke,
                BackColor = Color.FromArgb(33, 43, 54),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Cursor = Cursors.Hand,
                Padding = new Padding(15, 0, 0, 0)
            };

            btn.FlatAppearance.BorderSize = 0;

            // Sự kiện Click
            btn.Click += (s, e) =>
            {
                // Reset màu nút cũ
                if (currentBtn != null)
                {
                    currentBtn.BackColor = Color.FromArgb(33, 43, 54);
                    currentBtn.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                }

                // Cập nhật màu nút mới (Active)
                currentBtn = btn;
                currentBtn.BackColor = Color.FromArgb(0, 120, 215);
                currentBtn.Font = new Font("Segoe UI", 10, FontStyle.Bold);

                // Thực thi mở form
                clickAction();
            };

            // Hover effects
            btn.MouseEnter += (s, e) => { if (currentBtn != btn) btn.BackColor = Color.FromArgb(44, 62, 80); };
            btn.MouseLeave += (s, e) => { if (currentBtn != btn) btn.BackColor = Color.FromArgb(33, 43, 54); };

            pnlSidebar.Controls.Add(btn);
            btn.BringToFront(); // Đảm bảo thứ tự hiển thị đúng từ trên xuống
            return btn;
        }

        // ================== MỞ FORM CON ==================
        void MoForm(Form f)
        {
            // Nếu đang có Form con mở, phải đóng và giải phóng bộ nhớ (Dispose) trước khi mở cái mới
            if (currentForm != null)
            {
                currentForm.Close();
                currentForm.Dispose();
            }

            currentForm = f;
            f.TopLevel = false;//Để Form con có thể chui vào Panel
            f.FormBorderStyle = FormBorderStyle.None;// Bỏ khung viền Form con
            f.Dock = DockStyle.Fill;// Bỏ khung viền Form con

            pnlMain.Controls.Clear();// Xóa sạch các Label/Nút cũ trong Panel
            pnlMain.Controls.Add(f);// Xóa sạch các Label/Nút cũ trong Panel
            f.Show();// Hiển thị
        }

        // ================== DASHBOARD ==================
        void MoDashboard()
        {
            // Kiểm tra nếu đang có một Form con khác mở thì phải đóng và giải phóng bộ nhớ
            if (currentForm != null)
            {
                currentForm.Close();
                currentForm.Dispose();
                currentForm = null;
            }
            // Xóa tất cả các điều khiển (nút, label,...) đang có trên Panel chính để vẽ giao diện mới
            pnlMain.Controls.Clear();
            // 1. Tạo Tiêu đề khu vực báo cáo
            Label lblReport = new Label()
            {
                Text = "BÁO CÁO CHI TIẾT",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(30, 20), // Tọa độ Y=20 giúp đẩy chữ lên sát trên cùng
                ForeColor = Color.FromArgb(127, 140, 141)
            };
            pnlMain.Controls.Add(lblReport);

            // 2. Tạo một khung chứa (FlowLayoutPanel) giúp các nút bấm tự động sắp xếp hàng ngang/dọc
            FlowLayoutPanel flReports = new FlowLayoutPanel()
            {
                Location = new Point(30, 60),// Nằm ngay dưới Label tiêu đề
                Size = new Size(pnlMain.Width - 60, 250),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,// Co giãn theo chiều rộng Form
            };

            // Tạo Nút Thống kê Doanh thu bằng hàm TaoNutBaoCao
            Button btnTkDoanhThu = TaoNutBaoCao("Thống kê Doanh thu", "Xem biểu đồ tăng trưởng doanh số", Color.FromArgb(46, 204, 113));
            // Khi click nút này, sẽ đóng Dashboard và mở Form Thống kê doanh thu vào pnlMain
            btnTkDoanhThu.Click += (s, e) => MoForm(new frmThongKeDoanhThu(currentUser)); // Gọi Form của bạn
            // Tạo Nút Thống kê Sản phẩm
            Button btnTkSanPham = TaoNutBaoCao("Thống kê Sản phẩm", "Xem danh sách sản phẩm bán chạy", Color.FromArgb(155, 89, 182));
            btnTkSanPham.Click += (s, e) => MoForm(new frmThongKeSanPham(currentUser)); // Gọi Form của bạn
            // Đưa các nút vào khung chứa FlowLayoutPanel
            flReports.Controls.Add(btnTkDoanhThu);
            flReports.Controls.Add(btnTkSanPham);
            // Đưa khung chứa vào Panel chính của ứng dụng
            pnlMain.Controls.Add(flReports);
        }
        // ================== HÀM HIỂN THỊ HƯỚNG DẪN SỬ DỤNG ==================
        void MoHuongDan()
        {
            //dọn dẹp Form con đang mở nếu có
            if (currentForm != null)
            {
                currentForm.Close();
                currentForm.Dispose();
                currentForm = null;
            }

            pnlMain.Controls.Clear();

            // 1. Tiêu đề chính
            Label lblHelpTitle = new Label()
            {
                Text = "HƯỚNG DẪN SỬ DỤNG HỆ THỐNG",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 120, 215),
                AutoSize = true,
                Location = new Point(30, 20)
            };
            pnlMain.Controls.Add(lblHelpTitle);

            // Tạo FlowLayoutPanel với FlowDirection = TopDown để các mục hướng dẫn xếp chồng từ trên xuống
            FlowLayoutPanel flpContent = new FlowLayoutPanel()
            {
                Location = new Point(30, 70),
                Size = new Size(pnlMain.Width - 60, pnlMain.Height - 100),
                AutoScroll = true,// Tự động hiện thanh cuộn nếu nội dung quá dài
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,// Không cho phép nhảy sang cột mới
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };

            // Thêm các "Thẻ hướng dẫn" vào danh sách
            flpContent.Controls.Add(TaoMucHuongDan("🛒 QUY TRÌNH BÁN HÀNG",
                "- Bước 1: Vào mục 'Bán hàng (Xuất)'.\n" +
                "- Bước 2: Chọn khách hàng và thêm sản phẩm vào danh sách.\n" +
                "- Bước 3: Nhấn 'Xác nhận' để lưu hóa đơn và tự động trừ tồn kho."));

            flpContent.Controls.Add(TaoMucHuongDan("📦 QUY TRÌNH NHẬP HÀNG",
                "- Bước 1: Vào mục 'Nhập hàng (Mua)'.\n" +
                "- Bước 2: Chọn Nhà cung cấp và nhập số lượng, giá vốn.\n" +
                "- Bước 3: Sau khi lưu, số lượng tồn kho sẽ tự động tăng lên."));

            flpContent.Controls.Add(TaoMucHuongDan("💰 QUẢN LÝ CÔNG NỢ",
                "- Hệ thống tự động ghi nợ khi khách hàng chưa thanh toán hết hóa đơn.\n" +
                "- Vào mục 'Công nợ' để theo dõi danh sách chủ nợ/khách nợ.\n" +
                "- Sử dụng 'Phiếu thanh toán' để trừ nợ cho khách."));

            flpContent.Controls.Add(TaoMucHuongDan("📞 LIÊN HỆ KỸ THUẬT",
                "- Khi gặp lỗi hệ thống, vui lòng chụp màn hình lỗi.\n" +
                "- Hotline hỗ trợ: 0123.456.789 (Như Ý).\n" +
                "- Email: support@agristore.vn"));

            pnlMain.Controls.Add(flpContent);
        }

        // --- HÀM HỖ TRỢ VẼ MỘT MỤC HƯỚNG DẪN (CARD HELP) ---
        Panel TaoMucHuongDan(string title, string content)
        {
            Panel pnl = new Panel()
            {
                Width = pnlMain.Width - 100,// Chiều rộng linh hoạt theo Form chính
                AutoSize = true,// Tự động dãn chiều cao theo độ dài của văn bản
                BackColor = Color.White,
                Padding = new Padding(15),
                Margin = new Padding(0, 0, 0, 20)
            };
            // Tiêu đề của mục hướng dẫn
            Label lblT = new Label()
            {
                Text = title,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true,
                Location = new Point(15, 10)
            };
            // Nội dung chi tiết của mục hướng dẫn
            Label lblC = new Label()
            {
                Text = content,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(127, 140, 141),
                AutoSize = true,
                Location = new Point(15, 40),
                MaximumSize = new Size(pnl.Width - 30, 0)
            };

            pnl.Controls.Add(lblT);
            pnl.Controls.Add(lblC);

            // Vạch trang trí bên trái
            Panel line = new Panel() { Dock = DockStyle.Left, Width = 4, BackColor = Color.FromArgb(46, 204, 113) };
            pnl.Controls.Add(line);

            return pnl;
        }
        // ================== HÀM TẠO NÚT BÁO CÁO LỚN (DÙNG TRONG DASHBOARD) ==================
        // Hàm này giúp tạo ra các nút bấm có kích thước lớn, chứa cả tiêu đề và mô tả chi tiết
        Button TaoNutBaoCao(string title, string desc, Color color)
        {
            Button btn = new Button()
            {
                Width = 300,  // Độ rộng nút
                Height = 120, // Chiều cao nút (đủ rộng để chứa 2 dòng chữ)
                // Chèn tiêu đề và mô tả, xuống hàng bằng cặp ký tự \n\n
                Text = title + "\n\n" + desc,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat, // Chế độ phẳng hiện đại
                BackColor = color,         // Màu nền của nút (truyền vào từ tham số)
                ForeColor = Color.White,    // Màu chữ luôn là trắng cho nổi bật
                TextAlign = ContentAlignment.MiddleCenter, // Chữ nằm giữa nút
                Margin = new Padding(0, 0, 20, 20), // Khoảng cách với các nút xung quanh
                Cursor = Cursors.Hand       // Đổi trỏ chuột thành hình bàn tay khi rà vào
            };

            // Loại bỏ đường viền mặc định của Button để giao diện trông mượt hơn
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
        // ================== HÀM TẠO THẺ THÔNG TIN (INFO CARD) ==================
        // Thẻ này dùng để hiện các con số như "Tổng doanh thu", "Số khách hàng"...
        Panel TaoCard(string title, string value, Color stripColor)
        {
            // Tạo khung chứa Card (Panel trắng)
            Panel card = new Panel()
            {
                Width = 250,
                Height = 120,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 20, 20)
            };

            // Tạo vạch màu trang trí ở mép trái (tạo điểm nhấn thẩm mỹ cho thẻ)
            Panel strip = new Panel()
            {
                Width = 5,
                Dock = DockStyle.Left,
                BackColor = stripColor // Màu sắc vạch tùy biến (Xanh, đỏ, vàng...)
            };

            // Nhãn tiêu đề nhỏ phía trên (ví dụ: TỔNG DOANH THU)
            Label lblTitle = new Label()
            {
                Text = title.ToUpper(), // Luôn viết hoa tiêu đề cho chuyên nghiệp
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.Gray, // Màu xám nhẹ cho tiêu đề phụ
                Location = new Point(20, 20),
                AutoSize = true
            };

            // Nhãn hiển thị con số chính (ví dụ: 100,000,000đ)
            Label lblValue = new Label()
            {
                Text = value,
                Font = new Font("Segoe UI", 20, FontStyle.Bold), // Chữ to, đậm để làm nổi bật số liệu
                ForeColor = Color.FromArgb(33, 43, 54), // Màu xanh đen đậm
                Location = new Point(20, 50),
                AutoSize = true
            };

            // Đưa tất cả các thành phần vào Panel Card
            card.Controls.Add(lblTitle);
            card.Controls.Add(lblValue);
            card.Controls.Add(strip);

            return card;
        }

        // ================== SỰ KIỆN KHI ĐÓNG FORM CHÍNH ==================
        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Đảm bảo khi Form chính đóng lại, toàn bộ tiến trình ứng dụng sẽ thoát hẳn 
            // tránh tình trạng app chạy ngầm trong Task Manager
            Application.Exit();
        }
    }
}