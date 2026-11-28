using System;
using DAL_QLSTMN;

namespace BUS_QLSTMN
{
    public class CTHD_BUS
    {
        CTHD_DAL dalCT = new CTHD_DAL();

        public bool LuuChiTiet(string maHD, string maSP, int sl, decimal gia)
        {
            // Kiểm tra logic trước khi gọi xuống DAL
            if (sl <= 0) return false;

            // SỬA TẠI ĐÂY: Gọi đúng hàm LuuChiTiet và truyền 4 tham số
            return dalCT.LuuChiTiet(maHD, maSP, sl, gia);
        }
    }
}