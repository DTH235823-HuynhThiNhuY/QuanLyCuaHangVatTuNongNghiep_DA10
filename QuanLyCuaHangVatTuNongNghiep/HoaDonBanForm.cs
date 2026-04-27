using ClosedXML.Excel;
using QuanLyCuaHangVatTuNongNghiep.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangVatTuNongNghiep.Reports;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class HoaDonBanForm : Form
    {
        // --- KHAI BÁO BIẾN TOÀN CỤC ---
        QuanLyVatTuContext context;
        private NhanVien currentUser; // Lưu thông tin nhân viên đang đăng nhập để phân quyền

        public HoaDonBanForm(NhanVien user)
        {
            InitializeComponent();
            currentUser = user;

            // Đăng ký hiệu ứng hình ảnh (Hover, Click) cho các nút Icon chức năng
            StyleIcon(pcbLapHoaDon); StyleIcon(pcbSua); StyleIcon(pcbXoa);
            StyleIcon(pcbTimKiem); StyleIcon(pcbNhap); StyleIcon(pcbXuat);
            StyleIcon(pcbThoat); StyleIcon(pcbInHoaDon);
        }
        private void HoaDonBanForm_Load(object sender, EventArgs e)
        {
            CustomGridView(); // Bước 1: Thiết kế các cột hiển thị trên bảng (Grid)
            PhanQuyenUI();    // Bước 2: Ẩn/Hiện nút bấm dựa trên quyền hạn (Admin/Bán hàng/Thu ngân)
            LoadHoaDon();     // Bước 3: Truy vấn dữ liệu từ SQL và nạp vào bảng
        }
        void PhanQuyenUI()
        {
            bool isAdmin = AuthHelper.IsAdmin();
            bool isBanHang = AuthHelper.IsBanHang();
            bool isThuNgan = AuthHelper.IsThuNgan();
            // Quản lý và Bán hàng được phép tạo hóa đơn mới
            pcbLapHoaDon.Visible = isAdmin || isBanHang;
            pcbSua.Visible = isAdmin || isBanHang;
            // Chỉ Quản lý (Admin) mới có quyền Xóa hóa đơn hoặc nhập dữ liệu hàng loạt từ Excel
            pcbXoa.Visible = isAdmin;
            pcbNhap.Visible = isAdmin;
            // Nút in thì ai cũng thấy để phục vụ khách hàng
            pcbInHoaDon.Visible = true;
            // Thu ngân và Admin mới được xuất file báo cáo Excel
            pcbXuat.Visible = isAdmin || isThuNgan;
           
        }
        // ================= THIẾT KẾ GRID GIỐNG KHÁCH HÀNG =================
        void CustomGridView()
        {
            dgvHoaDonBan.AutoGenerateColumns = false;
            dgvHoaDonBan.Columns.Clear();
            dgvHoaDonBan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SoHD_Ao",
                HeaderText = "Số HD",
                Width = 70,
                ReadOnly = true
            });
            dgvHoaDonBan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ID_That",
                DataPropertyName = "colId",
                Visible = false 
            });
            dgvHoaDonBan.Columns.Add(new DataGridViewTextBoxColumn { Name = "NgayLap", DataPropertyName = "NgayLap", HeaderText = "Ngày Lập", Width = 150 });
            dgvHoaDonBan.Columns.Add(new DataGridViewTextBoxColumn { Name = "HoVaTenKhachHang", DataPropertyName = "HoVaTenKhachHang", HeaderText = "Khách Hàng", FillWeight = 150 });
            dgvHoaDonBan.Columns.Add(new DataGridViewTextBoxColumn { Name = "HoVaTenNhanVien", DataPropertyName = "HoVaTenNhanVien", HeaderText = "Người Lập", Width = 130 });

            var colTongTien = new DataGridViewTextBoxColumn { Name = "TongTien", DataPropertyName = "TongTienHoaDon", HeaderText = "Tổng Tiền", Width = 120 };
            colTongTien.DefaultCellStyle.Format = "N0";
            colTongTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTongTien.DefaultCellStyle.ForeColor = Color.DarkRed;
            dgvHoaDonBan.Columns.Add(colTongTien);

            dgvHoaDonBan.Columns.Add(new DataGridViewTextBoxColumn { Name = "GhiChu", DataPropertyName = "GhiChuHoaDon", HeaderText = "Ghi Chú", FillWeight = 100 });

            // Style tổng quát
            dgvHoaDonBan.BorderStyle = BorderStyle.None;
            dgvHoaDonBan.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvHoaDonBan.BackgroundColor = Color.White;
            dgvHoaDonBan.RowHeadersVisible = false;
            dgvHoaDonBan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDonBan.GridColor = Color.FromArgb(224, 224, 224);

            // Header Style xanh dương
            dgvHoaDonBan.EnableHeadersVisualStyles = false;
            dgvHoaDonBan.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvHoaDonBan.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 136, 229);
            dgvHoaDonBan.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHoaDonBan.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvHoaDonBan.ColumnHeadersHeight = 40;

            // Row Style
            dgvHoaDonBan.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvHoaDonBan.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 150, 136); // Xanh Teal
            dgvHoaDonBan.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvHoaDonBan.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvHoaDonBan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Hiệu ứng Hover
            dgvHoaDonBan.CellMouseEnter += (s, e) => { if (e.RowIndex >= 0) dgvHoaDonBan.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(224, 247, 250); };
            dgvHoaDonBan.CellMouseLeave += (s, e) => { if (e.RowIndex >= 0) dgvHoaDonBan.Rows[e.RowIndex].DefaultCellStyle.BackColor = (e.RowIndex % 2 == 0) ? Color.White : Color.FromArgb(245, 245, 245); };
        }

        void LoadHoaDon()
        {
            try
            {
                if (context != null) context.Dispose();
                context = new QuanLyVatTuContext();
                // Lấy danh sách hóa đơn, dùng Include để lôi thêm thông tin Nhân viên và Khách hàng (Join bảng)
                var hd = context.HoaDonBans
                    .Include(x => x.NhanVien)
                    .Include(x => x.KhachHang)
                    .Include(x => x.HoaDonBan_CTs)// Lấy kèm chi tiết để tính tổng tiền
                    .AsNoTracking()
                    // SẮP XẾP GIẢM DẦN THEO ID (Cái mới nhất nằm trên cùng)
                    .OrderByDescending(x => x.colId)
                    .Select(r => new DanhSachHoaDonBan
                    {
                        colId = r.colId,
                        HoVaTenNhanVien = r.NhanVien != null ? r.NhanVien.HoVaTen : "N/A",
                        HoVaTenKhachHang = r.KhachHang != null ? r.KhachHang.HoVaTen : "Khách lẻ",
                        NgayLap = r.NgayLap,
                        GhiChuHoaDon = r.GhiChuHoaDon,
                        // Tính toán tổng tiền hóa đơn ngay trong câu lệnh truy vấn
                        TongTienHoaDon = (decimal)r.HoaDonBan_CTs.Sum(ct => (decimal)ct.SoLuongBan * ct.DonGiaBan)
                    })
                    .ToList();

                dgvHoaDonBan.DataSource = null;
                dgvHoaDonBan.DataSource = hd;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải hóa đơn: " + ex.Message); }
        }
        // ================= LẬP HÓA ĐƠN =================
        private void pcbLapHoaDon_Click(object sender, EventArgs e)
        {
            if (AuthHelper.IsThuNgan()) { MessageBox.Show("Bạn không có quyền lập hóa đơn!"); return; }
            ActiveIcon(pcbLapHoaDon);
            using (HoaDonBan_CTForm f = new HoaDonBan_CTForm(currentUser))
            {
                f.ShowDialog();
                LoadHoaDon();
            }
        }

        // ================= SỬA / XEM CHI TIẾT =================
        private void pcbSua_Click(object sender, EventArgs e)
        {
            if (dgvHoaDonBan.CurrentRow == null) return;
            if (AuthHelper.IsThuNgan()) { MessageBox.Show("Thu ngân không được sửa hóa đơn!"); return; }
            ActiveIcon(pcbSua);
            int id = Convert.ToInt32(dgvHoaDonBan.CurrentRow.Cells["Id_That"].Value);
            using (HoaDonBan_CTForm f = new HoaDonBan_CTForm(currentUser, id))
            {
                f.ShowDialog();
                LoadHoaDon();
            }
        }

        // ================= DOUBLE CLICK =================
        private void dgvHoaDonBan_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int id = Convert.ToInt32(dgvHoaDonBan.Rows[e.RowIndex].Cells["Id_That"].Value);

            // Truyền currentUser và id sang form Chi Tiết
            using (HoaDonBan_CTForm f = new HoaDonBan_CTForm(currentUser, id))
            {
                f.ShowDialog();
            }

            LoadHoaDon();
        }

        // ================= XÓA =================
        private void pcbXoa_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra quyền hạn
            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Chỉ Quản lý mới được xóa hóa đơn!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // 2. Kiểm tra dòng được chọn
            if (dgvHoaDonBan.CurrentRow == null || dgvHoaDonBan.CurrentRow.IsNewRow) return;

            ActiveIcon(pcbXoa);

            // LẤY ID THẬT từ DataBoundItem để tránh lấy nhầm số thứ tự ảo trên lưới
            var selectedRow = dgvHoaDonBan.CurrentRow.DataBoundItem as DanhSachHoaDonBan;
            if (selectedRow == null) return;
            int idHD = selectedRow.colId;

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa hóa đơn số {idHD}?\nHàng hóa sẽ được hoàn lại vào kho.",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (var db = new QuanLyVatTuContext())
                    {
                        // Dùng Transaction để đảm bảo tính toàn vẹn (Xóa HD lỗi thì không hoàn kho)
                        using (var transaction = db.Database.BeginTransaction())
                        {
                            try
                            {
                                var hd = db.HoaDonBans.Include(x => x.HoaDonBan_CTs).FirstOrDefault(x => x.colId == idHD);

                                if (hd != null)
                                {
                                    // 3. LOGIC HOÀN KHO: Duyệt chi tiết để cộng lại tồn kho
                                    foreach (var ct in hd.HoaDonBan_CTs)
                                    {
                                        var sp = db.SanPhams.FirstOrDefault(s => s.colId == ct.SanPhamID);
                                        if (sp != null) sp.SoLuongTon += ct.SoLuongBan;
                                    }

                                    // 4. Xóa hóa đơn 
                                    db.HoaDonBans.Remove(hd);
                                    db.SaveChanges();

                                    // 5. RESET IDENTITY: Để hóa đơn sau nhập vào chiếm lại số vừa xóa (nếu là số lớn nhất)
                                    int maxId = 0;
                                    if (db.HoaDonBans.Any())
                                    {
                                        maxId = db.HoaDonBans.Max(x => x.colId);
                                    }
                                    db.Database.ExecuteSqlRaw($"DBCC CHECKIDENT ('HoaDonBans', RESEED, {maxId})");

                                    transaction.Commit();
                                    MessageBox.Show("Đã xóa hóa đơn và hoàn trả số lượng vào kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    // 6. LOAD LẠI DỮ LIỆU
                                    LoadHoaDon();
                                }
                            }
                            catch (Exception ex)
                            {
                                transaction.Rollback();
                                throw ex;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi hệ thống khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        // ================= TÌM KIẾM =================
        private void pcbTimKiem_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbTimKiem);

            // Xác định khoảng thời gian: 7 ngày gần đây (từ 00:00 ngày hôm kia đến hiện tại)
            DateTime tuNgay = DateTime.Today.AddDays(-7);
            DateTime denNgay = DateTime.Now;

            try
            {
                using (var db = new QuanLyVatTuContext())
                {
                    var ketQua = db.HoaDonBans
                        .Include(x => x.NhanVien)
                        .Include(x => x.KhachHang)
                        .Include(x => x.HoaDonBan_CTs)
                        .AsNoTracking()
                        .Where(x => x.NgayLap >= tuNgay && x.NgayLap <= denNgay)
                        .OrderByDescending(x => x.NgayLap)
                        .Select(r => new DanhSachHoaDonBan
                        {
                            colId = r.colId,
                            HoVaTenNhanVien = r.NhanVien != null ? r.NhanVien.HoVaTen : "N/A",
                            HoVaTenKhachHang = r.KhachHang != null ? r.KhachHang.HoVaTen : "Khách lẻ",
                            NgayLap = r.NgayLap,
                            GhiChuHoaDon = r.GhiChuHoaDon,
                            // Tính lại tổng tiền từ chi tiết hóa đơn
                            TongTienHoaDon = (decimal)r.HoaDonBan_CTs.Sum(ct => (decimal)ct.SoLuongBan * ct.DonGiaBan)
                        })
                        .ToList();

                    if (ketQua.Count > 0)
                    {
                        dgvHoaDonBan.DataSource = null;
                        dgvHoaDonBan.DataSource = ketQua;
                        MessageBox.Show($"Đã tìm thấy {ketQua.Count} hóa đơn trong 7 ngày qua!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy hóa đơn nào phát sinh trong 7 ngày gần đây.", "Thông báo");
                        LoadHoaDon(); // Quay lại nạp toàn bộ danh sách nếu không tìm thấy
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= THOÁT =================
        private void pcbThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ================= IMPORT EXCEL =================
        private void pcbNhap_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbNhap);

            if (!AuthHelper.IsAdmin())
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
                    // ===== HÓA ĐƠN =====
                    var sheetHD = wb.Worksheet("HoaDon");
                    foreach (var row in sheetHD.RowsUsed().Skip(1))
                    {
                        HoaDonBan hd = new HoaDonBan
                        {
                            NhanVienID = Convert.ToInt32(row.Cell(2).Value),
                            KhachHangID = Convert.ToInt32(row.Cell(3).Value),
                            NgayLap = DateTime.TryParse(row.Cell(4).Value.ToString(), out DateTime d) ? d : DateTime.Now,
                            GhiChuHoaDon = row.Cell(5).Value.ToString()
                        };
                        context.HoaDonBans.Add(hd);
                    }
                    context.SaveChanges();

                    // ===== CHI TIẾT =====
                    var sheetCT = wb.Worksheet("HoaDonBan_ChiTiet");
                    foreach (var row in sheetCT.RowsUsed().Skip(1))
                    {
                        HoaDonBan_CT ct = new HoaDonBan_CT
                        {
                            HoaDonID = Convert.ToInt32(row.Cell(2).Value),
                            SanPhamID = Convert.ToInt32(row.Cell(3).Value),
                            SoLuongBan = Convert.ToInt32(row.Cell(4).Value),
                            DonGiaBan = Convert.ToDecimal(row.Cell(5).Value)
                        };
                        context.HoaDonBan_CTs.Add(ct);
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

        // ================= EXPORT EXCEL =================
        private void pcbXuat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXuat);

            if (AuthHelper.IsBanHang()) return;

            SaveFileDialog save = new SaveFileDialog { Filter = "Excel|*.xlsx" };
            if (save.ShowDialog() != DialogResult.OK) return;

            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    // Lưu ý: ToDataTable có thể gặp lỗi nếu Object chứa tham chiếu vòng (Ví dụ NhanVien gọi ngược lại HoaDonBan). 
                    // Nên thường chỉ export các trường cơ bản. Ở đây tạm giữ code gốc của bạn.
                    var hoaDon = context.HoaDonBans.ToList();
                    var chiTiet = context.HoaDonBan_CTs.ToList();

                    wb.Worksheets.Add(ToDataTable(hoaDon), "HoaDonBan");
                    wb.Worksheets.Add(ToDataTable(chiTiet), "HoaDonBan_ChiTiet");

                    wb.SaveAs(save.FileName);
                }
                MessageBox.Show("Xuất Excel thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel: " + ex.Message);
            }
        }

        DataTable ToDataTable<T>(List<T> list)
        {
            DataTable dt = new DataTable();
            var props = typeof(T).GetProperties().Where(p => p.PropertyType.IsPrimitive || p.PropertyType == typeof(string) || p.PropertyType == typeof(DateTime) || p.PropertyType == typeof(decimal)).ToArray();

            // Tạo cột (Chỉ lấy các cột kiểu dữ liệu cơ bản để tránh lỗi vòng lặp)
            foreach (var p in props)
            {
                dt.Columns.Add(p.Name, Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType);
            }

            // Thêm dòng
            foreach (var item in list)
            {
                var row = dt.NewRow();
                foreach (var p in props)
                {
                    row[p.Name] = p.GetValue(item) ?? DBNull.Value;
                }
                dt.Rows.Add(row);
            }
            return dt;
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

        private void pcbInHoaDon_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbInHoaDon);
            // 2. Kiểm tra xem người dùng có đang chọn dòng nào không
            if (dgvHoaDonBan.CurrentRow == null) return;

            try
            {
                // LẤY GIÁ TRỊ TỪ CỘT ẨN (ID thật trong DB)
                var maHD_That = dgvHoaDonBan.CurrentRow.Cells["ID_That"].Value;

                if (maHD_That != null && int.TryParse(maHD_That.ToString(), out int maHD))
                {
                    using (frmInHoaDonBan fIn = new frmInHoaDonBan(maHD))
                    {
                        fIn.ShowDialog();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi in: " + ex.Message); }

        }

        private void dgvHoaDonBan_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            int totalRows = dgvHoaDonBan.Rows.Count;
            int rowNumber = totalRows - e.RowIndex; // Vẽ 3, 2, 1...
            dgvHoaDonBan.Rows[e.RowIndex].Cells["SoHD_Ao"].Value = rowNumber.ToString();
        }
    }
}