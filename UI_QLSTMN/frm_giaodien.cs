using BUS_QLSTMN;
using DTO_QLSTMN;
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace UI_QLSTMN
{
    public partial class frm_giaodien : Form
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern Int32 SendMessage(IntPtr hWnd, int msg, int wParam, [MarshalAs(UnmanagedType.LPWStr)] string lParam);
        private const int EM_SETCUEBANNER = 0x1501;

        DangNhap_BUS busDN = new DangNhap_BUS();

        public frm_giaodien()
        {
            InitializeComponent();
        }

        private void frm_giaodien_Load(object sender, EventArgs e)
        {
            txt_ten.TabIndex = 0;
            SendMessage(txt_ten.Handle, EM_SETCUEBANNER, 0, "Nhập tài khoản");
            SendMessage(txt_mk.Handle, EM_SETCUEBANNER, 0, "Nhập mật khẩu");
            label1.Visible = false;
            label2.Visible = false;
        }

        private void btbn_dangnhap_Click(object sender, EventArgs e)
        {
            string user = txt_ten.Text.Trim();
            string pass = txt_mk.Text.Trim();
            bool coLoi = false;

            if (string.IsNullOrEmpty(user))
            {
                label1.Text = "Vui lòng nhập tài khoản!";
                label1.Visible = true;
                coLoi = true;
            }
            if (string.IsNullOrEmpty(pass))
            {
                label2.Text = "Vui lòng nhập mật khẩu!";
                label2.Visible = true;
                coLoi = true;
            }

            if (coLoi) return;

            int ketQua = busDN.ThucHienDangNhap(user, pass);

            switch (ketQua)
            {
                case 1:
                    MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frm_UI f = new frm_UI();
                    f.Show();
                    this.Hide();
                    break;
                case 2:
                    label2.Text = "Tài khoản đang đăng nhập ở nơi khác!";
                    label2.Visible = true;
                    txt_ten.Focus();
                    break;
                case 0:
                default:
                    label2.Text = "Tài khoản hoặc mật khẩu không chính xác!";
                    label2.Visible = true;
                    txt_mk.Clear();
                    txt_mk.Focus();
                    break;
            }
        }

        private void txt_ten_TextChanged(object sender, EventArgs e)
        {
            if (txt_ten.Text.Length > 0) label1.Visible = false;
        }

        private void txt_mk_TextChanged(object sender, EventArgs e)
        {
            if (txt_mk.Text.Length > 0) label2.Visible = false;
        }
    }
}