namespace UI_QLSTMN
{
    partial class frm_BanHang
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.grb_banhang = new System.Windows.Forms.GroupBox();
            this.flpn_danhmuc = new System.Windows.Forms.FlowLayoutPanel();
            this.txt_TimKiem = new System.Windows.Forms.TextBox();
            this.grb_hoadon = new System.Windows.Forms.GroupBox();
            this.dtgv_dssp = new System.Windows.Forms.DataGridView();
            this.btn_themhd = new System.Windows.Forms.Button();
            this.btn_xoahd = new System.Windows.Forms.Button();
            this.grp_thanhtoan = new System.Windows.Forms.GroupBox();
            this.btn_thanhtoan = new System.Windows.Forms.Button();
            this.lbl_tongTien = new System.Windows.Forms.Label();
            this.lbl_tonggia = new System.Windows.Forms.Label();
            this.dgv_hoadon = new System.Windows.Forms.DataGridView();
            this.MaSP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenSP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GiaBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pn_page = new System.Windows.Forms.Panel();
            this.lbl_PageNumber = new System.Windows.Forms.Label();
            this.btn_Next = new System.Windows.Forms.Button();
            this.btn_Prev = new System.Windows.Forms.Button();
            this.grb_banhang.SuspendLayout();
            this.grb_hoadon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_dssp)).BeginInit();
            this.grp_thanhtoan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_hoadon)).BeginInit();
            this.pn_page.SuspendLayout();
            this.SuspendLayout();
            // 
            // grb_banhang
            // 
            this.grb_banhang.Controls.Add(this.flpn_danhmuc);
            this.grb_banhang.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grb_banhang.Location = new System.Drawing.Point(9, 72);
            this.grb_banhang.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grb_banhang.Name = "grb_banhang";
            this.grb_banhang.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grb_banhang.Size = new System.Drawing.Size(235, 523);
            this.grb_banhang.TabIndex = 0;
            this.grb_banhang.TabStop = false;
            this.grb_banhang.Text = "Danh mục hàng hóa nhanh";
            // 
            // flpn_danhmuc
            // 
            this.flpn_danhmuc.AutoScroll = true;
            this.flpn_danhmuc.Dock = System.Windows.Forms.DockStyle.Left;
            this.flpn_danhmuc.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpn_danhmuc.Location = new System.Drawing.Point(2, 24);
            this.flpn_danhmuc.Name = "flpn_danhmuc";
            this.flpn_danhmuc.Padding = new System.Windows.Forms.Padding(10, 10, 10, 10);
            this.flpn_danhmuc.Size = new System.Drawing.Size(232, 497);
            this.flpn_danhmuc.TabIndex = 2;
            this.flpn_danhmuc.WrapContents = false;
            // 
            // txt_TimKiem
            // 
            this.txt_TimKiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_TimKiem.Location = new System.Drawing.Point(9, 42);
            this.txt_TimKiem.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txt_TimKiem.Name = "txt_TimKiem";
            this.txt_TimKiem.Size = new System.Drawing.Size(232, 26);
            this.txt_TimKiem.TabIndex = 1;
            this.txt_TimKiem.TextChanged += new System.EventHandler(this.txt_TimKiem_TextChanged);
            // 
            // grb_hoadon
            // 
            this.grb_hoadon.Controls.Add(this.dtgv_dssp);
            this.grb_hoadon.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grb_hoadon.Location = new System.Drawing.Point(248, 82);
            this.grb_hoadon.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grb_hoadon.Name = "grb_hoadon";
            this.grb_hoadon.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grb_hoadon.Size = new System.Drawing.Size(483, 390);
            this.grb_hoadon.TabIndex = 1;
            this.grb_hoadon.TabStop = false;
            this.grb_hoadon.Text = "Danh sách sản phẩm";
            // 
            // dtgv_dssp
            // 
            this.dtgv_dssp.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_dssp.Location = new System.Drawing.Point(1, 24);
            this.dtgv_dssp.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtgv_dssp.Name = "dtgv_dssp";
            this.dtgv_dssp.RowHeadersWidth = 51;
            this.dtgv_dssp.RowTemplate.Height = 24;
            this.dtgv_dssp.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgv_dssp.Size = new System.Drawing.Size(501, 363);
            this.dtgv_dssp.TabIndex = 0;
            // 
            // btn_themhd
            // 
            this.btn_themhd.Location = new System.Drawing.Point(540, 497);
            this.btn_themhd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_themhd.Name = "btn_themhd";
            this.btn_themhd.Size = new System.Drawing.Size(95, 35);
            this.btn_themhd.TabIndex = 3;
            this.btn_themhd.Text = "Thêm";
            this.btn_themhd.UseVisualStyleBackColor = true;
            this.btn_themhd.Click += new System.EventHandler(this.btn_themhd_Click);
            // 
            // btn_xoahd
            // 
            this.btn_xoahd.Location = new System.Drawing.Point(639, 497);
            this.btn_xoahd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_xoahd.Name = "btn_xoahd";
            this.btn_xoahd.Size = new System.Drawing.Size(95, 35);
            this.btn_xoahd.TabIndex = 3;
            this.btn_xoahd.Text = "Xóa";
            this.btn_xoahd.UseVisualStyleBackColor = true;
            this.btn_xoahd.Click += new System.EventHandler(this.btn_xoahd_Click);
            // 
            // grp_thanhtoan
            // 
            this.grp_thanhtoan.Controls.Add(this.btn_thanhtoan);
            this.grp_thanhtoan.Controls.Add(this.lbl_tongTien);
            this.grp_thanhtoan.Controls.Add(this.lbl_tonggia);
            this.grp_thanhtoan.Controls.Add(this.dgv_hoadon);
            this.grp_thanhtoan.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grp_thanhtoan.Location = new System.Drawing.Point(735, 94);
            this.grp_thanhtoan.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grp_thanhtoan.Name = "grp_thanhtoan";
            this.grp_thanhtoan.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grp_thanhtoan.Size = new System.Drawing.Size(317, 404);
            this.grp_thanhtoan.TabIndex = 2;
            this.grp_thanhtoan.TabStop = false;
            this.grp_thanhtoan.Text = "Hóa đơn";
            // 
            // btn_thanhtoan
            // 
            this.btn_thanhtoan.Location = new System.Drawing.Point(8, 362);
            this.btn_thanhtoan.Name = "btn_thanhtoan";
            this.btn_thanhtoan.Size = new System.Drawing.Size(305, 34);
            this.btn_thanhtoan.TabIndex = 5;
            this.btn_thanhtoan.Text = "Thanh Toán";
            this.btn_thanhtoan.UseVisualStyleBackColor = true;
            this.btn_thanhtoan.Click += new System.EventHandler(this.btn_thanhtoan_Click);
            // 
            // lbl_tongTien
            // 
            this.lbl_tongTien.AutoSize = true;
            this.lbl_tongTien.Location = new System.Drawing.Point(4, 339);
            this.lbl_tongTien.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_tongTien.Name = "lbl_tongTien";
            this.lbl_tongTien.Size = new System.Drawing.Size(79, 20);
            this.lbl_tongTien.TabIndex = 4;
            this.lbl_tongTien.Text = "Tổng tiền:";
            // 
            // lbl_tonggia
            // 
            this.lbl_tonggia.AutoSize = true;
            this.lbl_tonggia.Location = new System.Drawing.Point(86, 339);
            this.lbl_tonggia.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_tonggia.Name = "lbl_tonggia";
            this.lbl_tonggia.Size = new System.Drawing.Size(18, 20);
            this.lbl_tonggia.TabIndex = 4;
            this.lbl_tonggia.Text = "0";
            this.lbl_tonggia.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dgv_hoadon
            // 
            this.dgv_hoadon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_hoadon.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgv_hoadon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_hoadon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaSP,
            this.TenSP,
            this.GiaBan,
            this.SoLuong});
            this.dgv_hoadon.Location = new System.Drawing.Point(4, 23);
            this.dgv_hoadon.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgv_hoadon.Name = "dgv_hoadon";
            this.dgv_hoadon.RowHeadersWidth = 51;
            this.dgv_hoadon.RowTemplate.Height = 24;
            this.dgv_hoadon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgv_hoadon.Size = new System.Drawing.Size(292, 314);
            this.dgv_hoadon.TabIndex = 0;
            this.dgv_hoadon.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_hoadon_CellEndEdit);
            // 
            // MaSP
            // 
            this.MaSP.HeaderText = "Mã SP";
            this.MaSP.MinimumWidth = 8;
            this.MaSP.Name = "MaSP";
            // 
            // TenSP
            // 
            this.TenSP.HeaderText = "Tên Sản Phẩm";
            this.TenSP.MinimumWidth = 6;
            this.TenSP.Name = "TenSP";
            this.TenSP.ReadOnly = true;
            // 
            // GiaBan
            // 
            this.GiaBan.HeaderText = "Giá Bán";
            this.GiaBan.MinimumWidth = 6;
            this.GiaBan.Name = "GiaBan";
            this.GiaBan.ReadOnly = true;
            // 
            // SoLuong
            // 
            this.SoLuong.HeaderText = "Số Lượng";
            this.SoLuong.MinimumWidth = 6;
            this.SoLuong.Name = "SoLuong";
            // 
            // pn_page
            // 
            this.pn_page.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.pn_page.Controls.Add(this.lbl_PageNumber);
            this.pn_page.Controls.Add(this.btn_Next);
            this.pn_page.Controls.Add(this.btn_Prev);
            this.pn_page.Location = new System.Drawing.Point(557, 473);
            this.pn_page.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pn_page.Name = "pn_page";
            this.pn_page.Size = new System.Drawing.Size(170, 20);
            this.pn_page.TabIndex = 4;
            // 
            // lbl_PageNumber
            // 
            this.lbl_PageNumber.AutoSize = true;
            this.lbl_PageNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_PageNumber.Location = new System.Drawing.Point(48, 0);
            this.lbl_PageNumber.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_PageNumber.Name = "lbl_PageNumber";
            this.lbl_PageNumber.Size = new System.Drawing.Size(51, 20);
            this.lbl_PageNumber.TabIndex = 6;
            this.lbl_PageNumber.Text = "label1";
            // 
            // btn_Next
            // 
            this.btn_Next.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Next.Location = new System.Drawing.Point(120, -2);
            this.btn_Next.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_Next.Name = "btn_Next";
            this.btn_Next.Size = new System.Drawing.Size(50, 22);
            this.btn_Next.TabIndex = 5;
            this.btn_Next.Text = ">";
            this.btn_Next.UseVisualStyleBackColor = true;
            this.btn_Next.Click += new System.EventHandler(this.btn_Next_Click);
            // 
            // btn_Prev
            // 
            this.btn_Prev.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Prev.Location = new System.Drawing.Point(0, -2);
            this.btn_Prev.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_Prev.Name = "btn_Prev";
            this.btn_Prev.Size = new System.Drawing.Size(50, 22);
            this.btn_Prev.TabIndex = 5;
            this.btn_Prev.Text = "<";
            this.btn_Prev.UseVisualStyleBackColor = true;
            this.btn_Prev.Click += new System.EventHandler(this.btn_Prev_Click_1);
            // 
            // frm_BanHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1043, 691);
            this.Controls.Add(this.pn_page);
            this.Controls.Add(this.btn_xoahd);
            this.Controls.Add(this.btn_themhd);
            this.Controls.Add(this.txt_TimKiem);
            this.Controls.Add(this.grp_thanhtoan);
            this.Controls.Add(this.grb_hoadon);
            this.Controls.Add(this.grb_banhang);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "frm_BanHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frm_BanHang_Load);
            this.grb_banhang.ResumeLayout(false);
            this.grb_hoadon.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_dssp)).EndInit();
            this.grp_thanhtoan.ResumeLayout(false);
            this.grp_thanhtoan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_hoadon)).EndInit();
            this.pn_page.ResumeLayout(false);
            this.pn_page.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grb_banhang;
        private System.Windows.Forms.TextBox txt_TimKiem;
        private System.Windows.Forms.GroupBox grb_hoadon;
        private System.Windows.Forms.DataGridView dtgv_dssp;
        private System.Windows.Forms.FlowLayoutPanel flpn_danhmuc;
        private System.Windows.Forms.Button btn_themhd;
        private System.Windows.Forms.Button btn_xoahd;
        private System.Windows.Forms.GroupBox grp_thanhtoan;
        private System.Windows.Forms.DataGridView dgv_hoadon;
        private System.Windows.Forms.Label lbl_tonggia;
        private System.Windows.Forms.Label lbl_tongTien;
        private System.Windows.Forms.Button btn_thanhtoan;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaSP;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenSP;
        private System.Windows.Forms.DataGridViewTextBoxColumn GiaBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoLuong;
        private System.Windows.Forms.Panel pn_page;
        private System.Windows.Forms.Label lbl_PageNumber;
        private System.Windows.Forms.Button btn_Next;
        private System.Windows.Forms.Button btn_Prev;
    }
}