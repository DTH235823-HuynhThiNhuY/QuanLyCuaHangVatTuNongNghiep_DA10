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
using Microsoft.VisualBasic;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class CongNoForm : Form
    {
        // --- KHAI BÁO BIẾN TOÀN CỤC ---
        QuanLyVatTuContext context;
        BindingSource bindingSource = new BindingSource(); // Cầu nối giữa List dữ liệu và DataGridView
        int currentId = -1;       // Lưu ID của dòng đang chọn để Sửa/Xóa
        bool xuLyThem = false;    // Cờ đánh dấu đang ở trạng thái Thêm mới hay Sửa
        bool dangTimKiem = false; // Cờ đánh dấu đang thực hiện lọc dữ liệu
        private NhanVien currentUser; // Lưu thông tin người đang đăng nhập

        public CongNoForm(NhanVien user)
        {
            InitializeComponent();
            currentUser = user;

            // Thiết lập hiệu ứng hình ảnh cho các nút bấm (Icon)
            StyleIcon(pcbThem); StyleIcon(pcbSua); StyleIcon(pcbXoa);
            StyleIcon(pcbLuu); StyleIcon(pcbTimKiem); StyleIcon(pcbNhap);
            StyleIcon(pcbXuat); StyleIcon(pcbThoat); StyleIcon(pcbHuyBo);

            // Gán sự kiện: Mỗi khi số tiền "Đã thanh toán" thay đổi thì tính lại số "Còn nợ" ngay lập tức
            txtDaThanhToan.TextChanged += (s, e) => TinhNo();
        }

        // --- PHẦN 1: QUẢN LÝ DỮ LIỆU ---

        private void CongNoForm_Load(object sender, EventArgs e)
        {
            context = new QuanLyVatTuContext();
            CustomGridView();    // Vẽ bảng
            LoadComboHoaDon();   // Nạp danh sách mã hóa đơn vào ComboBox
            LoadData();          // Lấy dữ liệu công nợ từ SQL hiện lên bảng
            SetupBindings();     // Đồng bộ các ô nhập liệu với dòng đang chọn trên bảng
            ToggleEdit(false);   // Khóa các ô nhập liệu (chỉ khi bấm Thêm/Sửa mới mở)
            PhanQuyenChuyenSau(); // Ẩn/Hiện nút dựa trên quyền Admin/Thu ngân
        }

        void LoadData()
        {
            if (context != null) context.Dispose(); // Giải phóng context cũ để lấy dữ liệu mới nhất
            context = new QuanLyVatTuContext();
            // Lấy danh sách công nợ, sắp xếp ngày mới nhất lên đầu (AsNoTracking giúp app chạy nhanh hơn vì chỉ đọc)
            var list = context.CongNos.AsNoTracking().OrderByDescending(x => x.NgayPhatSinh).ToList();
            bindingSource.DataSource = list;
            dgvCongNo.DataSource = bindingSource;
        }

        void CustomGridView()
        {
            dgvCongNo.AutoGenerateColumns = false;// Chặn Grid tự tạo cột lung tung
            dgvCongNo.Columns.Clear();

            // Cột STT ảo để người dùng dễ nhìn
            dgvCongNo.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "Mã CN",
                Width = 60,
                ReadOnly = true // Không cho sửa số thứ tự này
            });

            // Cột ID thật từ Database (Ẩn đi) để code dựa vào đây tìm dòng cần Sửa/Xóa
            dgvCongNo.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id_That",
                DataPropertyName = "Id", // Đây mới là ID thật từ DB
                Visible = false
            });
            dgvCongNo.Columns.Add(new DataGridViewTextBoxColumn { Name = "HoaDonID", DataPropertyName = "HoaDonID", HeaderText = "Mã HĐ", Width = 80 });
            // Định dạng cột Tiền: N0 giúp hiện dấu phân cách hàng nghìn (ví dụ: 1.000.000)
            var colTong = new DataGridViewTextBoxColumn { Name = "TongTien", DataPropertyName = "TongTien", HeaderText = "Tổng Tiền", Width = 110 };
            colTong.DefaultCellStyle.Format = "N0";
            colTong.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvCongNo.Columns.Add(colTong);

            var colDaTra = new DataGridViewTextBoxColumn { Name = "DaThanhToan", DataPropertyName = "DaThanhToan", HeaderText = "Đã Trả", Width = 110 };
            colDaTra.DefaultCellStyle.Format = "N0";
            colDaTra.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvCongNo.Columns.Add(colDaTra);

            var colNo = new DataGridViewTextBoxColumn { Name = "ConNo", DataPropertyName = "ConNo", HeaderText = "Còn Nợ", Width = 110 };
            colNo.DefaultCellStyle.Format = "N0";
            colNo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colNo.DefaultCellStyle.ForeColor = Color.Red;// Còn nợ thì hiện chữ đỏ cho nổi bật
            colNo.DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvCongNo.Columns.Add(colNo);

            dgvCongNo.Columns.Add(new DataGridViewTextBoxColumn { Name = "NgayPhatSinh", DataPropertyName = "NgayPhatSinh", HeaderText = "Ngày Ghi", Width = 130 });
            dgvCongNo.Columns.Add(new DataGridViewTextBoxColumn { Name = "GhiChu", DataPropertyName = "GhiChu", HeaderText = "Ghi Chú", FillWeight = 150 });

            // Giao diện xanh dương chuyên nghiệp
            dgvCongNo.BackgroundColor = Color.White;
            dgvCongNo.BorderStyle = BorderStyle.None;
            dgvCongNo.RowHeadersVisible = false;
            dgvCongNo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCongNo.EnableHeadersVisualStyles = false;
            dgvCongNo.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 136, 229);
            dgvCongNo.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCongNo.ColumnHeadersHeight = 40;
            dgvCongNo.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 150, 136);
            dgvCongNo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvCongNo.RowPostPaint -= dgvCongNo_RowPostPaint;
            dgvCongNo.RowPostPaint += dgvCongNo_RowPostPaint;
        }
        void SetupBindings()
        {
            // Xóa binding cũ để tránh lỗi chồng chéo
            cboHoaDon.DataBindings.Clear();
            txtTongTien.DataBindings.Clear();
            txtDaThanhToan.DataBindings.Clear();
            txtConNo.DataBindings.Clear();
            txtGhiChu.DataBindings.Clear();
            dtpNgayPhatSinh.DataBindings.Clear();

            // Thiết lập binding mới
            cboHoaDon.DataBindings.Add("SelectedValue", bindingSource, "HoaDonID", true, DataSourceUpdateMode.OnPropertyChanged);
            txtTongTien.DataBindings.Add("Text", bindingSource, "TongTien", true, DataSourceUpdateMode.OnPropertyChanged, 0, "N0");
            txtDaThanhToan.DataBindings.Add("Text", bindingSource, "DaThanhToan", true, DataSourceUpdateMode.OnPropertyChanged, 0, "N0");
            txtConNo.DataBindings.Add("Text", bindingSource, "ConNo", true, DataSourceUpdateMode.OnPropertyChanged, 0, "N0");
            txtGhiChu.DataBindings.Add("Text", bindingSource, "GhiChu", true, DataSourceUpdateMode.OnPropertyChanged);
            dtpNgayPhatSinh.DataBindings.Add("Value", bindingSource, "NgayPhatSinh", true, DataSourceUpdateMode.OnPropertyChanged);
        }
        void ToggleEdit(bool enable)
        {
           
            bool isAdmin = (currentUser != null && (currentUser.QuyenHan == "QuanLy" || currentUser.QuyenHan == "ThuNgan"));
            cboHoaDon.Enabled = txtDaThanhToan.Enabled = dtpNgayPhatSinh.Enabled = txtGhiChu.Enabled = enable;
            txtTongTien.Enabled = false;
            pcbLuu.Enabled = enable;
            pcbLuu.BackColor = enable ? Color.Transparent : Color.Gray;
            bool coDuLieuTimKiem = !string.IsNullOrEmpty(txtGhiChu.Text) || !string.IsNullOrEmpty(cboHoaDon.Text);

            pcbHuyBo.Enabled = enable || dangTimKiem || coDuLieuTimKiem;
            pcbHuyBo.BackColor = pcbHuyBo.Enabled ? Color.Transparent : Color.Gray;

            bool ranh = !enable;
            pcbThem.Enabled = pcbSua.Enabled = pcbXoa.Enabled =
            pcbNhap.Enabled = pcbXuat.Enabled = pcbTimKiem.Enabled = ranh && isAdmin;
        }
        void LoadComboHoaDon()
        {
            // Lấy danh sách hóa đơn bán để chọn gán nợ
            cboHoaDon.DataSource = context.HoaDonBans.AsNoTracking().ToList();
            cboHoaDon.DisplayMember = "colId";
            cboHoaDon.ValueMember = "colId";
            cboHoaDon.SelectedIndex = -1;
        }

        private void TinhNo()
        {
            decimal tt = decimal.TryParse(txtTongTien.Text.Replace(",", ""), out decimal t) ? t : 0;
            decimal dtt = decimal.TryParse(txtDaThanhToan.Text.Replace(",", ""), out decimal d) ? d : 0;
            txtConNo.Text = (tt - dtt).ToString("N0");
        }
        void PhanQuyenChuyenSau()
        {
            string role = currentUser.QuyenHan;
            // Chỉ Quản lý và Thu ngân được can thiệp Công nợ
            bool isAllowed = (role == "QuanLy" || role == "ThuNgan");

            pcbThem.Visible = pcbSua.Visible = pcbXoa.Visible = pcbLuu.Visible = pcbNhap.Visible = isAllowed;
            if (!isAllowed) this.Text += " (Chế độ chỉ xem)";
        }
        // --- PHẦN 2: CÁC NÚT CHỨC NĂNG ---

        private void pcbThem_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin() && !AuthHelper.IsThuNgan()) return;// Chỉ Quản lý/Thu ngân mới được làm
            ActiveIcon(pcbThem);

            xuLyThem = true;
            currentId = 0; // Đánh dấu là thêm mới

            // 1. Lấy danh sách hiện tại từ BindingSource
            var list = (List<CongNo>)bindingSource.DataSource;

            // 2. Tạo một đối tượng công nợ mới (trống)
            var newCongNo = new CongNo
            {
                Id = 0,
                HoaDonID = 0,
                TongTien = 0,
                DaThanhToan = 0,
                ConNo = 0,
                NgayPhatSinh = DateTime.Now,
                GhiChu = ""
            };

            // 3. CHÈN VÀO ĐẦU DANH SÁCH
            list.Insert(0, newCongNo);

            // 4. Làm mới Binding để Grid vẽ lại dòng mới ở trên cùng
            bindingSource.ResetBindings(false);

            // 5. Chọn dòng đầu tiên vừa thêm
            dgvCongNo.ClearSelection();
            dgvCongNo.Rows[0].Selected = true;
            dgvCongNo.FirstDisplayedScrollingRowIndex = 0;

            // 6. Mở khóa và xóa trắng các ô nhập liệu phía trên
            ToggleEdit(true);

            // Ngắt Binding tạm thời để người dùng nhập mới hoàn toàn không bị dính dữ liệu cũ
            cboHoaDon.DataBindings.Clear();
            txtTongTien.DataBindings.Clear();
            txtDaThanhToan.DataBindings.Clear();
            txtConNo.DataBindings.Clear();
            txtGhiChu.DataBindings.Clear();
            dtpNgayPhatSinh.DataBindings.Clear();

            // Xóa trắng ô nhập
            cboHoaDon.SelectedIndex = -1;
            txtTongTien.Text = "0";
            txtDaThanhToan.Text = "0";
            txtConNo.Text = "0";
            txtGhiChu.Clear();
            dtpNgayPhatSinh.Value = DateTime.Now;

            cboHoaDon.Focus();
        }

        private void pcbSua_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin() && !AuthHelper.IsThuNgan()) return;
            { if (dgvCongNo.CurrentRow != null) { xuLyThem = false; ToggleEdit(true); } }
        }

        private void pcbLuu_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbLuu);

            // 1. Kiểm tra rỗng mã hóa đơn
            if (cboHoaDon.SelectedValue == null && string.IsNullOrEmpty(cboHoaDon.Text))
            {
                MessageBox.Show("Vui lòng chọn hoặc nhập mã hóa đơn!", "Thông báo");
                return;
            }

            try
            {
                // Ép kiểu dữ liệu an toàn từ chuỗi sang số decimal
                if (!decimal.TryParse(txtTongTien.Text.Replace(",", ""), out decimal tt)) tt = 0;
                if (!decimal.TryParse(txtDaThanhToan.Text.Replace(",", ""), out decimal dtt)) dtt = 0;
                decimal conNo = tt - dtt;

                // --- BƯỚC KIỂM TRA QUAN TRỌNG ---
                // A. Chặn các giá trị tiền bị nhập số âm
                if (tt < 0 || dtt < 0)
                {
                    MessageBox.Show("Số tiền không được là số âm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // B. Chặn trường hợp Trả lố (Còn nợ bị âm)
                if (conNo < 0)
                {
                    MessageBox.Show($"Số tiền 'Đã trả' ({dtt:N0}) không được lớn hơn 'Tổng tiền' ({tt:N0})!\nCòn nợ không thể là số âm.",
                                    "Lỗi nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtDaThanhToan.Focus();
                    return;
                }

                // 3. Tiến hành lưu vào Database
                int maHD = (int)cboHoaDon.SelectedValue;

                using (var db = new QuanLyVatTuContext())
                {
                    if (xuLyThem)
                    {
                        var cn = new CongNo
                        {
                            HoaDonID = maHD,
                            TongTien = tt,
                            DaThanhToan = dtt,
                            ConNo = conNo,
                            NgayPhatSinh = dtpNgayPhatSinh.Value,
                            GhiChu = txtGhiChu.Text
                        };
                        db.CongNos.Add(cn);
                    }
                    else
                    {
                        var cn = db.CongNos.Find(currentId);
                        if (cn != null)
                        {
                            cn.HoaDonID = maHD;
                            cn.TongTien = tt;
                            cn.DaThanhToan = dtt;
                            cn.ConNo = conNo;
                            cn.NgayPhatSinh = dtpNgayPhatSinh.Value;
                            cn.GhiChu = txtGhiChu.Text;
                        }
                    }
                    db.SaveChanges();
                }

                MessageBox.Show("Lưu thành công!");
                xuLyThem = false;
                ToggleEdit(false);
                LoadData();
                SetupBindings();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message);
            }
        }

        private void pcbXoa_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin()) { MessageBox.Show("Chỉ Quản lý mới có quyền xóa bản ghi công nợ!"); return; }
            if (dgvCongNo.CurrentRow == null) return;
            ActiveIcon(pcbXoa);

            int deleteId = Convert.ToInt32(dgvCongNo.CurrentRow.Cells["Id_That"].Value);
            string lyDo = Interaction.InputBox("Nhập lý do xóa công nợ:", "Xác nhận xóa", "Đã thu hồi/Sai sót");
            if (string.IsNullOrWhiteSpace(lyDo)) return;

            if (MessageBox.Show($"Xác nhận xóa với lý do: {lyDo}?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                var cn = context.CongNos.Find(deleteId);
                if (cn != null)
                {
                    context.CongNos.Remove(cn);
                    context.SaveChanges();
                    LoadData();
                }
            }
        }

        private void pcbHuyBo_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbHuyBo);

            // Nếu đang thêm mà hủy thì nạp lại data gốc để mất dòng trống
            if (xuLyThem)
            {
                LoadData();
            }

            xuLyThem = false;
            dangTimKiem = false;

            // Nối lại dây điện Binding
            SetupBindings();
            ToggleEdit(false);

            if (dgvCongNo.Rows.Count > 0)
            {
                dgvCongNo.Rows[0].Selected = true;
                // Gọi lại CellClick để hiển thị dữ liệu dòng 1 lên các ô nhập
                dgvCongNo_CellClick(null, new DataGridViewCellEventArgs(0, 0));
            }
        }

        private void pcbTimKiem_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbTimKiem);

            if (!dangTimKiem)
            {
                // BƯỚC 1: BẬT CHẾ ĐỘ NHẬP TỪ KHÓA
                dangTimKiem = true;

                // Tạm thời gỡ bỏ Binding để khi gõ tìm kiếm không bị ghi đè vào dữ liệu cũ
                cboHoaDon.DataBindings.Clear();
                txtGhiChu.DataBindings.Clear();

                // Mở các ô cho người dùng nhập
                cboHoaDon.Enabled = true;
                txtGhiChu.Enabled = true;

                // Khóa các ô không cần thiết cho tìm kiếm
                txtDaThanhToan.Enabled = false;
                dtpNgayPhatSinh.Enabled = false;
                pcbLuu.Enabled = false;

                // Reset ô nhập để người dùng gõ mới
                cboHoaDon.SelectedIndex = -1;
                cboHoaDon.Text = "";
                txtGhiChu.Clear();

                MessageBox.Show("Vui lòng nhập Mã hóa đơn hoặc Ghi chú cần tìm, sau đó nhấn nút Tìm một lần nữa.", "Chế độ tìm kiếm");
                cboHoaDon.Focus();
            }
            else
            {
                // BƯỚC 2: THỰC HIỆN LỌC DỮ LIỆU
                try
                {
                    var query = context.CongNos.AsNoTracking().AsQueryable();
                    if (!string.IsNullOrWhiteSpace(cboHoaDon.Text) && int.TryParse(cboHoaDon.Text, out int hdId))
                        query = query.Where(x => x.HoaDonID == hdId);

                    if (!string.IsNullOrWhiteSpace(txtGhiChu.Text))
                        query = query.Where(x => x.GhiChu.ToLower().Contains(txtGhiChu.Text.ToLower()));

                    var result = query.ToList();

                    if (result.Count > 0)
                    {
                        bindingSource.DataSource = result;
                        dgvCongNo.DataSource = bindingSource;

                        // --- QUAN TRỌNG: MỞ NÚT HỦY BỎ TẠI ĐÂY ---
                        pcbHuyBo.Enabled = true;
                        pcbHuyBo.BackColor = Color.Transparent;
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy kết quả!");
                        LoadData();
                    }
                }
                catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }

                dangTimKiem = false;
                ToggleEdit(false);
                SetupBindings();

                // Đảm bảo sau ToggleEdit(false) nút Hủy vẫn sáng nếu đang xem kết quả tìm kiếm
                pcbHuyBo.Enabled = true;
                pcbHuyBo.BackColor = Color.Transparent;
            }
        }

        // --- PHẦN 3: EXCEL & UI HELPERS ---

        private void pcbXuat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXuat);
            SaveFileDialog saveFileDiaLog = new SaveFileDialog
            {
                Title = "Xuất dữ liệu ra tập tin Excel",
                Filter = "Tập tin Excel|*.xlsx",
                FileName = "DanhSachCongNo.xlsx"
            };

            if (saveFileDiaLog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.Add("ID", typeof(int));
                    table.Columns.Add("Mã Hóa Đơn", typeof(int));
                    table.Columns.Add("Tổng Tiền", typeof(decimal));
                    table.Columns.Add("Đã Thanh Toán", typeof(decimal));
                    table.Columns.Add("Còn Nợ", typeof(decimal));
                    table.Columns.Add("Ngày Phát Sinh", typeof(string));
                    table.Columns.Add("Ghi Chú", typeof(string));

                    var listCN = context.CongNos.ToList();
                    foreach (var p in listCN)
                    {
                        table.Rows.Add(
                            p.Id,
                            p.HoaDonID,
                            p.TongTien,
                            p.DaThanhToan,
                            p.ConNo,
                            p.NgayPhatSinh.ToString("dd/MM/yyyy HH:mm"),
                            p.GhiChu
                        );
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "CongNo");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDiaLog.FileName);

                        MessageBox.Show("Xuất dữ liệu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void pcbNhap_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin()) return;
            ActiveIcon(pcbNhap);
            OpenFileDialog openFile = new OpenFileDialog { Filter = "Excel|*.xls;*.xlsx" };
            if (openFile.ShowDialog() != DialogResult.OK) return;

            try
            {
                int success = 0, skip = 0;

                using (XLWorkbook wb = new XLWorkbook(openFile.FileName))
                {
                    var ws = wb.Worksheet(1);
                    var rows = ws.RowsUsed().Skip(1);

                    foreach (var row in rows)
                    {
                        if (!int.TryParse(row.Cell(2).GetValue<string>(), out int hoaDonId))
                        {
                            skip++;
                            continue;
                        }

                        decimal tongTien = decimal.TryParse(row.Cell(3).GetValue<string>(), out decimal tt) ? tt : 0;
                        decimal daThanhToan = decimal.TryParse(row.Cell(4).GetValue<string>(), out decimal dtt) ? dtt : 0;

                        var cn = new CongNo
                        {
                            HoaDonID = hoaDonId,
                            TongTien = tongTien,
                            DaThanhToan = daThanhToan,
                            ConNo = tongTien - daThanhToan,
                            NgayPhatSinh = DateTime.TryParse(row.Cell(6).GetValue<string>(), out DateTime ngay) ? ngay : DateTime.Now,
                            GhiChu = row.Cell(7).GetValue<string>()
                        };

                        context.CongNos.Add(cn);
                        success++;
                    }
                }
                context.SaveChanges();
                MessageBox.Show($"Import thành công: {success}\nBỏ qua: {skip}");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void pcbThoat_Click(object sender, EventArgs e) => this.Close();

        bool ValidateInput()
        {
            if (!int.TryParse(cboHoaDon.Text, out _)) { MessageBox.Show("Mã hóa đơn sai!"); return false; }
            if (!decimal.TryParse(txtTongTien.Text, out decimal tt) || tt < 0) { MessageBox.Show("Tổng tiền sai!"); return false; }
            return true;
        }

        private void TinhConNo_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtTongTien.Text, out decimal tt) && decimal.TryParse(txtDaThanhToan.Text, out decimal dtt))
                txtConNo.Text = (tt - dtt).ToString("N0");
        }

        void StyleIcon(PictureBox pcb)
        {
            pcb.Cursor = Cursors.Hand;
            pcb.MouseEnter += (s, e) => { if (pcb.Enabled) pcb.BackColor = Color.LightSkyBlue; };
            pcb.MouseLeave += (s, e) => pcb.BackColor = Color.Transparent;
        }

        void ActiveIcon(PictureBox current)
        {
            foreach (Control c in this.Controls) if (c is PictureBox p) p.BackColor = Color.Transparent;
            current.BackColor = Color.LightSkyBlue;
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

        private void dgvCongNo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (new[] { "TongTien", "DaThanhToan", "ConNo" }.Contains(dgvCongNo.Columns[e.ColumnIndex].DataPropertyName))
            {
                if (e.Value != null && decimal.TryParse(e.Value.ToString(), out decimal val))
                {
                    e.Value = val.ToString("N0"); e.FormattingApplied = true;
                    if (dgvCongNo.Columns[e.ColumnIndex].DataPropertyName == "ConNo" && val > 0) e.CellStyle.ForeColor = Color.Red;
                }
            }
        }

        private void dgvCongNo_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            // Lấy tổng số dòng hiện có trên lưới
            int tongSoDong = dgvCongNo.Rows.Count;

            // Tính toán số thứ tự ngược (Dòng đầu tiên Index 0 sẽ có số lớn nhất)
            string sttNguoc = (tongSoDong - e.RowIndex).ToString();

            // Gán vào ô ở cột "Id"
            dgvCongNo.Rows[e.RowIndex].Cells["Id"].Value = sttNguoc;
        }

        private void cboHoaDon_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Khi chọn 1 mã hóa đơn, code tự chạy vào bảng Chi tiết hóa đơn bán 
            // để tính tổng tiền và điền vào ô "Tổng tiền" giúp người dùng không phải gõ tay
            if (xuLyThem && cboHoaDon.SelectedValue != null)
            {
                int hdId = (int)cboHoaDon.SelectedValue;
                var hd = context.HoaDonBans.Include(x => x.HoaDonBan_CTs).FirstOrDefault(x => x.colId == hdId);
                if (hd != null)
                {
                    decimal total = hd.HoaDonBan_CTs.Sum(ct => ct.SoLuongBan * ct.DonGiaBan);
                    txtTongTien.Text = total.ToString("N0");
                }
            }
        }

        private void dgvCongNo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvCongNo.Rows[e.RowIndex];
            currentId = (int)row.Cells["Id_That"].Value;
            cboHoaDon.SelectedValue = row.Cells["HoaDonID"].Value;
            txtTongTien.Text = Convert.ToDecimal(row.Cells["TongTien"].Value).ToString("N0");
            txtDaThanhToan.Text = Convert.ToDecimal(row.Cells["DaThanhToan"].Value).ToString("N0");
            dtpNgayPhatSinh.Value = Convert.ToDateTime(row.Cells["NgayPhatSinh"].Value);
            txtGhiChu.Text = row.Cells["GhiChu"].Value?.ToString();
        }
    }
}