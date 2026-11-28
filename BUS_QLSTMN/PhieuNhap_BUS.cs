using System;
using System.Collections.Generic;
using System.Data; // Cần thêm namespace này để dùng DataTable
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL_QLSTMN;
using DAO_QLSTMN;

namespace BUS_QLSTMN // Namespace giữ nguyên của bạn
{
    public class PhieuNhap_BUS
    {
        PhieuNhap_DAL dalPN = new PhieuNhap_DAL(); // Khởi tạo DAL giữ nguyên

        // =========================================================================================
        // 1. HÀM CŨ CỦA BẠN: LƯU PHIẾU NHẬP MỚI (Dùng cho Form Nhập Hàng)
        // =========================================================================================
        public bool LuuPhieuNhap(PhieuNhap_DTO pn, List<ChiTietPhieuNhap_DTO> listCT)
        {
            // Kiểm tra nghiệp vụ cơ bản
            if (listCT == null || listCT.Count == 0)
            {
                return false; // Không có sản phẩm nào thì không lưu
            }
            // Mặc định khi lưu mới, trạng thái SQL tự set là 'Chờ duyệt'

            return dalPN.ThemPhieuNhapVaChiTiet(pn, listCT);
        }

        // =========================================================================================
        // 2. HÀM DÙNG CHO ADMIN: LẤY DANH SÁCH PHIẾU "CHỜ DUYỆT" (LOAD BẢNG 1 - MẶC ĐỊNH)
        // =========================================================================================
        public DataTable GetAllPhieuChoDuyet()
        {
            // Vẫn gọi DAL với fix cứng "Chờ duyệt" như cũ để phục vụ load mặc định
            return dalPN.GetPhieuNhapByStatus("Chờ duyệt");
        }

        // =========================================================================================
        // 3. HÀM DÙNG CHO ADMIN: LẤY CHI TIẾT SẢN PHẨM CỦA 1 PHIẾU KHI CLICK DÒNG (LOAD BẢNG 2)
        // =========================================================================================
        public DataTable GetListDetailById(string maPN)
        {
            // Kiểm tra nghiệp vụ cơ bản: Mã không được rỗng
            if (string.IsNullOrEmpty(maPN)) return null;

            // Gọi DAL lấy chi tiết, JOIN móc tên SP ra để hiển thị lên lưới
            return dalPN.GetChiTietById(maPN);
        }

        // =========================================================================================
        // 4. HÀM CỐT LÕI ADMIN: DUYỆT PHIẾU KHO (CỘNG KHO + ĐỔI TRẠNG THÁI)
        // =========================================================================================
        public bool ApproveReceipt(string maPN)
        {
            // 1. Kiểm tra nghiệp vụ cơ bản: Mã phiếu không rỗng
            if (string.IsNullOrEmpty(maPN)) return false;

            // 2. Thực hiện Duyệt phiếu trước (Cộng kho + Đổi trạng thái)
            bool result = dalPN.DuyetPhieuKho(maPN);

            // 3. NẾU duyệt thành công, thì mới tiến hành cập nhật giá bán tăng 20%
            if (result)
            {
                try
                {
                    dalPN.CapNhatGiaBanSauKhiDuyet(maPN);
                }
                catch (Exception ex)
                {
                    // Ghi log lỗi nếu quá trình cập nhật giá gặp vấn đề 
                    // (Không làm gián đoạn việc duyệt phiếu đã thành công)
                    Console.WriteLine("Lỗi cập nhật giá: " + ex.Message);
                }
            }

            return result;
        }

        // =========================================================================================
        // 5. HÀM MỚI BỔ SUNG: ADMIN HỦY PHIẾU (TỪ CHỐI)
        // =========================================================================================
        public bool RejectReceipt(string maPN)
        {
            // 1. Kiểm tra nghiệp vụ cơ bản: Mã phiếu không rỗng
            if (string.IsNullOrEmpty(maPN)) return false;

            // 2. Gọi DAL thực hiện Hủy (chỉ đổi status cha sang 'Từ chối', không cộng kho)
            return dalPN.HuyPhieuNhap(maPN);
        }

        // =========================================================================================
        // 6. HÀM MỚI BỔ SUNG: ADMIN XÓA PHIẾU VĨNH VIỄN
        // =========================================================================================
        public bool DeleteReceiptPermanently(string maPN)
        {
            // 1. Kiểm tra nghiệp vụ cơ bản: Mã phiếu không rỗng
            if (string.IsNullOrEmpty(maPN)) return false;

            // 2. Gọi DAL thực hiện xóa vĩnh viễn (DAL dùng Transaction xóa con trước cha sau an toàn)
            // DAL sẽ kiểm tra nếu phiếu 'Đã duyệt' thì sẽ không cho xóa.
            return dalPN.XoaVinhVienPhieuNhap(maPN);
        }

        // =========================================================================================
        // 7. HÀM MỚI BỔ SUNG (FIX PN001): LẤY DANH SÁCH PHIẾU THEO BỘ LỌC TRẠNG THÁI (TRUYỀN VÀO)
        // Dùng hàm này để GUI gọi và truyền vào "Tất cả" hoặc "Đã duyệt" thì PN001 sẽ hiện ra.
        // =========================================================================================
        public DataTable GetListReceiptsByFilter(string status)
        {
            // Kiểm tra cơ bản
            if (string.IsNullOrEmpty(status)) return null;

            // Gọi hàm DAL (hàm mà chúng ta đã sửa ở Turn 14 để xử lý dynamic status)
            // Nếu status là "Tất cả", DAL sẽ lấy toàn bộ phiếu.
            return dalPN.GetPhieuNhapByStatus(status);
        }
        public DataTable GetListReceiptsWithDynamicFilters(string status, DateTime fromDate, DateTime toDate)
        {
            // Kiểm tra cơ bản
            if (string.IsNullOrEmpty(status)) return null;

            // [LÕI]: Gọi hàm DAL dynamic (hàm số 2 chúng ta vừa sửa đổi ở trên)
            // Tầng DAL sẽ tự xây dựng câu SQL dynamic phù hợp.
            return dalPN.GetPhieuNhapFiltered(status, fromDate, toDate);
        }
        public DateTime GetMinDatePhieuNhap()
        {
            // dalPN là đối tượng PhieuNhap_DAL bạn đã khai báo trong BUS
            return dalPN.GetMinDatePhieuNhap();
        }
    }
}