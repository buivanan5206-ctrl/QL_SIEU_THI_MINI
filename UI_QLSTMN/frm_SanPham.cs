using BUS_QLSTMN;
using DTO_QLSTMN;
using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Drawing; // Thêm thư viện này để chỉnh màu

namespace UI_QLSTMN
{
    public partial class frm_SanPham : Form
    {
        SanPham_BUS busSP = new SanPham_BUS();
        NhaCungCap_BUS nccBUS = new NhaCungCap_BUS();
        private string _maNCCChon = "";

        public frm_SanPham()
        {
            InitializeComponent();
        }

        public frm_SanPham(string maNCCChon)
        {
            InitializeComponent();
            this._maNCCChon = maNCCChon;
        }

        private void frm_SanPham_Load(object sender, EventArgs e)
        {
            if (DangNhap_DTO.ChucVu != "Admin")
            {
                // Vô hiệu hóa nút Thêm và Sửa
                btn_them.Enabled = false;
                btn_sua.Enabled = false;
                btn_xoa.Enabled = false;
                txt_tensp.ReadOnly = true;
                cbb_dvt.Enabled = false;
            }

            try
            {
                cb_MaNCC.DataSource = nccBUS.getNhaCungCap();
                cb_MaNCC.DisplayMember = "MaNCC";
                cb_MaNCC.ValueMember = "MaNCC";
                cb_MaLoai.DataSource = busSP.getLoaiSanPham();
                cb_MaLoai.DisplayMember = "MaLoai";
                cb_MaLoai.ValueMember = "MaLoai";
                cbb_Loai.DataSource = busSP.getLoaiSanPham();
                cbb_Loai.DisplayMember = "MaLoai";
                cbb_Loai.ValueMember = "MaLoai";

                if (!string.IsNullOrEmpty(_maNCCChon))
                {
                    cb_MaNCC.SelectedValue = _maNCCChon;
                }
                else if (cb_MaNCC.Items.Count > 0)
                {
                    cb_MaNCC.SelectedIndex = 0;
                }

                // =======================================================
                // CODE THÊM MỚI: KHÓA BẢNG DATA GRID VIEW
                // =======================================================
                dgv_sanpham.ReadOnly = true;               // 1. Cấm sửa nội dung các ô
                dgv_sanpham.AllowUserToAddRows = false;    // 2. Tắt dòng trống (dấu *) ở cuối bảng
                dgv_sanpham.AllowUserToDeleteRows = false; // 3. Cấm bấm phím Delete để xóa dòng
                dgv_sanpham.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // 4. Bôi xanh cả dòng khi click cho đẹp
                                                                                     // =======================================================

                LoadGridData();

                txt_tensp.TabIndex = 0;
                cbb_dvt.SelectedIndex = 1;
                SetupImageFolder();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadGridData()
        {
            if (cb_MaNCC.SelectedValue != null)
            {
                string maNCC = cb_MaNCC.SelectedValue.ToString();
                dgv_sanpham.DataSource = busSP.getSanPhamNCC(maNCC);

                // Gọi hàm định dạng để ẩn cột thừa
                DinhDangBang();
            }
        }

        public void XoaTrang()
        {
            txt_tensp.Clear();
            cbb_dvt.SelectedIndex = 1;
            cb_MaLoai.Enabled = true;
            cb_MaNCC.Enabled = true;
            txt_tensp.Focus();
        }

        private void SetupImageFolder()
        {
            string path = Path.Combine(Application.StartupPath, "Images");
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
        }

        private void cb_MaNCC_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadGridData();
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txt_tensp.Text))
                {
                    MessageBox.Show("Vui lòng nhập đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SanPham_DTO sp = new SanPham_DTO
                {
                    TenSP = txt_tensp.Text,
                    DonViTinh = cbb_dvt.Text,
                    GiaBan = 0,
                    SoLuongTon = 0,
                    MaLoai = cb_MaLoai.SelectedValue.ToString(),
                    MaNCC = cb_MaNCC.SelectedValue.ToString()
                };

                if (busSP.ThemSanPham(sp))
                {
                    MessageBox.Show("Thêm sản phẩm thành công!");
                    LoadGridData();
                    XoaTrang();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txt_tensp.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên sản phẩm");
                }
                else
                {
                    if (dgv_sanpham.CurrentRow == null) return;

                    // Lấy MaSP từ Grid (Cột MaSP phải có trên Grid)
                    SanPham_DTO sp = new SanPham_DTO();
                    sp.MaSP = dgv_sanpham.CurrentRow.Cells["MaSP"].Value.ToString();
                    sp.TenSP = txt_tensp.Text;
                    sp.DonViTinh = cbb_dvt.Text;

                    if (busSP.SuaSanPham(sp))
                    {
                        MessageBox.Show("Cập nhật thành công!");
                        LoadGridData();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi sửa: " + ex.Message); }
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgv_sanpham.CurrentRow == null)
                {
                    MessageBox.Show("Hãy chọn sản phẩm muốn xóa!");
                    return;
                }

                string maSP = dgv_sanpham.CurrentRow.Cells["MaSP"].Value.ToString();
                DialogResult dr = MessageBox.Show("Xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo);

                if (dr == DialogResult.Yes)
                {
                    if (busSP.XoaSanPham(maSP))
                    {
                        MessageBox.Show("Xóa thành công!");
                        LoadGridData();
                        XoaTrang();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi xóa: " + ex.Message); }
        }

        private void dgv_sanpham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // CÁCH MỚI: Lấy trực tiếp từ nguồn dữ liệu ngầm (DataSource)
                // Cách này giúp bạn lấy được "MaLoai" ngay cả khi cột đó đang bị Visible = false
                DataRowView dataRow = (DataRowView)dgv_sanpham.Rows[e.RowIndex].DataBoundItem;

                txt_tensp.Text = dataRow["TenSP"].ToString();
                cbb_dvt.Text = dataRow["DonViTinh"].ToString();

                // Đổ Mã Loại vào ComboBox bằng SelectedValue (Chính xác hơn dùng .Text)
                cb_MaLoai.SelectedValue = dataRow["MaLoai"].ToString();

                cb_MaLoai.Enabled = false;
                cb_MaNCC.Enabled = false;
            }
        }

        private void btn_ThemLoaiSP_Click(object sender, EventArgs e)
        {
            frm_MaLoai ma = new frm_MaLoai();
            ma.ShowDialog();
        }
        private void HienThiKetQuaTimKiem()
        {
            string tuKhoa = txt_TimMa.Text.Trim();
            string maLoai = cbb_Loai.SelectedValue != null ? cbb_Loai.SelectedValue.ToString() : "";
            string maNCC = cb_MaNCC.SelectedValue != null ? cb_MaNCC.SelectedValue.ToString() : "";

            if (string.IsNullOrEmpty(maNCC)) return;

            dgv_sanpham.DataSource = busSP.TimKiemSanPhamTheoMaVaLoai(tuKhoa, maLoai, maNCC);

            // Gọi hàm định dạng để ẩn cột thừa
            DinhDangBang();
        }
        private void DinhDangBang()
        {
            // 1. Danh sách các cột bạn muốn ẨN ĐI (bạn tự thêm/bớt tên cột trong ngoặc kép nhé)
            // Ví dụ: Ẩn cột Mã Loại, Mã NCC, Giá Bán, Số Lượng Tồn...
            string[] cotCanAn = { "MaLoai", "MaNCC", "GiaBan", "SoLuongTon", "HinhAnh", "MoTa","TrangThai","GiaNhap" };

            foreach (string cot in cotCanAn)
            {
                // Kiểm tra xem DataGridView có cột đó không thì mới ẩn để tránh lỗi
                if (dgv_sanpham.Columns.Contains(cot))
                {
                    dgv_sanpham.Columns[cot].Visible = false;
                }
            }

            // 2. Đổi tên hiển thị cho các cột còn lại (tiếng Việt có dấu cho đẹp)
            if (dgv_sanpham.Columns.Contains("MaSP")) dgv_sanpham.Columns["MaSP"].HeaderText = "Mã SP";
            if (dgv_sanpham.Columns.Contains("TenSP")) dgv_sanpham.Columns["TenSP"].HeaderText = "Tên Sản Phẩm";
            if (dgv_sanpham.Columns.Contains("DonViTinh")) dgv_sanpham.Columns["DonViTinh"].HeaderText = "Đơn Vị Tính";

            // 3. Tự động dãn cột đều nhau cho vừa khung chữ
            dgv_sanpham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void cbb_Loai_SelectedIndexChanged(object sender, EventArgs e)
        {
            HienThiKetQuaTimKiem();
        }

        private void txt_TimMa_TextChanged(object sender, EventArgs e)
        {
            HienThiKetQuaTimKiem();
        }
    }
}