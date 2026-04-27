using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangVatTuNongNghiep.Data;
using QuanLyCuaHangVatTuNongNghiep.Reports;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static QuanLyCuaHangVatTuNongNghiep.Data.HoaDonMua_CT;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class HoaDonMua_CTForm : Form
    {
        // --- KHAI BÁO BIẾN TOÀN CỤC ---
        QuanLyVatTuContext context = new QuanLyVatTuContext();
        private NhanVien currentUser; // Nhân viên thực hiện nhập hàng
        int id; // ID hóa đơn mua (bằng 0 nếu là thêm mới)

        // BindingList giúp đồng bộ dữ liệu giữa danh sách trong code và bảng hiển thị trên giao diện
        BindingList<DanhSachHoaDonMua_ChiTiet> hoaDonMuaChiTiet = new BindingList<DanhSachHoaDonMua_ChiTiet>();

        // 2. Cập nhật Constructor nhận User
        public HoaDonMua_CTForm(NhanVien user, int maHoaDon = 0)
        {
            InitializeComponent();
            currentUser = user;
            id = maHoaDon;

            // Đăng ký hiệu ứng giao diện cho các nút bấm (Hover, màu sắc)
            StyleIcon(pcbXoa); StyleIcon(pcbLuu); StyleIcon(pcbNhap);
            StyleIcon(pcbXuat); StyleIcon(pcbThoat); StyleIcon(pcbInHoaDon);
            StyleIcon(pcbXacNhanMua);
        }

        // ================= PHÂN QUYỀN GIAO DIỆN (UI) =================
        void PhanQuyenUI()
        {
            if (currentUser == null) return;

            if (currentUser.QuyenHan == "BanHang")
            {
                // Bán hàng: Được nhập hàng nhưng cấm Xóa sửa bậy bạ và cấm thao tác Excel
                pcbXoa.Visible = false;
                pcbNhap.Visible = false;
                pcbXuat.Visible = false;
            }
            else if (currentUser.QuyenHan == "ThuNgan")
            {
                // Thu ngân: Không quản lý kho, chỉ được xem và xuất báo cáo
                pcbLuu.Visible = false;
                pcbXoa.Visible = false;
                pcbNhap.Visible = false;
                pcbXacNhanMua.Visible = false;

                // Khóa luôn các ô nhập liệu tránh bấm nhầm
                cboSanPham.Enabled = false;
                numSoLuongMua.Enabled = false;
                numDonGiaMua.Enabled = false;
                cboNhanVien.Enabled = false;
                cboNhaCungCap.Enabled = false;
                txtGhiChu.Enabled = false;
            }
        }

        // ================= LOAD COMBO =================
        void LoadCombo()
        {
            
            cboNhanVien.DataSource = context.NhanViens.AsNoTracking().ToList();
            cboNhanVien.ValueMember = "ID"; cboNhanVien.DisplayMember = "HoVaTen";
            var listNCC = context.NhaCungCaps.AsNoTracking().ToList();
            cboNhaCungCap.DataSource = listNCC;
            cboNhaCungCap.DisplayMember = "TenNhaCungCap";
            cboNhaCungCap.ValueMember = "NhaCungCapID"; 
            cboNhaCungCap.SelectedIndex = -1;
            cboSanPham.DataSource = context.SanPhams.AsNoTracking().ToList();
            cboSanPham.ValueMember = "colId"; cboSanPham.DisplayMember = "TenSanPham";
        }
        // ================= LOAD =================
        private void HoaDonMua_CTForm_Load(object sender, EventArgs e)
        {       
            CustomGridView();            
            LoadCombo();
            if (id != 0)
            {
                var hd = context.HoaDonMuas.AsNoTracking().FirstOrDefault(x => x.colId == id);
                if (hd != null)
                {
                    cboNhanVien.SelectedValue = hd.NhanVienID;
                    cboNhaCungCap.SelectedValue = hd.NhaCungCapID;
                    txtGhiChu.Text = hd.GhiChu;
                }

                var ct = context.HoaDonMua_CTs
                    .Where(x => x.HoaDonMuaID == id)
                    .Select(x => new DanhSachHoaDonMua_ChiTiet
                    {
                        colId = x.colId,
                        HoaDonMuaID = x.HoaDonMuaID,
                        SanPhamID = x.SanPhamID,
                        TenSanPham = x.SanPham.TenSanPham,
                        SoLuongMua = x.SoLuongMua, 
                        DonGiaMua = x.DonGiaMua,
                        ThanhTien = x.SoLuongMua * x.DonGiaMua
                    }).ToList();

                hoaDonMuaChiTiet = new BindingList<DanhSachHoaDonMua_ChiTiet>(ct);
            }

            dgvHoaDonMua_CT.DataSource = hoaDonMuaChiTiet;
            PhanQuyenChuyenSau();
        }
        void PhanQuyenChuyenSau()
        {
            if (currentUser == null) return;
            string role = currentUser.QuyenHan;

            if (role == "QuanLy")
            {
                pcbXoa.Visible = pcbLuu.Visible = pcbNhap.Visible = pcbXuat.Visible = pcbXacNhanMua.Visible = pcbInHoaDon.Visible = true;
            }
            else if (role == "BanHang")
            {
                pcbXoa.Visible = pcbNhap.Visible = pcbXuat.Visible = false;
                pcbLuu.Visible = pcbXacNhanMua.Visible = pcbInHoaDon.Visible = true;
                cboNhanVien.SelectedValue = currentUser.ID;
                cboNhanVien.Enabled = false;
            }
            else if (role == "ThuNgan")
            {
                pcbLuu.Visible = pcbXacNhanMua.Visible = pcbXoa.Visible = pcbNhap.Visible = false;
                pcbXuat.Visible = pcbInHoaDon.Visible = true;
                cboSanPham.Enabled = cboNhaCungCap.Enabled = cboNhanVien.Enabled = numSoLuongMua.Enabled = numDonGiaMua.Enabled = false;
                txtGhiChu.ReadOnly = true;
                this.Text = "Hóa Đơn Nhập (Chế độ Xem)";
            }
        }
        void CustomGridView()
        {
            dgvHoaDonMua_CT.AutoGenerateColumns = false;
            dgvHoaDonMua_CT.Columns.Clear();

            dgvHoaDonMua_CT.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colId",
                DataPropertyName = "colId",
                HeaderText = "Mã HD",
                Width = 60
            });
            dgvHoaDonMua_CT.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenSanPham", DataPropertyName = "TenSanPham", HeaderText = "Tên Sản Phẩm", FillWeight = 200 });

            var colSL = new DataGridViewTextBoxColumn { Name = "SoLuongMua", DataPropertyName = "SoLuongMua", HeaderText = "Số Lượng", Width = 80 };
            colSL.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvHoaDonMua_CT.Columns.Add(colSL);

            var colGia = new DataGridViewTextBoxColumn { Name = "DonGiaMua", DataPropertyName = "DonGiaMua", HeaderText = "Giá Nhập", Width = 110 };
            colGia.DefaultCellStyle.Format = "N0";
            colGia.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvHoaDonMua_CT.Columns.Add(colGia);

            var colTT = new DataGridViewTextBoxColumn { Name = "ThanhTien", DataPropertyName = "ThanhTien", HeaderText = "Thành Tiền", Width = 130 };
            colTT.DefaultCellStyle.Format = "N0";
            colTT.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTT.DefaultCellStyle.ForeColor = Color.DarkBlue;
            colTT.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvHoaDonMua_CT.Columns.Add(colTT);

            // Header xanh dương chuẩn
            dgvHoaDonMua_CT.EnableHeadersVisualStyles = false;
            dgvHoaDonMua_CT.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 136, 229);
            dgvHoaDonMua_CT.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHoaDonMua_CT.ColumnHeadersHeight = 40;
            dgvHoaDonMua_CT.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDonMua_CT.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }
        // ================= CHỌN SẢN PHẨM =================
        private void cboSanPham_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedValue == null) return;
            var sp = context.SanPhams.Find((int)cboSanPham.SelectedValue);
            if (sp != null) numDonGiaMua.Value = sp.GiaNhap;
        }

        // ================= THÊM SẢN PHẨM VÀO GIỎ =================
        private void pcbXacNhanMua_Click(object sender, EventArgs e)
        {
            if (AuthHelper.IsThuNgan() || cboSanPham.SelectedValue == null) return;
            ActiveIcon(pcbXacNhanMua);
            int maSP = (int)cboSanPham.SelectedValue;
            var existing = hoaDonMuaChiTiet.FirstOrDefault(x => x.SanPhamID == maSP);

            if (existing != null)
            {
                existing.SoLuongMua += (int)numSoLuongMua.Value;
                existing.ThanhTien = existing.SoLuongMua * existing.DonGiaMua;
                hoaDonMuaChiTiet.ResetBindings();
            }
            else
            {
                hoaDonMuaChiTiet.Add(new DanhSachHoaDonMua_ChiTiet
                {
                    SanPhamID = maSP,
                    TenSanPham = cboSanPham.Text,
                    SoLuongMua = (int)numSoLuongMua.Value,
                    DonGiaMua = numDonGiaMua.Value,
                    ThanhTien = numSoLuongMua.Value * numDonGiaMua.Value
                });
            }
        }

        // ================= XÓA =================
        private void pcbXoa_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin() || dgvHoaDonMua_CT.CurrentRow == null) return;
            ActiveIcon(pcbXoa);
            var item = dgvHoaDonMua_CT.CurrentRow.DataBoundItem as DanhSachHoaDonMua_ChiTiet;
            if (item != null) hoaDonMuaChiTiet.Remove(item);
        }

        // ================= LƯU =================
        private void pcbLuu_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbLuu);
            if (AuthHelper.IsThuNgan()) return;
            if (hoaDonMuaChiTiet.Count == 0) { MessageBox.Show("Hóa đơn chưa có sản phẩm nào!"); return; }
            if (cboNhaCungCap.SelectedValue == null) { MessageBox.Show("Vui lòng chọn Nhà cung cấp!"); return; }
            if (cboNhanVien.SelectedValue == null) { MessageBox.Show("Vui lòng chọn Nhân viên lập!"); return; }

            using (var db = new QuanLyVatTuContext())
            {
                // Mở một giao dịch (Transaction) để đảm bảo an toàn dữ liệu
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        //Tính toán mã ID tiếp theo cho cột hiển thị(colId)
                        int maxColId = db.HoaDonMuas.Any() ? db.HoaDonMuas.Max(x => x.colId) : 0;
                        int nextColId = maxColId + 1;
                        // 1. Lưu hóa đơn cha để lấy ID
                        HoaDonMua hd = new HoaDonMua
                        {
                            colId = nextColId,
                            NhanVienID = (int)cboNhanVien.SelectedValue,
                            NhaCungCapID = (int)cboNhaCungCap.SelectedValue,
                            NgayLap = DateTime.Now,
                            TongTien = hoaDonMuaChiTiet.Sum(x => x.ThanhTien)
                        };
                        db.HoaDonMuas.Add(hd);
                        db.SaveChanges();

                        // 2. Duyệt từng mặt hàng trong giỏ hàng để cập nhật kho
                        foreach (var item in hoaDonMuaChiTiet)
                        {
                            // A. Thêm vào bảng Chi tiết hóa đơn
                            var ct = new HoaDonMua_CT
                            {
                                HoaDonMuaID = hd.HoaDonMuaID,
                                SanPhamID = item.SanPhamID,
                                SoLuongMua = item.SoLuongMua,
                                DonGiaMua = item.DonGiaMua,
                                ThanhTien = item.ThanhTien
                            };
                            db.HoaDonMua_CTs.Add(ct);

                            // B. CẬP NHẬT TỒN KHO TRONG BẢNG SANPHAM
                            var sp = db.SanPhams.Find(item.SanPhamID);
                            if (sp != null) sp.SoLuongTon += item.SoLuongMua;

                            // C. CẬP NHẬT BẢNG KHO HÀNG
                            var kho = db.KhoHangs.FirstOrDefault(k => k.SanPhamID == item.SanPhamID);
                            if (kho != null)
                            {
                                kho.SoLuongTon += item.SoLuongMua;
                                kho.NgayCapNhat = DateTime.Now;
                            }
                            else
                            {
                                db.KhoHangs.Add(new KhoHang { SanPhamID = item.SanPhamID, SoLuongTon = item.SoLuongMua, NgayCapNhat = DateTime.Now });
                            }

                            // D.TỰ ĐỘNG THÊM VÀO LỊCH SỬ KHO
                            var lichSu = new LichSuKho
                            {
                                SanPhamID = item.SanPhamID,
                                LoaiGiaoDich = "Nhập kho",
                                SoLuong = item.SoLuongMua,
                                NgayGiaoDich = DateTime.Now,
                                GhiChu = $"Nhập hàng theo hóa đơn mua #{hd.colId}" // Lưu vết theo mã hóa đơn
                            };
                            db.LichSuKhos.Add(lichSu);
                        }

                        db.SaveChanges();
                        transaction.Commit();// Hoàn tất giao dịch, ghi mọi thay đổi xuống SQL
                        MessageBox.Show("Nhập hàng và cập nhật kho thành công!");
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();// Nếu có bất kỳ lỗi nào, hủy bỏ toàn bộ các bước trên (Hóa đơn, kho, lịch sử)
                        MessageBox.Show("Lỗi: " + ex.Message);
                    }
                }
            }
        }
        // ================= IMPORT =================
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
                    var sheet = wb.Worksheet(1);
                    hoaDonMuaChiTiet.Clear();

                    foreach (var row in sheet.RowsUsed().Skip(1))
                    {
                        hoaDonMuaChiTiet.Add(new DanhSachHoaDonMua_ChiTiet
                        {
                            SanPhamID = Convert.ToInt32(row.Cell(1).Value),
                            TenSanPham = row.Cell(2).Value.ToString(),
                            SoLuongMua = Convert.ToInt32(row.Cell(3).Value),
                            DonGiaMua = Convert.ToDecimal(row.Cell(4).Value),
                            ThanhTien = Convert.ToDecimal(row.Cell(3).Value) * Convert.ToDecimal(row.Cell(4).Value)
                        });
                    }
                }

                dgvHoaDonMua_CT.Refresh();
                MessageBox.Show("Đã tải dữ liệu từ Excel lên danh sách! Hãy bấm LƯU để cập nhật vào Database.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi import: " + ex.Message);
            }
        }

        // ================= EXPORT =================
        private void pcbXuat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXuat);

            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Nhân viên bán hàng không có quyền Export Excel!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog save = new SaveFileDialog { Filter = "Excel|*.xlsx" };
            if (save.ShowDialog() != DialogResult.OK) return;

            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("HoaDonMua_CT");

                    ws.Cell(1, 1).Value = "SanPhamID";
                    ws.Cell(1, 2).Value = "TenSanPham";
                    ws.Cell(1, 3).Value = "SoLuongMua";
                    ws.Cell(1, 4).Value = "DonGiaMua";
                    ws.Cell(1, 5).Value = "ThanhTien";

                    int row = 2;
                    foreach (var item in hoaDonMuaChiTiet)
                    {
                        ws.Cell(row, 1).Value = item.SanPhamID;
                        ws.Cell(row, 2).Value = item.TenSanPham;
                        ws.Cell(row, 3).Value = item.SoLuongMua;
                        ws.Cell(row, 4).Value = item.DonGiaMua;
                        ws.Cell(row, 5).Value = item.ThanhTien;
                        row++;
                    }

                    ws.Columns().AdjustToContents();
                    ws.RangeUsed().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    ws.RangeUsed().Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    wb.SaveAs(save.FileName);
                }

                MessageBox.Show("Xuất Excel thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel: " + ex.Message);
            }
        }

        // ================= IN =================
        private void pcbInHoaDon_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbInHoaDon);

            // 1. Kiểm tra xem Form hiện tại có ID hóa đơn chưa
            // 'id' là biến toàn cục đã khai báo ở đầu Form chi tiết (int id;)
            if (this.id == 0)
            {
                MessageBox.Show("Vui lòng lưu hóa đơn trước khi in hoặc chọn một hóa đơn hợp lệ!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 2. Truyền thẳng biến 'id' của Form vào Form in
                // Không nên lấy từ Cells["colId"] của bảng chi tiết vì đó là ID của dòng hàng
                using (frmInHoaDonMua fIn = new frmInHoaDonMua(this.id)) { fIn.ShowDialog(); }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra khi chuẩn bị bản in: " + ex.Message,
                                "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= THOÁT =================
        private void pcbThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ================= UI GIAO DIỆN =================
        void StyleIcon(PictureBox pcb)
        {
            pcb.Cursor = Cursors.Hand;
            pcb.SizeMode = PictureBoxSizeMode.Zoom;
            pcb.BackColor = Color.Transparent;

            pcb.MouseEnter += (s, e) =>
            {
                pcb.BackColor = Color.FromArgb(0, 120, 215);
                pcb.Padding = new Padding(3);
            };

            pcb.MouseLeave += (s, e) =>
            {
                pcb.BackColor = Color.Transparent;
                pcb.Padding = new Padding(0);
            };
        }

        void ActiveIcon(PictureBox current)
        {
            foreach (Control c in this.Controls)
                if (c is PictureBox pcb)
                {
                    pcb.BackColor = Color.Transparent;
                }

            current.BackColor = Color.FromArgb(0, 120, 215);
        }

        
    }
}