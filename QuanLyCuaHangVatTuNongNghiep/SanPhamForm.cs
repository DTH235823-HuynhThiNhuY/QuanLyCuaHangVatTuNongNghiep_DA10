using ClosedXML.Excel;
using QuanLyCuaHangVatTuNongNghiep.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class SanPhamForm : Form
    {
        QuanLyVatTuContext context;
        BindingSource bindingSource = new BindingSource();
        private NhanVien currentUser;

        bool xuLyThem = false;
        int id = 0;
        bool dangChinhSua = false;
        bool dangTimKiem = false;

        string currentImageName = "";
        string imagesFolder = Path.Combine(Application.StartupPath, "Images");

        public SanPhamForm(NhanVien user)
        {
            InitializeComponent();
            currentUser = user;

            // Đăng ký sự kiện Icon
            StyleIcon(pcbThem); StyleIcon(pcbSua); StyleIcon(pcbXoa);
            StyleIcon(pcbLuu); StyleIcon(pcbTimKiem); StyleIcon(pcbNhap);
            StyleIcon(pcbXuat); StyleIcon(pcbThoat); StyleIcon(pcbHuyBo);
        }

        private void SanPhamForm_Load(object sender, EventArgs e)
        {
            if (!Directory.Exists(imagesFolder)) Directory.CreateDirectory(imagesFolder);

            CustomGridView(); // 1. Tạo khung và định dạng trước
            LoadComboBox();   // 2. Nạp các combo
            LoadData();       // 3. Đổ dữ liệu vào sau cùng
            ToggleEdit(false);
            PhanQuyenUI();
        }

        void CustomGridView()
        {
            dgvSanPham.AutoGenerateColumns = false;
            dgvSanPham.Columns.Clear();

            // Cột Ảnh
            dgvSanPham.Columns.Add(new DataGridViewImageColumn { Name = "AnhHienThi", DataPropertyName = "AnhHienThi", HeaderText = "Ảnh", ImageLayout = DataGridViewImageCellLayout.Zoom, Width = 60 });

            // Cột STT ảo (Giảm dần)
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { Name = "STT", HeaderText = "Mã", Width = 40, ReadOnly = true });

            // Cột ID THẬT (Ẩn đi)
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id_That", DataPropertyName = "ID", Visible = false });

            // Các cột thông tin
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenSanPham", DataPropertyName = "TenSanPham", HeaderText = "Tên Sản Phẩm", FillWeight = 180 });
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { Name = "LoaiSanPham", DataPropertyName = "LoaiSanPham", HeaderText = "Loại", FillWeight = 100 });
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { Name = "DonViTinh", HeaderText = "ĐVT", DataPropertyName = "DonViTinh", Width = 55 });
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoLuongTon", HeaderText = "Tồn", DataPropertyName = "SoLuongTon", Width = 55 });

            var colGiaNhap = new DataGridViewTextBoxColumn { Name = "GiaNhap", DataPropertyName = "GiaNhap", HeaderText = "Giá Nhập", FillWeight = 100 };
            colGiaNhap.DefaultCellStyle.Format = "N0";
            dgvSanPham.Columns.Add(colGiaNhap);

            var colGiaBan = new DataGridViewTextBoxColumn { Name = "GiaBan", DataPropertyName = "GiaBan", HeaderText = "Giá Bán", FillWeight = 100 };
            colGiaBan.DefaultCellStyle.Format = "N0";
            dgvSanPham.Columns.Add(colGiaBan);

            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { Name = "NhaCungCap", DataPropertyName = "NhaCungCap", HeaderText = "Nhà Cung Cấp", FillWeight = 140 });
            dgvSanPham.RowTemplate.Height = 60; // Chiều cao đủ để xem ảnh mini
            dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // Ép các cột dãn đầy lưới
            dgvSanPham.BackgroundColor = Color.White;
            dgvSanPham.BorderStyle = BorderStyle.None;
            dgvSanPham.RowHeadersVisible = false;
            dgvSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Header màu xanh dương (Deep Sky Blue)
            dgvSanPham.EnableHeadersVisualStyles = false;
            dgvSanPham.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 136, 229);
            dgvSanPham.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSanPham.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvSanPham.ColumnHeadersHeight = 45;

            // Màu xen kẽ giữa các dòng
            dgvSanPham.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);

            // Khi chọn dòng hiện màu xanh Teal
            dgvSanPham.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 150, 136);
            dgvSanPham.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvSanPham.RowPostPaint -= dgvSanPham_RowPostPaint;
            dgvSanPham.RowPostPaint += dgvSanPham_RowPostPaint;
        }
        // ================= PHÂN QUYỀN =================
        void PhanQuyenUI()
        {
            if (currentUser == null) return;
            bool isManager = (currentUser.QuyenHan == "QuanLy");
            pcbThem.Visible = pcbSua.Visible = pcbXoa.Visible = pcbLuu.Visible = pcbHuyBo.Visible = pcbNhap.Visible = pcbXuat.Visible = isManager;
        }

        void ToggleEdit(bool isEditing)
        {
            dangChinhSua = isEditing;
            bool isManager = (currentUser != null && currentUser.QuyenHan == "QuanLy");
            txtTenSanPham.Enabled = txtDonViTinh.Enabled = cboNhaCungCap.Enabled = cboLoaiSanPham.Enabled =
            numSoLuongTon.Enabled = numGiaNhap.Enabled = numGiaBan.Enabled = isEditing;
            if (dtpHanSuDung != null) dtpHanSuDung.Enabled = isEditing;
            btnDoiAnh.Enabled = pcbLuu.Enabled = pcbHuyBo.Enabled = isEditing;
            pcbThem.Enabled = pcbSua.Enabled = pcbXoa.Enabled = !isEditing && isManager;
            pcbLuu.BackColor = isEditing ? Color.Transparent : Color.Gray;
        }

        void LoadData()
        {
            try
            {
                if (context != null) context.Dispose();
                context = new QuanLyVatTuContext();

                var rawData = context.SanPhams
                    .Include(x => x.LoaiSanPham).Include(x => x.NhaCungCap)
                    .AsNoTracking()
                    .OrderByDescending(x => x.colId)
                    .ToList();

                var listData = rawData.Select(x => new DanhSachSanPham
                {
                    ID = x.colId,
                    TenSanPham = x.TenSanPham,
                    LoaiSanPham = x.LoaiSanPham?.TenLoai ?? "Trống",
                    DonViTinh = x.DonViTinh,
                    NhaCungCap = x.NhaCungCap?.TenNhaCungCap ?? "Trống",
                    SoLuongTon = x.SoLuongTon,
                    GiaNhap = x.GiaNhap,
                    GiaBan = x.GiaBan,
                    HinhAnh = x.HinhAnh
                }).ToList();

                foreach (var item in listData)
                {
                    if (!string.IsNullOrEmpty(item.HinhAnh))
                        item.AnhHienThi = LoadImageSafe(Path.Combine(imagesFolder, item.HinhAnh));
                }

                dgvSanPham.DataSource = null;
                bindingSource.DataSource = listData;
                dgvSanPham.DataSource = bindingSource;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }

        void LoadComboBox()
        {
            if (context == null) context = new QuanLyVatTuContext();
            cboLoaiSanPham.DataSource = context.LoaiSanPhams.AsNoTracking().ToList();
            cboLoaiSanPham.DisplayMember = "TenLoai"; cboLoaiSanPham.ValueMember = "colId";
            cboNhaCungCap.DataSource = context.NhaCungCaps.AsNoTracking().ToList();
            cboNhaCungCap.DisplayMember = "TenNhaCungCap"; cboNhaCungCap.ValueMember = "NhaCungCapID";
            cboLoaiSanPham.SelectedIndex = -1; cboNhaCungCap.SelectedIndex = -1;
        }

        private void pcbThem_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbThem);
            xuLyThem = true;
            ToggleEdit(true);

            var list = (List<DanhSachSanPham>)bindingSource.DataSource;
            var newItem = new DanhSachSanPham { ID = 0, TenSanPham = "", SoLuongTon = 0 };
            list.Insert(0, newItem); // Chèn vào đầu để STT lớn nhất

            bindingSource.ResetBindings(false);
            dgvSanPham.Rows[0].Selected = true;
            txtTenSanPham.Focus();
        }

        private void pcbSua_Click(object sender, EventArgs e)
        {
            if (dgvSanPham.CurrentRow == null) return;
            ActiveIcon(pcbSua);
            xuLyThem = false;
            ToggleEdit(true);
            id = Convert.ToInt32(dgvSanPham.CurrentRow.Cells["Id_That"].Value);
        }
        private void pcbLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenSanPham.Text)) { MessageBox.Show("Nhập tên SP!"); return; }
            if (cboLoaiSanPham.SelectedValue == null || cboNhaCungCap.SelectedValue == null) { MessageBox.Show("Chọn Loại và NCC!"); return; }

            try
            {
                using (var db = new QuanLyVatTuContext())
                {
                    SanPham sp;
                    if (xuLyThem)
                    {
                        sp = new SanPham();
                        db.SanPhams.Add(sp);
                    }
                    else
                    {
                        int idSua = Convert.ToInt32(dgvSanPham.CurrentRow.Cells["Id_That"].Value);
                        sp = db.SanPhams.Find(idSua);
                        if (sp == null) return;
                    }

                    sp.TenSanPham = txtTenSanPham.Text.Trim();
                    sp.DonViTinh = txtDonViTinh.Text.Trim();
                    sp.LoaiSanPhamID = (int)cboLoaiSanPham.SelectedValue;
                    sp.NhaCungCapID = (int)cboNhaCungCap.SelectedValue;
                    sp.GiaNhap = numGiaNhap.Value;
                    sp.GiaBan = numGiaBan.Value;
                    sp.SoLuongTon = (int)numSoLuongTon.Value;
                    sp.HinhAnh = currentImageName;

                    db.SaveChanges();
                    MessageBox.Show("Lưu thành công!");
                    xuLyThem = false;
                    ToggleEdit(false);
                    LoadData();
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi lưu: " + (ex.InnerException?.Message ?? ex.Message)); }
        }

        private void pcbXoa_Click(object sender, EventArgs e)
        {
            if (dgvSanPham.CurrentRow == null) return;
            ActiveIcon(pcbXoa);
            int delId = Convert.ToInt32(dgvSanPham.CurrentRow.Cells["Id_That"].Value);

            if (MessageBox.Show("Xác nhận xóa?", "Cảnh báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (var db = new QuanLyVatTuContext())
                    {
                        var sp = db.SanPhams.Find(delId); // Tìm theo colId
                        if (sp != null) { db.SanPhams.Remove(sp); db.SaveChanges(); LoadData(); }
                    }
                }
                catch { MessageBox.Show("Sản phẩm đang được dùng trong hóa đơn, không thể xóa!"); }
            }
        }

        private void pcbHuyBo_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbHuyBo);

            // Nếu đang thêm mà hủy, thì nạp lại data để mất cái dòng trống ở đầu
            if (xuLyThem)
            {
                LoadData();
            }

            xuLyThem = false;
            dangTimKiem = false;
            ToggleEdit(false);
        }

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dangChinhSua) return;
            var item = dgvSanPham.Rows[e.RowIndex].DataBoundItem as DanhSachSanPham;
            if (item == null) return;

            id = item.ID;
            txtTenSanPham.Text = item.TenSanPham;
            txtDonViTinh.Text = item.DonViTinh;
            cboLoaiSanPham.Text = item.LoaiSanPham;
            cboNhaCungCap.Text = item.NhaCungCap;
            numGiaNhap.Value = item.GiaNhap;
            numGiaBan.Value = item.GiaBan;
            currentImageName = item.HinhAnh;

            // Chặn lỗi Value out of range cho numSoLuongTon
            numSoLuongTon.Value = Math.Max(numSoLuongTon.Minimum, Math.Min(numSoLuongTon.Maximum, item.SoLuongTon));
            picHinhAnh.Image = item.AnhHienThi;
        }

        private void pcbTimKiem_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbTimKiem);

            if (!dangTimKiem)
            {
                // BƯỚC 1: BẬT CHẾ ĐỘ TÌM KIẾM
                dangTimKiem = true;
                ToggleEdit(true); // Mở TextBox để nhập từ khóa
                pcbLuu.Enabled = false; // Khóa nút Lưu

                // QUAN TRỌNG: Ngắt kết nối Binding để không làm mất tên SP ở dòng đang chọn khi Clear
                bindingSource.SuspendBinding();

                // Xóa trắng các ô nhập để người dùng điền thông tin cần tìm
                txtTenSanPham.Clear();
                // Nếu ông muốn tìm theo Loại hoặc NCC qua ComboBox thì để nguyên, 
                // nhưng ở đây tui tập trung vào từ khóa tên SP theo code cũ của ông.

                txtTenSanPham.Focus();
                MessageBox.Show("Nhập Tên sản phẩm hoặc Loại cần tìm, sau đó bấm nút Tìm kiếm một lần nữa.", "Chế độ tìm kiếm");
            }
            else
            {
                // BƯỚC 2: THỰC THI TRUY VẤN
                try
                {
                    using (var db = new QuanLyVatTuContext())
                    {
                        string k = txtTenSanPham.Text.Trim().ToLower();

                        // Truy vấn lấy dữ liệu kèm theo các bảng liên quan
                        var query = db.SanPhams
                            .Include(x => x.LoaiSanPham)
                            .Include(x => x.NhaCungCap)
                            .AsNoTracking()
                            .AsQueryable();

                        if (!string.IsNullOrEmpty(k))
                        {
                            query = query.Where(x => x.TenSanPham.ToLower().Contains(k) ||
                                                   (x.LoaiSanPham != null && x.LoaiSanPham.TenLoai.ToLower().Contains(k)));
                        }

                        // Chuyển đổi sang danh sách hiển thị (ViewModel)
                        var res = query.Select(x => new DanhSachSanPham
                        {
                            ID = x.colId,
                            TenSanPham = x.TenSanPham,
                            LoaiSanPham = x.LoaiSanPham.TenLoai,
                            DonViTinh = x.DonViTinh,
                            NhaCungCap = x.NhaCungCap.TenNhaCungCap,
                            SoLuongTon = x.SoLuongTon,
                            GiaNhap = x.GiaNhap,
                            GiaBan = x.GiaBan,
                            HanSuDung = x.HanSuDung,
                            HinhAnh = x.HinhAnh
                        }).ToList();

                        // Xử lý nạp ảnh cho kết quả tìm kiếm
                        foreach (var item in res)
                        {
                            if (!string.IsNullOrEmpty(item.HinhAnh))
                            {
                                // Đảm bảo imagesFolder đã được khai báo toàn cục trong Form của ông
                                string fullPath = Path.Combine(imagesFolder, item.HinhAnh);
                                item.AnhHienThi = LoadImageSafe(fullPath);
                            }
                        }

                        // Kết nối lại Binding trước khi gán dữ liệu mới
                        bindingSource.ResumeBinding();

                        if (res.Count > 0)
                        {
                            bindingSource.DataSource = res;
                            dgvSanPham.DataSource = bindingSource;
                            MessageBox.Show($"Tìm thấy {res.Count} sản phẩm!");
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy sản phẩm nào khớp với từ khóa!", "Thông báo");
                            LoadData(); // Quay lại danh sách gốc
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
                    bindingSource.ResumeBinding();
                }
            }
        }

        private void btnDoiAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Cập nhật hình ảnh sản phẩm";
            openFileDialog.Filter = "Tệp tin hình ảnh|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog.Multiselect = false;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // 1. Tạo tên file mới bằng Guid để không bị trùng và không lo lỗi tiếng Việt
                string ext = Path.GetExtension(openFileDialog.FileName);
                string newFileName = Guid.NewGuid().ToString() + ext; // Tạo tên dạng: a1b2c3d4...jpg
                string fileSavePath = Path.Combine(imagesFolder, newFileName);

                // 2. Kiểm tra thư mục
                if (!Directory.Exists(imagesFolder))
                {
                    Directory.CreateDirectory(imagesFolder);
                }

                // 3. Copy ảnh vào thư mục Images của project
                File.Copy(openFileDialog.FileName, fileSavePath, true);

                // 4. Cập nhật vào Database
                if (dgvSanPham.CurrentRow != null)
                {
                    int selectedId = Convert.ToInt32(dgvSanPham.CurrentRow.Cells["Id_That"].Value);
                    var sp = context.SanPhams.Find(selectedId);
                    if (sp != null)
                    {
                        sp.HinhAnh = newFileName; // Lưu tên file mới vào DB
                        context.SanPhams.Update(sp);
                        context.SaveChanges();
                    }
                }

                // 5. Load lại dữ liệu và hiển thị lên PictureBox ngay lập tức
                currentImageName = newFileName;
                picHinhAnh.Image = LoadImageSafe(fileSavePath);
                LoadData(); // Để cập nhật lại ảnh trên GridView
            }
        }

        private Image LoadImageSafe(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return null;
            try
            {
                using (var bmp = new Bitmap(path))
                {
                    // Tạo một bản sao mới của ảnh để giải phóng file gốc ngay lập tức
                    return new Bitmap(bmp);
                }
            }
            catch { return null; }
        }

        void StyleIcon(PictureBox pcb)
        {
            pcb.Cursor = Cursors.Hand; pcb.SizeMode = PictureBoxSizeMode.Zoom;
            pcb.MouseEnter += (s, e) => { if (pcb.Enabled) pcb.BackColor = Color.LightSkyBlue; };
            pcb.MouseLeave += (s, e) => { pcb.BackColor = Color.Transparent; };
        }

        void ActiveIcon(PictureBox current)
        {
            foreach (Control c in this.Controls) if (c is PictureBox p) p.BackColor = Color.Transparent;
            current.BackColor = Color.LightSkyBlue;
        }

        private void pcbXuat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXuat);
            SaveFileDialog save = new SaveFileDialog { Filter = "Excel|*.xlsx", FileName = "DanhSachSanPham.xlsx" };
            if (save.ShowDialog() != DialogResult.OK) return;
            try
            {
                DataTable table = new DataTable();
                table.Columns.AddRange(new DataColumn[] {
                    new DataColumn("ID", typeof(int)),
                    new DataColumn("TenSanPham", typeof(string)),
                    new DataColumn("LoaiSanPhamID", typeof(int)),
                    new DataColumn("DonViTinh", typeof(string)),
                    new DataColumn("GiaNhap", typeof(decimal)),
                    new DataColumn("GiaBan", typeof(decimal)),
                    new DataColumn("HanSuDung", typeof(string)),
                    new DataColumn("HinhAnh", typeof(string)),
                    new DataColumn("NhaCungCapID", typeof(int)),
                    new DataColumn("SoLuongTon", typeof(int))
                });

                foreach (var sp in context.SanPhams.ToList())
                {
                    table.Rows.Add(sp.colId, sp.TenSanPham, sp.LoaiSanPhamID, sp.DonViTinh, sp.GiaNhap, sp.GiaBan,
                                   sp.HanSuDung.HasValue ? sp.HanSuDung.Value.ToString("dd/MM/yyyy") : "",
                                   sp.HinhAnh, sp.NhaCungCapID, sp.SoLuongTon);
                }

                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(table, "SanPham").Columns().AdjustToContents();
                    wb.SaveAs(save.FileName);
                }
                MessageBox.Show("Xuất Excel thành công!");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi xuất Excel: " + ex.Message); }
        }

        private void pcbNhap_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbNhap);
            OpenFileDialog open = new OpenFileDialog { Filter = "Excel|*.xls;*.xlsx" };
            if (open.ShowDialog() != DialogResult.OK) return;
            try
            {
                int count = 0;
                using (XLWorkbook wb = new XLWorkbook(open.FileName))
                {
                    var sheet = wb.Worksheet(1);
                    foreach (IXLRow row in sheet.RowsUsed().Skip(1))
                    {
                        SanPham sp = new SanPham
                        {
                            TenSanPham = row.Cell(2).Value.ToString(),
                            DonViTinh = row.Cell(4).Value.ToString()
                        };
                        if (int.TryParse(row.Cell(3).Value.ToString(), out int loaiID)) sp.LoaiSanPhamID = loaiID;
                        if (int.TryParse(row.Cell(9).Value.ToString(), out int ncc)) sp.NhaCungCapID = ncc;
                        if (int.TryParse(row.Cell(10).Value.ToString(), out int sl)) sp.SoLuongTon = sl;
                        if (decimal.TryParse(row.Cell(5).Value.ToString(), out decimal giaNhap)) sp.GiaNhap = giaNhap;
                        if (decimal.TryParse(row.Cell(6).Value.ToString(), out decimal giaBan)) sp.GiaBan = giaBan;
                        sp.HinhAnh = row.Cell(8).Value.ToString();
                        context.SanPhams.Add(sp);
                        count++;
                    }
                    context.SaveChanges();
                }
                MessageBox.Show($"Nhập thành công {count} sản phẩm!");
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi Import: " + ex.Message); }
        }

        private void pcbThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvSanPham_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            // Lấy tổng số dòng hiện có trên lưới (bao gồm cả dòng mới chèn)
            int tongSoDong = dgvSanPham.Rows.Count;

            // Tính toán số thứ tự ngược: Dòng đầu tiên (Index 0) sẽ có STT cao nhất
            // Ví dụ: Có 10 dòng thì dòng Index 0 sẽ hiện STT là 10, Index 1 hiện 9...
            string sttNguoc = (tongSoDong - e.RowIndex).ToString();

            // Vẽ STT vào cột ảo đã tạo
            dgvSanPham.Rows[e.RowIndex].Cells["STT"].Value = sttNguoc;
        }
    }
}