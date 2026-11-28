using DAL_QLSTMN;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS_QLSTMN
{
    public class DoanhThu_BUS
    {
        // Khởi tạo đối tượng DAL
        DoanhThu_DAL dalDT = new DoanhThu_DAL();

        /// <summary>
        /// Lấy báo cáo doanh thu theo ngày và mã sản phẩm (linh hoạt)
        /// </summary>
        public DataTable LayBaoCaoDoanhThu(DateTime tuNgay, DateTime denNgay, string maHD)
     => dalDT.LayBaoCaoDoanhThu(tuNgay, denNgay, maHD);

        /// <summary>
        /// Lấy chi tiết các mặt hàng trong một hóa đơn cụ thể
        /// </summary>
        public DataTable LayChiTietSanPham(string maHD)
        {
            // Kiểm tra nghiệp vụ cơ bản: nếu mã HĐ trống thì không cần gọi Database
            if (string.IsNullOrEmpty(maHD))
            {
                return null;
            }

            // Gọi hàm xử lý lấy chi tiết từ DAL
            return dalDT.GetChiTietSanPham(maHD);
        }
        public DateTime LayNgayHoaDonCuNhat() => dalDT.LayNgayHoaDonCuNhat();
    }
}