using System;
using System.Drawing;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI_QLKTX
{
    public class FormLogin : Form
    {
        private TextBox txtUser = null!;
        private TextBox txtPass = null!;
        private CheckBox chkShowPass = null!;
        private TaiKhoanBUS tkBUS = new TaiKhoanBUS();

        public FormLogin()
        {
            InitializeLoginUI();
        }

        private void InitializeLoginUI()
        {
            this.Text = "Đăng Nhập - Hệ Thống Quản Lý Ký Túc Xá";
            this.Size = new Size(760, 440);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);

            // ================= CỘT TRÁI: BANNER GIỚI THIỆU =================
            Panel pnlLeft = new Panel()
            {
                Dock = DockStyle.Left,
                Width = 310,
                BackColor = Color.FromArgb(31, 41, 55) // Dark Slate Blue
            };

            Label lblIcon = new Label()
            {
                Text = "🏢",
                Font = new Font("Segoe UI Emoji", 48F),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(105, 85)
            };

            Label lblBrand = new Label()
            {
                Text = "QUẢN LÝ KÝ TÚC XÁ",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(42, 185)
            };

            Label lblSubBrand = new Label()
            {
                Text = "Hệ thống quản lý nội trú sinh viên,\nphòng ở và hóa đơn điện nước",
                Font = new Font("Segoe UI", 9.75F, FontStyle.Regular),
                ForeColor = Color.FromArgb(209, 213, 219),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(270, 50),
                Location = new Point(20, 225)
            };

            pnlLeft.Controls.AddRange(new Control[] { lblIcon, lblBrand, lblSubBrand });

            // ================= CỘT PHẢI: KHUNG ĐĂNG NHẬP =================
            Panel pnlRight = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(30)
            };

            Label lblTitle = new Label()
            {
                Text = "ĐĂNG NHẬP HỆ THỐNG",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 41, 55),
                AutoSize = true,
                Location = new Point(45, 40)
            };

            Label lblDesc = new Label()
            {
                Text = "Vui lòng nhập thông tin tài khoản để tiếp tục",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(47, 75)
            };

            // Tài khoản
            Label lblUser = new Label()
            {
                Text = "Tên đăng nhập:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                AutoSize = true,
                Location = new Point(47, 118)
            };

            txtUser = new TextBox()
            {
                Location = new Point(47, 145),
                Width = 340,
                Font = new Font("Segoe UI", 11F),
                Text = "admin"
            };

            // Mật khẩu
            Label lblPass = new Label()
            {
                Text = "Mật khẩu:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                AutoSize = true,
                Location = new Point(47, 192)
            };

            txtPass = new TextBox()
            {
                Location = new Point(47, 219),
                Width = 340,
                Font = new Font("Segoe UI", 11F),
                UseSystemPasswordChar = true,
                Text = "123456"
            };

            // Checkbox Hiện mật khẩu
            chkShowPass = new CheckBox()
            {
                Text = "Hiển thị mật khẩu",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(75, 85, 99),
                AutoSize = true,
                Location = new Point(47, 260),
                Cursor = Cursors.Hand
            };
            chkShowPass.CheckedChanged += (s, e) =>
            {
                txtPass.UseSystemPasswordChar = !chkShowPass.Checked;
            };

            // Nút Đăng nhập & Thoát
            Button btnLogin = new Button()
            {
                Text = "ĐĂNG NHẬP",
                Location = new Point(47, 305),
                Size = new Size(210, 42),
                BackColor = Color.FromArgb(16, 185, 129), // Emerald Green
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;

            Button btnExit = new Button()
            {
                Text = "Thoát",
                Location = new Point(267, 305),
                Size = new Size(120, 42),
                BackColor = Color.FromArgb(229, 231, 235),
                ForeColor = Color.FromArgb(55, 65, 81),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnExit.FlatAppearance.BorderSize = 0;

            btnLogin.Click += BtnLogin_Click;
            btnExit.Click += (s, e) => Application.Exit();

            // Cho phép nhấn Enter ở bất kỳ đâu để đăng nhập
            this.AcceptButton = btnLogin;

            pnlRight.Controls.AddRange(new Control[] {
                lblTitle, lblDesc, lblUser, txtUser, lblPass, txtPass, chkShowPass, btnLogin, btnExit
            });

            this.Controls.Add(pnlRight);
            this.Controls.Add(pnlLeft);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            TaiKhoanDTO tk = tkBUS.KiemTraDangNhap(txtUser.Text.Trim(), txtPass.Text.Trim());
            if (tk == null)
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPass.Focus();
                txtPass.SelectAll();

            }
            else
            {
                this.Hide();
                Form1 mainForm = new Form1(tk);
                mainForm.FormClosed += (s, args) => this.Close();
                mainForm.Show();
            }
            
        }
    }
}