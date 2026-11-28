using BUS_QLSTMN;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTO_QLSTMN;

namespace UI_QLSTMN
{
    public partial class frm_UI : Form
    {
        public frm_UI()                                     
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized; // Phóng to
            this.Text = "Phần mềm Quản lý Siêu thị Mini"; // Đặt tên app
            if (DangNhap_DTO.ChucVu != "Admin")
            {
              duyệtPhiếuToolStripMenuItem.Visible = false;
              mnu_nhanvien.Visible = false;
              mnu_doanhthu.Visible = false;
            }

        }
      
        private void sảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Form frm = this.MdiChildren.FirstOrDefault(x => x is frm_SanPham);

            if (frm != null)
            {
                // 2. Nếu tìm thấy (đã mở rồi), thì chỉ cần đưa nó lên trên cùng
                frm.Activate();
            }
            else
            {
                // 3. Nếu chưa tìm thấy, lúc này mới khai báo BIẾN f DUY NHẤT
                frm_SanPham f = new frm_SanPham ();
                f.MdiParent = this; // Gán cha là frm_UI
                f.WindowState = FormWindowState.Maximized; // Phóng to cho đẹp
                f.Show();
                ptb_title.SendToBack();
            }


        }

        private void nhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void nghiệpVụToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void ptb_title_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

       
        private void mnu_khachhang_Click(object sender, EventArgs e)
        {
            Form frm = this.MdiChildren.FirstOrDefault(x => x is frm_KhachHang);

            if (frm != null)
            {
                // 2. Nếu tìm thấy (đã mở rồi), thì chỉ cần đưa nó lên trên cùng
                frm.Activate();
            }
            else
            {
                // 3. Nếu chưa tìm thấy, lúc này mới khai báo BIẾN f DUY NHẤT
                frm_KhachHang f = new frm_KhachHang();
                f.MdiParent = this; // Gán cha là frm_UI
                f.WindowState = FormWindowState.Maximized; // Phóng to cho đẹp
                f.Show();
                ptb_title.SendToBack();
            }

        }

        private void mnu_banhang_Click(object sender, EventArgs e)
        {
            Form frm = this.MdiChildren.FirstOrDefault(x => x is frm_BanHang);

            if (frm != null)
            {
                // 2. Nếu tìm thấy (đã mở rồi), thì chỉ cần đưa nó lên trên cùng
                frm.Activate();
            }
            else
            {
                // 3. Nếu chưa tìm thấy, lúc này mới khai báo BIẾN f DUY NHẤT
                frm_BanHang f = new frm_BanHang();
                f.MdiParent = this; // Gán cha là frm_UI
                f.WindowState = FormWindowState.Maximized; // Phóng to cho đẹp
                f.Show();
                ptb_title.SendToBack();
            }
        }

        private void nhậpKhoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_NhapKho frmNhapKho = new frm_NhapKho();
            frmNhapKho.ShowDialog();
        }

        private void mnu_khachhang_Click_1(object sender, EventArgs e)
        {
            Form frm = this.MdiChildren.FirstOrDefault(x => x is frm_KhachHang);

            if (frm != null)
            {
                frm.Activate();
            }
            else
            {
                frm_KhachHang f = new frm_KhachHang();
                f.MdiParent = this; // Bắt buộc phải có dòng này để nó nằm TRONG form cha

                // CÁCH ĐỂ CHE HẾT:
                f.FormBorderStyle = FormBorderStyle.None; // Bỏ viền và thanh tiêu đề
                f.Dock = DockStyle.Fill;                 // Ép nó giãn ra khít khịt form cha

                f.Show();
                ptb_title.SendToBack(); // Đẩy ảnh nền logo xuống sau form khách hàng
            }
            }

        private void mnu_nhanvien_Click_1(object sender, EventArgs e)
        {
            Form frm = this.MdiChildren.FirstOrDefault(x => x is frm_NhanVien);

            if (frm != null)
            {
                // 2. Nếu tìm thấy (đã mở rồi), thì chỉ cần đưa nó lên trên cùng
                frm.Activate();
            }
            else
            {
                // 3. Nếu chưa tìm thấy, lúc này mới khai báo BIẾN f DUY NHẤT
                frm_NhanVien f = new frm_NhanVien();
                f.MdiParent = this; // Gán cha là frm_UI
                f.WindowState = FormWindowState.Maximized; // Phóng to cho đẹp
                f.Show();
                ptb_title.SendToBack();
            }
        }

        private void nhàCungCấpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = this.MdiChildren.FirstOrDefault(x => x is frm_NCC);

            if (frm != null)
            {
                // 2. Nếu tìm thấy (đã mở rồi), thì chỉ cần đưa nó lên trên cùng
                frm.Activate();
            }
            else
            {
                // 3. Nếu chưa tìm thấy, lúc này mới khai báo BIẾN f DUY NHẤT
                frm_NCC f = new frm_NCC();
                f.MdiParent = this; // Gán cha là frm_UI
                f.WindowState = FormWindowState.Maximized; // Phóng to cho đẹp
                f.Show();
                ptb_title.SendToBack();
            }
        }

        private void mnu_doanhthu_Click(object sender, EventArgs e)
        {
            Form frm = this.MdiChildren.FirstOrDefault(x => x is frm_DoanhThu);

            if (frm != null)
            {
                // 2. Nếu tìm thấy (đã mở rồi), thì chỉ cần đưa nó lên trên cùng
                frm.Activate();
            }
            else
            {
                // 3. Nếu chưa tìm thấy, lúc này mới khai báo BIẾN f DUY NHẤT
                frm_DoanhThu f = new frm_DoanhThu();
                f.MdiParent = this; // Gán cha là frm_UI
                f.WindowState = FormWindowState.Maximized; // Phóng to cho đẹp
                f.Show();
                ptb_title.SendToBack();
            }

        }

        private void mnu_hethong_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            DangNhap_BUS busDN  = new DangNhap_BUS();

            if (result == DialogResult.Yes)
            {
                // 1. GỌI HÀM ĐĂNG XUẤT TỪ LỚP BUS (Để set trạng thái = 0 và dọn dẹp DTO)
                // Lưu ý: Đảm bảo bạn đã khai báo 'DangNhap_BUS busDN = new DangNhap_BUS();' ở đầu class form này nhé.
                busDN.ThucHienDangXuat();

                // 2. Mở lại form đăng nhập
                frm_giaodien f = new frm_giaodien();
                f.Show();

                // 3. Ẩn form chính hiện tại
                this.Hide();
            }
        }

        private void mnu_baocao_Click(object sender, EventArgs e)
        {

        }

        private void mnu_danhmuc_Click(object sender, EventArgs e)
        {

        }

        private void duyệtPhiếuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_QuanLyDuyetPhieu frmNhapKho = new frm_QuanLyDuyetPhieu();
            frmNhapKho.ShowDialog();
        }

        private void tồnKhoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_TonKho frmTonKho = new Frm_TonKho();
            frmTonKho.ShowDialog();
        }

        private void frm_UI_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Hiển thị hộp thoại hỏi xem người dùng có chắc chắn muốn thoát không
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát phần mềm?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // 1. Gọi hàm đăng xuất để set lại trạng thái trong DB
                DangNhap_BUS busDN = new DangNhap_BUS();
                busDN.ThucHienDangXuat();

                // 2. Dọn dẹp DTO (Chỉ gọi những biến mà DTO của bạn thực sự có)
                DangNhap_DTO.ChucVu = null;
                DangNhap_DTO.HoTen = null;
                DangNhap_DTO.MaNV = null;
                // Nếu DTO của bạn có biến MaNV, bạn có thể thêm: DangNhap_DTO.MaNV = null;

                // 3. Tắt hoàn toàn chương trình
                Environment.Exit(0);
            }
            else
            {
                // Nếu chọn No, hủy lệnh đóng Form
                e.Cancel = true;
            }
        }
    }
}
