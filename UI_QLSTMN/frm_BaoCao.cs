using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace UI_QLSTMN
{
    public partial class frm_BaoCao : Form
    {
        DataTable reportData;
        string pTuNgay, pDenNgay; // Tạo 2 biến để hứng dữ liệu ngày

        // Sửa hàm khởi tạo để nhận thêm 2 biến ngày
        public frm_BaoCao(DataTable dt, string tuNgay, string denNgay)
        {
            InitializeComponent();
            reportData = dt;
            pTuNgay = tuNgay;
            pDenNgay = denNgay;
        }

        private void frm_BaoCao_Load(object sender, EventArgs e)
        {
            // 1. Xóa dữ liệu cũ và gán dữ liệu mới vào
            this.reportViewer1.LocalReport.DataSources.Clear();
            ReportDataSource rds = new ReportDataSource("DataSet_doanhthu", reportData); // Nhớ đúng tên "DataSet_doanhthu"
            this.reportViewer1.LocalReport.DataSources.Add(rds);

            // 2. THÊM ĐOẠN NÀY ĐỂ TRUYỀN THAM SỐ (PARAMETER)
            ReportParameter[] param = new ReportParameter[2];
            param[0] = new ReportParameter("pTuNgay", "Từ: " + pTuNgay);
            param[1] = new ReportParameter("pDenNgay", "Đến: " + pDenNgay);
            this.reportViewer1.LocalReport.SetParameters(param);

            // 3. Refresh lại báo cáo
            this.reportViewer1.RefreshReport();
        }
    }
}
