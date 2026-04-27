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
    public partial class KhachHangForm : Form
    {
        // --- KHAI BÁO BIẾN TOÀN CỤC ---
        QuanLyVatTuContext context;
        BindingSource bindingSource = new BindingSource(); // Quản lý việc đồng bộ dữ liệu giữa List và các TextBox

        private NhanVien currentUser; // Lưu thông tin nhân viên đang đăng nhập để phân quyền thao tác

        bool xuLyThem = false;    // Cờ đánh dấu đang thêm mới (true) hay đang sửa (false)
        int currentId = -1;       // Lưu ID của khách hàng đang được chọn trên lưới
        bool dangTimKiem = false; // Cờ đánh dấu đang ở chế độ lọc dữ liệu

        // Constructor nhận thông tin User từ MainForm truyền sang
        public KhachHangForm(NhanVien user)
        {
            InitializeComponent();
            currentUser = user;

            // Thiết lập hiệu ứng hình ảnh (Style) cho các nút bấm dạng PictureBox
            StyleIcon(pcbThem); StyleIcon(pcbSua); StyleIcon(pcbXoa);
            StyleIcon(pcbLuu); StyleIcon(pcbTimKiem); StyleIcon(pcbNhap);
            StyleIcon(pcbXuat); StyleIcon(pcbThoat); StyleIcon(pcbHuyBo);
        }

        private void KhachHangForm_Load(object sender, EventArgs e)
        {
            CustomGridView(); // Thiết kế giao diện bảng (Grid)
            LoadData();       // Lấy dữ liệu từ database SQL Server
            dgvKhachHang.AutoGenerateColumns = false; // Chặn Grid tự ý tạo thêm cột
            SetupBindings();  //  Ánh xạ dữ liệu từ bảng lên các ô nhập liệu (TextBox)
            ToggleEdit(false);//  Khóa các ô nhập liệu khi mới mở Form
            PhanQuyenUI();    //  Ẩn/Hiện nút dựa trên quyền hạn (Admin/Bán hàng/Thu ngân)
        }

        // ================= PHÂN QUYỀN GIAO DIỆN (UI) =================
        void PhanQuyenUI()
        {
            if (currentUser == null) return;

            // Kiểm tra: Nếu là nhân viên Bán hàng hoặc Thu ngân
            if (currentUser.QuyenHan == "BanHang" || currentUser.QuyenHan == "ThuNgan")
            {
                // Cho phép Thêm/Sửa để phục vụ việc lên đơn hàng nhanh
                // Nhưng chặn (Ẩn) các chức năng nguy hiểm hoặc nhạy cảm
                pcbXoa.Visible = false;  // Không cho xóa dữ liệu khách hàng
                pcbNhap.Visible = false; // Không cho Import Excel hàng loạt
                pcbXuat.Visible = false; // Không cho trích xuất danh sách khách hàng (Bảo mật Data)
            }
        }

        // ================= LOAD DATA & BINDINGS =================
        void LoadData()
        {
            context?.Dispose();
            context = new QuanLyVatTuContext();

            var data = context.KhachHangs.ToList();
            bindingSource.DataSource = data;
            dgvKhachHang.DataSource = bindingSource;
        }

        void SetupBindings()
        {
            txtHoVaTen.DataBindings.Clear();
            txtHoVaTen.DataBindings.Add("Text", bindingSource, "HoVaTen", true, DataSourceUpdateMode.OnPropertyChanged);

            txtDienThoai.DataBindings.Clear();
            txtDienThoai.DataBindings.Add("Text", bindingSource, "DienThoai", true, DataSourceUpdateMode.OnPropertyChanged);

            txtDiaChi.DataBindings.Clear();
            txtDiaChi.DataBindings.Add("Text", bindingSource, "DiaChi", true, DataSourceUpdateMode.OnPropertyChanged);
        }

        void ToggleEdit(bool enable)
        {
            txtHoVaTen.Enabled = enable;
            txtDienThoai.Enabled = enable;
            txtDiaChi.Enabled = enable;

            pcbLuu.Enabled = enable;
            pcbHuyBo.Enabled = enable;

            pcbThem.Enabled = !enable;
            pcbSua.Enabled = !enable;
            pcbXoa.Enabled = !enable;
        }

        // ================= CÁC NÚT THAO TÁC =================
        private void pcbThem_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbThem);
            xuLyThem = true;
            dangTimKiem = false;
            ToggleEdit(true); // Mở khóa các ô TextBox

            bindingSource.AddNew(); // Tạo một đối tượng Khách hàng rỗng trong danh sách tạm

            // Xóa trắng dữ liệu hiển thị trên giao diện
            txtHoVaTen.Text = "";
            txtDienThoai.Text = "";
            txtDiaChi.Text = "";

            txtHoVaTen.Focus(); // Đưa con trỏ vào ô Họ tên để người dùng nhập ngay
        }

        private void pcbSua_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbSua);
            if (dgvKhachHang.CurrentRow == null) return;

            xuLyThem = false;
            dangTimKiem = false;
            ToggleEdit(true);

            currentId = Convert.ToInt32(dgvKhachHang.CurrentRow.Cells["ID"].Value);
            txtHoVaTen.Focus();
        }

        private void pcbLuu_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbLuu);
            bindingSource.EndEdit();// Xác nhận kết thúc việc chỉnh sửa trên BindingSource

            string sdt = txtDienThoai.Text.Trim();

            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên khách hàng!");
                return;
            }

            if (sdt.Length < 10 || !sdt.All(char.IsDigit))
            {
                MessageBox.Show("Số điện thoại không hợp lệ!");
                return;
            }

            try
            {
                if (xuLyThem)
                {
                    // Tạo đối tượng khách hàng mới và thêm vào bảng
                    var kh = new KhachHang
                    {
                        HoVaTen = txtHoVaTen.Text,
                        DienThoai = sdt,
                        DiaChi = txtDiaChi.Text
                    };
                    context.KhachHangs.Add(kh);
                }
                else
                {
                    // Tìm khách hàng cũ trong Database dựa trên ID để cập nhật thông tin
                    var kh = context.KhachHangs.Find(currentId);
                    if (kh != null)
                    {
                        kh.HoVaTen = txtHoVaTen.Text;
                        kh.DienThoai = sdt;
                        kh.DiaChi = txtDiaChi.Text;
                    }
                }

                context.SaveChanges();
                MessageBox.Show("Lưu thành công!");

                LoadData();
                ToggleEdit(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void pcbXoa_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXoa);

            if (currentUser.QuyenHan != "QuanLy")
            {
                MessageBox.Show("Chỉ Quản lý mới được quyền xóa Khách hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvKhachHang.CurrentRow == null || dgvKhachHang.CurrentRow.IsNewRow) return;

            int idThat = Convert.ToInt32(dgvKhachHang.CurrentRow.Cells["ID"].Value);

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    var kh = context.KhachHangs.Find(idThat);
                    if (kh != null)
                    {
                        // Có thể thêm bước kiểm tra xem Khách hàng này đã có Hóa Đơn chưa ở đây
                        context.KhachHangs.Remove(kh);
                        context.SaveChanges();
                        MessageBox.Show("Xóa thành công!");
                        LoadData();
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Không thể xóa khách hàng này vì họ đã có lịch sử giao dịch (Hóa đơn) trong hệ thống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void pcbHuyBo_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbHuyBo);
            dangTimKiem = false;
            pcbTimKiem.Text = "Tìm kiếm";

            bindingSource.CancelEdit();
            ToggleEdit(false);
            LoadData();
        }

        // ================= TÌM KIẾM (2 BƯỚC) =================
        private void pcbTimKiem_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbTimKiem);

            if (!dangTimKiem)
            {
                // Bước 1: Bật chế độ tìm kiếm, mở ô nhập liệu
                dangTimKiem = true;
                ToggleEdit(true);
                pcbLuu.Enabled = false; // Tắt nút Lưu để không lưu nhầm từ khóa vào DB

                // QUAN TRỌNG: Ngắt kết nối để khi Clear TextBox không làm mất tên khách hàng ở dòng 1
                bindingSource.SuspendBinding();

                txtHoVaTen.Clear();
                txtDienThoai.Clear();
                txtDiaChi.Clear();

                txtHoVaTen.Focus();
                MessageBox.Show("Nhập Tên hoặc SĐT cần tìm, rồi bấm nút Tìm kiếm một lần nữa.", "Chế độ tìm kiếm");
            }
            else
            {
                // Bước 2: Thực thi truy vấn tìm kiếm
                try
                {
                    // Luôn dùng db mới hoặc nạp lại để tránh cache dữ liệu cũ
                    using (var db = new QuanLyVatTuContext())
                    {
                        string hoTen = txtHoVaTen.Text.Trim().ToLower();
                        string sdt = txtDienThoai.Text.Trim();

                        var query = db.KhachHangs.AsNoTracking().AsQueryable();

                        if (!string.IsNullOrWhiteSpace(hoTen))
                            query = query.Where(x => x.HoVaTen.ToLower().Contains(hoTen));

                        if (!string.IsNullOrWhiteSpace(sdt))
                            query = query.Where(x => x.DienThoai.Contains(sdt));

                        var result = query.ToList();

                        // Kết nối lại Binding trước khi gán dữ liệu mới
                        bindingSource.ResumeBinding();

                        if (result.Count > 0)
                        {
                            bindingSource.DataSource = result;
                            dgvKhachHang.DataSource = bindingSource;
                            MessageBox.Show($"Tìm thấy {result.Count} khách hàng!", "Kết quả");
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy khách hàng nào khớp với thông tin!", "Thông báo");
                            // Nếu không thấy thì nên nạp lại toàn bộ data để tránh lưới trắng bóc
                            LoadData();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
                    bindingSource.ResumeBinding();
                }

                // Sau khi tìm xong, có thể tắt chế độ tìm kiếm để quay về trạng thái sửa/xóa
                dangTimKiem = false; 
            }
        }

        // ================= IMPORT / EXPORT EXCEL =================
        private void pcbNhap_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbNhap);

            if (currentUser.QuyenHan != "QuanLy")
            {
                MessageBox.Show("Chỉ Quản lý mới có quyền Import Excel!");
                return;
            }

            OpenFileDialog openFileDiaLog = new OpenFileDialog
            {
                Title = "Nhập dữ liệu từ tập tin Excel",
                Filter = "Tập tin Excel|*.xls;*.xlsx"
            };

            if (openFileDiaLog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    int count = 0;
                    using (XLWorkbook workbook = new XLWorkbook(openFileDiaLog.FileName))
                    {
                        IXLWorksheet worksheet = workbook.Worksheet(1);
                        foreach (IXLRow row in worksheet.RowsUsed().Skip(1)) // Bỏ qua dòng tiêu đề
                        {
                            string sdt = row.Cell(3).Value.ToString();

                            // Bỏ qua nếu SĐT đã tồn tại (Chống trùng lặp data)
                            if (!context.KhachHangs.Any(x => x.DienThoai == sdt))
                            {
                                KhachHang kh = new KhachHang
                                {
                                    HoVaTen = row.Cell(2).Value.ToString(),
                                    DienThoai = sdt,
                                    DiaChi = row.Cell(4).Value.ToString()
                                };
                                context.KhachHangs.Add(kh);
                                count++;
                            }
                        }
                        context.SaveChanges();
                        MessageBox.Show($"Đã nhập mới thành công {count} khách hàng!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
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

            if (currentUser.QuyenHan != "QuanLy")
            {
                MessageBox.Show("Chỉ Quản lý mới có quyền Export Excel!");
                return;
            }

            SaveFileDialog saveFileDiaLog = new SaveFileDialog
            {
                Title = "Xuất dữ liệu ra tập tin Excel",
                Filter = "Tập tin Excel|*.xlsx",
                FileName = "DanhSachKhachHang.xlsx"
            };

            if (saveFileDiaLog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.Add("ID", typeof(int));
                    table.Columns.Add("Họ và Tên", typeof(string));
                    table.Columns.Add("Điện Thoại", typeof(string));
                    table.Columns.Add("Địa Chỉ", typeof(string));

                    var khachHang = context.KhachHangs.ToList();
                    foreach (var p in khachHang)
                    {
                        table.Rows.Add(p.ID, p.HoVaTen, p.DienThoai, p.DiaChi);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "KhachHang");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDiaLog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu ra tập tin Excel thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        // ================= GIAO DIỆN & STYLE =================
        void CustomGridView()
        {
            dgvKhachHang.AutoGenerateColumns = false;
            dgvKhachHang.Columns.Clear();

            // 1. Cột STT ảo (Để hiện 1, 2, 3...)
            dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "STT",
                HeaderText = "Mã KH",
                Width = 60,
                ReadOnly = true
            });

            // 2. Cột ID thật (Ẩn đi để dùng cho code Xóa/Sửa)
            dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ID",
                DataPropertyName = "ID",
                Visible = false
            });

            // 3. Cột Họ và Tên
            dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "HoVaTen",
                DataPropertyName = "HoVaTen",
                HeaderText = "Họ và Tên",
                FillWeight = 150
            });

            // 4. Cột Điện thoại
            dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DienThoai",
                DataPropertyName = "DienThoai",
                HeaderText = "Điện Thoại",
                Width = 100
            });

            // 5. Cột Địa chỉ
            dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DiaChi",
                DataPropertyName = "DiaChi",
                HeaderText = "Địa Chỉ",
                FillWeight = 180
            });
            dgvKhachHang.BorderStyle = BorderStyle.None;
            dgvKhachHang.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvKhachHang.BackgroundColor = Color.White;
            dgvKhachHang.RowHeadersVisible = false;
            dgvKhachHang.EnableHeadersVisualStyles = false;
            dgvKhachHang.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 136, 229);
            dgvKhachHang.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvKhachHang.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvKhachHang.ColumnHeadersHeight = 40;
            dgvKhachHang.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvKhachHang.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 150, 136);
            dgvKhachHang.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvKhachHang.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Đăng ký lại sự kiện vẽ số thứ tự
            dgvKhachHang.RowPostPaint -= dgvKhachHang_RowPostPaint;
            dgvKhachHang.RowPostPaint += dgvKhachHang_RowPostPaint;
        }

        void StyleIcon(PictureBox pcb)
        {
            pcb.Cursor = Cursors.Hand;
            pcb.SizeMode = PictureBoxSizeMode.Zoom;
            pcb.BackColor = Color.Transparent;

            pcb.MouseEnter += (s, e) => { if (pcb.Enabled) { pcb.BackColor = Color.FromArgb(0, 120, 215); pcb.Padding = new Padding(4); } };
            pcb.MouseLeave += (s, e) => { pcb.BackColor = Color.Transparent; pcb.Padding = new Padding(0); };
            pcb.MouseDown += (s, e) => { if (pcb.Enabled) pcb.BackColor = Color.FromArgb(0, 150, 136); };
        }

        void ActiveIcon(PictureBox current)
        {
            foreach (Control c in this.Controls)
                if (c is PictureBox pcb)
                    pcb.BackColor = Color.Transparent;

            current.BackColor = Color.FromArgb(0, 120, 215);
        }

        private void pcbThoat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbThoat);
            if (dangTimKiem || xuLyThem) bindingSource.CancelEdit();
            this.Close();
        }

        private void dgvKhachHang_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            dgvKhachHang.Rows[e.RowIndex].Cells["STT"].Value = (e.RowIndex + 1).ToString();
        }
    }
}