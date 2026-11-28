using BUS_QLSTMN;
using DAO_QLSTMN;
using DTO_QLSTMN;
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
    public partial class frm_KhachHang : Form
    {
        public frm_KhachHang()
        {
            InitializeComponent();

        }
        KhachHang_BUS buskh = new KhachHang_BUS();
        private void frm_KhachHang_Load(object sender, EventArgs e)
        {
            try
            {
                dtgv_khachhang.DataSource = buskh.getKhachHang();

                // =======================================================
                // CODE THÊM MỚI: KHÓA BẢNG DATA GRID VIEW KHÁCH HÀNG
                // =======================================================
                dtgv_khachhang.ReadOnly = true;               // Cấm sửa nội dung các ô
                dtgv_khachhang.AllowUserToAddRows = false;    // Tắt dòng trống (dấu *) ở cuối bảng
                dtgv_khachhang.AllowUserToDeleteRows = false; // Cấm bấm phím Delete để xóa dòng
                dtgv_khachhang.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Bôi xanh cả dòng khi click
                                                                                        // =======================================================

                CapNhatSoLuong(); // Gọi ở đây
                txt_tenkh.TabIndex = 0;
            }
            catch (Exception ex)
            {
                // GUI là nơi duy nhất nên hiện thông báo cho người dùng
                MessageBox.Show(ex.Message);
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void dtgv_khachhang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            try
            {
                // Chỉ kiểm tra Tên và SĐT
                if (string.IsNullOrWhiteSpace(txt_tenkh.Text) || string.IsNullOrWhiteSpace(txt_sdt.Text))
                {
                    MessageBox.Show("Vui lòng nhập Tên và SĐT!");
                    return;
                }

                // Tạo DTO tối giản
                KhachHang_DTO kh = new KhachHang_DTO()
                {
                    TenKH = txt_tenkh.Text,
                    SDT = txt_sdt.Text
                };

                if (buskh.insertKhachHang(kh))
                {
                    MessageBox.Show("Thêm khách hàng thành công!");
                    dtgv_khachhang.DataSource = buskh.getKhachHang(); // Load lại bảng
                    CapNhatSoLuong(); // Gọi ở đây
                    // Xóa trắng ô nhập để nhập khách tiếp theo
                    txt_tenkh.Clear();
                    txt_sdt.Clear();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {

            try
    {
        // 1. Kiểm tra xem người dùng đã chọn dòng nào trên bảng chưa
        if (dtgv_khachhang.CurrentRow == null)
        {
            MessageBox.Show("Vui lòng chọn khách hàng cần sửa từ bảng!", "Thông báo");
            return;
        }

        // 2. Lấy MaKH từ dòng đang chọn trên GridView (Khóa chính để sửa)
        string maDangChon = dtgv_khachhang.CurrentRow.Cells["MaKH"].Value.ToString();

        // 3. Kiểm tra dữ liệu nhập trong TextBox không được để trống
        if (string.IsNullOrWhiteSpace(txt_tenkh.Text) || string.IsNullOrWhiteSpace(txt_sdt.Text))
        {
            MessageBox.Show("Vui lòng nhập đầy đủ Họ tên và SĐT mới!", "Thông báo");
            return;
        }

        // 4. Tạo đối tượng DTO để truyền xuống DAL
        // Lấy MaKH từ bảng, lấy TenKH và SDT từ TextBox
        KhachHang_DTO kh = new KhachHang_DTO()
        {
            MaKH = maDangChon,
            TenKH = txt_tenkh.Text,
            SDT = txt_sdt.Text
        };

        // 5. Gọi tầng BUS để thực hiện cập nhật
        if (buskh.updateKhachHang(kh))
        {
            MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo");
            // Load lại bảng để thấy dữ liệu mới
            dtgv_khachhang.DataSource = buskh.getKhachHang();
        }
        else
        {
            MessageBox.Show("Cập nhật thất bại!");
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show("Lỗi: " + ex.Message);
    }
        }

        private void dtgv_khachhang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtgv_khachhang.Rows[e.RowIndex];
                txt_tenkh.Text = row.Cells["TenKH"].Value?.ToString();
                txt_sdt.Text = row.Cells["SDT"].Value?.ToString();

               
            }
        }
        private void CapNhatSoLuong()
        {
            // 1. Cập nhật tổng số khách hàng (như cũ)
            label7.Text = buskh.countkhachhang().ToString();

            // 2. Đếm khách hàng thân thiết (Điểm > 1000)
            int countThanThiet = 0;
            foreach (DataGridViewRow row in dtgv_khachhang.Rows)
            {
                // Bỏ qua dòng trống dưới cùng của GridView
                if (row.IsNewRow) continue;

                // Giả sử tên cột điểm trong SQL/GridView của bạn là "Diem". 
                // Nếu tên khác (vd: DiemTichLuy) thì bạn đổi chữ "Diem" lại cho đúng nhé.
                if (row.Cells["Diem"].Value != null)
                {
                    int diem = 0;
                    // Ép kiểu an toàn, tránh lỗi crash app nếu ô điểm bị trống
                    if (int.TryParse(row.Cells["Diem"].Value.ToString(), out diem))
                    {
                        if (diem > 1000)
                        {
                            countThanThiet++;
                        }
                    }
                }
            }

            // 3. Hiển thị lên Label (Thay 'lbl_KhachHangThanThiet' bằng tên Label thực tế của bạn)
            label8.Text = countThanThiet.ToString();
            // lbl_KhachHangThanThiet.Text = countThanThiet.ToString();
        }
        private void btn_xoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtgv_khachhang.CurrentRow == null)
                {
                    MessageBox.Show("Hãy chọn sản phẩm muốn xóa!");
                    return;
                }

                string maKH = dtgv_khachhang.CurrentRow.Cells["MaKH"].Value.ToString();
                DialogResult dr = MessageBox.Show("Xóa Khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo);

                if (dr == DialogResult.Yes)
                {
                    if (buskh.deleteKhachHang(maKH))
                    {
                        MessageBox.Show("Xóa thành công!");
                        dtgv_khachhang.DataSource = buskh.getKhachHang();
                        CapNhatSoLuong(); // Gọi ở đây
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi xóa: " + ex.Message); }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // chặn ký tự không hợp lệ
                txt_TimKiem.MaxLength = 10;
            }
        }

        private void txt_sdt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // chặn ký tự không hợp lệ
                txt_sdt.MaxLength = 10;
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            string sdt = txt_TimKiem.Text.Trim();

            // Nếu textbox trống thì hiện tất cả, nếu có chữ thì tìm theo số điện thoại
            if (string.IsNullOrEmpty(sdt))
            {
                dtgv_khachhang.DataSource = buskh.getKhachHang();
            }
            else
            {
                dtgv_khachhang.DataSource = buskh.TimKiemKhachHangTheoSDT(sdt);
            }
        }
    }
}
