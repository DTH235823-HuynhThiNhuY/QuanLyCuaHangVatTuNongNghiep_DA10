using ClosedXML.Excel;
using QuanLyCuaHangVatTuNongNghiep.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class KhoHangForm : Form
    {
        // --- KHAI BÁO BIẾN TOÀN CỤC ---
        QuanLyVatTuContext context;
        BindingSource bindingSource = new BindingSource(); // Lớp trung gian kết nối dữ liệu và Grid
        private NhanVien currentUser; // Lưu thông tin nhân viên đăng nhập để phân quyền

        bool xuLyThem = false;    // Cờ đánh dấu đang thêm mới
        int id = 0;               // Lưu ID bản ghi kho đang chọn
        bool dangChinhSua = false;// Cờ đánh dấu trạng thái đang sửa (khóa click dòng khác)
        bool dangTimKiem = false; // Cờ đánh dấu trạng thái tìm kiếm

        public KhoHangForm(NhanVien user)
        {
            InitializeComponent();
            currentUser = user;

            // Thiết lập hiệu ứng màu sắc và trỏ chuột cho các nút Icon
            StyleIcon(pcbThem); StyleIcon(pcbSua); StyleIcon(pcbXoa);
            StyleIcon(pcbLuu); StyleIcon(pcbTimKiem); StyleIcon(pcbNhap);
            StyleIcon(pcbXuat); StyleIcon(pcbThoat); StyleIcon(pcbHuyBo);
        }

        private void KhoHang_Load(object sender, EventArgs e)
        {
            CustomGridView(); // Vẽ các cột cho bảng (Tên SP, SL, Ngày cập nhật)
            LoadComboBox();   // Đổ danh sách Sản phẩm vào ComboBox để chọn
            LoadData();       // Lấy dữ liệu thực tế từ SQL hiện lên Grid
            ToggleEdit(false);// Khóa các ô nhập liệu lúc mới mở
            PhanQuyenUI();    // Kiểm tra quyền Admin/Nhân viên để ẩn hiện nút
        }

        // ================= GIAO DIỆN DATAGRIDVIEW CHUẨN =================
        void CustomGridView()
        {
            dgvKhoHang.AutoGenerateColumns = false;
            dgvKhoHang.Columns.Clear();

            // 1. CỘT STT ẢO
            dgvKhoHang.Columns.Add(new DataGridViewTextBoxColumn { Name = "STT", HeaderText = "Mã kho", Width = 50, ReadOnly = true });

            // 2. CỘT ID THẬT (ẨN) - Map với cột "Id" trong DataTable
            dgvKhoHang.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id_That", DataPropertyName = "Id", Visible = false });

            dgvKhoHang.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenSanPham", DataPropertyName = "TenSanPham", HeaderText = "Tên Sản Phẩm", FillWeight = 200 });
            dgvKhoHang.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoLuongTon", DataPropertyName = "SoLuongTon", HeaderText = "Số Lượng", Width = 120 });
            dgvKhoHang.Columns.Add(new DataGridViewTextBoxColumn { Name = "NgayCapNhat", DataPropertyName = "NgayCapNhat", HeaderText = "Ngày Cập Nhật", Width = 180 });

            dgvKhoHang.BorderStyle = BorderStyle.None;
            dgvKhoHang.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvKhoHang.BackgroundColor = Color.White;
            dgvKhoHang.RowHeadersVisible = false;
            dgvKhoHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhoHang.GridColor = Color.FromArgb(224, 224, 224);

            dgvKhoHang.EnableHeadersVisualStyles = false;
            dgvKhoHang.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvKhoHang.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 136, 229); // Xanh dương
            dgvKhoHang.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvKhoHang.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvKhoHang.ColumnHeadersHeight = 40;

            dgvKhoHang.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvKhoHang.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 150, 136); // Xanh Teal
            dgvKhoHang.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvKhoHang.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvKhoHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvKhoHang.Columns["Id_That"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Hiệu ứng Hover
            dgvKhoHang.CellMouseEnter += (s, e) => { if (e.RowIndex >= 0) dgvKhoHang.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(224, 247, 250); };
            dgvKhoHang.CellMouseLeave += (s, e) => { if (e.RowIndex >= 0) dgvKhoHang.Rows[e.RowIndex].DefaultCellStyle.BackColor = (e.RowIndex % 2 == 0) ? Color.White : Color.FromArgb(245, 245, 245); };
        }

        void LoadComboBox()
        {
            using (var db = new QuanLyVatTuContext())
            {
                cboSanPham.DataSource = db.SanPhams.AsNoTracking().ToList();
                cboSanPham.DisplayMember = "TenSanPham";
                cboSanPham.ValueMember = "colId";
                cboSanPham.SelectedIndex = -1;
            }
        }

        void LoadData()
        {
            try
            {
                if (context != null) context.Dispose();
                context = new QuanLyVatTuContext();
                // Lấy dữ liệu kho hàng, lôi thêm thông tin Sản phẩm (Include) và sắp xếp ngày mới nhất lên trên
                var data = context.KhoHangs.Include(k => k.SanPham)
                    .OrderByDescending(k => k.NgayCapNhat).ToList();

                // KHỞI TẠO DATATABLE ảo
                DataTable dt = new DataTable();
                dt.Columns.Add("Id", typeof(int));
                dt.Columns.Add("TenSanPham", typeof(string));
                dt.Columns.Add("SoLuongTon", typeof(int));
                dt.Columns.Add("NgayCapNhat", typeof(DateTime));

                foreach (var k in data)
                {
                    dt.Rows.Add(k.colId, k.SanPham?.TenSanPham ?? "N/A", k.SoLuongTon, k.NgayCapNhat);
                }

                bindingSource.DataSource = dt;
                dgvKhoHang.DataSource = bindingSource;
                xuLyThem = false;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }

        void PhanQuyenUI()
        {
            if (currentUser == null) return;
            bool isAdmin = (currentUser.QuyenHan == "QuanLy");

            pcbThem.Visible = pcbSua.Visible = pcbXoa.Visible =
            pcbLuu.Visible = pcbHuyBo.Visible = pcbNhap.Visible = pcbXuat.Visible = isAdmin;

            if (!isAdmin)
            {
                cboSanPham.Enabled = numSoLuong.Enabled = dtpNgayCapNhat.Enabled = false;
            }
        }

        void ToggleEdit(bool gt)
        {
            dangChinhSua = gt;
            bool isAdmin = (currentUser != null && currentUser.QuyenHan == "QuanLy");

            cboSanPham.Enabled = numSoLuong.Enabled = dtpNgayCapNhat.Enabled = gt && isAdmin;
            pcbLuu.Enabled = gt && isAdmin;

            pcbHuyBo.Enabled = gt || !string.IsNullOrEmpty(txtTimKiem.Text);

            pcbThem.Enabled = pcbSua.Enabled = pcbXoa.Enabled =
            pcbNhap.Enabled = pcbXuat.Enabled = pcbTimKiem.Enabled = !gt && isAdmin;

            // Màu sắc hiển thị cho dễ nhìn
            pcbHuyBo.BackColor = pcbHuyBo.Enabled ? Color.Transparent : Color.Gray;
            pcbLuu.BackColor = pcbLuu.Enabled ? Color.Transparent : Color.Gray;
        }

        private void pcbThem_Click(object sender, EventArgs e)
        {
            if (currentUser.QuyenHan != "QuanLy") return;
            ActiveIcon(pcbThem);
            xuLyThem = true;
            ToggleEdit(true);
            // Ép kiểu DataSource về DataTable để thực hiện chèn dòng
            DataTable dt = (DataTable)bindingSource.DataSource;
            DataRow newRow = dt.NewRow();

            newRow["Id"] = 0; // Id tạm
            newRow["TenSanPham"] = "";
            newRow["SoLuongTon"] = 0;
            newRow["NgayCapNhat"] = DateTime.Now;

            dt.Rows.InsertAt(newRow, 0); // Chèn lên đầu

            dgvKhoHang.Rows[0].Selected = true;
            cboSanPham.SelectedIndex = -1;
            numSoLuong.Value = 0;
            cboSanPham.Focus();
        }

        private void pcbSua_Click(object sender, EventArgs e)
        {
            if (dgvKhoHang.CurrentRow == null) return;
            ActiveIcon(pcbSua);
            xuLyThem = false;
            ToggleEdit(true);
            id = Convert.ToInt32(dgvKhoHang.CurrentRow.Cells["Id_That"].Value);
        }

        private void pcbLuu_Click(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedValue == null) { MessageBox.Show("Vui lòng chọn sản phẩm!"); return; }
            int spID = Convert.ToInt32(cboSanPham.SelectedValue);

            try
            {
                using (var db = new QuanLyVatTuContext())
                {
                    if (xuLyThem)
                    {
                        // Kiểm tra xem sản phẩm này đã có trong kho chưa (tránh trùng mặt hàng trong bảng Kho)
                        var existing = db.KhoHangs.FirstOrDefault(x => x.SanPhamID == spID);
                        if (existing != null)
                        {
                            existing.SoLuongTon += (int)numSoLuong.Value;// Nếu có rồi thì cộng thêm số lượng
                            existing.NgayCapNhat = DateTime.Now;
                        }
                        else
                        {
                            // Nếu chưa có thì thêm mới hoàn toàn một bản ghi kho
                            db.KhoHangs.Add(new KhoHang { SanPhamID = spID, SoLuongTon = (int)numSoLuong.Value, NgayCapNhat = DateTime.Now });
                        }
                    }
                    else
                    {
                        // CHẾ ĐỘ SỬA: Tìm đúng bản ghi kho theo ID để cập nhật lại số lượng
                        var k = db.KhoHangs.Find(id);
                        if (k != null)
                        {
                            k.SanPhamID = spID;
                            k.SoLuongTon = (int)numSoLuong.Value;
                            k.NgayCapNhat = DateTime.Now;
                        }
                    }
                    db.SaveChanges();
                }
                MessageBox.Show("Lưu thành công!");
                LoadData(); // Nạp lại toàn bộ để cập nhật STT
                ToggleEdit(false);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi lưu: " + ex.Message); }
        }

        private void pcbXoa_Click(object sender, EventArgs e)
        {
            if (dgvKhoHang.CurrentRow == null) return;
            ActiveIcon(pcbXoa);
            int delId = Convert.ToInt32(dgvKhoHang.CurrentRow.Cells["Id_That"].Value);
            if (MessageBox.Show("Xác nhận xóa?", "Hỏi", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (var db = new QuanLyVatTuContext())
                {
                    var k = db.KhoHangs.Find(delId);
                    if (k != null) { db.KhoHangs.Remove(k); db.SaveChanges(); LoadData(); }
                }
            }
        }
        private void dgvKhoHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dangChinhSua || e.RowIndex < 0) return;

            // Lấy ID thật từ cột ẩn Id_That
            id = Convert.ToInt32(dgvKhoHang.Rows[e.RowIndex].Cells["Id_That"].Value);

            using (var db = new QuanLyVatTuContext())
            {
                var k = db.KhoHangs.Find(id);
                if (k != null)
                {
                    cboSanPham.SelectedValue = k.SanPhamID;
                    numSoLuong.Value = k.SoLuongTon;
                    dtpNgayCapNhat.Value = k.NgayCapNhat;
                }
            }
        }

        private void pcbTimKiem_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbTimKiem);
            string keyword = txtTimKiem.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm cần tìm!");
                return;
            }

            try
            {
                using (var db = new QuanLyVatTuContext())
                {
                    var result = db.KhoHangs
                        .Include(k => k.SanPham)
                        .AsNoTracking()
                        .Where(k => k.SanPham.TenSanPham.ToLower().Contains(keyword))
                        .Select(k => new { Id = k.colId, k.SanPhamID, TenSanPham = k.SanPham.TenSanPham, k.SoLuongTon, k.NgayCapNhat })
                        .ToList();

                    if (result.Count > 0)
                    {
                        bindingSource.DataSource = result;
                        dgvKhoHang.DataSource = null;
                        dgvKhoHang.DataSource = bindingSource;

                        // --- ĐOẠN QUAN TRỌNG: Sau khi tìm xong, mở nút Hủy bỏ ---
                        pcbHuyBo.Enabled = true;
                        pcbHuyBo.BackColor = Color.Transparent; // Bỏ màu xám (nếu có)
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy sản phẩm: " + keyword);
                        LoadData();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        // ================= IMPORT & EXPORT =================
        private void pcbNhap_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbNhap);

            if (currentUser.QuyenHan != "QuanLy") return;

            OpenFileDialog openFileDiaLog = new OpenFileDialog
            {
                Title = "Nhập dữ liệu từ tập tin Excel",
                Filter = "Tập tin Excel|*.xls;*.xlsx",
                Multiselect = false
            };

            if (openFileDiaLog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook workbook = new XLWorkbook(openFileDiaLog.FileName))
                    {
                        IXLWorksheet worksheet = workbook.Worksheet(1);
                        int count = 0;

                        foreach (IXLRow row in worksheet.RowsUsed().Skip(1))
                        {
                            int.TryParse(row.Cell(2).Value.ToString(), out int spID);
                            int.TryParse(row.Cell(4).Value.ToString(), out int soLuong);

                            DateTime.TryParse(row.Cell(5).Value.ToString(), out DateTime ngayCapNhat);
                            if (ngayCapNhat == DateTime.MinValue) ngayCapNhat = DateTime.Now;

                            if (spID > 0)
                            {
                                KhoHang kh = new KhoHang
                                {
                                    SanPhamID = spID,
                                    SoLuongTon = soLuong,
                                    NgayCapNhat = ngayCapNhat
                                };
                                context.KhoHangs.Add(kh);
                                count++;
                            }
                        }

                        context.SaveChanges();
                        MessageBox.Show($"Đã import thành công {count} dòng dữ liệu!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi Import: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void pcbXuat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXuat);

            if (currentUser.QuyenHan != "QuanLy") return;

            SaveFileDialog saveFileDiaLog = new SaveFileDialog
            {
                Title = "Xuất dữ liệu ra tập tin Excel",
                Filter = "Tập tin Excel|*.xlsx",
                FileName = "BaoCaoKhoHang.xlsx"
            };

            if (saveFileDiaLog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.Add("Mã Tồn Kho", typeof(int));
                    table.Columns.Add("Tên Sản Phẩm", typeof(string));
                    table.Columns.Add("Số Lượng Tồn", typeof(int));
                    table.Columns.Add("Ngày Cập Nhật", typeof(string));

                    var khoHang = context.KhoHangs.ToList();

                    foreach (var k in khoHang)
                    {
                        var tenSP = context.SanPhams.Find(k.SanPhamID)?.TenSanPham ?? "Không xác định";
                        table.Rows.Add(k.colId, tenSP, k.SoLuongTon, k.NgayCapNhat.ToString("dd/MM/yyyy HH:mm"));
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "KhoHang");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDiaLog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu kho hàng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi Export: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        // ================= GIAO DIỆN ICON =================
        private void pcbThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        void StyleIcon(PictureBox pcb)
        {
            pcb.Cursor = Cursors.Hand;
            pcb.SizeMode = PictureBoxSizeMode.Zoom;
            pcb.BackColor = Color.Transparent;

            pcb.MouseEnter += (s, e) => { if (pcb.Enabled) { pcb.BackColor = Color.FromArgb(0, 120, 215); pcb.Padding = new Padding(3); } };
            pcb.MouseLeave += (s, e) => { pcb.BackColor = Color.Transparent; pcb.Padding = new Padding(0); };
            pcb.MouseDown += (s, e) => { if (pcb.Enabled) pcb.BackColor = Color.FromArgb(0, 150, 136); };
        }

        void ActiveIcon(PictureBox current)
        {
            foreach (Control c in this.Controls)
                if (c is PictureBox pcb)
                    pcb.BackColor = Color.Transparent;

            current.BackColor = Color.FromArgb(0, 120, 215);
        }
        private void pcbHuybo_Click_1(object sender, EventArgs e)
        {
            ActiveIcon(pcbHuyBo);
            xuLyThem = false;
            dangChinhSua = false;

            txtTimKiem.Clear();
            LoadData(); // Nạp lại dữ liệu gốc từ DB (Sẽ tự động mất dòng trống ở đầu)
            ToggleEdit(false);
        }

        private void dgvKhoHang_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            // STT GIẢM DẦN
            int total = dgvKhoHang.Rows.Count;
            dgvKhoHang.Rows[e.RowIndex].Cells["STT"].Value = (total - e.RowIndex).ToString();
        }
    }
}