using ClosedXML.Excel;
using QuanLyCuaHangVatTuNongNghiep.Data;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class LoaiSanPhamForm : Form
    {
        QuanLyVatTuContext context;
        BindingSource bindingSource = new BindingSource();
        private NhanVien currentUser;
        bool xuLyThem = false;
        int id = 0;
        bool dangChinhSua = false;
        bool dangTimKiem = false;

        public class LoaiSanPhamView
        {
            public int colId { get; set; }
            public string TenLoai { get; set; }
        }

        public LoaiSanPhamForm(NhanVien user)
        {
            InitializeComponent();
            currentUser = user;

            // Đăng ký Icon Style
            StyleIcon(pcbThem);
            StyleIcon(pcbSua);
            StyleIcon(pcbXoa);
            StyleIcon(pcbLuu); 
            StyleIcon(pcbTimKiem); 
            StyleIcon(pcbNhap);
            StyleIcon(pcbXuat);
            StyleIcon(pcbThoat); 
            StyleIcon(pcbHuyBo);


            dgvLoaiSanPham.CellClick += dgvLoaiSanPham_CellClick;
        }

        private void LoaiSanPhamForm_Load(object sender, EventArgs e)
        {
            CustomGridView(); // Gọi định dạng lưới trước
            LoadData();       // Đổ dữ liệu sau
            ToggleEdit(false);
            PhanQuyenUI();
        }

        void PhanQuyenUI()
        {
            if (currentUser == null) return;
            bool isManager = (currentUser.QuyenHan == "QuanLy");
            pcbThem.Visible = pcbSua.Visible = pcbXoa.Visible = pcbLuu.Visible =
            pcbHuyBo.Visible = pcbNhap.Visible = pcbXuat.Visible = isManager;
            if (!isManager) txtTenLoai.Enabled = false;
        }

        void ToggleEdit(bool isEditing)
        {
            dangChinhSua = isEditing;
            bool isManager = (currentUser != null && currentUser.QuyenHan == "QuanLy");
            txtTenLoai.Enabled = isEditing;
            pcbLuu.Enabled = isEditing;
            pcbHuyBo.Enabled = isEditing;
            pcbThem.Enabled = !isEditing && isManager;
            pcbSua.Enabled = !isEditing && isManager;
            pcbXoa.Enabled = !isEditing && isManager;
            pcbLuu.BackColor = (isEditing) ? Color.Transparent : Color.Gray;
        }

        void LoadData()
        {
            try
            {
                if (context != null) context.Dispose();
                context = new QuanLyVatTuContext();

                // Lấy trực tiếp danh sách thực thể để BindingSource hỗ trợ AddNew()
                var data = context.LoaiSanPhams.AsNoTracking().ToList();

                bindingSource.DataSource = data;
                dgvLoaiSanPham.DataSource = bindingSource;

                SetupBindings();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }
        void SetupBindings()
        {
            // Xóa liên kết cũ để tránh chồng chéo
            txtTenLoai.DataBindings.Clear();

            // Nối dây điện (Binding) với thuộc tính TenLoai của thực thể
            txtTenLoai.DataBindings.Add("Text", bindingSource, "TenLoai", true, DataSourceUpdateMode.OnPropertyChanged);
        }
        void CustomGridView()
        {
            dgvLoaiSanPham.AutoGenerateColumns = false;
            dgvLoaiSanPham.Columns.Clear();

            // Cột Mã Loại
            dgvLoaiSanPham.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colId",
                DataPropertyName = "colId", // Khớp chính xác với tên trong class LoaiSanPham
                HeaderText = "Mã Loại",
                Width = 80
            });

            // Cột Tên Loại
            dgvLoaiSanPham.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TenLoai",
                DataPropertyName = "TenLoai",
                HeaderText = "Tên Loại Sản Phẩm"
            });

            dgvLoaiSanPham.BorderStyle = BorderStyle.None;
            dgvLoaiSanPham.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLoaiSanPham.BackgroundColor = Color.White;
            dgvLoaiSanPham.RowHeadersVisible = false;
            dgvLoaiSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLoaiSanPham.GridColor = Color.FromArgb(224, 224, 224);

            dgvLoaiSanPham.EnableHeadersVisualStyles = false;
            dgvLoaiSanPham.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 136, 229);
            dgvLoaiSanPham.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLoaiSanPham.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvLoaiSanPham.ColumnHeadersHeight = 40;

            dgvLoaiSanPham.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvLoaiSanPham.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 150, 136);
            dgvLoaiSanPham.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvLoaiSanPham.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvLoaiSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvLoaiSanPham.Columns["colId"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Hiệu ứng Hover
            dgvLoaiSanPham.CellMouseEnter += (s, e) => { if (e.RowIndex >= 0) dgvLoaiSanPham.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(224, 247, 250); };
            dgvLoaiSanPham.CellMouseLeave += (s, e) => { if (e.RowIndex >= 0) dgvLoaiSanPham.Rows[e.RowIndex].DefaultCellStyle.BackColor = (e.RowIndex % 2 == 0) ? Color.White : Color.FromArgb(245, 245, 245); };
        }

        private void pcbThem_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin()) return;
            ActiveIcon(pcbThem);
            xuLyThem = true;
            dangTimKiem = false;
            ToggleEdit(true);

            // 1. Tính toán mã ID tạm thời để hiện lên Grid cho đẹp
            int nextId = 1;
            if (dgvLoaiSanPham.Rows.Count > 0)
            {
                var list = (List<LoaiSanPham>)bindingSource.DataSource;
                nextId = list.Max(x => x.colId) + 1;
            }

            // 2. Tạo dòng mới và gán ID tạm
            var newLSP = (LoaiSanPham)bindingSource.AddNew();
            newLSP.colId = nextId;

            // 3. Cuộn lưới xuống dòng cuối cùng
            dgvLoaiSanPham.FirstDisplayedScrollingRowIndex = dgvLoaiSanPham.RowCount - 1;
            dgvLoaiSanPham.Rows[dgvLoaiSanPham.RowCount - 1].Selected = true;

            txtTenLoai.Text = "";
            txtTenLoai.Focus();
        }

        private void pcbSua_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin()) return;
            if (dgvLoaiSanPham.CurrentRow == null) { MessageBox.Show("Chọn loại cần sửa!"); return; }
            ActiveIcon(pcbSua);
            xuLyThem = false;
            ToggleEdit(true);
            txtTenLoai.Focus();
        }

        private void pcbLuu_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin()) return;
            string tenMoi = txtTenLoai.Text.Trim();
            if (string.IsNullOrWhiteSpace(tenMoi)) { MessageBox.Show("Nhập tên loại!"); return; }

            try
            {
                if (xuLyThem)
                {
                    // SQL tự tăng ID nên ko cần gán colId ở đây
                    context.LoaiSanPhams.Add(new LoaiSanPham { TenLoai = tenMoi });
                }
                else
                {
                    // Lấy ID thật từ dòng đang chọn trên Grid
                    int idThat = Convert.ToInt32(dgvLoaiSanPham.CurrentRow.Cells["colId"].Value);
                    var obj = context.LoaiSanPhams.Find(idThat);
                    if (obj != null) obj.TenLoai = tenMoi;
                }
                context.SaveChanges();
                MessageBox.Show("Lưu thành công!");
                ToggleEdit(false);
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void dgvLoaiSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dangChinhSua || e.RowIndex < 0) return;
            var row = dgvLoaiSanPham.Rows[e.RowIndex];
            if (row.Cells["colId"].Value != null)
                id = Convert.ToInt32(row.Cells["colId"].Value);
            txtTenLoai.Text = row.Cells["TenLoai"].Value?.ToString() ?? "";
        }

        private void pcbTimKiem_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbTimKiem);

            if (!dangTimKiem)
            {
                // BƯỚC 1: BẬT CHẾ ĐỘ TÌM KIẾM

                dangTimKiem = true;
                ToggleEdit(true); // Mở các ô TextBox để người dùng nhập từ khóa
                pcbLuu.Enabled = false; // Khóa nút Lưu để tránh lưu nhầm từ khóa vào DB

                // QUAN TRỌNG: Ngắt kết nối Binding tạm thời
                // Để khi Clear TextBox không làm mất tên Loại ở dòng đang chọn
                bindingSource.SuspendBinding();

                txtTenLoai.Clear();
                // Xóa thêm các trường khác nếu Form này có (ví dụ: txtMoTa)

                txtTenLoai.Focus();
                MessageBox.Show("Nhập Tên loại cần tìm, sau đó bấm nút Tìm kiếm một lần nữa.", "Chế độ tìm kiếm");
            }
            else
            {
                // BƯỚC 2: THỰC THI TRUY VẤN
                try
                {
                    using (var db = new QuanLyVatTuContext())
                    {
                        string keyword = txtTenLoai.Text.Trim().ToLower();

                        // Dùng AsNoTracking để tìm nhanh và nhẹ bộ nhớ
                        var query = db.LoaiSanPhams.AsNoTracking().AsQueryable();

                        if (!string.IsNullOrWhiteSpace(keyword))
                        {
                            query = query.Where(x => x.TenLoai.ToLower().Contains(keyword));
                        }

                        // Chuyển đổi sang View Model nếu cần hoặc lấy trực tiếp
                        var ketQua = query.Select(x => new LoaiSanPhamView
                        {
                            colId = x.colId,
                            TenLoai = x.TenLoai
                        }).ToList();

                        // Kết nối lại Binding trước khi gán dữ liệu mới
                        bindingSource.ResumeBinding();

                        if (ketQua.Count > 0)
                        {
                            bindingSource.DataSource = ketQua;
                            dgvLoaiSanPham.DataSource = bindingSource;
                            MessageBox.Show($"Tìm thấy {ketQua.Count} kết quả!");
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy loại sản phẩm nào khớp với từ khóa!", "Thông báo");
                            LoadData(); // Quay lại danh sách gốc nếu không tìm thấy
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
                    bindingSource.ResumeBinding(); // Đảm bảo ResumeBinding ngay cả khi lỗi
                }

                // Sau khi tìm xong, có thể giữ trạng thái hoặc reset dangTimKiem tùy nhu cầu của ông
            }
        }

        private void pcbThoat_Click(object sender, EventArgs e) => this.Close();

        void StyleIcon(PictureBox pcb)
        {
            pcb.Cursor = Cursors.Hand; pcb.SizeMode = PictureBoxSizeMode.Zoom;
            pcb.MouseEnter += (s, e) => { if (pcb.Enabled) pcb.BackColor = Color.FromArgb(0, 120, 215); };
            pcb.MouseLeave += (s, e) => pcb.BackColor = Color.Transparent;
        }

        void ActiveIcon(PictureBox current)
        {
            foreach (Control c in this.Controls) if (c is PictureBox p) p.BackColor = Color.Transparent;
            current.BackColor = Color.FromArgb(0, 120, 215);
        }

        private void pcbNhap_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbNhap);
            if (!AuthHelper.IsAdmin()) return;
            OpenFileDialog open = new OpenFileDialog { Filter = "Excel|*.xls;*.xlsx" };
            if (open.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    int count = 0;
                    using (XLWorkbook wb = new XLWorkbook(open.FileName))
                    {
                        var sheet = wb.Worksheet(1);
                        foreach (var row in sheet.RowsUsed().Skip(1))
                        {
                            string ten = row.Cell(2).Value.ToString().Trim();
                            if (!string.IsNullOrEmpty(ten) && !context.LoaiSanPhams.Any(x => x.TenLoai.ToLower() == ten.ToLower()))
                            {
                                context.LoaiSanPhams.Add(new LoaiSanPham { TenLoai = ten });
                                count++;
                            }
                        }
                        context.SaveChanges();
                    }
                    MessageBox.Show($"Nhập thành công {count} dòng!");
                    LoadData();
                }
                catch (Exception ex) { MessageBox.Show("Lỗi Excel: " + ex.Message); }
            }
        }

        private void pcbXuat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXuat);
            if (!AuthHelper.IsAdmin()) return;
            SaveFileDialog save = new SaveFileDialog { Filter = "Excel|*.xlsx", FileName = "DS_LoaiSanPham.xlsx" };
            if (save.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.Add("Mã Loại", typeof(int));
                    table.Columns.Add("Tên Loại", typeof(string));
                    foreach (var p in context.LoaiSanPhams.ToList()) table.Rows.Add(p.colId, p.TenLoai);
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        wb.Worksheets.Add(table, "LoaiSanPham").Columns().AdjustToContents();
                        wb.SaveAs(save.FileName);
                    }
                    MessageBox.Show("Xuất thành công!");
                }
                catch (Exception ex) { MessageBox.Show("Lỗi xuất file: " + ex.Message); }
            }
        }

        private void pcbXoa_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra quyền (Chỉ quản lý mới được xóa)
            if (currentUser.QuyenHan != "QuanLy") return;

            // 2. Kiểm tra xem người dùng đã chọn dòng nào chưa
            if (dgvLoaiSanPham.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn loại sản phẩm cần xóa từ danh sách!", "Thông báo");
                return;
            }

            // Hiệu ứng icon active
            ActiveIcon(pcbXoa);

            // 3. Xác nhận xóa
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa loại sản phẩm này?\nLưu ý: Hành động này không thể hoàn tác.",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    // Lấy ID từ dòng đang chọn
                    int deleteId = Convert.ToInt32(dgvLoaiSanPham.CurrentRow.Cells["colId"].Value);

                    using (var db = new QuanLyVatTuContext())
                    {
                        var lsp = db.LoaiSanPhams.Find(deleteId);
                        if (lsp != null)
                        {
                            db.LoaiSanPhams.Remove(lsp);
                            db.SaveChanges();
                            MessageBox.Show("Đã xóa loại sản phẩm thành công!", "Thành công");
                        }
                    }

                    // Tải lại dữ liệu lên lưới
                    LoadData();
                }
                catch (Exception)
                {
                    // Lỗi này thường xảy ra nếu loại sản phẩm này đang có Sản phẩm thuộc về nó (ràng buộc khóa ngoại)
                    MessageBox.Show("Không thể xóa loại sản phẩm này vì đang có các sản phẩm liên quan trong hệ thống!",
                        "Lỗi ràng buộc", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void pcbHuyBo_Click(object sender, EventArgs e)
        {
            // 1. Hiệu ứng icon active
            ActiveIcon(pcbHuyBo);

            // 2. PHỤC HỒI BINDING (Quan trọng nhất)        
            try
            {
                bindingSource.ResumeBinding();
            }
            catch { /* Phòng trường hợp chưa Suspend thì không báo lỗi */ }

            // 3. Hủy các thay đổi chưa lưu trên BindingSource
            bindingSource.CancelEdit();

            // 4. RESET TẤT CẢ TRẠNG THÁI BIẾN CỜ
            xuLyThem = false;
            dangChinhSua = false;
            dangTimKiem = false; // Phải đưa cái này về false để nút Tìm kiếm chạy lại từ đầu

            // 5. Khóa các control nhập liệu và nạp lại dữ liệu gốc
            ToggleEdit(false);
            LoadData();

            // 6. Đưa giao diện về trạng thái sạch sẽ
            if (dgvLoaiSanPham.RowCount > 0)
            {
                dgvLoaiSanPham.Rows[0].Selected = true; // Chọn dòng đầu tiên cho đẹp
            }
        }
    }
}