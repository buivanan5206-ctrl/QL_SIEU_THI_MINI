namespace UI_QLSTMN
{
    partial class frm_UI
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
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnu_nghiepvu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_banhang = new System.Windows.Forms.ToolStripMenuItem();
            this.nhậpKhoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.duyệtPhiếuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_danhmuc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_sanpham = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_nhanvien = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_khachhang = new System.Windows.Forms.ToolStripMenuItem();
            this.nhàCungCấpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_baocao = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_doanhthu = new System.Windows.Forms.ToolStripMenuItem();
            this.tồnKhoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mn_DangXuat = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ptb_title = new System.Windows.Forms.PictureBox();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptb_title)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnu_nghiepvu,
            this.mnu_danhmuc,
            this.mnu_baocao,
            this.mn_DangXuat});
            this.menuStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(862, 33);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mnu_nghiepvu
            // 
            this.mnu_nghiepvu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnu_banhang,
            this.nhậpKhoToolStripMenuItem,
            this.duyệtPhiếuToolStripMenuItem});
            this.mnu_nghiepvu.Name = "mnu_nghiepvu";
            this.mnu_nghiepvu.Size = new System.Drawing.Size(111, 29);
            this.mnu_nghiepvu.Text = "&Nghiệp vụ";
            this.mnu_nghiepvu.Click += new System.EventHandler(this.nghiệpVụToolStripMenuItem_Click);
            // 
            // mnu_banhang
            // 
            this.mnu_banhang.Name = "mnu_banhang";
            this.mnu_banhang.Size = new System.Drawing.Size(186, 30);
            this.mnu_banhang.Text = "Bán hàng";
            this.mnu_banhang.Click += new System.EventHandler(this.mnu_banhang_Click);
            // 
            // nhậpKhoToolStripMenuItem
            // 
            this.nhậpKhoToolStripMenuItem.Name = "nhậpKhoToolStripMenuItem";
            this.nhậpKhoToolStripMenuItem.Size = new System.Drawing.Size(186, 30);
            this.nhậpKhoToolStripMenuItem.Text = "Nhập kho";
            this.nhậpKhoToolStripMenuItem.Click += new System.EventHandler(this.nhậpKhoToolStripMenuItem_Click);
            // 
            // duyệtPhiếuToolStripMenuItem
            // 
            this.duyệtPhiếuToolStripMenuItem.Name = "duyệtPhiếuToolStripMenuItem";
            this.duyệtPhiếuToolStripMenuItem.Size = new System.Drawing.Size(186, 30);
            this.duyệtPhiếuToolStripMenuItem.Text = "Duyệt phiếu";
            this.duyệtPhiếuToolStripMenuItem.Click += new System.EventHandler(this.duyệtPhiếuToolStripMenuItem_Click);
            // 
            // mnu_danhmuc
            // 
            this.mnu_danhmuc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnu_sanpham,
            this.mnu_nhanvien,
            this.mnu_khachhang,
            this.nhàCungCấpToolStripMenuItem});
            this.mnu_danhmuc.Name = "mnu_danhmuc";
            this.mnu_danhmuc.Size = new System.Drawing.Size(110, 29);
            this.mnu_danhmuc.Text = "&Danh mục";
            this.mnu_danhmuc.Click += new System.EventHandler(this.mnu_danhmuc_Click);
            // 
            // mnu_sanpham
            // 
            this.mnu_sanpham.Name = "mnu_sanpham";
            this.mnu_sanpham.Size = new System.Drawing.Size(201, 30);
            this.mnu_sanpham.Text = "Sản phẩm";
            this.mnu_sanpham.Click += new System.EventHandler(this.sảnPhẩmToolStripMenuItem_Click);
            // 
            // mnu_nhanvien
            // 
            this.mnu_nhanvien.Name = "mnu_nhanvien";
            this.mnu_nhanvien.Size = new System.Drawing.Size(201, 30);
            this.mnu_nhanvien.Text = "Nhân Viên";
            this.mnu_nhanvien.Click += new System.EventHandler(this.mnu_nhanvien_Click_1);
            // 
            // mnu_khachhang
            // 
            this.mnu_khachhang.Name = "mnu_khachhang";
            this.mnu_khachhang.Size = new System.Drawing.Size(201, 30);
            this.mnu_khachhang.Text = "Khách hàng";
            this.mnu_khachhang.Click += new System.EventHandler(this.mnu_khachhang_Click_1);
            // 
            // nhàCungCấpToolStripMenuItem
            // 
            this.nhàCungCấpToolStripMenuItem.Name = "nhàCungCấpToolStripMenuItem";
            this.nhàCungCấpToolStripMenuItem.Size = new System.Drawing.Size(201, 30);
            this.nhàCungCấpToolStripMenuItem.Text = "Nhà cung cấp";
            this.nhàCungCấpToolStripMenuItem.Click += new System.EventHandler(this.nhàCungCấpToolStripMenuItem_Click);
            // 
            // mnu_baocao
            // 
            this.mnu_baocao.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnu_doanhthu,
            this.tồnKhoToolStripMenuItem});
            this.mnu_baocao.Name = "mnu_baocao";
            this.mnu_baocao.Size = new System.Drawing.Size(91, 29);
            this.mnu_baocao.Text = "&Báo cáo";
            this.mnu_baocao.Click += new System.EventHandler(this.mnu_baocao_Click);
            // 
            // mnu_doanhthu
            // 
            this.mnu_doanhthu.Name = "mnu_doanhthu";
            this.mnu_doanhthu.Size = new System.Drawing.Size(221, 30);
            this.mnu_doanhthu.Text = "Doanh thu hàng";
            this.mnu_doanhthu.Click += new System.EventHandler(this.mnu_doanhthu_Click);
            // 
            // tồnKhoToolStripMenuItem
            // 
            this.tồnKhoToolStripMenuItem.Name = "tồnKhoToolStripMenuItem";
            this.tồnKhoToolStripMenuItem.Size = new System.Drawing.Size(221, 30);
            this.tồnKhoToolStripMenuItem.Text = "Tồn kho";
            this.tồnKhoToolStripMenuItem.Click += new System.EventHandler(this.tồnKhoToolStripMenuItem_Click);
            // 
            // mn_DangXuat
            // 
            this.mn_DangXuat.Name = "mn_DangXuat";
            this.mn_DangXuat.Size = new System.Drawing.Size(112, 29);
            this.mn_DangXuat.Text = "&Đăng Xuất";
            this.mn_DangXuat.Click += new System.EventHandler(this.mnu_hethong_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // ptb_title
            // 
            this.ptb_title.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ptb_title.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ptb_title.Image = global::UI_QLSTMN.Properties.Resources.thiet_ke_sieu_thi_mini_28;
            this.ptb_title.Location = new System.Drawing.Point(0, 36);
            this.ptb_title.Name = "ptb_title";
            this.ptb_title.Size = new System.Drawing.Size(1134, 520);
            this.ptb_title.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ptb_title.TabIndex = 2;
            this.ptb_title.TabStop = false;
            // 
            // frm_UI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(862, 456);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.ptb_title);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frm_UI";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frm_UI_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptb_title)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mn_DangXuat;
        private System.Windows.Forms.ToolStripMenuItem mnu_danhmuc;
        private System.Windows.Forms.ToolStripMenuItem mnu_sanpham;
        private System.Windows.Forms.ToolStripMenuItem mnu_nghiepvu;
        private System.Windows.Forms.ToolStripMenuItem mnu_baocao;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnu_doanhthu;
        private System.Windows.Forms.PictureBox ptb_title;
        private System.Windows.Forms.ToolStripMenuItem mnu_banhang;
        private System.Windows.Forms.ToolStripMenuItem nhậpKhoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnu_nhanvien;
        private System.Windows.Forms.ToolStripMenuItem mnu_khachhang;
        private System.Windows.Forms.ToolStripMenuItem nhàCungCấpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tồnKhoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem duyệtPhiếuToolStripMenuItem;
    }
}

