namespace UI_QLSTMN
{
    partial class frm_ThanhToan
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.grp_dshanghoa = new System.Windows.Forms.GroupBox();
            this.dgv_dshanghoa = new System.Windows.Forms.DataGridView();
            this.MaSP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenSP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GiaBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.thanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.grp_tinhtien = new System.Windows.Forms.GroupBox();
            this.txt_KhuyenMai = new System.Windows.Forms.TextBox();
            this.txt_KhachDua = new System.Windows.Forms.TextBox();
            this.button3 = new System.Windows.Forms.Button();
            this.btn_HoaDon = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.lblTienThua = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lbl_TongCongCuoi = new System.Windows.Forms.Label();
            this.lbl_TongTien = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lbl_tongcuoi = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblSDTKH = new System.Windows.Forms.Label();
            this.txtsdtKH = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.grp_dshanghoa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_dshanghoa)).BeginInit();
            this.panel1.SuspendLayout();
            this.grp_tinhtien.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grp_dshanghoa
            // 
            this.grp_dshanghoa.Controls.Add(this.dgv_dshanghoa);
            this.grp_dshanghoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grp_dshanghoa.Location = new System.Drawing.Point(12, 88);
            this.grp_dshanghoa.Name = "grp_dshanghoa";
            this.grp_dshanghoa.Size = new System.Drawing.Size(800, 226);
            this.grp_dshanghoa.TabIndex = 0;
            this.grp_dshanghoa.TabStop = false;
            this.grp_dshanghoa.Text = "Danh sách hàng hóa";
            // 
            // dgv_dshanghoa
            // 
            this.dgv_dshanghoa.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_dshanghoa.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgv_dshanghoa.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_dshanghoa.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaSP,
            this.TenSP,
            this.GiaBan,
            this.SoLuong,
            this.thanhTien});
            this.dgv_dshanghoa.Location = new System.Drawing.Point(17, 28);
            this.dgv_dshanghoa.Name = "dgv_dshanghoa";
            this.dgv_dshanghoa.RowHeadersWidth = 62;
            this.dgv_dshanghoa.Size = new System.Drawing.Size(777, 187);
            this.dgv_dshanghoa.TabIndex = 0;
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
            this.TenSP.MinimumWidth = 8;
            this.TenSP.Name = "TenSP";
            // 
            // GiaBan
            // 
            this.GiaBan.HeaderText = "Giá Bán";
            this.GiaBan.MinimumWidth = 8;
            this.GiaBan.Name = "GiaBan";
            // 
            // SoLuong
            // 
            this.SoLuong.HeaderText = "Số Lượng";
            this.SoLuong.MinimumWidth = 8;
            this.SoLuong.Name = "SoLuong";
            // 
            // thanhTien
            // 
            this.thanhTien.HeaderText = "Thành Tiền";
            this.thanhTien.MinimumWidth = 8;
            this.thanhTien.Name = "thanhTien";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(271, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(271, 42);
            this.label1.TabIndex = 0;
            this.label1.Text = "THANH TOÁN";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.HotTrack;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(812, 69);
            this.panel1.TabIndex = 1;
            // 
            // grp_tinhtien
            // 
            this.grp_tinhtien.Controls.Add(this.txt_KhuyenMai);
            this.grp_tinhtien.Controls.Add(this.txt_KhachDua);
            this.grp_tinhtien.Controls.Add(this.button3);
            this.grp_tinhtien.Controls.Add(this.btn_HoaDon);
            this.grp_tinhtien.Controls.Add(this.button1);
            this.grp_tinhtien.Controls.Add(this.lblTienThua);
            this.grp_tinhtien.Controls.Add(this.label5);
            this.grp_tinhtien.Controls.Add(this.lbl_TongCongCuoi);
            this.grp_tinhtien.Controls.Add(this.lbl_TongTien);
            this.grp_tinhtien.Controls.Add(this.label4);
            this.grp_tinhtien.Controls.Add(this.label3);
            this.grp_tinhtien.Controls.Add(this.lbl_tongcuoi);
            this.grp_tinhtien.Controls.Add(this.label2);
            this.grp_tinhtien.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grp_tinhtien.Location = new System.Drawing.Point(401, 320);
            this.grp_tinhtien.Name = "grp_tinhtien";
            this.grp_tinhtien.Size = new System.Drawing.Size(411, 288);
            this.grp_tinhtien.TabIndex = 2;
            this.grp_tinhtien.TabStop = false;
            this.grp_tinhtien.Text = "Tính tiền";
            // 
            // txt_KhuyenMai
            // 
            this.txt_KhuyenMai.Location = new System.Drawing.Point(231, 68);
            this.txt_KhuyenMai.Name = "txt_KhuyenMai";
            this.txt_KhuyenMai.ReadOnly = true;
            this.txt_KhuyenMai.Size = new System.Drawing.Size(164, 29);
            this.txt_KhuyenMai.TabIndex = 9;
            this.txt_KhuyenMai.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txt_KhuyenMai.TextChanged += new System.EventHandler(this.txt_KhachDua_TextChanged);
            this.txt_KhuyenMai.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_KhachDua_KeyPress);
            // 
            // txt_KhachDua
            // 
            this.txt_KhachDua.Location = new System.Drawing.Point(231, 146);
            this.txt_KhachDua.Name = "txt_KhachDua";
            this.txt_KhachDua.Size = new System.Drawing.Size(164, 29);
            this.txt_KhachDua.TabIndex = 9;
            this.txt_KhachDua.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txt_KhachDua.TextChanged += new System.EventHandler(this.txt_KhachDua_TextChanged);
            this.txt_KhachDua.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_KhachDua_KeyPress);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(275, 218);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(122, 61);
            this.button3.TabIndex = 8;
            this.button3.Text = "Hủy Bỏ";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // btn_HoaDon
            // 
            this.btn_HoaDon.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_HoaDon.Location = new System.Drawing.Point(147, 218);
            this.btn_HoaDon.Name = "btn_HoaDon";
            this.btn_HoaDon.Size = new System.Drawing.Size(122, 61);
            this.btn_HoaDon.TabIndex = 7;
            this.btn_HoaDon.Text = "Thanh Toán && In HĐ";
            this.btn_HoaDon.UseVisualStyleBackColor = true;
            this.btn_HoaDon.Click += new System.EventHandler(this.btn_HoaDon_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(19, 218);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(122, 61);
            this.button1.TabIndex = 6;
            this.button1.Text = "Thanh Toán";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblTienThua
            // 
            this.lblTienThua.AutoSize = true;
            this.lblTienThua.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTienThua.Location = new System.Drawing.Point(227, 183);
            this.lblTienThua.Name = "lblTienThua";
            this.lblTienThua.Size = new System.Drawing.Size(20, 24);
            this.lblTienThua.TabIndex = 4;
            this.lblTienThua.Text = "0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(37, 74);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(95, 20);
            this.label5.TabIndex = 1;
            this.label5.Text = "Khuyến Mãi:";
            // 
            // lbl_TongCongCuoi
            // 
            this.lbl_TongCongCuoi.AutoSize = true;
            this.lbl_TongCongCuoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_TongCongCuoi.Location = new System.Drawing.Point(228, 108);
            this.lbl_TongCongCuoi.Name = "lbl_TongCongCuoi";
            this.lbl_TongCongCuoi.Size = new System.Drawing.Size(20, 24);
            this.lbl_TongCongCuoi.TabIndex = 3;
            this.lbl_TongCongCuoi.Text = "0";
            // 
            // lbl_TongTien
            // 
            this.lbl_TongTien.AutoSize = true;
            this.lbl_TongTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_TongTien.Location = new System.Drawing.Point(227, 34);
            this.lbl_TongTien.Name = "lbl_TongTien";
            this.lbl_TongTien.Size = new System.Drawing.Size(20, 24);
            this.lbl_TongTien.TabIndex = 3;
            this.lbl_TongTien.Text = "0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(37, 186);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 20);
            this.label4.TabIndex = 2;
            this.label4.Text = "Tiền Thừa:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(37, 151);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(92, 20);
            this.label3.TabIndex = 1;
            this.label3.Text = "Khách Đưa:";
            // 
            // lbl_tongcuoi
            // 
            this.lbl_tongcuoi.AutoSize = true;
            this.lbl_tongcuoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_tongcuoi.Location = new System.Drawing.Point(38, 112);
            this.lbl_tongcuoi.Name = "lbl_tongcuoi";
            this.lbl_tongcuoi.Size = new System.Drawing.Size(121, 18);
            this.lbl_tongcuoi.TabIndex = 0;
            this.lbl_tongcuoi.Text = "Tổng Cộng Cuối:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(37, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(160, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Tổng Cộng Tạm Tính:";
            // 
            // lblSDTKH
            // 
            this.lblSDTKH.AutoSize = true;
            this.lblSDTKH.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSDTKH.Location = new System.Drawing.Point(16, 46);
            this.lblSDTKH.Name = "lblSDTKH";
            this.lblSDTKH.Size = new System.Drawing.Size(106, 18);
            this.lblSDTKH.TabIndex = 3;
            this.lblSDTKH.Text = "Số Điện Thoại:";
            // 
            // txtsdtKH
            // 
            this.txtsdtKH.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsdtKH.Location = new System.Drawing.Point(137, 39);
            this.txtsdtKH.Name = "txtsdtKH";
            this.txtsdtKH.Size = new System.Drawing.Size(169, 29);
            this.txtsdtKH.TabIndex = 4;
            this.txtsdtKH.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtsdtKH.TextChanged += new System.EventHandler(this.txtsdtKH_TextChanged);
            this.txtsdtKH.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtsdtKH_KeyPress);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblSDTKH);
            this.groupBox1.Controls.Add(this.txtsdtKH);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(29, 332);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(326, 98);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Khách thành viên";
            // 
            // frm_ThanhToan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(813, 618);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.grp_tinhtien);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.grp_dshanghoa);
            this.Name = "frm_ThanhToan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thanh Toán";
            this.Load += new System.EventHandler(this.frm_ThanhToan_Load);
            this.grp_dshanghoa.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_dshanghoa)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.grp_tinhtien.ResumeLayout(false);
            this.grp_tinhtien.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grp_dshanghoa;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox grp_tinhtien;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btn_HoaDon;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblTienThua;
        private System.Windows.Forms.Label lbl_TongTien;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_KhachDua;
        private System.Windows.Forms.DataGridView dgv_dshanghoa;
        private System.Windows.Forms.TextBox txt_KhuyenMai;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblSDTKH;
        private System.Windows.Forms.TextBox txtsdtKH;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaSP;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenSP;
        private System.Windows.Forms.DataGridViewTextBoxColumn GiaBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn thanhTien;
        private System.Windows.Forms.Label lbl_TongCongCuoi;
        private System.Windows.Forms.Label lbl_tongcuoi;
    }
}