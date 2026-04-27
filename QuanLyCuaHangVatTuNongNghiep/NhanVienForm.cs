using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangVatTuNongNghiep.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using Microsoft.VisualBasic; // Hỗ trợ InputBox
using BC = BCrypt.Net.BCrypt;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class NhanVienForm : Form
    {
        // --- KHAI BÁO BIẾN TOÀN CỤC ---
        QuanLyVatTuContext context;
        BindingSource bindingSource = new BindingSource();

        int currentId = -1;
        bool xuLyThem = false;
        bool dangTimKiem = false;
        private NhanVien currentUser;

        public NhanVienForm(NhanVien user)
        {
            InitializeComponent();
            currentUser = user;

            // Thiết lập hiệu ứng hình ảnh
            StyleIcon(pcbThem);
            StyleIcon(pcbSua);
            StyleIcon(pcbXoa);
            StyleIcon(pcbLuu);
            StyleIcon(pcbTimKiem);
            StyleIcon(pcbNhap);
            StyleIcon(pcbXuat);
            StyleIcon(pcbThoat);
            StyleIcon(pcbHuyBo);

            this.Load += NhanVienForm_Load;
            dgvNhanVien.RowPostPaint += dgvNhanVien_RowPostPaint;
            dgvNhanVien.CellFormatting += dgvNhanVien_CellFormatting;
        }

        // --- PHẦN 1: QUẢN LÝ DỮ LIỆU ---

        private void NhanVienForm_Load(object sender, EventArgs e)
        {
            LoadComboBox();
            CustomGridView();
            LoadData();
            dgvNhanVien.AutoGenerateColumns = false;
            SetupBindings();
            ToggleEdit(false);
            PhanQuyen();
            if (dgvNhanVien.Columns.Contains("LoaiNhanVien"))
            {
                dgvNhanVien.Columns.Remove("LoaiNhanVien");
            }
        }

        void LoadData()
        {
            if (context != null) context.Dispose();
            context = new QuanLyVatTuContext();
            var list = context.NhanViens.AsNoTracking().ToList();
            bindingSource.DataSource = list;
            dgvNhanVien.DataSource = bindingSource;
        }

        void LoadComboBox()
        {
            // Quyền hạn lưu dưới dạng chuỗi để khớp Database
            cboQuyenHan.DataSource = new List<object>() {
                new { Text = "Quản lý", Value = "QuanLy" },
                new { Text = "Nhân viên bán hàng", Value = "BanHang" },
                new { Text = "Thu ngân", Value = "ThuNgan" }
            };
            cboQuyenHan.DisplayMember = "Text";
            cboQuyenHan.ValueMember = "Value";
        }

        void SetupBindings()
        {
            txtHoVaTen.DataBindings.Clear();
            txtHoVaTen.DataBindings.Add("Text", bindingSource, "HoVaTen", true, DataSourceUpdateMode.OnPropertyChanged);

            txtDienThoai.DataBindings.Clear();
            txtDienThoai.DataBindings.Add("Text", bindingSource, "DienThoai", true, DataSourceUpdateMode.OnPropertyChanged);

            txtDiaChi.DataBindings.Clear();
            txtDiaChi.DataBindings.Add("Text", bindingSource, "DiaChi", true, DataSourceUpdateMode.OnPropertyChanged);

            txtTenDangNhap.DataBindings.Clear();
            txtTenDangNhap.DataBindings.Add("Text", bindingSource, "TenDangNhap", true, DataSourceUpdateMode.OnPropertyChanged);

            cboQuyenHan.DataBindings.Clear();
            cboQuyenHan.DataBindings.Add("SelectedValue", bindingSource, "QuyenHan", true, DataSourceUpdateMode.OnPropertyChanged);
        }

        void ToggleEdit(bool enable)
        {
            txtHoVaTen.Enabled = enable;
            txtDienThoai.Enabled = enable;
            txtDiaChi.Enabled = enable;
            txtTenDangNhap.Enabled = enable;
            txtMatKhau.Enabled = enable;
            cboQuyenHan.Enabled = enable;

            pcbLuu.Enabled = enable;
            pcbHuyBo.Enabled = enable;

            if (!enable)
                PhanQuyen();

            // Cập nhật trạng thái hiển thị (Mờ đi nếu không sử dụng)
            pcbThem.Image = pcbThem.Enabled ? pcbThem.Image : MakeGray(pcbThem.Image);
            pcbSua.Image = pcbSua.Enabled ? pcbSua.Image : MakeGray(pcbSua.Image);
            pcbXoa.Image = pcbXoa.Enabled ? pcbXoa.Image : MakeGray(pcbXoa.Image);
        }

        bool ValidateInput()
        {
            string sdt = txtDienThoai.Text.Trim();
            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!");
                return false;
            }
            if (sdt.Length != 10 || !sdt.All(char.IsDigit) || !sdt.StartsWith("0"))
            {
                MessageBox.Show("SĐT không hợp lệ! Phải có 10 số và bắt đầu bằng số 0.");
                return false;
            }
            if (xuLyThem && string.IsNullOrWhiteSpace(txtMatKhau.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu cho nhân viên mới!");
                return false;
            }
            if (xuLyThem && context.NhanViens.Any(x => x.TenDangNhap == txtTenDangNhap.Text))
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại trong hệ thống!");
                return false;
            }
            return true;
            if (cboQuyenHan.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn quyền hạn cho nhân viên!");
                return false;
            }

            return true;
        }
        private void pcbThem_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin()) return;
            ActiveIcon(pcbThem);

            xuLyThem = true;
            ToggleEdit(true);

            bindingSource.AddNew();
            txtMatKhau.Clear();

            if (dgvNhanVien.RowCount > 0)
            {
                dgvNhanVien.FirstDisplayedScrollingRowIndex = dgvNhanVien.RowCount - 1;
            }

            txtHoVaTen.Focus();
        }

        private void pcbSua_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin()) return;
            if (dgvNhanVien.CurrentRow == null) return;
            ActiveIcon(pcbSua);
            xuLyThem = false;
            currentId = Convert.ToInt32(dgvNhanVien.CurrentRow.Cells["ID"].Value);
            ToggleEdit(true);
            txtMatKhau.Clear();
        }

        private void pcbLuu_Click(object sender, EventArgs e)
        {
            bindingSource.EndEdit(); // Xác nhận dữ liệu dòng mới
            if (!ValidateInput()) return;
            ActiveIcon(pcbLuu);

            try
            {
                var currentNV = (NhanVien)bindingSource.Current;
                using (var db = new QuanLyVatTuContext())
                {
                    if (xuLyThem)
                    {
                        currentNV.MatKhau = BC.HashPassword(txtMatKhau.Text);
                        db.NhanViens.Add(currentNV);
                    }
                    else
                    {
                        db.Entry(currentNV).State = EntityState.Modified;
                    }
                    db.SaveChanges();
                }

                MessageBox.Show("Thành công!");
                xuLyThem = false;
                ToggleEdit(false);
                LoadData(); // Nạp lại sạch sẽ
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); LoadData(); }
        }

        private void pcbXoa_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Bạn không có quyền xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            if (dgvNhanVien.CurrentRow == null || dgvNhanVien.CurrentRow.IsNewRow) return;

            ActiveIcon(pcbXoa);
            try
            {
                var cellId = dgvNhanVien.CurrentRow.Cells["ID"].Value;
                var cellTenDN = dgvNhanVien.CurrentRow.Cells["TenDangNhap"].Value;

                if (cellId == null || cellTenDN == null) return;

                int deleteId = Convert.ToInt32(cellId);
                string tenDN = cellTenDN.ToString();

                if (tenDN.Equals(currentUser.TenDangNhap, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Không thể tự xóa chính mình!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string lyDo = Interaction.InputBox("Nhập lý do xóa nhân viên:", "Xác nhận xóa", "Nghỉ việc");
                if (string.IsNullOrWhiteSpace(lyDo)) return;

                if (MessageBox.Show($"Xác nhận xóa nhân viên '{tenDN}' với lý do: {lyDo}?", "Cảnh báo",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    var nv = context.NhanViens.Find(deleteId);
                    if (nv != null)
                    {
                        bool daCoHoaDon = context.HoaDonBans.Any(h => h.NhanVienID == deleteId);
                        if (daCoHoaDon)
                        {
                            MessageBox.Show("Nhân viên này đã có dữ liệu hóa đơn, không thể xóa!", "Thông báo");
                            return;
                        }

                        context.NhanViens.Remove(nv);
                        context.SaveChanges();
                        MessageBox.Show("Xóa nhân viên thành công!");
                        LoadData();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi khi xóa: " + ex.Message); }
        }

        private void pcbHuyBo_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbHuyBo);

            // Hủy bỏ dòng tạm thời đang tạo/sửa
            bindingSource.CancelEdit();

            xuLyThem = false;
            ToggleEdit(false);
            LoadData();
        }

        private void pcbThoat_Click(object sender, EventArgs e) => this.Close();

        void CustomGridView()
        {
            dgvNhanVien.AutoGenerateColumns = false;
            dgvNhanVien.Columns.Clear();

            dgvNhanVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "STT",
                HeaderText = "Mã NV",
                Width = 60,
                ReadOnly = true
            });

            dgvNhanVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ID",
                DataPropertyName = "colId", 
                Visible = false
            });

            dgvNhanVien.Columns.Add(new DataGridViewTextBoxColumn { Name = "HoVaTen", DataPropertyName = "HoVaTen", HeaderText = "Họ và tên", FillWeight = 150 });
            dgvNhanVien.Columns.Add(new DataGridViewTextBoxColumn { Name = "DienThoai", DataPropertyName = "DienThoai", HeaderText = "Điện thoại", Width = 100 });
            dgvNhanVien.Columns.Add(new DataGridViewTextBoxColumn { Name = "DiaChi", DataPropertyName = "DiaChi", HeaderText = "Địa chỉ", FillWeight = 120 });
            dgvNhanVien.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenDangNhap", DataPropertyName = "TenDangNhap", HeaderText = "Tên đăng nhập", Width = 120 });
            dgvNhanVien.Columns.Add(new DataGridViewTextBoxColumn { Name = "QuyenHan", DataPropertyName = "QuyenHan", HeaderText = "Quyền hạn", Width = 100 });

            dgvNhanVien.BorderStyle = BorderStyle.None;
            dgvNhanVien.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvNhanVien.BackgroundColor = Color.White;
            dgvNhanVien.RowHeadersVisible = false;
            dgvNhanVien.AllowUserToAddRows = false;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.GridColor = Color.FromArgb(224, 224, 224);

            dgvNhanVien.EnableHeadersVisualStyles = false;
            dgvNhanVien.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvNhanVien.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 136, 229);
            dgvNhanVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvNhanVien.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvNhanVien.ColumnHeadersHeight = 40;

            dgvNhanVien.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvNhanVien.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 150, 136);
            dgvNhanVien.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvNhanVien.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            
        }

        private void dgvNhanVien_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvNhanVien.Columns[e.ColumnIndex].DataPropertyName == "QuyenHan" && e.Value != null)
            {
                string quyen = e.Value.ToString();
                switch (quyen)
                {
                    case "QuanLy": e.Value = "Quản lý"; e.CellStyle.ForeColor = Color.DarkRed; break;
                    case "ThuNgan": e.Value = "Thu ngân"; e.CellStyle.ForeColor = Color.DarkOrange; break;
                    case "BanHang": e.Value = "Bán hàng"; e.CellStyle.ForeColor = Color.DarkGreen; break;
                }
                e.FormattingApplied = true;
            }
        }

        private void dgvNhanVien_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            dgvNhanVien.Rows[e.RowIndex].Cells["STT"].Value = (e.RowIndex + 1).ToString();
        }

        private void pcbNhap_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin()) return;
            ActiveIcon(pcbNhap);
            OpenFileDialog openFile = new OpenFileDialog { Filter = "Excel|*.xls;*.xlsx" };
            if (openFile.ShowDialog() != DialogResult.OK) return;

            try
            {
                int success = 0;
                using (XLWorkbook wb = new XLWorkbook(openFile.FileName))
                {
                    var rows = wb.Worksheet(1).RowsUsed().Skip(1);
                    foreach (var row in rows)
                    {
                        string username = row.Cell(4).GetValue<string>().Trim();
                        if (context.NhanViens.Any(x => x.TenDangNhap == username)) continue;

                        context.NhanViens.Add(new NhanVien
                        {
                            HoVaTen = row.Cell(1).GetValue<string>(),
                            DienThoai = row.Cell(2).GetValue<string>(),
                            DiaChi = row.Cell(3).GetValue<string>(),
                            TenDangNhap = username,
                            MatKhau = BC.HashPassword("123"),
                            QuyenHan = "BanHang"
                        });
                        success++;
                    }
                }
                context.SaveChanges();
                MessageBox.Show($"Đã nhập thành công {success} nhân viên!");
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi Excel: " + ex.Message); }
        }

        private void pcbXuat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXuat);
            SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel|*.xlsx", FileName = "DS_NhanVien.xlsx" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("NhanVien");
                    ws.Cell(1, 1).Value = "Họ Tên";
                    ws.Cell(1, 2).Value = "SĐT";
                    var list = context.NhanViens.ToList();
                    for (int i = 0; i < list.Count; i++)
                    {
                        ws.Cell(i + 2, 1).Value = list[i].HoVaTen;
                        ws.Cell(i + 2, 2).Value = list[i].DienThoai;
                    }
                    wb.SaveAs(sfd.FileName);
                    MessageBox.Show("Xuất Excel thành công!");
                }
            }
        }

        private void pcbTimKiem_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbTimKiem);

            if (!dangTimKiem)
            {
                // BƯỚC 1: BẬT CHẾ ĐỘ TÌM KIẾM
                dangTimKiem = true;
                ToggleEdit(true); // Mở các ô TextBox để người dùng nhập từ khóa

                // Quan trọng: Ngắt kết nối Binding tạm thời để việc nhập từ khóa không ghi đè vào nhân viên đang chọn
                bindingSource.SuspendBinding();

                txtHoVaTen.Clear();
                txtDienThoai.Clear();
                txtDiaChi.Clear(); // Nếu muốn tìm theo địa chỉ
                txtTenDangNhap.Clear();

                pcbLuu.Enabled = false; // Khóa nút lưu để tránh lưu nhầm từ khóa tìm kiếm vào DB
                txtHoVaTen.Focus();

                // Nếu ông dùng ToolTip hoặc Label thì đổi chữ ở đây
                MessageBox.Show("Vui lòng nhập Tên hoặc SĐT cần tìm, sau đó bấm nút Tìm kiếm một lần nữa.", "Chế độ tìm kiếm");
            }
            else
            {
                // BƯỚC 2: THỰC THI TÌM KIẾM
                try
                {
                    using (var db = new QuanLyVatTuContext())
                    {
                        string hoTen = txtHoVaTen.Text.Trim().ToLower();
                        string sdt = txtDienThoai.Text.Trim();

                        // Truy vấn linh hoạt: Tìm gần đúng (Contains) và không phân biệt hoa thường (ToLower)
                        var query = db.NhanViens.AsNoTracking().AsQueryable();

                        if (!string.IsNullOrEmpty(hoTen))
                            query = query.Where(x => x.HoVaTen.ToLower().Contains(hoTen));

                        if (!string.IsNullOrEmpty(sdt))
                            query = query.Where(x => x.DienThoai.Contains(sdt));

                        var ketQua = query.ToList();

                        if (ketQua.Count > 0)
                        {
                            bindingSource.ResumeBinding(); // Kết nối lại Binding
                            bindingSource.DataSource = ketQua;
                            dgvNhanVien.DataSource = bindingSource;
                            MessageBox.Show($"Tìm thấy {ketQua.Count} kết quả!");
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy nhân viên nào khớp với thông tin cung cấp!", "Thông báo");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
                }
            }
        }

        void StyleIcon(PictureBox pcb)
        {
            pcb.Cursor = Cursors.Hand;
            pcb.MouseEnter += (s, e) => { if (pcb.Enabled) pcb.BackColor = Color.LightSkyBlue; };
            pcb.MouseLeave += (s, e) => { pcb.BackColor = Color.Transparent; };
        }

        void ActiveIcon(PictureBox current)
        {
            foreach (Control c in this.Controls) if (c is PictureBox p) p.BackColor = Color.Transparent;
            current.BackColor = Color.LightSkyBlue;
        }

        void PhanQuyen()
        {
            string role = currentUser.QuyenHan?.Trim().ToLower();
            bool isAdmin = role == "quanly";

            pcbThem.Enabled = isAdmin;
            pcbSua.Enabled = isAdmin;
            pcbXoa.Enabled = isAdmin;
            pcbNhap.Enabled = isAdmin;
            pcbHuyBo.Enabled = isAdmin;
        }

        Image MakeGray(Image original)
        {
            if (original == null) return null;
            Bitmap bmp = new Bitmap(original.Width, original.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                ColorMatrix cm = new ColorMatrix(new float[][] { new float[] { .3f, .3f, .3f, 0, 0 }, new float[] { .59f, .59f, .59f, 0, 0 }, new float[] { .11f, .11f, .11f, 0, 0 }, new float[] { 0, 0, 0, 1, 0 }, new float[] { 0, 0, 0, 0, 1 } });
                ImageAttributes attr = new ImageAttributes(); attr.SetColorMatrix(cm);
                g.DrawImage(original, new Rectangle(0, 0, bmp.Width, bmp.Height), 0, 0, original.Width, original.Height, GraphicsUnit.Pixel, attr);
            }
            return bmp;
        }
    }
}