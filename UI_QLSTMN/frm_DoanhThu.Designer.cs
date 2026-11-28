namespace UI_QLSTMN
{
    partial class frm_DoanhThu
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
            this.lbl_tungay = new System.Windows.Forms.Label();
            this.lbl_denngay = new System.Windows.Forms.Label();
            this.lbl_manv = new System.Windows.Forms.Label();
            this.lbl_MaHD = new System.Windows.Forms.Label();
            this.dtpk_tungay = new System.Windows.Forms.DateTimePicker();
            this.dtpk_denngay = new System.Windows.Forms.DateTimePicker();
            this.lbl_tongdoanhthu = new System.Windows.Forms.Label();
            this.lbl_tien = new System.Windows.Forms.Label();
            this.btn_xembaocao = new System.Windows.Forms.Button();
            this.txt_manv = new System.Windows.Forms.TextBox();
            this.txt_MaHD = new System.Windows.Forms.TextBox();
            this.dtgv_infosp = new System.Windows.Forms.DataGridView();
            this.dtgv_chitiet = new System.Windows.Forms.DataGridView();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_infosp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_chitiet)).BeginInit();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel6.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_tungay
            // 
            this.lbl_tungay.AutoSize = true;
            this.lbl_tungay.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lbl_tungay.Location = new System.Drawing.Point(474, 20);
            this.lbl_tungay.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_tungay.Name = "lbl_tungay";
            this.lbl_tungay.Size = new System.Drawing.Size(67, 20);
            this.lbl_tungay.TabIndex = 0;
            this.lbl_tungay.Text = "Từ Ngày";
            // 
            // lbl_denngay
            // 
            this.lbl_denngay.AutoSize = true;
            this.lbl_denngay.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lbl_denngay.Location = new System.Drawing.Point(728, 20);
            this.lbl_denngay.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_denngay.Name = "lbl_denngay";
            this.lbl_denngay.Size = new System.Drawing.Size(79, 20);
            this.lbl_denngay.TabIndex = 0;
            this.lbl_denngay.Text = "Đến Ngày";
            // 
            // lbl_manv
            // 
            this.lbl_manv.AutoSize = true;
            this.lbl_manv.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_manv.Location = new System.Drawing.Point(28, 20);
            this.lbl_manv.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_manv.Name = "lbl_manv";
            this.lbl_manv.Size = new System.Drawing.Size(57, 20);
            this.lbl_manv.TabIndex = 0;
            this.lbl_manv.Text = "Mã NV";
            // 
            // lbl_MaHD
            // 
            this.lbl_MaHD.AutoSize = true;
            this.lbl_MaHD.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_MaHD.Location = new System.Drawing.Point(248, 20);
            this.lbl_MaHD.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_MaHD.Name = "lbl_MaHD";
            this.lbl_MaHD.Size = new System.Drawing.Size(59, 20);
            this.lbl_MaHD.TabIndex = 0;
            this.lbl_MaHD.Text = "Mã HD";
            // 
            // dtpk_tungay
            // 
            this.dtpk_tungay.CustomFormat = "dd/MM/yyyy";
            this.dtpk_tungay.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpk_tungay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpk_tungay.Location = new System.Drawing.Point(545, 17);
            this.dtpk_tungay.Margin = new System.Windows.Forms.Padding(2);
            this.dtpk_tungay.Name = "dtpk_tungay";
            this.dtpk_tungay.Size = new System.Drawing.Size(143, 26);
            this.dtpk_tungay.TabIndex = 1;
            this.dtpk_tungay.ValueChanged += new System.EventHandler(this.dtpk_tungay_ValueChanged);
            // 
            // dtpk_denngay
            // 
            this.dtpk_denngay.CustomFormat = "dd/MM/yyyy";
            this.dtpk_denngay.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpk_denngay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpk_denngay.Location = new System.Drawing.Point(811, 18);
            this.dtpk_denngay.Margin = new System.Windows.Forms.Padding(2);
            this.dtpk_denngay.Name = "dtpk_denngay";
            this.dtpk_denngay.Size = new System.Drawing.Size(129, 26);
            this.dtpk_denngay.TabIndex = 1;
            this.dtpk_denngay.ValueChanged += new System.EventHandler(this.dtpk_denngay_ValueChanged);
            // 
            // lbl_tongdoanhthu
            // 
            this.lbl_tongdoanhthu.AutoSize = true;
            this.lbl_tongdoanhthu.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_tongdoanhthu.Location = new System.Drawing.Point(685, 6);
            this.lbl_tongdoanhthu.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_tongdoanhthu.Name = "lbl_tongdoanhthu";
            this.lbl_tongdoanhthu.Size = new System.Drawing.Size(150, 24);
            this.lbl_tongdoanhthu.TabIndex = 3;
            this.lbl_tongdoanhthu.Text = "Tổng doanh thu:";
            // 
            // lbl_tien
            // 
            this.lbl_tien.AutoSize = true;
            this.lbl_tien.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_tien.Location = new System.Drawing.Point(836, -2);
            this.lbl_tien.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_tien.Name = "lbl_tien";
            this.lbl_tien.Size = new System.Drawing.Size(29, 32);
            this.lbl_tien.TabIndex = 3;
            this.lbl_tien.Text = "...";
            // 
            // btn_xembaocao
            // 
            this.btn_xembaocao.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_xembaocao.Location = new System.Drawing.Point(937, 435);
            this.btn_xembaocao.Margin = new System.Windows.Forms.Padding(2);
            this.btn_xembaocao.Name = "btn_xembaocao";
            this.btn_xembaocao.Size = new System.Drawing.Size(139, 42);
            this.btn_xembaocao.TabIndex = 4;
            this.btn_xembaocao.Text = "Xem báo cáo";
            this.btn_xembaocao.UseVisualStyleBackColor = true;
            this.btn_xembaocao.Click += new System.EventHandler(this.btn_xembaocao_Click);
            // 
            // txt_manv
            // 
            this.txt_manv.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_manv.Location = new System.Drawing.Point(90, 17);
            this.txt_manv.Name = "txt_manv";
            this.txt_manv.Size = new System.Drawing.Size(119, 26);
            this.txt_manv.TabIndex = 5;
            // 
            // txt_MaHD
            // 
            this.txt_MaHD.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_MaHD.Location = new System.Drawing.Point(309, 17);
            this.txt_MaHD.Name = "txt_MaHD";
            this.txt_MaHD.Size = new System.Drawing.Size(119, 26);
            this.txt_MaHD.TabIndex = 5;
            this.txt_MaHD.TextChanged += new System.EventHandler(this.txt_MaHD_TextChanged);
            // 
            // dtgv_infosp
            // 
            this.dtgv_infosp.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgv_infosp.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_infosp.Location = new System.Drawing.Point(0, 127);
            this.dtgv_infosp.Margin = new System.Windows.Forms.Padding(2);
            this.dtgv_infosp.Name = "dtgv_infosp";
            this.dtgv_infosp.RowHeadersWidth = 62;
            this.dtgv_infosp.RowTemplate.Height = 28;
            this.dtgv_infosp.Size = new System.Drawing.Size(566, 259);
            this.dtgv_infosp.TabIndex = 2;
            this.dtgv_infosp.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_infosp_CellClick);
            // 
            // dtgv_chitiet
            // 
            this.dtgv_chitiet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgv_chitiet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_chitiet.Location = new System.Drawing.Point(571, 127);
            this.dtgv_chitiet.Margin = new System.Windows.Forms.Padding(2);
            this.dtgv_chitiet.Name = "dtgv_chitiet";
            this.dtgv_chitiet.RowHeadersWidth = 62;
            this.dtgv_chitiet.RowTemplate.Height = 28;
            this.dtgv_chitiet.Size = new System.Drawing.Size(505, 259);
            this.dtgv_chitiet.TabIndex = 2;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.panel4.Controls.Add(this.lbl_manv);
            this.panel4.Controls.Add(this.lbl_MaHD);
            this.panel4.Controls.Add(this.txt_MaHD);
            this.panel4.Controls.Add(this.txt_manv);
            this.panel4.Controls.Add(this.lbl_tungay);
            this.panel4.Controls.Add(this.dtpk_tungay);
            this.panel4.Controls.Add(this.lbl_denngay);
            this.panel4.Controls.Add(this.dtpk_denngay);
            this.panel4.Location = new System.Drawing.Point(0, 34);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1076, 59);
            this.panel4.TabIndex = 21;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.SystemColors.HotTrack;
            this.panel3.Controls.Add(this.label2);
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1076, 34);
            this.panel3.TabIndex = 20;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.Control;
            this.label2.Location = new System.Drawing.Point(18, 7);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(159, 20);
            this.label2.TabIndex = 6;
            this.label2.Text = "Bộ Lọc && Tìm Kiếm";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.HotTrack;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(0, 93);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(566, 34);
            this.panel1.TabIndex = 22;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(18, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(174, 20);
            this.label1.TabIndex = 6;
            this.label1.Text = "Danh Sách Hóa Đơn";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.HotTrack;
            this.panel2.Controls.Add(this.label3);
            this.panel2.Location = new System.Drawing.Point(571, 93);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(505, 34);
            this.panel2.TabIndex = 23;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.Control;
            this.label3.Location = new System.Drawing.Point(18, 7);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(146, 20);
            this.label3.TabIndex = 6;
            this.label3.Text = "Chi Tiết Hóa Đơn";
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.panel6.Controls.Add(this.lbl_tongdoanhthu);
            this.panel6.Controls.Add(this.lbl_tien);
            this.panel6.Location = new System.Drawing.Point(0, 386);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(1076, 35);
            this.panel6.TabIndex = 24;
            // 
            // frm_DoanhThu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1092, 495);
            this.Controls.Add(this.dtgv_infosp);
            this.Controls.Add(this.panel6);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.btn_xembaocao);
            this.Controls.Add(this.dtgv_chitiet);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frm_DoanhThu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DoanhThu";
            this.Load += new System.EventHandler(this.frm_DoanhThu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_infosp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_chitiet)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbl_tungay;
        private System.Windows.Forms.Label lbl_denngay;
        private System.Windows.Forms.Label lbl_manv;
        private System.Windows.Forms.Label lbl_MaHD;
        private System.Windows.Forms.DateTimePicker dtpk_denngay;
        internal System.Windows.Forms.DateTimePicker dtpk_tungay;
        private System.Windows.Forms.Label lbl_tongdoanhthu;
        private System.Windows.Forms.Label lbl_tien;
        private System.Windows.Forms.Button btn_xembaocao;
        private System.Windows.Forms.TextBox txt_manv;
        private System.Windows.Forms.TextBox txt_MaHD;
        private System.Windows.Forms.DataGridView dtgv_infosp;
        private System.Windows.Forms.DataGridView dtgv_chitiet;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel6;
    }
}