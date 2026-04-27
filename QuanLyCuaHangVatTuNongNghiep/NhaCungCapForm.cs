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
    public partial class NhaCungCapForm : Form
    {
        QuanLyVatTuContext context;
        BindingSource bindingSource = new BindingSource();

        private NhanVien currentUser;
        bool xuLyThem = false;
        int id = 0;
        bool dangChinhSua = false;
        bool dangTimKiem = false;

        public NhaCungCapForm(NhanVien user)
        {
            InitializeComponent();
            currentUser = user;

            StyleIcon(pcbThem);
            StyleIcon(pcbSua);
            StyleIcon(pcbXoa);
            StyleIcon(pcbLuu);
            StyleIcon(pcbTimKiem);
            StyleIcon(pcbNhap);
            StyleIcon(pcbXuat);
            StyleIcon(pcbThoat);
            StyleIcon(pcbHuyBo);
        }

        private void NhaCungCapForm_Load(object sender, EventArgs e)
        {
            CustomGridView();
            LoadData();
            ToggleEdit(false);
            PhanQuyenUI();
        }

        void PhanQuyenUI()
        {
            if (currentUser == null) return;
            if (currentUser.QuyenHan == "BanHang" || currentUser.QuyenHan == "ThuNgan")
            {
                pcbThem.Visible = pcbSua.Visible = pcbXoa.Visible = pcbLuu.Visible =
                pcbHuyBo.Visible = pcbNhap.Visible = pcbXuat.Visible = false;
            }
        }

        void ToggleEdit(bool isEditing)
        {
            dangChinhSua = isEditing;
            bool isManager = (currentUser != null && currentUser.QuyenHan == "QuanLy");

            txtTenNhaCungCap.Enabled = txtSoDienThoai.Enabled = txtDiaChi.Enabled =
            txtEmail.Enabled = txtGhiChu.Enabled = isEditing && isManager;

            if (txtNhaCungCapID != null) txtNhaCungCapID.Enabled = false;

            pcbLuu.Enabled = pcbHuyBo.Enabled = isEditing && isManager;
            pcbThem.Enabled = pcbSua.Enabled = pcbXoa.Enabled = pcbNhap.Enabled = !isEditing && isManager;
            pcbLuu.BackColor = (isEditing && isManager) ? Color.Transparent : Color.Gray;
        }
        void SetupBindings()
        {
            // Xóa binding cũ
            txtTenNhaCungCap.DataBindings.Clear();
            txtSoDienThoai.DataBindings.Clear();
            txtDiaChi.DataBindings.Clear();
            txtEmail.DataBindings.Clear();
            txtGhiChu.DataBindings.Clear();

            // Nối lại với đúng tên thuộc tính trong class NhaCungCap
            txtTenNhaCungCap.DataBindings.Add("Text", bindingSource, "TenNhaCungCap", true, DataSourceUpdateMode.OnPropertyChanged);
            txtSoDienThoai.DataBindings.Add("Text", bindingSource, "SoDienThoai", true, DataSourceUpdateMode.OnPropertyChanged);
            txtDiaChi.DataBindings.Add("Text", bindingSource, "DiaChi", true, DataSourceUpdateMode.OnPropertyChanged);
            txtEmail.DataBindings.Add("Text", bindingSource, "Email", true, DataSourceUpdateMode.OnPropertyChanged);
            txtGhiChu.DataBindings.Add("Text", bindingSource, "GhiChu", true, DataSourceUpdateMode.OnPropertyChanged);
        }

        void LoadData()
        {
            try
            {
                if (context != null) context.Dispose();
                context = new QuanLyVatTuContext();
                // Lấy trực tiếp danh sách thực thể NhaCungCap để BindingSource cho phép AddNew
                var data = context.NhaCungCaps.AsNoTracking().ToList();

                bindingSource.DataSource = data;
                dgvNhaCungCap.DataSource = bindingSource;

                SetupBindings(); // Gọi nạp liên kết
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }

        private void pcbThem_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin()) return;
            ActiveIcon(pcbThem);
            xuLyThem = true;
            dangTimKiem = false;
            ToggleEdit(true);

            // 1. Lấy mã lớn nhất hiện tại đang có trên Grid để dự đoán mã tiếp theo
            int nextId = 1;
            if (dgvNhaCungCap.Rows.Count > 0)
            {
                // Duyệt qua danh sách để tìm mã ID lớn nhất
                var list = (List<NhaCungCap>)bindingSource.DataSource;
                nextId = list.Max(x => x.NhaCungCapID) + 1;
            }

            // 2. Tạo dòng mới trong bộ nhớ
            var newNCC = (NhaCungCap)bindingSource.AddNew();

            // 3. Gán mã tạm thời cho dòng mới để người dùng thấy số tăng dần
            newNCC.NhaCungCapID = nextId;

            // 4. Nhảy xuống dòng cuối cùng trên Grid
            dgvNhaCungCap.FirstDisplayedScrollingRowIndex = dgvNhaCungCap.RowCount - 1;
            dgvNhaCungCap.Rows[dgvNhaCungCap.RowCount - 1].Selected = true;

            // 5. Reset các TextBox để nhập mới
            txtTenNhaCungCap.Text = "";
            txtSoDienThoai.Text = "";
            txtDiaChi.Text = "";
            txtEmail.Text = "";
            txtGhiChu.Text = "";

            txtTenNhaCungCap.Focus();
        }

        private void pcbSua_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbSua);
            if (!AuthHelper.IsAdmin()) return;
            if (dgvNhaCungCap.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn Nhà cung cấp để sửa!");
                return;
            }
            xuLyThem = false;
            ToggleEdit(true);
            txtTenNhaCungCap.Focus();
        }

        private void pcbXoa_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXoa);
            if (!AuthHelper.IsAdmin()) return;
            if (dgvNhaCungCap.CurrentRow == null) return;

            if (MessageBox.Show("Xác nhận xóa Nhà cung cấp này?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                // Lấy ID từ cell đã được đổi tên thành "Id" trong LoadData
                int deleteId = Convert.ToInt32(dgvNhaCungCap.CurrentRow.Cells["Id"].Value);
                try
                {
                    var ncc = context.NhaCungCaps.Find(deleteId);
                    if (ncc != null)
                    {
                        context.NhaCungCaps.Remove(ncc);
                        context.SaveChanges();
                        MessageBox.Show("Xóa thành công!");
                        LoadData();
                    }
                }
                catch
                {
                    MessageBox.Show("Không thể xóa do ràng buộc dữ liệu!");
                }
            }
        }

        private void pcbLuu_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbLuu);
            if (!AuthHelper.IsAdmin()) return;

            if (string.IsNullOrWhiteSpace(txtTenNhaCungCap.Text))
            {
                MessageBox.Show("Vui lòng nhập tên Nhà cung cấp!");
                return;
            }

            try
            {
                if (xuLyThem)
                {
                    var ncc = new NhaCungCap
                    {
                        TenNhaCungCap = txtTenNhaCungCap.Text.Trim(),
                        SoDienThoai = txtSoDienThoai.Text.Trim(),
                        DiaChi = txtDiaChi.Text.Trim(),
                        Email = txtEmail.Text.Trim(),
                        GhiChu = txtGhiChu.Text.Trim()
                    };
                    context.NhaCungCaps.Add(ncc);
                }
                else
                {
                    if (dgvNhaCungCap.CurrentRow != null)
                    {
                        int idThat = Convert.ToInt32(dgvNhaCungCap.CurrentRow.Cells["Id"].Value);
                        var ncc = context.NhaCungCaps.Find(idThat);
                        if (ncc != null)
                        {
                            ncc.TenNhaCungCap = txtTenNhaCungCap.Text.Trim();
                            ncc.SoDienThoai = txtSoDienThoai.Text.Trim();
                            ncc.DiaChi = txtDiaChi.Text.Trim();
                            ncc.Email = txtEmail.Text.Trim();
                            ncc.GhiChu = txtGhiChu.Text.Trim();
                        }
                    }
                }

                context.SaveChanges();
                MessageBox.Show("Lưu thành công!");
                LoadData();
                ToggleEdit(false);
                xuLyThem = false;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi khi lưu: " + ex.Message); }
        }

        private void pcbHuyBo_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbHuyBo);

            // 1. Phục hồi liên kết dữ liệu nếu đang bị ngắt (do Tìm kiếm hoặc Thêm)
            try
            {
                bindingSource.ResumeBinding();
            }
            catch { /* Tránh lỗi nếu chưa Suspend */ }

            // 2. Hủy bỏ mọi thay đổi tạm thời trên BindingSource
            bindingSource.CancelEdit();

            // 3. QUAN TRỌNG: Phải đưa các biến cờ về trạng thái ban đầu
            dangTimKiem = false;
            xuLyThem = false;

            // 4. Khóa các ô nhập liệu và nạp lại dữ liệu gốc
            ToggleEdit(false);
            LoadData();

            // 5. Đảm bảo nút Lưu được bật lại cho chế độ Sửa (nếu cần)
            pcbLuu.Enabled = false; // Ở chế độ xem thì Lưu luôn tắt

        }

        private void pcbTimKiem_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbTimKiem);

            if (!dangTimKiem)
            {
                // BƯỚC 1: BẬT CHẾ ĐỘ TÌM KIẾM
                dangTimKiem = true;
                ToggleEdit(true); // Mở các ô TextBox lên để nhập từ khóa
                pcbLuu.Enabled = false; // Khóa nút Lưu để tránh lưu nhầm từ khóa vào DB

                // QUAN TRỌNG: Ngắt kết nối Binding để khi xóa TextBox không làm mất tên ở dòng đang chọn
                bindingSource.SuspendBinding();

                // Xóa trắng các ô để người dùng nhập nội dung cần tìm
                txtTenNhaCungCap.Clear();
                txtSoDienThoai.Clear();
                if (txtEmail != null) txtEmail.Clear(); // Xóa thêm các trường khác nếu ông có

                txtTenNhaCungCap.Focus();
                MessageBox.Show("Nhập Tên hoặc SĐT nhà cung cấp cần tìm, sau đó bấm nút Tìm kiếm một lần nữa.", "Chế độ tìm kiếm");
            }
            else
            {
                // BƯỚC 2: THỰC THI TRUY VẤN
                try
                {
                    using (var db = new QuanLyVatTuContext())
                    {
                        string ten = txtTenNhaCungCap.Text.Trim().ToLower();
                        string sdt = txtSoDienThoai.Text.Trim();

                        // Dùng AsNoTracking để tìm nhanh và AsQueryable để cộng dồn điều kiện
                        var query = db.NhaCungCaps.AsNoTracking().AsQueryable();

                        if (!string.IsNullOrWhiteSpace(ten))
                            query = query.Where(x => x.TenNhaCungCap.ToLower().Contains(ten));

                        if (!string.IsNullOrWhiteSpace(sdt))
                            query = query.Where(x => x.SoDienThoai.Contains(sdt));

                        var result = query.ToList();

                        // Kết nối lại Binding trước khi gán dữ liệu mới để Grid không bị lỗi
                        bindingSource.ResumeBinding();

                        if (result.Count > 0)
                        {
                            bindingSource.DataSource = result;
                            dgvNhaCungCap.DataSource = bindingSource;
                            MessageBox.Show($"Tìm thấy {result.Count} nhà cung cấp!", "Kết quả");
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy nhà cung cấp nào khớp với thông tin!", "Thông báo");
                            LoadData(); // Nếu không thấy thì nạp lại toàn bộ danh sách gốc
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
                    bindingSource.ResumeBinding();
                }

                // Tùy chọn: dangTimKiem = false; // Nếu muốn thoát chế độ tìm ngay sau khi có kết quả
            }
        }

        private void dgvNhaCungCap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dangChinhSua || e.RowIndex < 0) return;

            var row = dgvNhaCungCap.Rows[e.RowIndex];
            // Lấy ID từ cột "Id" 
            if (row.Cells["Id"].Value != null)
            {
                id = Convert.ToInt32(row.Cells["Id"].Value);
            }
        }

        // ================= IMPORT & EXPORT EXCEL =================
        private void pcbNhap_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbNhap);
            if (!AuthHelper.IsAdmin()) return;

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
                    int count = 0;
                    using (XLWorkbook workbook = new XLWorkbook(openFileDiaLog.FileName))
                    {
                        IXLWorksheet worksheet = workbook.Worksheet(1);
                        foreach (IXLRow row in worksheet.RowsUsed().Skip(1)) // Bỏ qua Header
                        {
                            string ten = row.Cell(2).Value.ToString().Trim();
                            string sdt = row.Cell(3).Value.ToString().Trim();

                            if (!string.IsNullOrEmpty(ten))
                            {
                                // Chống trùng lặp theo Tên hoặc SĐT
                                if (!context.NhaCungCaps.Any(x => x.TenNhaCungCap.ToLower() == ten.ToLower() || (x.SoDienThoai == sdt && sdt != "")))
                                {
                                    context.NhaCungCaps.Add(new NhaCungCap
                                    {
                                        TenNhaCungCap = ten,
                                        SoDienThoai = sdt,
                                        DiaChi = row.Cell(4).Value.ToString(),
                                        Email = row.Cell(5).Value.ToString(),
                                        GhiChu = row.Cell(6).Value.ToString()
                                    });
                                    count++;
                                }
                            }
                        }
                        context.SaveChanges();
                        MessageBox.Show($"Đã nhập mới thành công {count} Nhà cung cấp!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi cấu trúc file Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }


        private void pcbXuat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXuat);
            if (!AuthHelper.IsAdmin()) return;

            SaveFileDialog saveFileDiaLog = new SaveFileDialog
            {
                Title = "Xuất dữ liệu ra tập tin Excel",
                Filter = "Tập tin Excel|*.xlsx",
                FileName = "DanhSachNhaCungCap.xlsx"
            };

            if (saveFileDiaLog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.Add("Mã NCC", typeof(int));
                    table.Columns.Add("Tên Nhà Cung Cấp", typeof(string));
                    table.Columns.Add("Số Điện Thoại", typeof(string));
                    table.Columns.Add("Địa Chỉ", typeof(string));
                    table.Columns.Add("Email", typeof(string));
                    table.Columns.Add("Ghi Chú", typeof(string));

                    var nccList = context.NhaCungCaps.ToList();
                    foreach (var p in nccList)
                    {
                        table.Rows.Add(p.Id, p.TenNhaCungCap, p.SoDienThoai, p.DiaChi, p.Email, p.GhiChu);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "NhaCungCap");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDiaLog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }


        private void pcbThoat_Click(object sender, EventArgs e) => this.Close();

        void CustomGridView()
        {
            dgvNhaCungCap.AutoGenerateColumns = false; // Tắt tự động sinh cột để kiểm soát thủ công
            dgvNhaCungCap.Columns.Clear();

            // 1. Cột Mã NCC
            dgvNhaCungCap.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id", // Tên cột trong code
                DataPropertyName = "NhaCungCapID", // Tên thuộc tính chuẩn trong CSDL
                HeaderText = "Mã NCC",
                Width = 80
            });

            // 2. Cột Tên Nhà Cung Cấp
            dgvNhaCungCap.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TenNhaCungCap",
                DataPropertyName = "TenNhaCungCap",
                HeaderText = "Tên Nhà Cung Cấp",
                FillWeight = 200
            });

            // 3. Cột Số Điện Thoại
            dgvNhaCungCap.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SoDienThoai",
                DataPropertyName = "SoDienThoai",
                HeaderText = "Số Điện Thoại",
                Width = 120
            });

            // 4. Cột Địa Chỉ
            dgvNhaCungCap.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DiaChi",
                DataPropertyName = "DiaChi",
                HeaderText = "Địa Chỉ",
                Width = 200
            });

            // 5. Cột Email
            dgvNhaCungCap.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Email",
                DataPropertyName = "Email",
                HeaderText = "Email",
                Width = 150
            });

            // 6. Cột Ghi Chú
            dgvNhaCungCap.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "GhiChu",
                DataPropertyName = "GhiChu",
                HeaderText = "Ghi Chú",
                Width = 150
            });

            // --- STYLE GIAO DIỆN XANH DƯƠNG ---
            dgvNhaCungCap.BorderStyle = BorderStyle.None;
            dgvNhaCungCap.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvNhaCungCap.BackgroundColor = Color.White;
            dgvNhaCungCap.RowHeadersVisible = false;
            dgvNhaCungCap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhaCungCap.EnableHeadersVisualStyles = false;

            // Header Style
            dgvNhaCungCap.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 136, 229);
            dgvNhaCungCap.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvNhaCungCap.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvNhaCungCap.ColumnHeadersHeight = 40;

            // Row Style
            dgvNhaCungCap.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvNhaCungCap.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 150, 136); // Xanh Teal
            dgvNhaCungCap.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvNhaCungCap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Hiệu ứng Hover
            dgvNhaCungCap.CellMouseEnter += (s, e) => { if (e.RowIndex >= 0) dgvNhaCungCap.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(224, 247, 250); };
            dgvNhaCungCap.CellMouseLeave += (s, e) => { if (e.RowIndex >= 0) dgvNhaCungCap.Rows[e.RowIndex].DefaultCellStyle.BackColor = e.RowIndex % 2 == 0 ? Color.White : Color.FromArgb(245, 245, 245); };
        }

        void StyleIcon(PictureBox pcb)
        {
            pcb.Cursor = Cursors.Hand; pcb.SizeMode = PictureBoxSizeMode.Zoom; pcb.BackColor = Color.Transparent;
            pcb.MouseEnter += (s, e) => { if (pcb.Enabled) { pcb.BackColor = Color.FromArgb(0, 120, 215); pcb.Padding = new Padding(3); } };
            pcb.MouseLeave += (s, e) => { pcb.BackColor = Color.Transparent; pcb.Padding = new Padding(0); };
        }

        void ActiveIcon(PictureBox current)
        {
            foreach (Control c in this.Controls) if (c is PictureBox pcb) pcb.BackColor = Color.Transparent;
            current.BackColor = Color.FromArgb(0, 120, 215);
        }
    }
}