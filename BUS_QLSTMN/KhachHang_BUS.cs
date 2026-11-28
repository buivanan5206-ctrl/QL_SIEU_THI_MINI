using DAL_QLSTMN;
using DAO_QLSTMN;
using DTO_QLSTMN;
using System;
using System.Data;

namespace BUS_QLSTMN
{
    public class KhachHang_BUS
    {
        KhachHang_DAL dalKH = new KhachHang_DAL();

        public DataTable getKhachHang() => dalKH.getKhachHang();

        public bool insertKhachHang(KhachHang_DTO kh) => dalKH.insertKhachHang(kh);

        public bool updateKhachHang(KhachHang_DTO kh) => dalKH.updateKhachHang(kh);

        public bool deleteKhachHang(string ma) => dalKH.deleteKhachHang(ma);

        public int countkhachhang() => dalKH.countkhachhang();
        public string TuDongTaoKhachHangMoi(string ten, string sdt)=> dalKH.TuDongTaoKhachHangMoi(ten, sdt);
        public string LayMaKHTheoSDT(string sdt) => dalKH.LayMaKHTheoSDT(sdt);
        public int XuLyTichDiemSauThanhToan(string maKH, decimal tongSauGiam)
        {
            // Cứ 10,000 VNĐ được 1 điểm (Theo code của bạn đang để / 10000)
            int diemDuocCong = (int)Math.Floor(tongSauGiam / 10000);

            if (diemDuocCong > 0)
            {
                // Gọi xuống DAL, nếu update database thành công thì trả về số điểm đã cộng
                bool kqluu = dalKH.CapNhatDiemVaHang(maKH.Trim(), diemDuocCong);
                if (kqluu == true) return diemDuocCong;
            }

            // Nếu không đủ điều kiện cộng điểm hoặc lỗi, trả về 0
            return 0;
        }
        public string GetHangKH(string maKH)
        {
            if (string.IsNullOrEmpty(maKH)) return "";
            return dalKH.LayHangKhachHang(maKH);
        }
        public DataTable TimKiemKhachHangTheoSDT(string sdt) => dalKH.TimKiemKhachHangTheoSDT(sdt);
        public string LayTenKH(string maKH)
        {
            return dalKH.LayTenKH(maKH); // Chú ý: "khDAL" là tên biến đối tượng KhachHang_DAL trong class BUS của bạn, hãy sửa lại cho khớp nếu bạn đặt tên khác (ví dụ: dal_kh, _dal, v.v.)
        }
    }
}