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
    public partial class frm_MaLoai : Form
    {
        // Khởi tạo đối tượng giao tiếp với tầng BUS
        Loai_SanPham_BUS busLoaiSP = new Loai_SanPham_BUS();

        // BIẾN QUAN TRỌNG: Dùng để lưu Mã Loại mỗi khi click vào DataGridView
        string maLoaiDangChon = "";

        public frm_MaLoai()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen; // Tự động căn giữa màn hình như bạn muốn lúc đầu
        }

        // 1. TẢI DỮ LIỆU LÊN FORM
        private void frm_MaLoai_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // Hàm tự viết để load lại DataGridView cho gọn
        private void LoadData()
        {
            dtgv_ncc.DataSource = busLoaiSP.LayDanhSach();

            // Reset lại biến và textbox sau mỗi lần Load
            maLoaiDangChon = "";
            txt_tenloai.Clear();

            // Đổi tên cột cho đẹp (Tùy chọn)
            if (dtgv_ncc.Columns.Count > 0)
            {
                dtgv_ncc.Columns["MaLoai"].HeaderText = "Mã Loại";
                dtgv_ncc.Columns["TenLoai"].HeaderText = "Tên Loại Sản Phẩm";
            }
        }

        // 2. CLICK VÀO GRIDVIEW ĐỂ LẤY DỮ LIỆU
        private void dtgv_ncc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtgv_ncc.Rows[e.RowIndex];

                // Lưu mã loại vào biến ngầm để dành cho nút Sửa/Xóa
                maLoaiDangChon = row.Cells["MaLoai"].Value.ToString();

                // Đẩy Tên Loại lên TextBox cho người dùng thấy
                txt_tenloai.Text = row.Cells["TenLoai"].Value.ToString();
            }
        }

        // 3. THÊM
        private void btn_them_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_tenloai.Text))
            {
                MessageBox.Show("Vui lòng nhập tên loại sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Gọi thủ tục thêm (SQL tự sinh mã)
            if (busLoaiSP.Them(txt_tenloai.Text))
            {
                MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show("Thêm thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 4. SỬA
        private void btn_sua_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem đã click chọn dòng nào dưới GridView chưa
            if (string.IsNullOrEmpty(maLoaiDangChon))
            {
                MessageBox.Show("Vui lòng chọn loại sản phẩm cần sửa từ danh sách bên dưới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Loai_SanPham_DTO loai = new Loai_SanPham_DTO();
            loai.MaLoai = maLoaiDangChon; // Lấy mã từ biến ngầm
            loai.TenLoai = txt_tenloai.Text; // Lấy tên mới từ textbox

            if (busLoaiSP.Sua(loai))
            {
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 5. XÓA
        private void btn_xoa_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem đã click chọn dòng nào dưới GridView chưa
            if (string.IsNullOrEmpty(maLoaiDangChon))
            {
                MessageBox.Show("Vui lòng chọn loại sản phẩm cần xóa từ danh sách bên dưới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn xóa mã loại này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                // Xóa dựa trên biến ngầm
                if (busLoaiSP.Xoa(maLoaiDangChon))
                {
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại! Có thể mã này đang được dùng ở bảng Sản Phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 6. TÌM KIẾM
        private void txt_TimKiem_TextChanged(object sender, EventArgs e)
        {
            string tuKhoa = txt_TimKiem.Text.Trim();
            dtgv_ncc.DataSource = busLoaiSP.TimKiem(tuKhoa);
        }
    }
}