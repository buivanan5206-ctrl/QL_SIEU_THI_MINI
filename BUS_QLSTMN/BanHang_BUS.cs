using DAL_QLSTMN;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace BUS_QLSTMN
{
    public class BanHang_BUS
    {
        // File: MatHangBUS.cs trong project BUS_QLSTMN
       BanHang_DAL bhDAL = new BanHang_DAL();

        public DataTable LayTatCaMatHang()
        {
            // Bạn có thể thêm logic kiểm tra ở đây (ví dụ: chỉ lấy hàng còn tồn > 0)
            return bhDAL.LayDanhSachMatHang();
        }
        public DataTable LayTatCaLoai()
        {
            return bhDAL.LayDanhSachLoai();
        }
        // Trong file BanHang_BUS.cs
        public DataTable LocSanPham(string maLoai)
        {
            return bhDAL.LocMatHangTheoLoai(maLoai);
        }
    }
}
