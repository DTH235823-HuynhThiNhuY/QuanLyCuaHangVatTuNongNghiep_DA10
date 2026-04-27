using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangVatTuNongNghiep.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class PhieuThanhToanForm : Form
    {
        QuanLyVatTuContext context;
        BindingSource bs = new BindingSource();
        private NhanVien currentUser;

        int id = 0;
        bool xuLyThem = false;
        bool dangChinhSua = false;
        bool dangTimKiem = false;

        public PhieuThanhToanForm(NhanVien user)
        {
            InitializeComponent();
            currentUser = user;

            StyleIcon(pcbThem); StyleIcon(pcbXoa); StyleIcon(pcbSua);
            StyleIcon(pcbLuu); StyleIcon(pcbThoat); StyleIcon(pcbTimKiem);
            StyleIcon(pcbNhap); StyleIcon(pcbXuat); StyleIcon(pcbHuyBo);
        }

        private void PhieuThanhToanForm_Load(object sender, EventArgs e)
        {
            context = new QuanLyVatTuContext();
            CustomGridView();
            LoadCombo();
            LoadData();
            ToggleEdit(false);
            PhanQuyenUI();
            cbHoaDon.SelectionChangeCommitted += cbHoaDon_SelectionChangeCommitted;
        }

        void CustomGridView()
        {
            dgvPhieuThanhToan.AutoGenerateColumns = false;
            dgvPhieuThanhToan.Columns.Clear();

            // 1. Cột STT ảo (Hiện số 3, 2, 1...)
            dgvPhieuThanhToan.Columns.Add(new DataGridViewTextBoxColumn { Name = "STT", HeaderText = "Mã Phiếu", Width = 80, ReadOnly = true });

            // 2. Cột ID THẬT (Ẩn đi để dùng cho code Sửa/Xóa)
            dgvPhieuThanhToan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id_That",
                DataPropertyName = "Id",
                Visible = false
            });
            dgvPhieuThanhToan.Columns.Add(new DataGridViewTextBoxColumn { Name = "HoaDonID", DataPropertyName = "HoaDonID", HeaderText = "Mã HĐ", Width = 80 });

            var colTien = new DataGridViewTextBoxColumn { Name = "SoTien", DataPropertyName = "SoTien", HeaderText = "Số Tiền Thu", Width = 120 };
            colTien.DefaultCellStyle.Format = "N0";
            colTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colTien.DefaultCellStyle.ForeColor = Color.Red;
            colTien.DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvPhieuThanhToan.Columns.Add(colTien);

            dgvPhieuThanhToan.Columns.Add(new DataGridViewTextBoxColumn { Name = "NgayThanhToan", DataPropertyName = "NgayThanhToan", HeaderText = "Ngày Thu", Width = 140 });
            dgvPhieuThanhToan.Columns.Add(new DataGridViewTextBoxColumn { Name = "PhuongThuc", DataPropertyName = "PhuongThuc", HeaderText = "PT Thanh Toán", Width = 110 });
            dgvPhieuThanhToan.Columns.Add(new DataGridViewTextBoxColumn { Name = "TrangThai", DataPropertyName = "TrangThai", HeaderText = "Trạng Thái", FillWeight = 100 });


            dgvPhieuThanhToan.BackgroundColor = Color.White;
            dgvPhieuThanhToan.BorderStyle = BorderStyle.None;
            dgvPhieuThanhToan.RowHeadersVisible = false;
            dgvPhieuThanhToan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhieuThanhToan.EnableHeadersVisualStyles = false;

            dgvPhieuThanhToan.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 136, 229);
            dgvPhieuThanhToan.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPhieuThanhToan.ColumnHeadersHeight = 40;


            dgvPhieuThanhToan.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 150, 136);
            dgvPhieuThanhToan.DefaultCellStyle.SelectionForeColor = Color.White;

            dgvPhieuThanhToan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhieuThanhToan.GridColor = Color.FromArgb(224, 224, 224);

            dgvPhieuThanhToan.RowPostPaint -= dgvPhieuThanhToan_RowPostPaint;
            dgvPhieuThanhToan.RowPostPaint += dgvPhieuThanhToan_RowPostPaint;
        }

        void PhanQuyenUI()
        {
            if (currentUser == null) return;
            string role = currentUser.QuyenHan;
            if (role == "BanHang")
            {
                pcbThem.Visible = pcbSua.Visible = pcbXoa.Visible = pcbLuu.Visible = pcbHuyBo.Visible = pcbNhap.Visible = pcbXuat.Visible = false;
                this.Text += " (Chế độ chỉ xem)";
            }
            else if (role == "ThuNgan")
            {
                pcbXoa.Visible = false;
                pcbNhap.Visible = false;
            }
        }

        void LoadData()
        {
            if (context != null) context.Dispose();
            context = new QuanLyVatTuContext();
            var data = context.PhieuThanhToans.AsNoTracking().OrderByDescending(x => x.NgayThanhToan).ToList();
            bs.DataSource = data;
            dgvPhieuThanhToan.DataSource = bs;
        }

        void LoadCombo()
        {
            cbHoaDon.DataSource = context.HoaDonBans.AsNoTracking().ToList();
            cbHoaDon.ValueMember = "colId";
            cbHoaDon.DisplayMember = "colId";
            cbHoaDon.SelectedIndex = -1;
            cbPhuongThuc.DataSource = new string[] { "Tiền mặt" };
            cbTrangThai.DataSource = new string[] { "Đã hoàn thành", "Chờ xử lý" };
        }

        void ToggleEdit(bool isEditing)
        {
            dangChinhSua = isEditing;
            bool isAllowed = (currentUser.QuyenHan == "QuanLy" || currentUser.QuyenHan == "ThuNgan");

            // cbHoaDon mở khi (Đang sửa và Thêm) HOẶC (Đang ở chế độ Tìm kiếm)
            cbHoaDon.Enabled = (isEditing && xuLyThem) || dangTimKiem;

            txtSoTien.Enabled = false;

            pcbLuu.Enabled = isEditing;
            pcbLuu.BackColor = isEditing ? Color.Transparent : Color.Gray;

            // Nút Hủy mở khi Đang sửa hoặc Đang tìm
            pcbHuyBo.Enabled = isEditing || dangTimKiem;
            pcbHuyBo.BackColor = pcbHuyBo.Enabled ? Color.Transparent : Color.Gray;

            bool ranh = !isEditing;
            pcbThem.Enabled = pcbSua.Enabled = pcbXoa.Enabled =
            pcbNhap.Enabled = pcbXuat.Enabled = ranh && isAllowed;

            pcbTimKiem.Enabled = ranh;
        }
        void ResetForm()
        {
            id = 0;
            cbHoaDon.SelectedIndex = -1;
            txtSoTien.Text = "0";
            cbPhuongThuc.SelectedIndex = 0;
            cbTrangThai.SelectedIndex = 0;
        }

        private void pcbLuu_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbLuu);
            if (cbHoaDon.SelectedValue == null) { MessageBox.Show("Chưa chọn hóa đơn!"); return; }
            if (!decimal.TryParse(txtSoTien.Text.Replace(",", ""), out decimal soTienMoi) || soTienMoi <= 0) return;

            try
            {
                int maHD = (int)cbHoaDon.SelectedValue;
                var hd = context.HoaDonBans.Include(x => x.HoaDonBan_CTs).FirstOrDefault(x => x.colId == maHD);

                decimal tongHoaDon = hd.HoaDonBan_CTs.Sum(ct => ct.SoLuongBan * ct.DonGiaBan);

                // Tính các phiếu đã thu trước đó (trừ phiếu đang sửa - id)
                decimal daThanhToanTruoc = context.PhieuThanhToans
                    .Where(p => p.HoaDonID == maHD && p.Id != id)
                    .Sum(p => (decimal?)p.SoTien) ?? 0;

                if (daThanhToanTruoc + soTienMoi > tongHoaDon)
                {
                    MessageBox.Show($"Tổng thanh toán vượt quá đơn hàng!", "Lỗi");
                    return;
                }

                if (xuLyThem)
                {
                    context.PhieuThanhToans.Add(new PhieuThanhToan
                    {
                        HoaDonID = maHD,
                        SoTien = soTienMoi,
                        NgayThanhToan = DateTime.Now,
                        PhuongThuc = cbPhuongThuc.Text,
                        TrangThai = cbTrangThai.Text
                    });
                }
                else
                {
                    var p = context.PhieuThanhToans.Find(id);
                    if (p != null)
                    {
                        p.SoTien = soTienMoi; p.PhuongThuc = cbPhuongThuc.Text; p.TrangThai = cbTrangThai.Text;
                    }
                }
                context.SaveChanges();
                MessageBox.Show("Lưu thành công!");
                ToggleEdit(false); LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void dgvPhieuThanhToan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dangChinhSua) return;
            var row = dgvPhieuThanhToan.Rows[e.RowIndex];

            // Lấy ID từ cột ẩn
            id = (int)row.Cells["Id_That"].Value;

            cbHoaDon.SelectedValue = row.Cells["HoaDonID"].Value;
            txtSoTien.Text = Convert.ToDecimal(row.Cells["SoTien"].Value).ToString("N0");
            cbPhuongThuc.Text = row.Cells["PhuongThuc"].Value?.ToString();
            cbTrangThai.Text = row.Cells["TrangThai"].Value?.ToString();
        }

        private void pcbThem_Click(object sender, EventArgs e)
        {
            if (currentUser.QuyenHan == "BanHang") return;
            ActiveIcon(pcbThem);
            xuLyThem = true;

            // 1. Tạo đối tượng mới trống
            var newItem = new PhieuThanhToan
            {
                Id = 0,
                NgayThanhToan = DateTime.Now,
                SoTien = 0,
                PhuongThuc = "Tiền mặt",
                TrangThai = "Đã hoàn thành"
            };

            // 2. Lấy list hiện tại và chèn vào vị trí 0
            var list = (List<PhieuThanhToan>)bs.DataSource;
            list.Insert(0, newItem);

            // 3. Làm mới Grid
            bs.ResetBindings(false);
            dgvPhieuThanhToan.Rows[0].Selected = true;

            // 4. Mở control để nhập liệu
            ResetForm();
            ToggleEdit(true);
            txtSoTien.Text = "0";
            cbHoaDon.Focus();
        }

        private void pcbSua_Click(object sender, EventArgs e)
        {
            if (dgvPhieuThanhToan.CurrentRow == null) return;
            xuLyThem = false;
            ToggleEdit(true);
            ActiveIcon(pcbSua);
            // Lấy ID từ cột ẩn
            id = (int)dgvPhieuThanhToan.CurrentRow.Cells["Id_That"].Value;
        }

        private void pcbXoa_Click(object sender, EventArgs e)
        {
            if (dgvPhieuThanhToan.CurrentRow == null) return;
            ActiveIcon(pcbXoa);
            if (MessageBox.Show("Xác nhận xóa?", "Hỏi", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int idXoa = (int)dgvPhieuThanhToan.CurrentRow.Cells["Id"].Value;
                var p = context.PhieuThanhToans.Find(idXoa);
                if (p != null) { context.PhieuThanhToans.Remove(p); context.SaveChanges(); LoadData(); ResetForm(); }
            }
        }

        private void pcbHuyBo_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbHuyBo);
            xuLyThem = false;
            dangTimKiem = false;

            // Nạp lại data gốc để xóa dòng Insert tạm thời
            LoadData();
            ToggleEdit(false);
        }

        private void pcbThoat_Click(object sender, EventArgs e) => this.Close();

        void StyleIcon(PictureBox pcb)
        {
            pcb.Cursor = Cursors.Hand; pcb.SizeMode = PictureBoxSizeMode.Zoom;
            pcb.MouseEnter += (s, e) => { if (pcb.Enabled) pcb.BackColor = Color.FromArgb(0, 120, 215); };
            pcb.MouseLeave += (s, e) => pcb.BackColor = Color.Transparent;
        }

        void ActiveIcon(PictureBox p)
        {
            foreach (Control c in this.Controls)
                if (c is PictureBox pic) pic.BackColor = Color.Transparent; p.BackColor = Color.FromArgb(0, 120, 215);
        }
        private void pcbTimKiem_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbTimKiem);

            if (!dangTimKiem)
            {
                // BƯỚC 1: CHUẨN BỊ
                dangTimKiem = true; // Phải set cái này lên trước

                try { bs.SuspendBinding(); } catch { }

                // Gọi ToggleEdit sau khi đã bật cờ dangTimKiem
                ToggleEdit(false);

                cbHoaDon.SelectedIndex = -1;
                cbHoaDon.Text = "";
                cbHoaDon.Focus();

                MessageBox.Show("Bây giờ ô Mã Hóa Đơn đã mở, vui lòng chọn mã cần lọc và nhấn nút Tìm một lần nữa.", "Thông báo");
            }
            else
            {
                // BƯỚC 2: THỰC THI (Code giữ nguyên như cũ của ông)
                try
                {
                    string val = cbHoaDon.SelectedValue != null ? cbHoaDon.SelectedValue.ToString() : cbHoaDon.Text;
                    if (int.TryParse(val, out int idSearch))
                    {
                        using (var db = new QuanLyVatTuContext())
                        {
                            var result = db.PhieuThanhToans
                                .AsNoTracking()
                                .Where(x => x.HoaDonID == idSearch)
                                .OrderByDescending(x => x.NgayThanhToan)
                                .ToList();

                            try { bs.ResumeBinding(); } catch { }

                            if (result.Count > 0)
                            {
                                bs.DataSource = result;
                                dgvPhieuThanhToan.DataSource = null;
                                dgvPhieuThanhToan.DataSource = bs;

                                dangTimKiem = true;
                                ToggleEdit(false);
                            }
                            else
                            {
                                MessageBox.Show("Không tìm thấy dữ liệu!");
                                pcbHuyBo_Click(null, null);
                            }
                        }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
            }
        }
        // ================= IMPORT & EXPORT EXCEL =================
        private void pcbNhap_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbNhap);
            if (currentUser.QuyenHan != "QuanLy") return;

            OpenFileDialog open = new OpenFileDialog { Filter = "Excel|*.xlsx", Title = "Nhập dữ liệu Phiếu Thanh Toán" };

            if (open.ShowDialog() != DialogResult.OK) return;

            try
            {
                int count = 0;
                using (XLWorkbook wb = new XLWorkbook(open.FileName))
                {
                    var sheet = wb.Worksheet(1);
                    foreach (IXLRow row in sheet.RowsUsed().Skip(1))
                    {
                        if (int.TryParse(row.Cell(2).Value.ToString(), out int maHD))
                        {
                            context.PhieuThanhToans.Add(new PhieuThanhToan
                            {
                                HoaDonID = maHD,
                                NgayThanhToan = DateTime.TryParse(row.Cell(3).Value.ToString(), out DateTime ngay) ? ngay : DateTime.Now,
                                SoTien = decimal.TryParse(row.Cell(4).Value.ToString(), out decimal tien) ? tien : 0,
                                PhuongThuc = row.Cell(5).Value.ToString(),
                                TrangThai = row.Cell(6).Value.ToString()
                            });
                            count++;
                        }
                    }
                    context.SaveChanges();
                }
                MessageBox.Show($"Đã Import thành công {count} phiếu thanh toán!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi Import: " + ex.Message);
            }
        }

        private void pcbXuat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXuat);

            if (currentUser.QuyenHan == "BanHang") return; // Bán hàng không được xuất Excel

            SaveFileDialog save = new SaveFileDialog { Filter = "Excel|*.xlsx", FileName = "DanhSachPhieuThanhToan.xlsx" };

            if (save.ShowDialog() != DialogResult.OK) return;

            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("PhieuThanhToan");

                    ws.Cell(1, 1).Value = "ID";
                    ws.Cell(1, 2).Value = "Mã Hóa Đơn";
                    ws.Cell(1, 3).Value = "Ngày Thanh Toán";
                    ws.Cell(1, 4).Value = "Số Tiền";
                    ws.Cell(1, 5).Value = "Phương Thức";
                    ws.Cell(1, 6).Value = "Trạng Thái";

                    int row = 2;
                    foreach (var x in context.PhieuThanhToans.OrderByDescending(p => p.NgayThanhToan))
                    {
                        ws.Cell(row, 1).Value = x.Id;
                        ws.Cell(row, 2).Value = x.HoaDonID;
                        ws.Cell(row, 3).Value = x.NgayThanhToan.ToString("dd/MM/yyyy HH:mm:ss");
                        ws.Cell(row, 4).Value = x.SoTien;
                        ws.Cell(row, 5).Value = x.PhuongThuc;
                        ws.Cell(row, 6).Value = x.TrangThai;
                        row++;
                    }

                    ws.Columns().AdjustToContents();
                    ws.RangeUsed().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    ws.RangeUsed().Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    wb.SaveAs(save.FileName);
                }
                MessageBox.Show("Xuất báo cáo Excel thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel: " + ex.Message);
            }
        }

        private void cbHoaDon_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cbHoaDon.SelectedValue == null) return;

            try
            {
                int maHD = (int)cbHoaDon.SelectedValue;

                // Truy vấn lấy tổng tiền hóa đơn trừ đi các phiếu đã thanh toán trước đó
                using (var db = new QuanLyVatTuContext())
                {
                    var hd = db.HoaDonBans.Include(x => x.HoaDonBan_CTs).FirstOrDefault(x => x.colId == maHD);
                    if (hd != null)
                    {
                        // 1. Tính tổng tiền của hóa đơn đó
                        decimal tongHoaDon = hd.HoaDonBan_CTs.Sum(ct => ct.SoLuongBan * ct.DonGiaBan);

                        // 2. Tính số tiền đã trả trước đây (trừ phiếu hiện tại nếu đang sửa)
                        decimal daTra = db.PhieuThanhToans
                            .Where(p => p.HoaDonID == maHD && p.Id != id)
                            .Sum(p => (decimal?)p.SoTien) ?? 0;

                        // 3. Số tiền còn nợ (số tiền tối đa có thể thu)
                        decimal conNo = tongHoaDon - daTra;

                        // Gán vào TextBox và định dạng số
                        txtSoTien.Text = conNo > 0 ? conNo.ToString("N0") : "0";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy thông tin hóa đơn: " + ex.Message);
            }
        }

        private void dgvPhieuThanhToan_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            int totalRows = dgvPhieuThanhToan.Rows.Count;
            // Dòng đầu tiên (Index 0) sẽ mang số STT lớn nhất
            dgvPhieuThanhToan.Rows[e.RowIndex].Cells["STT"].Value = (totalRows - e.RowIndex).ToString();
        }
    }
}
    

