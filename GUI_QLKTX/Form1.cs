using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI_QLKTX
{
    public partial class Form1 : Form
    {
        private TaiKhoanDTO currentUser;
        private PhieuDangKyBUS dangKyBUS = new PhieuDangKyBUS();
        private SinhVienBUS svBUS = new SinhVienBUS();
        private PhongBUS phongBUS = new PhongBUS();
        private HoaDonBUS hoaDonBUS = new HoaDonBUS();

        private TabControl tabControlMain = null!;

        // Tab 1: Đăng ký KTX & Chuyển phòng
        private ComboBox cbDK_SinhVien = null!;
        private ComboBox cbDK_Phong = null!;
        private TextBox txtDK_Search = null!;
        private DataGridView dgvDangKy = null!;

        // Tab 2: Sinh viên
        private TextBox txtSV_Ma = null!;
        private TextBox txtSV_Ten = null!;
        private ComboBox cbSV_GioiTinh = null!;
        private DateTimePicker dtpSV_NgaySinh = null!;
        private TextBox txtSV_Lop = null!;
        private TextBox txtSV_SDT = null!;
        private TextBox txtSV_Search = null!;
        private DataGridView dgvSinhVien = null!;
        private Button btnSV_Del = null!;

        // Tab 3: Phòng
        private TextBox txtP_Ma = null!;
        private TextBox txtP_Ten = null!;
        private ComboBox cbP_Loai = null!;
        private NumericUpDown numP_SucChua = null!;
        private TextBox txtP_Gia = null!;
        private TextBox txtP_Search = null!;
        private DataGridView dgvPhong = null!;
        private Button btnP_Del = null!;

        // Tab 4: Hóa đơn Điện Nước
        private ComboBox cbHD_Phong = null!;
        private NumericUpDown numHD_Thang = null!;
        private NumericUpDown numHD_Nam = null!;
        private NumericUpDown numHD_DienCu = null!;
        private NumericUpDown numHD_DienMoi = null!;
        private NumericUpDown numHD_NuocCu = null!;
        private NumericUpDown numHD_NuocMoi = null!;
        private DataGridView dgvHoaDon = null!;

        // Tab 5: Thống kê Dashboard
        private Label lblStat_SV = null!;
        private Label lblStat_PhongTrong = null!;
        private Label lblStat_DoanhThu = null!;
        private Label lblStat_ChuaThu = null!;

        public Form1(TaiKhoanDTO user)
        {
            this.currentUser = user;
            InitializeComponentCustom();
            ApplyRolePermissions();
            LoadAllData();
        }

        private void ApplyRolePermissions()
        {
            // Nếu là Nhân viên thì khóa chức năng Xóa dữ liệu
            if (currentUser.Quyen != "Admin")
            {
                btnSV_Del.Enabled = false;
                btnP_Del.Enabled = false;
            }
        }

        private void InitializeComponentCustom()
        {
            this.Text = "HỆ THỐNG QUẢN LÝ KÝ TÚC XÁ - C# WINFORMS";
            this.Size = new Size(1200, 740);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.75F);
            this.BackColor = Color.FromArgb(243, 244, 246);

            // Header Banner
            Panel pnlHeader = new Panel() { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(31, 41, 55) };
            Label lblHeaderTitle = new Label()
            {
                Text = "QUẢN LÝ KÝ TÚC XÁ SINH VIÊN",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 14)
            };

            Label lblUserInfo = new Label()
            {
                Text = $"Xin chào: {currentUser.HoTenHienThi}",
                ForeColor = Color.LightGreen,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(780, 17)
            };

            Button btnLogout = new Button()
            {
                Text = "Đăng Xuất",
                Location = new Point(1060, 12),
                Size = new Size(100, 32),
                BackColor = Color.FromArgb(239, 68, 68),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => this.Close();

            pnlHeader.Controls.AddRange(new Control[] { lblHeaderTitle, lblUserInfo, btnLogout });

            // Main TabControl
            tabControlMain = new TabControl() { Dock = DockStyle.Fill, Padding = new Point(12, 8), Font = new Font("Segoe UI", 10F, FontStyle.Bold) };

            TabPage tabDangKy = new TabPage("  1. Đăng Ký & Chuyển Phòng  ");
            TabPage tabSinhVien = new TabPage("  2. Quản Lý Sinh Viên  ");
            TabPage tabPhong = new TabPage("  3. Quản Lý Phòng  ");
            TabPage tabHoaDon = new TabPage("  4. Hóa Đơn Điện - Nước  ");
            TabPage tabThongKe = new TabPage("  5. Thống Kê & Báo Cáo  ");

            tabDangKy.Font = tabSinhVien.Font = tabPhong.Font = tabHoaDon.Font = tabThongKe.Font = new Font("Segoe UI", 9.75F);

            BuildTabDangKy(tabDangKy);
            BuildTabSinhVien(tabSinhVien);
            BuildTabPhong(tabPhong);
            BuildTabHoaDon(tabHoaDon);
            BuildTabThongKe(tabThongKe);

            tabControlMain.TabPages.AddRange(new TabPage[] { tabDangKy, tabSinhVien, tabPhong, tabHoaDon, tabThongKe });

            this.Controls.Add(tabControlMain);
            this.Controls.Add(pnlHeader);
        }

        private void StyleDataGridView(DataGridView dgv)
        {
            dgv.Dock = DockStyle.Fill;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.Fixed3D;
            dgv.RowHeadersVisible = false;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 41, 55);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 36;
            dgv.RowTemplate.Height = 30;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(243, 244, 246);
        }

        #region TAB 1: ĐĂNG KÝ & CHUYỂN PHÒNG
        private void BuildTabDangKy(TabPage tab)
        {
            Panel pnlTop = new Panel() { Dock = DockStyle.Top, Height = 145, Padding = new Padding(10), BackColor = Color.White };

            GroupBox gbDangKy = new GroupBox() { Text = "Đăng Ký Mới / Chọn Phòng Mới Để Chuyển", Font = new Font("Segoe UI", 10F, FontStyle.Bold), Size = new Size(560, 125), Location = new Point(10, 8) };
            Label lblSV = new Label() { Text = "Sinh viên:", Location = new Point(15, 38), AutoSize = true, Font = new Font("Segoe UI", 9.75F) };
            cbDK_SinhVien = new ComboBox() { Location = new Point(120, 34), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.75F) };
            cbDK_SinhVien.SelectedIndexChanged += CbDK_SinhVien_SelectedIndexChanged;

            Label lblPhong = new Label() { Text = "Phòng trống:", Location = new Point(15, 78), AutoSize = true, Font = new Font("Segoe UI", 9.75F) };
            cbDK_Phong = new ComboBox() { Location = new Point(120, 74), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.75F) };

            Button btnDangKy = new Button() { Text = "✔ Đăng Ký Mới", Location = new Point(390, 30), Size = new Size(150, 38), BackColor = Color.FromArgb(16, 185, 129), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnChuyenPhong = new Button() { Text = "⇄ Chuyển Phòng", Location = new Point(390, 75), Size = new Size(150, 38), BackColor = Color.FromArgb(245, 158, 11), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnDangKy.FlatAppearance.BorderSize = btnChuyenPhong.FlatAppearance.BorderSize = 0;

            btnDangKy.Click += BtnDK_DangKy_Click;
            btnChuyenPhong.Click += BtnDK_ChuyenPhong_Click;

            gbDangKy.Controls.AddRange(new Control[] { lblSV, cbDK_SinhVien, lblPhong, cbDK_Phong, btnDangKy, btnChuyenPhong });

            GroupBox gbTacVu = new GroupBox() { Text = "Trả Phòng, Tìm Kiếm & Xuất Excel", Font = new Font("Segoe UI", 10F, FontStyle.Bold), Size = new Size(575, 125), Location = new Point(585, 8) };
            Label lblSearch = new Label() { Text = "Tìm nhanh:", Location = new Point(15, 38), AutoSize = true, Font = new Font("Segoe UI", 9.75F) };
            txtDK_Search = new TextBox() { Location = new Point(110, 34), Width = 260, Font = new Font("Segoe UI", 9.75F) };
            txtDK_Search.TextChanged += TxtDK_Search_TextChanged;

            Button btnTraPhong = new Button() { Text = "✖ Trả Phòng", Location = new Point(390, 30), Size = new Size(165, 38), BackColor = Color.FromArgb(239, 68, 68), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnExportDK = new Button() { Text = "📥 Xuất Excel (CSV)", Location = new Point(390, 75), Size = new Size(165, 38), BackColor = Color.FromArgb(59, 130, 246), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnTraPhong.FlatAppearance.BorderSize = btnExportDK.FlatAppearance.BorderSize = 0;

            btnTraPhong.Click += BtnDK_TraPhong_Click;
            btnExportDK.Click += (s, e) => ExportDataGridViewToCSV(dgvDangKy, "DanhSachDangKyKTX.csv");

            gbTacVu.Controls.AddRange(new Control[] { lblSearch, txtDK_Search, btnTraPhong, btnExportDK });

            pnlTop.Controls.AddRange(new Control[] { gbDangKy, gbTacVu });
            dgvDangKy = new DataGridView();
            StyleDataGridView(dgvDangKy);
            dgvDangKy.DataBindingComplete += (s, e) =>
            {
                if (dgvDangKy.Columns.Contains("NgayDangKy"))
                    dgvDangKy.Columns["NgayDangKy"].DefaultCellStyle.Format = "dd/MM/yyyy";
                if (dgvDangKy.Columns.Contains("MaPhieu"))
                    dgvDangKy.Columns["MaPhieu"].FillWeight = 45;
                if (dgvDangKy.Columns.Contains("HoTen"))
                    dgvDangKy.Columns["HoTen"].FillWeight = 160;
            };
            tab.Controls.Add(dgvDangKy);
            tab.Controls.Add(pnlTop);
        }
        #endregion

        #region TAB 2: QUẢN LÝ SINH VIÊN
        private void BuildTabSinhVien(TabPage tab)
        {
            Panel pnlInput = new Panel() { Dock = DockStyle.Top, Height = 160, Padding = new Padding(10), BackColor = Color.White };

            Label lblMa = new Label() { Text = "Mã SV:", Location = new Point(20, 20), AutoSize = true };
            txtSV_Ma = new TextBox() { Location = new Point(115, 17), Width = 170 };
            Label lblNS = new Label() { Text = "Ngày Sinh:", Location = new Point(20, 62), AutoSize = true };
            dtpSV_NgaySinh = new DateTimePicker() { Location = new Point(115, 59), Width = 170, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy" };

            Label lblTen = new Label() { Text = "Họ Tên:", Location = new Point(320, 20), AutoSize = true };
            txtSV_Ten = new TextBox() { Location = new Point(400, 17), Width = 230 };
            Label lblLop = new Label() { Text = "Lớp:", Location = new Point(320, 62), AutoSize = true };
            txtSV_Lop = new TextBox() { Location = new Point(400, 59), Width = 230 };

            Label lblGT = new Label() { Text = "Giới Tính:", Location = new Point(665, 20), AutoSize = true };
            cbSV_GioiTinh = new ComboBox() { Location = new Point(760, 17), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cbSV_GioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
            cbSV_GioiTinh.SelectedIndex = 0;
            Label lblSDT = new Label() { Text = "Số ĐT:", Location = new Point(665, 62), AutoSize = true };
            txtSV_SDT = new TextBox() { Location = new Point(760, 59), Width = 180 };

            Button btnAdd = new Button() { Text = "Thêm", Location = new Point(115, 105), Width = 95, Height = 36, BackColor = Color.FromArgb(16, 185, 129), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnEdit = new Button() { Text = "Sửa", Location = new Point(220, 105), Width = 95, Height = 36, BackColor = Color.FromArgb(245, 158, 11), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSV_Del = new Button() { Text = "Xóa", Location = new Point(325, 105), Width = 95, Height = 36, BackColor = Color.FromArgb(239, 68, 68), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnAdd.FlatAppearance.BorderSize = btnEdit.FlatAppearance.BorderSize = btnSV_Del.FlatAppearance.BorderSize = 0;

            Label lblSearch = new Label() { Text = "Tìm kiếm:", Location = new Point(475, 112), AutoSize = true };
            txtSV_Search = new TextBox() { Location = new Point(560, 109), Width = 380 };
            txtSV_Search.TextChanged += (s, e) => { dgvSinhVien.DataSource = svBUS.SearchSinhVien(txtSV_Search.Text.Trim()); };

            btnAdd.Click += BtnSV_Add_Click;
            btnEdit.Click += BtnSV_Edit_Click;
            btnSV_Del.Click += BtnSV_Del_Click;

            pnlInput.Controls.AddRange(new Control[] { lblMa, txtSV_Ma, lblTen, txtSV_Ten, lblGT, cbSV_GioiTinh, lblNS, dtpSV_NgaySinh, lblLop, txtSV_Lop, lblSDT, txtSV_SDT, btnAdd, btnEdit, btnSV_Del, lblSearch, txtSV_Search });
            dgvSinhVien = new DataGridView();
            StyleDataGridView(dgvSinhVien);
            dgvSinhVien.DataBindingComplete += (s, e) =>
            {
                if (dgvSinhVien.Columns.Contains("NgaySinh"))
                    dgvSinhVien.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
            };
            dgvSinhVien.CellClick += DgvSinhVien_CellClick;
            tab.Controls.Add(dgvSinhVien);
            tab.Controls.Add(pnlInput);
        }
        #endregion

        #region TAB 3: QUẢN LÝ PHÒNG
        private void BuildTabPhong(TabPage tab)
        {
            Panel pnlInput = new Panel() { Dock = DockStyle.Top, Height = 160, Padding = new Padding(10), BackColor = Color.White };

            Label lblMa = new Label() { Text = "Mã Phòng:", Location = new Point(20, 20), AutoSize = true };
            txtP_Ma = new TextBox() { Location = new Point(115, 17), Width = 170 };
            Label lblSucChua = new Label() { Text = "Sức Chứa:", Location = new Point(20, 62), AutoSize = true };
            numP_SucChua = new NumericUpDown() { Location = new Point(115, 59), Width = 170, Value = 8 };

            Label lblTen = new Label() { Text = "Tên Phòng:", Location = new Point(320, 20), AutoSize = true };
            txtP_Ten = new TextBox() { Location = new Point(420, 17), Width = 210 };
            Label lblGia = new Label() { Text = "Giá Phòng:", Location = new Point(320, 62), AutoSize = true };
            txtP_Gia = new TextBox() { Location = new Point(420, 59), Width = 210 };
            txtP_Gia.Leave += TxtP_Gia_Leave;

            Label lblLoai = new Label() { Text = "Loại Phòng:", Location = new Point(665, 20), AutoSize = true };
            cbP_Loai = new ComboBox() { Location = new Point(770, 17), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cbP_Loai.Items.AddRange(new object[] { "Nam", "Nữ" });
            cbP_Loai.SelectedIndex = 0;

            Button btnAdd = new Button() { Text = "Thêm", Location = new Point(115, 105), Width = 95, Height = 36, BackColor = Color.FromArgb(16, 185, 129), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnEdit = new Button() { Text = "Sửa", Location = new Point(220, 105), Width = 95, Height = 36, BackColor = Color.FromArgb(245, 158, 11), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnP_Del = new Button() { Text = "Xóa", Location = new Point(325, 105), Width = 95, Height = 36, BackColor = Color.FromArgb(239, 68, 68), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnAdd.FlatAppearance.BorderSize = btnEdit.FlatAppearance.BorderSize = btnP_Del.FlatAppearance.BorderSize = 0;

            Label lblSearch = new Label() { Text = "Tìm kiếm:", Location = new Point(475, 112), AutoSize = true };
            txtP_Search = new TextBox() { Location = new Point(560, 109), Width = 360 };
            txtP_Search.TextChanged += (s, e) => { dgvPhong.DataSource = phongBUS.SearchPhong(txtP_Search.Text.Trim()); };

            btnAdd.Click += BtnP_Add_Click;
            btnEdit.Click += BtnP_Edit_Click;
            btnP_Del.Click += BtnP_Del_Click;

            pnlInput.Controls.AddRange(new Control[] { lblMa, txtP_Ma, lblTen, txtP_Ten, lblLoai, cbP_Loai, lblSucChua, numP_SucChua, lblGia, txtP_Gia, btnAdd, btnEdit, btnP_Del, lblSearch, txtP_Search });
            dgvPhong = new DataGridView();
            StyleDataGridView(dgvPhong);
            dgvPhong.DataBindingComplete += (s, e) =>
            {
                if (dgvPhong.Columns.Contains("GiaPhong"))
                {
                    dgvPhong.Columns["GiaPhong"].DefaultCellStyle.Format = "#,##0 'VND'";
                    dgvPhong.Columns["GiaPhong"].DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("vi-VN");
                }
            };
            dgvPhong.CellClick += DgvPhong_CellClick;
            tab.Controls.Add(dgvPhong);
            tab.Controls.Add(pnlInput);
        }
        #endregion

        #region TAB 4: HÓA ĐƠN ĐIỆN - NƯỚC
        private void BuildTabHoaDon(TabPage tab)
        {
            Panel pnlTop = new Panel() { Dock = DockStyle.Top, Height = 165, Padding = new Padding(10), BackColor = Color.White };

            Label lblPhong = new Label() { Text = "Chọn Phòng:", Location = new Point(20, 20), AutoSize = true };
            cbHD_Phong = new ComboBox() { Location = new Point(125, 17), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblThang = new Label() { Text = "Tháng:", Location = new Point(20, 62), AutoSize = true };
            numHD_Thang = new NumericUpDown() { Location = new Point(125, 59), Width = 70, Minimum = 1, Maximum = 12, Value = DateTime.Now.Month };
            Label lblNam = new Label() { Text = "Năm:", Location = new Point(205, 62), AutoSize = true };
            numHD_Nam = new NumericUpDown() { Location = new Point(270, 59), Width = 80, Minimum = 2020, Maximum = 2035, Value = DateTime.Now.Year };

            Label lblDienCu = new Label() { Text = "Điện Cũ:", Location = new Point(360, 20), AutoSize = true };
            numHD_DienCu = new NumericUpDown() { Location = new Point(445, 17), Width = 110, Maximum = 999999 };
            Label lblDienMoi = new Label() { Text = "Điện Mới:", Location = new Point(360, 62), AutoSize = true };
            numHD_DienMoi = new NumericUpDown() { Location = new Point(445, 59), Width = 110, Maximum = 999999 };

            Label lblNuocCu = new Label() { Text = "Nước Cũ:", Location = new Point(590, 20), AutoSize = true };
            numHD_NuocCu = new NumericUpDown() { Location = new Point(680, 17), Width = 110, Maximum = 999999 };
            Label lblNuocMoi = new Label() { Text = "Nước Mới:", Location = new Point(590, 62), AutoSize = true };
            numHD_NuocMoi = new NumericUpDown() { Location = new Point(680, 59), Width = 110, Maximum = 999999 };

            Button btnLapHD = new Button() { Text = "✚ Lập Hóa Đơn", Location = new Point(125, 108), Width = 145, Height = 38, BackColor = Color.FromArgb(16, 185, 129), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnThanhToan = new Button() { Text = "✔ Xác Nhận Đã Thu Tiền", Location = new Point(285, 108), Width = 195, Height = 38, BackColor = Color.FromArgb(59, 130, 246), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnExportHD = new Button() { Text = "📥 Xuất DS Hóa Đơn", Location = new Point(495, 108), Width = 175, Height = 38, BackColor = Color.DarkSlateGray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnLapHD.FlatAppearance.BorderSize = btnThanhToan.FlatAppearance.BorderSize = btnExportHD.FlatAppearance.BorderSize = 0;

            btnLapHD.Click += BtnHD_LapHD_Click;
            btnThanhToan.Click += BtnHD_ThanhToan_Click;
            btnExportHD.Click += (s, e) => ExportDataGridViewToCSV(dgvHoaDon, "DanhSachHoaDonKTX.csv");

            pnlTop.Controls.AddRange(new Control[] { lblPhong, cbHD_Phong, lblThang, numHD_Thang, lblNam, numHD_Nam, lblDienCu, numHD_DienCu, lblDienMoi, numHD_DienMoi, lblNuocCu, numHD_NuocCu, lblNuocMoi, numHD_NuocMoi, btnLapHD, btnThanhToan, btnExportHD });

            dgvHoaDon = new DataGridView();
            StyleDataGridView(dgvHoaDon);
            dgvHoaDon.DataBindingComplete += (s, e) =>
            {
                foreach (string columnName in new[] { "TienPhong", "TongTien" })
                {
                    if (dgvHoaDon.Columns.Contains(columnName))
                    {
                        dgvHoaDon.Columns[columnName].DefaultCellStyle.Format = "#,##0 'VND'";
                        dgvHoaDon.Columns[columnName].DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("vi-VN");
                    }
                }
            };
            dgvHoaDon.DataBindingComplete += (s, e) =>
            {
                string[] compactColumnNames = { "MaHD", "MaPhong", "Thang", "Nam", "DienCu", "DienMoi", "NuocCu", "NuocMoi" };
                foreach (string compactColumnName in compactColumnNames)
                {
                    if (dgvHoaDon.Columns.Contains(compactColumnName))
                        dgvHoaDon.Columns[compactColumnName].FillWeight = 55;
                }
            };
            tab.Controls.Add(dgvHoaDon);
            tab.Controls.Add(pnlTop);
        }
        #endregion

        #region TAB 5: DASHBOARD THỐNG KÊ
        private void BuildTabThongKe(TabPage tab)
        {
            Panel pnlDashboard = new Panel() { Dock = DockStyle.Fill, Padding = new Padding(30), BackColor = Color.White };

            Label lblTitle = new Label() { Text = "BÁO CÁO TỔNG QUAN HOẠT ĐỘNG KÝ TÚC XÁ", Font = new Font("Segoe UI", 15F, FontStyle.Bold), ForeColor = Color.FromArgb(31, 41, 55), Location = new Point(30, 25), AutoSize = true };

            lblStat_SV = CreateStatCard(pnlDashboard, "SINH VIÊN ĐANG Ở", "0", Color.FromArgb(59, 130, 246), new Point(30, 90));
            lblStat_PhongTrong = CreateStatCard(pnlDashboard, "PHÒNG CÒN TRỐNG", "0", Color.FromArgb(16, 185, 129), new Point(300, 90));
            lblStat_DoanhThu = CreateStatCard(pnlDashboard, "DOANH THU ĐÃ THU (VNĐ)", "0", Color.FromArgb(245, 158, 11), new Point(570, 90));
            lblStat_ChuaThu = CreateStatCard(pnlDashboard, "CÔNG NỢ CHƯA THU (VNĐ)", "0", Color.FromArgb(239, 68, 68), new Point(840, 90));

            Button btnRefreshStat = new Button() { Text = "🔄 Cập Nhật Số Liệu Thống Kê", Location = new Point(30, 260), Size = new Size(250, 45), BackColor = Color.FromArgb(31, 41, 55), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnRefreshStat.FlatAppearance.BorderSize = 0;
            btnRefreshStat.Click += (s, e) => LoadAllData();

            pnlDashboard.Controls.AddRange(new Control[] { lblTitle, btnRefreshStat });
            tab.Controls.Add(pnlDashboard);
        }

        private Label CreateStatCard(Panel parent, string title, string value, Color bgColor, Point loc)
        {
            Panel card = new Panel() { Size = new Size(245, 135), Location = loc, BackColor = bgColor };
            Label lblT = new Label() { Text = title, ForeColor = Color.White, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(15, 18), AutoSize = true };
            Label lblV = new Label() { Text = value, ForeColor = Color.White, Font = new Font("Segoe UI", 18F, FontStyle.Bold), Location = new Point(15, 60), AutoSize = true };
            card.Controls.AddRange(new Control[] { lblT, lblV });
            parent.Controls.Add(card);
            return lblV;
        }
        #endregion

        #region LOAD DATA & EXPORT CSV
        private void LoadAllData()
        {
            try
            {
                DataTable dtSV = svBUS.GetAllSinhVien();
                cbDK_SinhVien.DataSource = null;
                cbDK_SinhVien.DisplayMember = "HoTen";
                cbDK_SinhVien.ValueMember = "MaSV";
                cbDK_SinhVien.DataSource = dtSV;

                dgvDangKy.DataSource = dangKyBUS.GetDanhSachDangKy();
                dgvSinhVien.DataSource = svBUS.GetAllSinhVien();

                DataTable dtPhong = phongBUS.GetAllPhong();
                dgvPhong.DataSource = dtPhong;
                cbHD_Phong.DataSource = dtPhong.Copy();
                cbHD_Phong.DisplayMember = "TenPhong";
                cbHD_Phong.ValueMember = "MaPhong";

                dgvHoaDon.DataSource = hoaDonBUS.GetAllHoaDon();

                // Nạp số liệu thống kê
                DataTable dtStat = hoaDonBUS.GetThongKeTongQuan();
                if (dtStat.Rows.Count > 0)
                {
                    DataRow r = dtStat.Rows[0];
                    lblStat_SV.Text = r["TongSVDangO"].ToString();
                    lblStat_PhongTrong.Text = r["SoPhongTrong"].ToString();
                    lblStat_DoanhThu.Text = string.Format("{0:N0}", r["TongDoanhThu"]);
                    lblStat_ChuaThu.Text = string.Format("{0:N0}", r["TienChuaThu"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp dữ liệu: " + ex.Message);
            }
        }

        private void ExportDataGridViewToCSV(DataGridView dgv, string defaultFileName)
        {
            if (dgv.Rows.Count == 0) return;
            using SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel CSV (*.csv)|*.csv", FileName = defaultFileName };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    sb.Append(dgv.Columns[i].HeaderText + (i < dgv.Columns.Count - 1 ? "," : ""));
                }
                sb.AppendLine();
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    for (int i = 0; i < dgv.Columns.Count; i++)
                    {
                        sb.Append("\"" + row.Cells[i].Value?.ToString() + "\"" + (i < dgv.Columns.Count - 1 ? "," : ""));
                    }
                    sb.AppendLine();
                }
                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Xuất file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        #endregion

        #region EVENT HANDLERS
        private void CbDK_SinhVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbDK_SinhVien.SelectedItem is DataRowView row)
            {
                string gioiTinh = Convert.ToString(row["GioiTinh"]) ?? string.Empty;
                DataTable dtPhongTrong = dangKyBUS.GetDanhSachPhongTheoGioiTinh(gioiTinh);

                cbDK_Phong.DataSource = null;
                cbDK_Phong.DisplayMember = "TenPhong";
                cbDK_Phong.ValueMember = "MaPhong";
                cbDK_Phong.DataSource = dtPhongTrong;
            }
            else
            {
                cbDK_Phong.DataSource = null;
            }
        }

        private void TxtDK_Search_TextChanged(object sender, EventArgs e)
        {
            string kw = txtDK_Search.Text.Trim().ToLower();
            DataTable dt = dangKyBUS.GetDanhSachDangKy();
            if (string.IsNullOrEmpty(kw)) dgvDangKy.DataSource = dt;
            else
            {
                DataView dv = dt.DefaultView;
                dv.RowFilter = string.Format("HoTen LIKE '%{0}%' OR MaSV LIKE '%{0}%' OR TenPhong LIKE '%{0}%'", kw);
                dgvDangKy.DataSource = dv.ToTable();
            }
        }

        private void BtnDK_DangKy_Click(object sender, EventArgs e)
        {
            if (cbDK_SinhVien.SelectedValue == null || cbDK_Phong.SelectedValue == null) return;
            string res = dangKyBUS.DangKyPhong(cbDK_SinhVien.SelectedValue.ToString()!, cbDK_Phong.SelectedValue.ToString()!);
            if (res == "SUCCESS") { MessageBox.Show("Đăng ký thành công!"); LoadAllData(); }
            else MessageBox.Show(res);
        }

        private void BtnDK_ChuyenPhong_Click(object sender, EventArgs e)
        {
            if (dgvDangKy.SelectedRows.Count == 0 || cbDK_Phong.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn 1 phiếu đăng ký ở bảng dưới và chọn phòng trống mới ở ô trên!");
                return;
            }
            DataGridViewRow row = dgvDangKy.SelectedRows[0];
            if (row.Cells["TrangThai"].Value?.ToString() != "Đang ở")
            {
                MessageBox.Show("Chỉ được chuyển phòng cho sinh viên có trạng thái 'Đang ở'!");
                return;
            }
            int maPhieu = Convert.ToInt32(row.Cells["MaPhieu"].Value);
            string maPhongCu = row.Cells["MaPhong"].Value.ToString()!;
            string maPhongMoi = cbDK_Phong.SelectedValue.ToString()!;

            string res = dangKyBUS.ChuyenPhong(maPhieu, maPhongCu, maPhongMoi);
            if (res == "SUCCESS") { MessageBox.Show("Chuyển phòng thành công!"); LoadAllData(); }
            else MessageBox.Show(res);
        }

        private void BtnDK_TraPhong_Click(object sender, EventArgs e)
        {
            if (dgvDangKy.SelectedRows.Count == 0) return;
            DataGridViewRow row = dgvDangKy.SelectedRows[0];
            int maPhieu = Convert.ToInt32(row.Cells["MaPhieu"].Value);
            string maPhong = row.Cells["MaPhong"].Value.ToString()!;
            if (MessageBox.Show("Xác nhận trả phòng?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string res = dangKyBUS.TraPhong(maPhieu, maPhong);
                if (res == "SUCCESS") { MessageBox.Show("Trả phòng thành công!"); LoadAllData(); }
                else MessageBox.Show(res);
            }
        }

        // Hóa đơn Handlers
        private void BtnHD_LapHD_Click(object sender, EventArgs e)
        {
            if (cbHD_Phong.SelectedItem is not DataRowView row) return;
            HoaDonDTO hd = new HoaDonDTO
            {
                MaPhong = row["MaPhong"].ToString()!,
                TienPhong = Convert.ToDecimal(row["GiaPhong"]),
                Thang = (int)numHD_Thang.Value,
                Nam = (int)numHD_Nam.Value,
                DienCu = (int)numHD_DienCu.Value,
                DienMoi = (int)numHD_DienMoi.Value,
                NuocCu = (int)numHD_NuocCu.Value,
                NuocMoi = (int)numHD_NuocMoi.Value
            };
            string res = hoaDonBUS.TaoHoaDon(hd);
            if (res == "SUCCESS") { MessageBox.Show("Lập hóa đơn thành công!"); LoadAllData(); }
            else MessageBox.Show(res);
        }

        private void BtnHD_ThanhToan_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.SelectedRows.Count == 0) return;
            int maHD = Convert.ToInt32(dgvHoaDon.SelectedRows[0].Cells["MaHD"].Value);
            if (hoaDonBUS.ThanhToan(maHD)) { MessageBox.Show("Đã xác nhận thanh toán!"); LoadAllData(); }
        }

        // Sinh viên & Phòng Handlers
        private void DgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvSinhVien.Rows[e.RowIndex];
            txtSV_Ma.Text = row.Cells["MaSV"].Value?.ToString();
            txtSV_Ten.Text = row.Cells["HoTen"].Value?.ToString();
            cbSV_GioiTinh.SelectedItem = row.Cells["GioiTinh"].Value?.ToString();
            if (row.Cells["NgaySinh"].Value != DBNull.Value && row.Cells["NgaySinh"].Value != null)
                dtpSV_NgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
            txtSV_Lop.Text = row.Cells["Lop"].Value?.ToString();
            txtSV_SDT.Text = row.Cells["SoDienThoai"].Value?.ToString();
        }

        private void BtnSV_Add_Click(object sender, EventArgs e)
        {
            SinhVienDTO sv = new SinhVienDTO { MaSV = txtSV_Ma.Text.Trim(), HoTen = txtSV_Ten.Text.Trim(), GioiTinh = cbSV_GioiTinh.SelectedItem?.ToString() ?? "Nam", NgaySinh = dtpSV_NgaySinh.Value, Lop = txtSV_Lop.Text.Trim(), SoDienThoai = txtSV_SDT.Text.Trim() };
            string res = svBUS.AddSinhVien(sv);
            if (res == "SUCCESS") { MessageBox.Show("Thêm thành công!"); LoadAllData(); } else MessageBox.Show(res);
        }

        private void BtnSV_Edit_Click(object sender, EventArgs e)
        {
            SinhVienDTO sv = new SinhVienDTO { MaSV = txtSV_Ma.Text.Trim(), HoTen = txtSV_Ten.Text.Trim(), GioiTinh = cbSV_GioiTinh.SelectedItem?.ToString() ?? "Nam", NgaySinh = dtpSV_NgaySinh.Value, Lop = txtSV_Lop.Text.Trim(), SoDienThoai = txtSV_SDT.Text.Trim() };
            string res = svBUS.UpdateSinhVien(sv);
            if (res == "SUCCESS") { MessageBox.Show("Cập nhật thành công!"); LoadAllData(); } else MessageBox.Show(res);
        }

        private void BtnSV_Del_Click(object sender, EventArgs e)
        {
            string res = svBUS.DeleteSinhVien(txtSV_Ma.Text.Trim());
            if (res == "SUCCESS") { MessageBox.Show("Xóa thành công!"); LoadAllData(); } else MessageBox.Show(res);
        }

        private static string FormatGiaPhong(decimal gia)
        {
            return gia.ToString("#,##0 'VND'", CultureInfo.GetCultureInfo("vi-VN"));
        }

        private static bool TryParseGiaPhong(string text, out decimal gia)
        {
            string giaText = text.Replace("VND", "", StringComparison.OrdinalIgnoreCase)
                                 .Trim();
            return decimal.TryParse(giaText, NumberStyles.Number, CultureInfo.GetCultureInfo("vi-VN"), out gia);
        }

        private void TxtP_Gia_Leave(object sender, EventArgs e)
        {
            if (TryParseGiaPhong(txtP_Gia.Text, out decimal gia))
                txtP_Gia.Text = FormatGiaPhong(gia);
        }

        private void DgvPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvPhong.Rows[e.RowIndex];
            txtP_Ma.Text = row.Cells["MaPhong"].Value?.ToString();
            txtP_Ten.Text = row.Cells["TenPhong"].Value?.ToString();
            cbP_Loai.SelectedItem = row.Cells["LoaiPhong"].Value?.ToString();
            numP_SucChua.Value = Convert.ToDecimal(row.Cells["SucChua"].Value);
            txtP_Gia.Text = FormatGiaPhong(Convert.ToDecimal(row.Cells["GiaPhong"].Value));
        }

        private void BtnP_Add_Click(object sender, EventArgs e)
        {
            if (!TryParseGiaPhong(txtP_Gia.Text, out decimal gia))
            {
                MessageBox.Show("Gia phong khong hop le. Vi du: 1.000.000 VND.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtP_Gia.Focus();
                return;
            }
            PhongDTO p = new PhongDTO { MaPhong = txtP_Ma.Text.Trim(), TenPhong = txtP_Ten.Text.Trim(), LoaiPhong = cbP_Loai.SelectedItem?.ToString() ?? "Nam", SucChua = (int)numP_SucChua.Value, GiaPhong = gia };
            string res = phongBUS.AddPhong(p);
            if (res == "SUCCESS") { MessageBox.Show("Thêm phòng thành công!"); LoadAllData(); } else MessageBox.Show(res);
        }

        private void BtnP_Edit_Click(object sender, EventArgs e)
        {
            if (!TryParseGiaPhong(txtP_Gia.Text, out decimal gia))
            {
                MessageBox.Show("Gia phong khong hop le. Vi du: 1.000.000 VND.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtP_Gia.Focus();
                return;
            }
            PhongDTO p = new PhongDTO { MaPhong = txtP_Ma.Text.Trim(), TenPhong = txtP_Ten.Text.Trim(), LoaiPhong = cbP_Loai.SelectedItem?.ToString() ?? "Nam", SucChua = (int)numP_SucChua.Value, GiaPhong = gia };
            string res = phongBUS.UpdatePhong(p);
            if (res == "SUCCESS") { MessageBox.Show("Cập nhật phòng thành công!"); LoadAllData(); } else MessageBox.Show(res);
        }

        private void BtnP_Del_Click(object sender, EventArgs e)
        {
            string res = phongBUS.DeletePhong(txtP_Ma.Text.Trim());
            if (res == "SUCCESS") { MessageBox.Show("Xóa phòng thành công!"); LoadAllData(); } else MessageBox.Show(res);
        }
        #endregion
    }
}
