using BUS_QLSTMN;
using DAO_QLSTMN;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI_QLSTMN
{
    public partial class frm_NhanVien : Form
    {
        public frm_NhanVien()
        {
            InitializeComponent();
        }

        private void ClearForm()
        {
            txtHoTen.Text = "";
            txtSDT.Text = "";
            txtEmail.Text = "";
            txtMatKhau.Text = "";
            dtpNgaySinh.Value = DateTime.Now;
            dtpNgayVaoLam.Value = DateTime.Now;
            cboGioiTinh.SelectedIndex = 0;
            cboChucVu.SelectedIndex = 1;
        }
        private void frm_NhanVien_Load(object sender, EventArgs e)
        {
            try
            {
                NhanVien_BUS bus = new NhanVien_BUS();
                dgvNhanVien.DataSource = bus.getNhanVien();

                // =======================================================
                // CODE THÊM MỚI: KHÓA BẢNG DATA GRID VIEW NHÂN VIÊN
                // =======================================================
                dgvNhanVien.ReadOnly = true;               // Cấm sửa nội dung các ô
                dgvNhanVien.AllowUserToAddRows = false;    // Tắt dòng trống (dấu *) ở cuối bảng
                dgvNhanVien.AllowUserToDeleteRows = false; // Cấm bấm phím Delete để xóa dòng
                dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Bôi xanh cả dòng khi click
                                                                                     // =======================================================

                txtHoTen.TabIndex = 0;
                dtpNgaySinh.TabIndex = 1;
                cboGioiTinh.TabIndex = 2;
                txtSDT.TabIndex = 3;
                dtpNgayVaoLam.TabIndex = 4;
                txtEmail.TabIndex = 5;
                txtMatKhau.TabIndex = 6;
                cboChucVu.TabIndex = 7;
            }
            catch (Exception ex)
            {
                // GUI là nơi duy nhất nên hiện thông báo cho người dùng
                MessageBox.Show(ex.Message);
            }
            cboChucVu.SelectedIndex = 1;
            cboGioiTinh.SelectedIndex = 0;
        }

        private NhanVien_BUS bus = new NhanVien_BUS();
        private void btn_them_Click(object sender, EventArgs e)
        {
            try
            {
                NhanVien_DTO nv = new NhanVien_DTO()
                {
                    HoTen = txtHoTen.Text,
                    NgaySinh = dtpNgaySinh.Value,
                    GioiTinh = cboGioiTinh.Text,
                    SDT = txtSDT.Text,
                    NgayVaoLam = dtpNgayVaoLam.Value,
                    Email = txtEmail.Text,
                    MatKhau = txtMatKhau.Text,
                    ChucVu = cboChucVu.Text
                };

                string maNV = bus.ThemNhanVien(nv);
                MessageBox.Show("Thêm nhân viên thành công! Mã: " + maNV);
                dgvNhanVien.DataSource = bus.getNhanVien();
                dgvNhanVien.ClearSelection();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow != null)
            {
                // Lấy mã nhân viên từ dòng đang chọn
                string maNV = dgvNhanVien.CurrentRow.Cells["MaNV"].Value.ToString();

                DialogResult result = MessageBox.Show(
                    "Bạn có chắc muốn xóa nhân viên " + maNV + " không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    bus.XoaNhanVien(maNV);
                    MessageBox.Show("Xóa nhân viên thành công!");
                    dgvNhanVien.DataSource = bus.getNhanVien(); // Load lại danh sách
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa.");
            }
        }

        private void txtSDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // chặn ký tự không hợp lệ
            }
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow != null)
            {
                // Lấy mã NV từ dòng đang chọn
                string maNV = dgvNhanVien.CurrentRow.Cells["MaNV"].Value.ToString();

                NhanVien_DTO nv = new NhanVien_DTO()
                {
                    MaNV = maNV,
                    HoTen = txtHoTen.Text,
                    NgaySinh = dtpNgaySinh.Value,
                    GioiTinh = cboGioiTinh.Text,
                    SDT = txtSDT.Text,
                    NgayVaoLam = dtpNgayVaoLam.Value,
                    Email = txtEmail.Text,
                    MatKhau = txtMatKhau.Text,
                    ChucVu = cboChucVu.Text
                };
                bus.SuaNhanVien(nv);
                MessageBox.Show("Sửa nhân viên thành công!");
                dgvNhanVien.DataSource = bus.getNhanVien();// Load lại danh sách
                dgvNhanVien.ClearSelection();
                ClearForm();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa.");
            }
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // đảm bảo không click vào header
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];
                txtHoTen.Text = row.Cells["HoTen"].Value.ToString();
                dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
                cboGioiTinh.Text = row.Cells["GioiTinh"].Value.ToString();
                txtSDT.Text = row.Cells["SDT"].Value.ToString();
                dtpNgayVaoLam.Value = Convert.ToDateTime(row.Cells["NgayVaoLam"].Value);
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtMatKhau.Text = row.Cells["MatKhau"].Value.ToString();
                cboChucVu.Text = row.Cells["ChucVu"].Value.ToString();
            }
        }

        private void grp_info_Enter(object sender, EventArgs e)
        {

        }

        private void lbl_chucvu_Click(object sender, EventArgs e)
        {

        }

        private void lbl_matkhau_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lbl_sdt_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void lbl_ten_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            string tuKhoa = txt_TimKiem.Text.Trim();

            if (string.IsNullOrEmpty(tuKhoa))
            {
                // Nếu xóa trắng ô tìm kiếm thì load lại toàn bộ nhân viên
                dgvNhanVien.DataSource = bus.getNhanVien();
            }
            else
            {
                // Vừa gõ vừa tự động lọc
                dgvNhanVien.DataSource = bus.TimKiemNhanVien(tuKhoa);
            }
        }
    }
}
