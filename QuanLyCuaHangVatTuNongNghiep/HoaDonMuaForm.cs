using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangVatTuNongNghiep.Data;
using QuanLyCuaHangVatTuNongNghiep.Reports;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class HoaDonMuaForm : Form
    {
        // --- KHAI BÁO BIẾN TOÀN CỤC ---
        QuanLyVatTuContext context;
        private NhanVien currentUser; // Lưu thông tin nhân viên đang đăng nhập để phân quyền

        public HoaDonMuaForm(NhanVien user)
        {
            InitializeComponent();
            currentUser = user;

            // Đăng ký hiệu ứng hình ảnh và màu sắc cho các nút chức năng (Icon)
            StyleIcon(pcbSua); StyleIcon(pcbXoa); StyleIcon(pcbTimKiem);
            StyleIcon(pcbNhap); StyleIcon(pcbXuat); StyleIcon(pcbThoat);
            StyleIcon(pcbLapHoaDon); StyleIcon(pcbInHoaDon);
        }
        void CustomGridView()
        {
            dgvHoaDonMua.AutoGenerateColumns = false;
            dgvHoaDonMua.Columns.Clear();

            // 1. Cột STT (Chỉ để hiển thị số thứ tự ảo)
            dgvHoaDonMua.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "Mã Nhập", Width = 60 });

            // 2. Cột ID THẬT (PHẢI CÓ cột này ẩn đi để code Sửa/Xóa hoạt động)
            dgvHoaDonMua.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id_That",
                DataPropertyName = "colId", // Map đúng trường ID khóa chính trong DB
                Visible = false
            });

            dgvHoaDonMua.Columns.Add(new DataGridViewTextBoxColumn { Name = "NgayLap", DataPropertyName = "NgayLap", HeaderText = "Ngày Nhập", Width = 150 });
            dgvHoaDonMua.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenNCC", DataPropertyName = "TenNCC", HeaderText = "Nhà Cung Cấp", FillWeight = 180 });
            dgvHoaDonMua.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenNV", DataPropertyName = "TenNV", HeaderText = "Nhân Viên", Width = 130 });

            var colTongTien = new DataGridViewTextBoxColumn { Name = "TongTien", DataPropertyName = "TongTien", HeaderText = "Tổng Tiền", Width = 120 };
            colTongTien.DefaultCellStyle.Format = "N0";
            colTongTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvHoaDonMua.Columns.Add(colTongTien);

            dgvHoaDonMua.Columns.Add(new DataGridViewTextBoxColumn { Name = "GhiChu", DataPropertyName = "GhiChu", HeaderText = "Ghi Chú", FillWeight = 100 });

            // Style tổng quát
            dgvHoaDonMua.BorderStyle = BorderStyle.None;
            dgvHoaDonMua.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvHoaDonMua.BackgroundColor = Color.White;
            dgvHoaDonMua.RowHeadersVisible = false;
            dgvHoaDonMua.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDonMua.GridColor = Color.FromArgb(224, 224, 224);

            // Header xanh dương đậm
            dgvHoaDonMua.EnableHeadersVisualStyles = false;
            dgvHoaDonMua.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvHoaDonMua.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 136, 229);
            dgvHoaDonMua.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHoaDonMua.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvHoaDonMua.ColumnHeadersHeight = 40;

            // Row Style
            dgvHoaDonMua.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvHoaDonMua.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 150, 136); // Xanh Teal
            dgvHoaDonMua.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvHoaDonMua.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvHoaDonMua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Hover effect
            dgvHoaDonMua.CellMouseEnter += (s, e) => { if (e.RowIndex >= 0) dgvHoaDonMua.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(224, 247, 250); };
            dgvHoaDonMua.CellMouseLeave += (s, e) => { if (e.RowIndex >= 0) dgvHoaDonMua.Rows[e.RowIndex].DefaultCellStyle.BackColor = (e.RowIndex % 2 == 0) ? Color.White : Color.FromArgb(245, 245, 245); };
            dgvHoaDonMua.RowPostPaint -= dgvHoaDonMua_RowPostPaint;
            dgvHoaDonMua.RowPostPaint += dgvHoaDonMua_RowPostPaint;
        }
        private void HoaDonMuaForm_Load(object sender, EventArgs e)
        {
            CustomGridView(); //  Vẽ các cột hiển thị trên bảng
            PhanQuyenUI();    //  Ẩn/Hiện nút dựa trên chức vụ (Quản lý/Bán hàng/Thu ngân)
            LoadHoaDon();     //  Lấy dữ liệu từ SQL hiện lên Grid
        }

        // ================= PHÂN QUYỀN GIAO DIỆN =================
        void PhanQuyenUI()
        {
            bool isAdmin = currentUser.QuyenHan == "QuanLy";
            bool isBanHang = currentUser.QuyenHan == "BanHang";
            // Chỉ Quản lý mới được Xóa hóa đơn nhập và Import Excel
            pcbXoa.Visible = isAdmin;
            pcbNhap.Visible = isAdmin;
            // Nhân viên bán hàng không được lập hóa đơn nhập hàng (chỉ Quản lý/Kho mới làm)
            pcbXuat.Visible = !isBanHang;
            pcbLapHoaDon.Visible = !isBanHang;
        }

        // ================= LOAD =================
        void LoadHoaDon()
        {
            try
            {
                if (context != null) context.Dispose();
                context = new QuanLyVatTuContext();
                // Lấy danh sách hóa đơn mua, dùng Include để lôi thêm tên Nhân viên và Nhà cung cấp
                var data = context.HoaDonMuas
                    .Include(x => x.NhanVien)
                    .Include(x => x.NhaCungCap)
                    .AsNoTracking()
                    .OrderByDescending(x => x.NgayLap) // Mới nhất lên đầu
                    .Select(x => new
                    {
                        Id_That = x.HoaDonMuaID,// Lưu ID thật vào cột ẩn để dùng cho việc Xóa/Sửa
                        colId = x.colId,
                        NgayLap = x.NgayLap,
                        TenNV = x.NhanVien != null ? x.NhanVien.HoVaTen : "N/A",
                        TenNCC = x.NhaCungCap != null ? x.NhaCungCap.TenNhaCungCap : "Trống",
                        TongTien = x.TongTien,
                        GhiChu = x.GhiChu
                    })
                    .ToList();

                dgvHoaDonMua.DataSource = data;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }
        // ================= THÊM (LẬP HÓA ĐƠN) =================
        private void pcbLapHoaDon_Click(object sender, EventArgs e)
        {
            if (currentUser.QuyenHan == "ThuNgan") { MessageBox.Show("Thu ngân không được lập hóa đơn nhập!"); return; }
            ActiveIcon(pcbLapHoaDon);
            using (HoaDonMua_CTForm f = new HoaDonMua_CTForm(currentUser)) { f.ShowDialog(); LoadHoaDon(); }
        }

        // ================= SỬA / XEM CHI TIẾT =================
        private void pcbSua_Click(object sender, EventArgs e)
        {
            if (dgvHoaDonMua.CurrentRow == null) return;
            // Lấy ID thật từ cột ẩn
            int realId = Convert.ToInt32(dgvHoaDonMua.CurrentRow.Cells["Id_That"].Value);
            using (HoaDonMua_CTForm f = new HoaDonMua_CTForm(currentUser, realId)) { f.ShowDialog(); LoadHoaDon(); }
        }

        // Thêm sự kiện Double Click cho tiện dụng giống Form Bán
        private void dgvHoaDonMua_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int id = Convert.ToInt32(dgvHoaDonMua.Rows[e.RowIndex].Cells["colId"].Value);

            using (HoaDonMua_CTForm f = new HoaDonMua_CTForm(currentUser, id))
            {
                f.ShowDialog();
            }

            LoadHoaDon();
        }

        // ================= XÓA =================
        private void pcbXoa_Click(object sender, EventArgs e)
        {
            if (currentUser.QuyenHan != "QuanLy") { MessageBox.Show("Chỉ Quản lý mới có quyền xóa!"); return; }
            if (dgvHoaDonMua.CurrentRow == null) return;

            // 1. Lấy HoaDonMuaID (Mã thật trong DB) từ cột ẩn
            int realPK = Convert.ToInt32(dgvHoaDonMua.CurrentRow.Cells["Id_That"].Value);
            // Lấy thêm mã hiển thị để hiện thông báo cho dễ nhìn
            string maHienThi = dgvHoaDonMua.CurrentRow.Cells["colId"].Value.ToString();

            if (MessageBox.Show($"Xác nhận xóa hóa đơn nhập số {maHienThi} (Mã hệ thống: {realPK})?\nDữ liệu kho sẽ được hoàn tác!",
                "Cảnh báo quan trọng", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (var db = new QuanLyVatTuContext())
                    {
                        // 2. Tìm chính xác theo HoaDonMuaID (Khóa chính PK)
                        var hd = db.HoaDonMuas
                            .Include(x => x.HoaDonMua_CTs)
                            .FirstOrDefault(x => x.HoaDonMuaID == realPK); // SỬA TẠI ĐÂY

                        if (hd != null)
                        {
                            // 3. Hoàn kho: Trừ lại số lượng đã cộng vào kho khi nhập hàng
                            foreach (var ct in hd.HoaDonMua_CTs)
                            {
                                var sp = db.SanPhams.Find(ct.SanPhamID);
                                if (sp != null)
                                {
                                    sp.SoLuongTon -= ct.SoLuongMua; // Nhập vào thì giờ xóa đi phải trừ ra
                                }
                            }

                            // 4. Xóa hóa đơn (Bảng con CT sẽ tự động xóa nếu có Cascade, hoặc DB tự lo)
                            db.HoaDonMuas.Remove(hd);
                            db.SaveChanges();

                            MessageBox.Show("Đã xóa hóa đơn và cập nhật lại tồn kho thành công!");
                            LoadHoaDon(); // Nạp lại danh sách
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy hóa đơn này trong hệ thống!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }
        }
        // ================= TÌM KIẾM =================
        private void pcbTimKiem_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbTimKiem);

            // Xác định khoảng thời gian: 7 ngày gần đây
            DateTime tuNgay = DateTime.Today.AddDays(-7);
            DateTime denNgay = DateTime.Now;

            try
            {
                using (var db = new QuanLyVatTuContext())
                {
                    var ketQua = db.HoaDonMuas
                        .Include(x => x.NhanVien)
                        .Include(x => x.NhaCungCap)
                        .AsNoTracking()
                        .Where(x => x.NgayLap >= tuNgay && x.NgayLap <= denNgay)
                        .OrderByDescending(x => x.NgayLap)
                        .Select(x => new
                        {
                            colId = x.colId,
                            NgayLap = x.NgayLap,
                            TenNV = x.NhanVien != null ? x.NhanVien.HoVaTen : "N/A",
                            TenNCC = x.NhaCungCap != null ? x.NhaCungCap.TenNhaCungCap : "Trống",
                            TongTien = (decimal)x.TongTien,
                            GhiChu = x.GhiChu
                        })
                        .ToList();

                    if (ketQua.Count > 0)
                    {
                        dgvHoaDonMua.DataSource = ketQua;
                        MessageBox.Show($"Đã lọc được {ketQua.Count} hóa đơn trong 7 ngày qua!", "Thông báo");
                    }
                    else
                    {
                        MessageBox.Show("Không có hóa đơn nào trong 7 ngày gần đây.", "Thông báo");
                        LoadHoaDon(); // Quay lại danh sách gốc
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lọc dữ liệu: " + ex.Message);
            }
        }

        // ================= XUẤT EXCEL =================
        private void pcbXuat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXuat);

            if (currentUser.QuyenHan == "BanHang")
            {
                MessageBox.Show("Nhân viên bán hàng không có quyền Export Excel!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog save = new SaveFileDialog { Filter = "Excel|*.xlsx" };

            if (save.ShowDialog() != DialogResult.OK) return;

            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var list = context.HoaDonMuas
                        .Include(x => x.NhanVien)
                        .Include(x => x.NhaCungCap)
                        .ToList();

                    DataTable dt = new DataTable("HoaDonMua");

                    dt.Columns.Add("Id");
                    dt.Columns.Add("NgayLap");
                    dt.Columns.Add("NhanVien");
                    dt.Columns.Add("NhaCungCap");
                    dt.Columns.Add("TongTien");
                    dt.Columns.Add("GhiChu");

                    foreach (var x in list)
                    {
                        dt.Rows.Add(
                            x.colId,
                            x.NgayLap,
                            x.NhanVien?.HoVaTen,
                            x.NhaCungCap?.TenNhaCungCap,
                            x.TongTien,
                            x.GhiChu
                        );
                    }

                    var ws = wb.Worksheets.Add(dt);
                    ws.Columns().AdjustToContents();
                    wb.SaveAs(save.FileName);
                }

                MessageBox.Show("Xuất Excel thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất: " + ex.Message);
            }
        }

        // ================= NHẬP EXCEL =================
        private void pcbNhap_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbNhap);

            if (currentUser.QuyenHan != "QuanLy")
            {
                MessageBox.Show("Chỉ Quản lý mới có quyền Import Excel!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            OpenFileDialog open = new OpenFileDialog { Filter = "Excel|*.xlsx" };

            if (open.ShowDialog() != DialogResult.OK) return;

            try
            {
                using (XLWorkbook wb = new XLWorkbook(open.FileName))
                {
                    var sheet = wb.Worksheet(1);

                    foreach (var row in sheet.RowsUsed().Skip(1))
                    {
                        HoaDonMua hd = new HoaDonMua
                        {
                            NgayLap = DateTime.Parse(row.Cell(2).Value.ToString()),
                            TongTien = Convert.ToDecimal(row.Cell(5).Value),
                            GhiChu = row.Cell(6).Value.ToString()
                        };

                        context.HoaDonMuas.Add(hd);
                    }

                    context.SaveChanges();
                }

                MessageBox.Show("Import thành công!");
                LoadHoaDon();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi import: " + ex.Message);
            }
        }

        // ================= IN =================
        private void pcbInHoaDon_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem người dùng có đang chọn dòng nào không
            if (dgvHoaDonMua.CurrentRow == null || dgvHoaDonMua.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần in!", "Thông báo");
                return;
            }

            try
            {
                ActiveIcon(pcbInHoaDon);

                // 2. Lấy ID thật từ cột ẩn "Id_That" (Đã map với colId trong DB)
                // Cách này an toàn hơn dùng dynamic rất nhiều
                int maHD = Convert.ToInt32(dgvHoaDonMua.CurrentRow.Cells["Id_That"].Value);

                // 3. Mở form in với mã hóa đơn vừa lấy được
                using (frmInHoaDonMua fIn = new frmInHoaDonMua(maHD))
                {
                    fIn.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi in hóa đơn: " + ex.Message, "Lỗi hệ thống");
            }
        }

        // ================= THOÁT =================
        private void pcbThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ================= UI ICON =================
        void StyleIcon(PictureBox pcb)
        {
            pcb.Cursor = Cursors.Hand;
            pcb.SizeMode = PictureBoxSizeMode.Zoom;
            pcb.BackColor = Color.Transparent;

            pcb.MouseEnter += Pcb_MouseEnter;
            pcb.MouseLeave += Pcb_MouseLeave;
            pcb.MouseDown += Pcb_MouseDown;
            pcb.MouseUp += Pcb_MouseUp;
        }

        private void Pcb_MouseEnter(object sender, EventArgs e)
        {
            PictureBox pcb = sender as PictureBox;
            pcb.BackColor = Color.FromArgb(0, 120, 215);
            pcb.Padding = new Padding(3);
        }

        private void Pcb_MouseLeave(object sender, EventArgs e)
        {
            PictureBox pcb = sender as PictureBox;
            pcb.BackColor = Color.Transparent;
            pcb.Padding = new Padding(0);
        }

        private void Pcb_MouseDown(object sender, MouseEventArgs e)
        {
            (sender as PictureBox).BackColor = Color.FromArgb(0, 150, 136);
        }

        private void Pcb_MouseUp(object sender, MouseEventArgs e)
        {
            (sender as PictureBox).BackColor = Color.FromArgb(0, 120, 215);
        }

        void ActiveIcon(PictureBox current)
        {
            foreach (Control c in this.Controls)
                if (c is PictureBox pcb)
                    pcb.BackColor = Color.Transparent;

            current.BackColor = Color.FromArgb(0, 120, 215);
        }

        private void dgvHoaDonMua_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            // STT giảm dần
            int total = dgvHoaDonMua.Rows.Count;
            dgvHoaDonMua.Rows[e.RowIndex].Cells["colId"].Value = (total - e.RowIndex).ToString();
        }
    }
}