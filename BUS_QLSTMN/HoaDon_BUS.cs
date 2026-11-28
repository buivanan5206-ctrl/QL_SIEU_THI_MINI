using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL_QLSTMN;
namespace BUS_QLSTMN
{
    public class HoaDon_BUS
    {
      
            HoaDon_DAL dalHD = new HoaDon_DAL();

            public bool LuuHoaDon(string maHD, DateTime ngayLap, string maNV,string makh, decimal tongTien)
            {
                // Kiểm tra logic: Ví dụ hóa đơn không thể có tổng tiền âm
                if (tongTien < 0) return false;

                // Nếu ổn thì đẩy xuống DAL lưu vào Database
                return dalHD.LuuHoaDon(maHD, ngayLap, maNV, makh,tongTien);
            }
        public double TinhTienGiamGia(string hangKH, double tongTien)
        {
            double phanTram = 0;
            if (hangKH == "Đồng") phanTram = 0.05;
            else if (hangKH == "Bạc") phanTram = 0.10;
            else if (hangKH == "Vàng") phanTram = 0.15;

            return tongTien * phanTram;
        }
    }
}
