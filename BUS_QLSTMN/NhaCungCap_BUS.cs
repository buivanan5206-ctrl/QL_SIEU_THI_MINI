using DAL_QLSTMN;
using DAO_QLSTMN;
using DTO_QLSTMN;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS_QLSTMN
{
    public class NhaCungCap_BUS
    {
        NhaCungCap_DAL nccDAL = new NhaCungCap_DAL();
        public DataTable getNhaCungCap()
        {
            return nccDAL.getNCC();
        }
        public bool ThemNCC(NhaCungCap_DTO ncc)
        {
            // Ở đây bạn có thể thêm kiểm tra nghiệp vụ nếu muốn
            // Ví dụ: Kiểm tra Mã SP đã tồn tại chưa, giá có < 0 không...
            return nccDAL.ThemNCC(ncc);
        }
        public bool SuaNCC(NhaCungCap_DTO ncc)
        {
            // Ở đây bạn có thể thêm kiểm tra nghiệp vụ nếu muốn
            // Ví dụ: Kiểm tra Mã SP đã tồn tại chưa, giá có < 0 không...
            return nccDAL.SuaNCC(ncc);
        }
        public bool xoaNCC(string ncc)
        {
            // Ở đây bạn có thể thêm kiểm tra nghiệp vụ nếu muốn
            // Ví dụ: Kiểm tra Mã SP đã tồn tại chưa, giá có < 0 không...
            return nccDAL.XoaNCC(ncc);
        }
        public DataTable TimKiemNhaCungCap(string tuKhoa) => nccDAL.TimKiemNhaCungCap(tuKhoa);
    }
}
