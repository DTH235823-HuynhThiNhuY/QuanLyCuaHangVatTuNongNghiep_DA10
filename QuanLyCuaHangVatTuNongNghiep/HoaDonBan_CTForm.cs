using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangVatTuNongNghiep.Data;
using QuanLyCuaHangVatTuNongNghiep.Reports;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static QuanLyCuaHangVatTuNongNghiep.Data.HoaDonBan_CT;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class HoaDonBan_CTForm : Form
    {
        // --- KHAI BÁO BIẾN TOÀN CỤC ---
        QuanLyVatTuContext context = new QuanLyVatTuContext();
        private NhanVien currentUser; // Nhân viên đang thực hiện bán hàng
        int id; // ID hóa đơn (bằng 0 nếu là thêm mới, khác 0 nếu là xem/sửa)

        // BindingList giúp tự động cập nhật giao diện Grid khi danh sách sản phẩm thay đổi
        BindingList<DanhSachHoaDon_ChiTiet> hoaDonChiTiet = new BindingList<DanhSachHoaDon_ChiTiet>();
        public HoaDonBan_CTForm(NhanVien user, int maHoaDon = 0)
        {
            InitializeComponent();
            currentUser = user;
            id = maHoaDon;
            // Thiết lập hiệu ứng hình ảnh cho các PictureBox (nút chức năng)
            StyleIcon(pcbXoa); StyleIcon(pcbLuu); StyleIcon(pcbNhap);
            StyleIcon(pcbXuat); StyleIcon(pcbThoat); StyleIcon(pcbInHoaDon);
            StyleIcon(pcbXacNhanBan); StyleIcon(pcbThemKhachHang);
        }

        // ================= PHÂN QUYỀN GIAO DIỆN (UI) =================
        void PhanQuyenUI()
        {
            bool isAdmin = AuthHelper.IsAdmin();
            pcbXoa.Visible = isAdmin;
            pcbNhap.Visible = isAdmin;
            pcbXuat.Visible = !AuthHelper.IsBanHang();
            if (AuthHelper.IsThuNgan())
            {
                pcbLuu.Visible = pcbXacNhanBan.Visible = false;
                cboSanPham.Enabled = numSoLuongBan.Enabled = false;
            }
        }

        // ================= LOAD COMBO & LOAD FORM =================
        void LoadCombo()
        {
            cboNhanVien.DataSource = context.NhanViens.AsNoTracking().ToList();
            cboNhanVien.ValueMember = "ID";
            cboNhanVien.DisplayMember = "HoVaTen";
            cboNhanVien.SelectedValue = currentUser.ID;

            LoadComboKhachHang();

            cboSanPham.DataSource = context.SanPhams.AsNoTracking().ToList();
            cboSanPham.ValueMember = "colId";
            cboSanPham.DisplayMember = "TenSanPham";

            // Thêm danh sách vào ComboBox Loại hóa đơn
            cboLoaiHoaDon.Items.Clear();
            cboLoaiHoaDon.Items.Add("Bán lẻ");
            cboLoaiHoaDon.Items.Add("Bán sỉ");
            cboLoaiHoaDon.Items.Add("Giao hàng");

            // Thiết lập chọn mặc định dòng đầu tiên để không bị trống khi mới mở
            if (cboLoaiHoaDon.Items.Count > 0)
                cboLoaiHoaDon.SelectedIndex = 0;
        }

        void LoadComboKhachHang()
        {
            // Hàm riêng để dễ dàng refresh khi thêm khách hàng mới
            using (var db = new QuanLyVatTuContext())
            {
                cboKhachHang.DataSource = db.KhachHangs.AsNoTracking().ToList();
                cboKhachHang.ValueMember = "ID";
                cboKhachHang.DisplayMember = "HoVaTen";
            }
        }

        // ================= FORMAT GRID ĐẸP =================
        void CustomGridView()
        {
            dgvHoaDonBan_CT.Columns.Clear();
            dgvHoaDonBan_CT.Columns.Add(new DataGridViewTextBoxColumn { Name = "SanPhamID", DataPropertyName = "SanPhamID", HeaderText = "Mã SP", Width = 60 });
            dgvHoaDonBan_CT.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenSanPham", DataPropertyName = "TenSanPham", HeaderText = "Tên Sản Phẩm", FillWeight = 200 });
            dgvHoaDonBan_CT.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoLuongBan", DataPropertyName = "SoLuongBan", HeaderText = "SL", Width = 60 });

            var colGia = new DataGridViewTextBoxColumn { Name = "DonGiaBan", DataPropertyName = "DonGiaBan", HeaderText = "Đơn Giá", Width = 100 };
            colGia.DefaultCellStyle.Format = "N0";
            dgvHoaDonBan_CT.Columns.Add(colGia);

            var colTotal = new DataGridViewTextBoxColumn { Name = "ThanhTien", DataPropertyName = "ThanhTien", HeaderText = "Thành Tiền", Width = 120 };
            colTotal.DefaultCellStyle.Format = "N0";
            colTotal.DefaultCellStyle.ForeColor = Color.DarkRed;
            colTotal.DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvHoaDonBan_CT.Columns.Add(colTotal);

            // Style
            dgvHoaDonBan_CT.BorderStyle = BorderStyle.None;
            dgvHoaDonBan_CT.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvHoaDonBan_CT.BackgroundColor = Color.White;
            dgvHoaDonBan_CT.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDonBan_CT.RowHeadersVisible = false;

            dgvHoaDonBan_CT.EnableHeadersVisualStyles = false;
            dgvHoaDonBan_CT.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 136, 229);
            dgvHoaDonBan_CT.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHoaDonBan_CT.ColumnHeadersHeight = 35;

            dgvHoaDonBan_CT.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 150, 136);
            dgvHoaDonBan_CT.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Hover effect
            dgvHoaDonBan_CT.CellMouseEnter += (s, e) => { if (e.RowIndex >= 0) dgvHoaDonBan_CT.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(224, 247, 250); };
            dgvHoaDonBan_CT.CellMouseLeave += (s, e) => { if (e.RowIndex >= 0) dgvHoaDonBan_CT.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White; };
        }
        private void HoaDonBan_CTForm_Load(object sender, EventArgs e)
        {
            CustomGridView(); // Định dạng bảng (Cột tiền, tiêu đề...)
            LoadCombo();      // Nạp SP, Khách hàng, Nhân viên vào ComboBox
            dgvHoaDonBan_CT.AutoGenerateColumns = false;
            // Nếu là chế độ XEM/SỬA (id != 0)
            if (id != 0)
            {
                // 1. Lấy thông tin chung của hóa đơn (Ngày, Khách hàng, Ghi chú)
                var hoaDon = context.HoaDonBans.AsNoTracking().FirstOrDefault(x => x.colId == id);
                if (hoaDon != null)
                {
                    cboNhanVien.SelectedValue = hoaDon.NhanVienID;
                    cboKhachHang.SelectedValue = hoaDon.KhachHangID;
                    txtGhiChuHoaDon.Text = hoaDon.GhiChuHoaDon;
                }
                // 2. Lấy danh sách các mặt hàng đã bán trong hóa đơn
                var ct = context.HoaDonBan_CTs
                    .Include(r => r.SanPham)
                    .Where(r => r.HoaDonID == id)
                    .Select(r => new DanhSachHoaDon_ChiTiet
                    {
                        colId = r.colId,
                        HoaDonID = r.HoaDonID,
                        SanPhamID = r.SanPhamID,
                        TenSanPham = r.SanPham.TenSanPham,
                        SoLuongBan = r.SoLuongBan,
                        DonGiaBan = r.DonGiaBan,
                        ThanhTien = r.SoLuongBan * r.DonGiaBan
                    }).ToList();

                hoaDonChiTiet = new BindingList<DanhSachHoaDon_ChiTiet>(ct);
            }

            dgvHoaDonBan_CT.DataSource = hoaDonChiTiet;
            PhanQuyenUI();
        }

        // ================= XÓA =================
        private void pcbXoa_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin()) { MessageBox.Show("Chỉ Quản lý mới được phép xóa!"); return; }
            if (dgvHoaDonBan_CT.CurrentRow == null) return;

            var item = dgvHoaDonBan_CT.CurrentRow.DataBoundItem as DanhSachHoaDon_ChiTiet;
            if (item != null)
            {
                hoaDonChiTiet.Remove(item);
                dgvHoaDonBan_CT.Refresh();
            }
        }

        // ================= THÊM SẢN PHẨM VÀO GIỎ =================
        private void pcbXacNhanBan_Click(object sender, EventArgs e)
        {
            if (AuthHelper.IsThuNgan()) return;
            if (cboSanPham.SelectedValue == null) return;
            int maSP = (int)cboSanPham.SelectedValue;
            int sl = (int)numSoLuongBan.Value;

            if (sl <= 0) { MessageBox.Show("Số lượng phải > 0"); return; }
            // KIỂM TRA TỒN KHO TRƯỚC KHI BÁN
            var sp = context.SanPhams.AsNoTracking().FirstOrDefault(x => x.colId == maSP);
            if (sp == null || sp.SoLuongTon < sl)
            {
                MessageBox.Show($"Kho không đủ! Hiện còn: {sp?.SoLuongTon ?? 0}");
                return;
            }
            // Kiểm tra xem sản phẩm này đã chưa
            var existing = hoaDonChiTiet.FirstOrDefault(x => x.SanPhamID == maSP);
            if (existing != null)
            {
                existing.SoLuongBan += sl;// Nếu có rồi thì cộng dồn số lượng
                existing.ThanhTien = existing.SoLuongBan * existing.DonGiaBan;
                hoaDonChiTiet.ResetBindings();// Vẽ lại lưới
            }
            else
            {   // Nếu chưa có thì thêm dòng mới vào
                hoaDonChiTiet.Add(new DanhSachHoaDon_ChiTiet
                {
                    SanPhamID = maSP,
                    TenSanPham = cboSanPham.Text,
                    SoLuongBan = sl,
                    DonGiaBan = numDonGiaBan.Value,
                    ThanhTien = sl * numDonGiaBan.Value
                });
            }
        }

        // ================= LƯU =================
        private void pcbLuu_Click(object sender, EventArgs e)
        {
            if (AuthHelper.IsThuNgan()) return;
            if (hoaDonChiTiet.Count == 0) { MessageBox.Show("Hóa đơn chưa có sản phẩm!"); return; }
            // Sử dụng Transaction: Đảm bảo hoặc là lưu hết thành công, hoặc là không lưu gì cả nếu lỗi
            using (var transaction = context.Database.BeginTransaction())
            {
                try
                {
                    HoaDonBan hd;
                    if (id != 0) hd = context.HoaDonBans.Find(id);// Tìm hóa đơn cũ nếu là sửa
                    else { hd = new HoaDonBan(); context.HoaDonBans.Add(hd); }

                    hd.NhanVienID = (int)cboNhanVien.SelectedValue;
                    hd.KhachHangID = (int)cboKhachHang.SelectedValue;
                    hd.NgayLap = DateTime.Now;
                    hd.GhiChuHoaDon = txtGhiChuHoaDon.Text;
                    context.SaveChanges();// Lưu để lấy ID hóa đơn

                    int currentHDId = hd.colId;

                    // 1. XỬ LÝ HOÀN KHO & XÓA LỊCH SỬ CŨ (Nếu là sửa hóa đơn)
                    if (id != 0)
                    {
                        var oldDetails = context.HoaDonBan_CTs.Where(x => x.HoaDonID == id).ToList();
                        foreach (var old in oldDetails)
                        {
                            var sp = context.SanPhams.Find(old.SanPhamID);
                            if (sp != null) sp.SoLuongTon += old.SoLuongBan;// Cộng lại số lượng đã trừ trước đó
                        }
                        context.HoaDonBan_CTs.RemoveRange(oldDetails);// Xóa chi tiết cũ

                        // Xóa luôn lịch sử cũ của hóa đơn này để ghi lại cái mới
                        var oldHistory = context.LichSuKhos.Where(x => x.GhiChu.Contains($"HĐ Bán #{id}")).ToList();
                        context.LichSuKhos.RemoveRange(oldHistory);

                        context.SaveChanges();
                    }

                    // 2. TRỪ KHO MỚI & GHI LỊCH SỬ KHO
                    foreach (var item in hoaDonChiTiet)
                    {
                        var sp = context.SanPhams.Find(item.SanPhamID);
                        if (sp == null || sp.SoLuongTon < item.SoLuongBan)// Trừ tồn kho thực tế
                            throw new Exception($"Sản phẩm '{item.TenSanPham}' không đủ tồn kho!");

                        // A. Cập nhật tồn kho trong bảng SanPhams
                        sp.SoLuongTon -= item.SoLuongBan;

                        // B. Lưu chi tiết hóa đơn
                        context.HoaDonBan_CTs.Add(new HoaDonBan_CT
                        {
                            HoaDonID = currentHDId,
                            SanPhamID = item.SanPhamID,
                            SoLuongBan = item.SoLuongBan,
                            DonGiaBan = item.DonGiaBan
                        });

                        // C. TỰ ĐỘNG CẬP NHẬT LỊCH SỬ KHO (Phần thêm mới)
                        var lichSu = new LichSuKho
                        {
                            SanPhamID = item.SanPhamID,
                            LoaiGiaoDich = "Xuất kho",
                            SoLuong = item.SoLuongBan,
                            NgayGiaoDich = DateTime.Now,
                            GhiChu = $"Bán hàng theo HĐ Bán #{currentHDId}"
                        };
                        context.LichSuKhos.Add(lichSu);
                    }

                    context.SaveChanges();
                    transaction.Commit();// Chốt giao dịch thành công

                    MessageBox.Show("Lưu hóa đơn và cập nhật lịch sử kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();// Nếu có lỗi, trả mọi thứ về ban đầu (không trừ kho, không lưu HD)
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ================= IMPORT & EXPORT EXCEL =================
        private void pcbNhap_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbNhap);

            if (!AuthHelper.IsAdmin()) return;

            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Excel|*.xlsx";

            if (open.ShowDialog() != DialogResult.OK) return;

            try
            {
                using (XLWorkbook wb = new XLWorkbook(open.FileName))
                {
                    var sheet = wb.Worksheet("HoaDonBan_ChiTiet");
                    hoaDonChiTiet.Clear();

                    foreach (var row in sheet.RowsUsed().Skip(1))
                    {
                        hoaDonChiTiet.Add(new DanhSachHoaDon_ChiTiet
                        {
                            colId = 0,
                            HoaDonID = id,
                            SanPhamID = Convert.ToInt32(row.Cell(1).Value),
                            TenSanPham = row.Cell(2).Value.ToString(),
                            SoLuongBan = Convert.ToInt32(row.Cell(3).Value),
                            DonGiaBan = Convert.ToDecimal(row.Cell(4).Value),
                            ThanhTien = Convert.ToDecimal(row.Cell(3).Value) * Convert.ToDecimal(row.Cell(4).Value)
                        });
                    }
                }
                dgvHoaDonBan_CT.Refresh();
                MessageBox.Show("Import thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi import: " + ex.Message);
            }
        }

        private void pcbXuat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXuat);

            if (AuthHelper.IsBanHang()) return;

            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "Excel|*.xlsx";

            if (save.ShowDialog() != DialogResult.OK) return;

            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("HoaDonBan_ChiTiet");

                    // HEADER
                    ws.Cell(1, 1).Value = "SanPhamID";
                    ws.Cell(1, 2).Value = "TenSanPham";
                    ws.Cell(1, 3).Value = "SoLuongBan";
                    ws.Cell(1, 4).Value = "DonGiaBan";
                    ws.Cell(1, 5).Value = "ThanhTien";

                    int row = 2;
                    foreach (var item in hoaDonChiTiet)
                    {
                        ws.Cell(row, 1).Value = item.SanPhamID;
                        ws.Cell(row, 2).Value = item.TenSanPham ?? "";
                        ws.Cell(row, 3).Value = item.SoLuongBan;
                        ws.Cell(row, 4).Value = Convert.ToDecimal(item.DonGiaBan);
                        ws.Cell(row, 5).Value = Convert.ToDecimal(item.ThanhTien);
                        row++;
                    }

                    ws.Columns().AdjustToContents();
                    ws.RangeUsed().Style.Border.OutsideBorder = ClosedXML.Excel.XLBorderStyleValues.Thin;
                    ws.RangeUsed().Style.Border.InsideBorder = ClosedXML.Excel.XLBorderStyleValues.Thin;

                    wb.SaveAs(save.FileName);
                }
                MessageBox.Show("Xuất Excel thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel: " + ex.Message);
            }
        }

        // ================= CÁC HÀM PHỤ TRỢ (UI, Sự kiện) =================
        private void cboSanPham_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedValue == null) return;
            int idSP = (int)cboSanPham.SelectedValue;
            var sp = context.SanPhams.Find(idSP);
            if (sp != null) numDonGiaBan.Value = sp.GiaBan;
        }

        private void cboLoaiHoaDon_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboSanPham_SelectionChangeCommitted(null, null);
        }

        private void pcbThoat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbThoat);
            this.Close();
        }

        void StyleIcon(PictureBox pcb)
        {
            pcb.Cursor = Cursors.Hand;
            pcb.SizeMode = PictureBoxSizeMode.Zoom;
            pcb.BackColor = Color.Transparent;

            pcb.MouseEnter += (s, e) => { pcb.BackColor = Color.FromArgb(0, 120, 215); pcb.Padding = new Padding(3); };
            pcb.MouseLeave += (s, e) => { pcb.BackColor = Color.Transparent; pcb.Padding = new Padding(0); };
            pcb.MouseDown += (s, e) => { pcb.BackColor = Color.FromArgb(0, 150, 136); };
            pcb.MouseUp += (s, e) => { pcb.BackColor = Color.FromArgb(0, 120, 215); };
        }

        void ActiveIcon(PictureBox current)
        {
            foreach (Control c in this.Controls)
                if (c is PictureBox pcb) pcb.BackColor = Color.Transparent;
            current.BackColor = Color.FromArgb(0, 120, 215);
        }

        private void pcbInHoaDon_Click(object sender, EventArgs e)
        {
            // 1. Hiệu ứng đổi màu icon 
            ActiveIcon(pcbInHoaDon);

            // 2. Kiểm tra an toàn: Người dùng đã chọn hóa đơn nào trên lưới chưa?
            // dgvHoaDonBan là tên DataGridView danh sách hóa đơn bán hàng 
            if (dgvHoaDonBan_CT.CurrentRow == null || dgvHoaDonBan_CT.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn bán hàng trong danh sách để in!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 3. Lấy mã hóa đơn (ID)
                var cellValue = dgvHoaDonBan_CT.CurrentRow.Cells["SanPhamID"].Value;

                if (cellValue != null && int.TryParse(cellValue.ToString(), out int maHDBan))
                {
                    // 4. Khởi tạo và hiển thị Form Report In Hóa Đơn Bán
                    // Đảm bảo đã tạo Form frmInHoaDonBan có constructor nhận vào 1 số nguyên (int)
                    using (frmInHoaDonBan fIn = new frmInHoaDonBan(maHDBan))
                    {
                        fIn.ShowDialog(); // Mở dưới dạng hộp thoại
                    }
                }
                else
                {
                    MessageBox.Show("Mã hóa đơn bán không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra khi chuẩn bị bản in hóa đơn bán: " + ex.Message,
                                "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pcbThemKhachHang_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbThemKhachHang);
            // Mở form khách hàng dưới dạng Dialog
            using (KhachHangForm frm = new KhachHangForm(currentUser))
            {
                frm.ShowDialog();

                // Sau khi đóng form khách hàng, load lại ComboBox khách hàng
                var currentSelected = cboKhachHang.SelectedValue;
                LoadComboKhachHang();
                cboKhachHang.SelectedValue = currentSelected; // Giữ lại khách hàng đang chọn nếu có
            }
        }
    }
}