using DTO_QLSTMN;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_QLSTMN
{
    // 1. Chỉ giữ lại MỘT class duy nhất
    public class DoanhThu_DAL
    {
        DBConnect db = new DBConnect();

        public DataTable LayBaoCaoDoanhThu(DateTime tuNgay, DateTime denNgay, string maHD)
        {
            string sql = "";

            // TRƯỜNG HỢP 1: Người dùng KHÔNG nhập mã HD -> Lọc theo khoảng ngày
            if (string.IsNullOrEmpty(maHD))
            {
                sql = @"SELECT 
                    hd.MaHD, 
                    hd.NgayLap, 
                    hd.MaNV, 
                    SUM(ct.SoLuong * ct.DonGia) AS TongTien
                FROM HOADON hd
                INNER JOIN CHITIETHOADON ct ON hd.MaHD = ct.MaHD
                WHERE CAST(hd.NgayLap AS DATE) BETWEEN CAST(@tuNgay AS DATE) AND CAST(@denNgay AS DATE)
                GROUP BY hd.MaHD, hd.NgayLap, hd.MaNV";
            }
            // TRƯỜNG HỢP 2: Người dùng CÓ nhập mã HD -> Tìm theo mã (Bỏ qua lọc ngày)
            else
            {
                sql = @"SELECT 
                    hd.MaHD, 
                    hd.NgayLap, 
                    hd.MaNV, 
                    SUM(ct.SoLuong * ct.DonGia) AS TongTien
                FROM HOADON hd
                INNER JOIN CHITIETHOADON ct ON hd.MaHD = ct.MaHD
                WHERE hd.MaHD LIKE '%' + @maHD + '%'
                GROUP BY hd.MaHD, hd.NgayLap, hd.MaNV";
            }

            SqlParameter[] sqlParams = {
        new SqlParameter("@tuNgay", tuNgay),
        new SqlParameter("@denNgay", denNgay),
        new SqlParameter("@maHD", maHD)
    };
            return db.getDatatable(sql, sqlParams);
        }

        public DataTable GetChiTietSanPham(string maHD)
        {
            // Nên dùng alias rõ ràng để tránh nhầm lẫn giữa các bảng
            string sql = @"SELECT 
                    sp.TenSP, 
                    ct.SoLuong, 
                    ct.DonGia, 
                    (ct.SoLuong * ct.DonGia) AS ThanhTien
                   FROM CHITIETHOADON ct
                   INNER JOIN SANPHAM sp ON ct.MaSP = sp.MaSP
                   WHERE ct.MaHD = @maHD";

            SqlParameter[] sqlParams = {
        new SqlParameter("@maHD", maHD)
    };

            return db.getDatatable(sql, sqlParams);
        }
        public DateTime LayNgayHoaDonCuNhat()
        {
            try
            {
                // Câu lệnh SQL lấy ngày cũ nhất
                string sql = "SELECT MIN(NgayLap) AS NgayCuNhat FROM HoaDon";

                // Dùng luôn hàm getDatatable của bạn. Vì không có biến @ nào nên truyền mảng SqlParameter rỗng
                DataTable dt = db.getDatatable(sql, new SqlParameter[0]);

                // Kiểm tra xem bảng có dữ liệu trả về và không bị rỗng (NULL) không
                if (dt != null && dt.Rows.Count > 0 && dt.Rows[0]["NgayCuNhat"] != DBNull.Value)
                {
                    // Ép kiểu dữ liệu ô đầu tiên về DateTime
                    return Convert.ToDateTime(dt.Rows[0]["NgayCuNhat"]);
                }
            }
            catch (Exception ex)
            {
                // Có thể để trống hoặc ghi log lỗi
            }

            // Nếu database trống chưa có hóa đơn nào, hoặc bị lỗi, thì trả về ngày hôm nay
            return DateTime.Now;
        }
    }
}