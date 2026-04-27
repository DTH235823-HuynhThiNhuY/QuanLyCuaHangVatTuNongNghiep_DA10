using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangVatTuNongNghiep.Data;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class LichSuKhoForm : Form
    {
        // --- KHAI BÁO BIẾN TOÀN CỤC ---
        QuanLyVatTuContext context = new QuanLyVatTuContext();
        BindingSource bs = new BindingSource(); // Cầu nối đồng bộ dữ liệu giữa List và Grid

        private NhanVien currentUser; // Thông tin người đang dùng app để phân quyền

        bool xuLyThem = false;    // Cờ đánh dấu trạng thái đang thêm mới
        int id;                   // Lưu ID lịch sử đang chọn để sửa/xóa
        bool dangTimKiem = false; // Cờ đánh dấu đang thực hiện lọc dữ liệu
        bool dangChinhSua = false;// Cờ khóa logic CellClick khi đang nhập liệu

        // 2. Cập nhật Constructor nhận User
        public LichSuKhoForm(NhanVien user)
        {
            InitializeComponent();
            currentUser = user;

            // Đăng ký hiệu ứng giao diện (Hover, màu sắc) cho các nút Icon
            StyleIcon(pcbThem); StyleIcon(pcbSua); StyleIcon(pcbXoa);
            StyleIcon(pcbLuu); StyleIcon(pcbTimKiem); StyleIcon(pcbNhap);
            StyleIcon(pcbXuat); StyleIcon(pcbThoat); StyleIcon(pcbHuyBo);
        }

        private void LichSuKhoForm_Load(object sender, EventArgs e)
        {
            CustomGridView(); // Vẽ các cột (Tên SP, Loại GD, Số lượng, Thời gian)
            LoadComboBox();   // Nạp danh sách Sản phẩm và các loại giao dịch
            LoadData();       // Lấy dữ liệu lịch sử từ SQL Server
            ToggleEdit(false);//  Khóa các ô nhập liệu (TextBox/Combo) ban đầu
            PhanQuyenUI();    //  Kiểm tra quyền Quản lý để ẩn/hiện nút
        }

        // ================= PHÂN QUYỀN GIAO DIỆN =================
        void PhanQuyenUI()
        {
            if (currentUser == null) return;
            bool isManager = (currentUser.QuyenHan == "QuanLy");
            pcbThem.Visible = pcbSua.Visible = pcbXoa.Visible = pcbLuu.Visible =
            pcbHuyBo.Visible = pcbNhap.Visible = pcbXuat.Visible = isManager;
        }

        void ToggleEdit(bool gt)
        {
            dangChinhSua = gt;
            bool isAdmin = (currentUser != null && currentUser.QuyenHan == "QuanLy");

            cboSanPham.Enabled = cboLoaiGiaoDich.Enabled =
            numSoLuong.Enabled = dtpNgayGiaoDich.Enabled = gt && isAdmin;

            pcbLuu.Enabled = gt && isAdmin;
            pcbLuu.BackColor = (gt && isAdmin) ? Color.Transparent : Color.Gray;

            // Nút Hủy mở khi (Đang sửa/thêm) HOẶC (Ô tìm kiếm có chữ)
            pcbHuyBo.Enabled = gt || !string.IsNullOrEmpty(txtTimKiem.Text);
            pcbHuyBo.BackColor = pcbHuyBo.Enabled ? Color.Transparent : Color.Gray;

            // Nút chức năng chính
            pcbThem.Enabled = pcbSua.Enabled = pcbXoa.Enabled =
            pcbNhap.Enabled = pcbXuat.Enabled = pcbTimKiem.Enabled = !gt && isAdmin;

            // LUÔN MỞ ô tìm kiếm để người dùng gõ từ khóa
            txtTimKiem.Enabled = true;
        }

        // ================= LOAD DỮ LIỆU =================
        void LoadData()
        {
            try
            {
                if (context != null) context.Dispose();
                context = new QuanLyVatTuContext();

                // Lấy danh sách lịch sử kho, lôi kèm (Include) bảng Sản phẩm để hiện tên
                // Sắp xếp giảm dần theo thời gian (NgayGiaoDich) để cái mới nhất hiện lên đầu
                var data = context.LichSuKhos
                    .Include(x => x.SanPham)
                    .AsNoTracking()// Tăng tốc độ vì chỉ cần đọc dữ liệu để hiện lên lưới
                    .OrderByDescending(x => x.NgayGiaoDich)
                    .ToList();

                dgvLichSuKho.DataSource = null;
                bs.DataSource = data;
                dgvLichSuKho.DataSource = bs;

                if (dgvLichSuKho.Rows.Count > 0) dgvLichSuKho.ClearSelection();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }
        void LoadComboBox()
        {
            using (var db = new QuanLyVatTuContext())
            {
                cboSanPham.DataSource = db.SanPhams.AsNoTracking().ToList();
                cboSanPham.DisplayMember = "TenSanPham";
                cboSanPham.ValueMember = "colId";
                cboSanPham.SelectedIndex = -1;

                cboLoaiGiaoDich.Items.Clear();
                cboLoaiGiaoDich.Items.AddRange(new string[] { "Nhập kho", "Xuất kho", "Điều chỉnh" });
            }
        }
        // ================= CÁC NÚT THAO TÁC =================
        private void pcbThem_Click(object sender, EventArgs e)
        {
            if (currentUser.QuyenHan != "QuanLy") return;
            ActiveIcon(pcbThem);
            xuLyThem = true;
            ToggleEdit(true);

            // Lấy danh sách thực thể
            var currentList = (List<LichSuKho>)bs.DataSource;

            // Tạo đối tượng LichSuKho thật sự
            LichSuKho newItem = new LichSuKho
            {
                colId = 0, // SQL tự tăng
                NgayGiaoDich = DateTime.Now,
                SoLuong = 0
            };

            currentList.Insert(0, newItem);// Chèn dòng trống vào vị trí đầu tiên trên Grid

            bs.ResetBindings(false);// Cập nhật lại giao diện bảng ngay lập tức
            dgvLichSuKho.Rows[0].Selected = true;
            dgvLichSuKho.FirstDisplayedScrollingRowIndex = 0;

            cboSanPham.SelectedIndex = -1;
            cboSanPham.Focus();
        }
        private void pcbSua_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbSua);

            if (currentUser.QuyenHan != "QuanLy") return;

            if (dgvLichSuKho.CurrentRow == null) return;
            xuLyThem = false;
            ToggleEdit(true);
            id = Convert.ToInt32(dgvLichSuKho.CurrentRow.Cells["colId"].Value);
        }

        private void pcbXoa_Click(object sender, EventArgs e)
        {
            if (dgvLichSuKho.CurrentRow == null) return;

            // Lấy ID thật từ cột ẩn của dòng đang chọn
            int delId = Convert.ToInt32(dgvLichSuKho.CurrentRow.Cells["colId"].Value);

            if (MessageBox.Show("Xác nhận xóa?", "Hỏi", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var x = context.LichSuKhos.Find(delId); // Tìm theo ID thật
                if (x != null)
                {
                    context.LichSuKhos.Remove(x);
                    context.SaveChanges();
                    LoadData(); // Load lại
                }
            }
        }

        private void pcbLuu_Click(object sender, EventArgs e)
        {
            if (currentUser.QuyenHan != "QuanLy") return;
            if (cboSanPham.SelectedValue == null) { MessageBox.Show("Chọn sản phẩm!"); return; }

            try
            {
                using (var db = new QuanLyVatTuContext())
                {
                    int spID = Convert.ToInt32(cboSanPham.SelectedValue);
                    if (xuLyThem)
                    {
                        // Thêm mới một dòng nhật ký kho
                        db.LichSuKhos.Add(new LichSuKho
                        {
                            SanPhamID = spID,
                            LoaiGiaoDich = cboLoaiGiaoDich.Text,
                            SoLuong = (int)numSoLuong.Value,
                            NgayGiaoDich = DateTime.Now // Lưu thời gian thực tế lúc nhấn nút
                        });
                    }
                    else
                    {
                        // Tìm dòng cũ để cập nhật thay đổi
                        var item = db.LichSuKhos.Find(id);
                        if (item != null)
                        {
                            item.SanPhamID = spID;
                            item.LoaiGiaoDich = cboLoaiGiaoDich.Text;
                            item.SoLuong = (int)numSoLuong.Value;
                        }
                    }
                    db.SaveChanges();
                }
                MessageBox.Show("Lưu thành công!");
                pcbHuyBo_Click(null, null); // Dùng chính nút Hủy để đưa Form về trạng thái chuẩn
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void pcbHuyBo_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbHuyBo);

            // reset toàn bộ cờ trạng thái
            xuLyThem = false;
            dangChinhSua = false;
            dangTimKiem = false;

            txtTimKiem.Clear();

            // Khóa các ô nhập lại
            ToggleEdit(false);

            // Nạp lại dữ liệu sạch từ DB (giúp xóa dòng tạm ở đầu bảng)
            LoadData();
        }

        // ================= TÌM KIẾM =================
        private void pcbTimKiem_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbTimKiem);

            // Lấy từ khóa từ TextBox
            string keyword = txtTimKiem.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm hoặc loại giao dịch cần tìm!", "Thông báo");
                txtTimKiem.Focus();
                return;
            }

            try
            {
                using (var db = new QuanLyVatTuContext())
                {
                    // Truy vấn: Tìm theo Tên sản phẩm HOẶC Loại giao dịch
                    var result = db.LichSuKhos
                        .Include(x => x.SanPham)
                        .AsNoTracking()
                        .Where(x => x.SanPham.TenSanPham.ToLower().Contains(keyword) ||
                                    x.LoaiGiaoDich.ToLower().Contains(keyword))
                        .Select(x => new
                        {
                            x.colId,
                            x.SanPhamID,
                            TenSanPham = x.SanPham != null ? x.SanPham.TenSanPham : "N/A",
                            x.LoaiGiaoDich,
                            x.SoLuong,
                            x.NgayGiaoDich
                        })
                        .OrderByDescending(x => x.NgayGiaoDich)
                        .ToList();

                    if (result.Count > 0)
                    {
                        bs.DataSource = result;
                        dgvLichSuKho.DataSource = null;
                        dgvLichSuKho.DataSource = bs;

                        // Mở nút Hủy bỏ để người dùng có đường quay lại danh sách gốc
                        pcbHuyBo.Enabled = true;
                        pcbHuyBo.BackColor = Color.Transparent;
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy kết quả phù hợp với: " + keyword);
                        LoadData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        // ================= CELL CLICK HIỂN THỊ LÊN Ô NHẬP =================
        private void dgvLichSuKho_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dangChinhSua || e.RowIndex < 0) return;

            // Lấy ID từ cột "colId" của dòng đang chọn
            id = Convert.ToInt32(dgvLichSuKho.Rows[e.RowIndex].Cells["colId"].Value);

            // Tìm trong database để đổ lên các ô nhập
            var item = context.LichSuKhos.AsNoTracking().FirstOrDefault(x => x.colId == id);
            if (item != null)
            {
                cboSanPham.SelectedValue = item.SanPhamID;
                cboLoaiGiaoDich.Text = item.LoaiGiaoDich;
                numSoLuong.Value = item.SoLuong;
                dtpNgayGiaoDich.Value = item.NgayGiaoDich;
            }
        }



        private void pcbThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ================= GIAO DIỆN & UI =================
        void CustomGridView()
        {
            dgvLichSuKho.AutoGenerateColumns = false;
            dgvLichSuKho.Columns.Clear();

            // 1. CỘT SỐ ẢO (STT): Hiện 1, 2, 3...
            dgvLichSuKho.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "STT",
                HeaderText = "Mã LS",
                Width = 50,
                ReadOnly = true
            });

            // 2. CỘT ID THẬT: Dùng để xóa/sửa nhưng ẨN đi (Visible = false)
            dgvLichSuKho.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colId",
                DataPropertyName = "colId", // Tên thuộc tính trong Database
                Visible = false
            });
            dgvLichSuKho.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenSanPham", DataPropertyName = "SanPham", HeaderText = "Tên Sản Phẩm", FillWeight = 200 });
            dgvLichSuKho.Columns.Add(new DataGridViewTextBoxColumn { Name = "LoaiGiaoDich", DataPropertyName = "LoaiGiaoDich", HeaderText = "Loại GD", Width = 100 });

            var colSL = new DataGridViewTextBoxColumn { Name = "SoLuong", DataPropertyName = "SoLuong", HeaderText = "Số Lượng", Width = 90 };
            colSL.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLichSuKho.Columns.Add(colSL);

            var colNgay = new DataGridViewTextBoxColumn { Name = "NgayGiaoDich", DataPropertyName = "NgayGiaoDich", HeaderText = "Thời Gian", Width = 160 };
            colNgay.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dgvLichSuKho.Columns.Add(colNgay);

            // Style tổng quát
            dgvLichSuKho.BorderStyle = BorderStyle.None;
            dgvLichSuKho.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLichSuKho.BackgroundColor = Color.White;
            dgvLichSuKho.RowHeadersVisible = false;
            dgvLichSuKho.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLichSuKho.GridColor = Color.FromArgb(224, 224, 224);

            // Header Style xanh dương
            dgvLichSuKho.EnableHeadersVisualStyles = false;
            dgvLichSuKho.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvLichSuKho.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 136, 229);
            dgvLichSuKho.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLichSuKho.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvLichSuKho.ColumnHeadersHeight = 40;

            // Row Style
            dgvLichSuKho.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvLichSuKho.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 150, 136); // Xanh Teal khi chọn
            dgvLichSuKho.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvLichSuKho.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvLichSuKho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Hiệu ứng Hover
            dgvLichSuKho.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0) dgvLichSuKho.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(224, 247, 250);
            };
            dgvLichSuKho.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvLichSuKho.Rows[e.RowIndex].DefaultCellStyle.BackColor = e.RowIndex % 2 == 0 ? Color.White : Color.FromArgb(245, 245, 245);
            };
            dgvLichSuKho.RowPostPaint -= dgvLichSuKho_RowPostPaint;
            dgvLichSuKho.RowPostPaint += dgvLichSuKho_RowPostPaint;
            dgvLichSuKho.CellFormatting += dgvLichSuKho_CellFormatting;
        }

        void StyleIcon(PictureBox pcb)
        {
            pcb.Cursor = Cursors.Hand;
            pcb.SizeMode = PictureBoxSizeMode.Zoom;
            pcb.BackColor = Color.Transparent;

            pcb.MouseEnter += (s, e) => { if (pcb.Enabled) { pcb.BackColor = Color.FromArgb(0, 120, 215); pcb.Padding = new Padding(3); } };
            pcb.MouseLeave += (s, e) => { pcb.BackColor = Color.Transparent; pcb.Padding = new Padding(0); };
            pcb.MouseDown += (s, e) => { if (pcb.Enabled) pcb.BackColor = Color.FromArgb(0, 150, 136); };
            pcb.MouseUp += (s, e) => { if (pcb.Enabled) pcb.BackColor = Color.FromArgb(0, 120, 215); };
        }

        void ActiveIcon(PictureBox current)
        {
            foreach (Control c in this.Controls)
                if (c is PictureBox pcb)
                    pcb.BackColor = Color.Transparent;

            current.BackColor = Color.FromArgb(0, 120, 215);
        }
        // ================= IMPORT & EXPORT EXCEL =================
        private void pcbNhap_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbNhap);

            if (currentUser.QuyenHan != "QuanLy") return;

            OpenFileDialog openFileDiaLog = new OpenFileDialog
            {
                Title = "Nhập dữ liệu Lịch Sử từ tập tin Excel",
                Filter = "Tập tin Excel|*.xls;*.xlsx"
            };

            if (openFileDiaLog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    int dem = 0;

                    using (XLWorkbook workbook = new XLWorkbook(openFileDiaLog.FileName))
                    {
                        IXLWorksheet worksheet = workbook.Worksheet(1);
                        foreach (IXLRow row in worksheet.RowsUsed().Skip(1)) // Bỏ qua Header
                        {
                            int.TryParse(row.Cell(2).Value.ToString(), out int spID); // Cột 2: SanPhamID
                            string loaiGD = row.Cell(3).Value.ToString();             // Cột 3: LoaiGiaoDich
                            int.TryParse(row.Cell(4).Value.ToString(), out int soLuong);// Cột 4: SoLuong

                            DateTime ngayGD;
                            if (!DateTime.TryParse(row.Cell(5).Value.ToString(), out ngayGD))
                                ngayGD = DateTime.Now;

                            if (spID > 0 && soLuong > 0 && !string.IsNullOrWhiteSpace(loaiGD))
                            {
                                context.LichSuKhos.Add(new LichSuKho
                                {
                                    SanPhamID = spID,
                                    LoaiGiaoDich = loaiGD,
                                    SoLuong = soLuong,
                                    NgayGiaoDich = ngayGD
                                });
                                dem++;
                            }
                        }
                    }
                    context.SaveChanges();
                    MessageBox.Show($"Đã nhập thành công {dem} dòng lịch sử!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi định dạng File Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void pcbXuat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXuat);

            if (currentUser.QuyenHan != "QuanLy") return;

            SaveFileDialog saveFileDiaLog = new SaveFileDialog
            {
                Title = "Xuất dữ liệu Lịch Sử ra tập tin Excel",
                Filter = "Tập tin Excel|*.xlsx",
                FileName = "LichSuKhoHang.xlsx"
            };

            if (saveFileDiaLog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.Add("ID", typeof(int));
                    table.Columns.Add("Tên Sản Phẩm", typeof(string));
                    table.Columns.Add("Loại Giao Dịch", typeof(string));
                    table.Columns.Add("Số Lượng", typeof(int));
                    table.Columns.Add("Ngày Giao Dịch", typeof(string));

                    var lichSu = context.LichSuKhos.ToList();

                    foreach (var x in lichSu)
                    {
                        var tenSP = context.SanPhams.Find(x.SanPhamID)?.TenSanPham ?? "Không xác định";
                        table.Rows.Add(x.colId, tenSP, x.LoaiGiaoDich, x.SoLuong, x.NgayGiaoDich.ToString("dd/MM/yyyy HH:mm:ss"));
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "LichSuKho");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDiaLog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu lịch sử kho thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void dgvLichSuKho_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            // Lấy tổng số dòng hiện có trên lưới
            int totalRows = dgvLichSuKho.Rows.Count;

            // Tính toán số thứ tự ngược: dòng trên cùng là số lớn nhất
            string stt = (totalRows - e.RowIndex).ToString();

            // Vẽ chuỗi STT này vào cột "STT"
            dgvLichSuKho.Rows[e.RowIndex].Cells["STT"].Value = stt;
        }

        private void dgvLichSuKho_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;

            // Nếu là cột Tên Sản Phẩm, hãy lấy tên từ object SanPham liên kết
            if (dgvLichSuKho.Columns[e.ColumnIndex].Name == "TenSanPham")
            {
                if (dgvLichSuKho.Rows[e.RowIndex].DataBoundItem is LichSuKho ls && ls.SanPham != null)
                {
                    e.Value = ls.SanPham.TenSanPham;
                    e.FormattingApplied = true;
                }
            }
        }
    }
}