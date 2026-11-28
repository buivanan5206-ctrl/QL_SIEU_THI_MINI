using DAL_QLSTMN;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAO_QLSTMN;
namespace BUS_QLSTMN
{
    public class NhanVien_BUS
    {
        NhanVien_DAL nvDAL = new NhanVien_DAL();

        public DataTable getNhanVien()
        {
            return nvDAL.getNhanVien();
        }
        public string ThemNhanVien(NhanVien_DTO nv)
        {
            return nvDAL.ThemNhanVien(nv);
        }
        public void XoaNhanVien(string maNV)
        {
            nvDAL.XoaNhanVien(maNV);
        }
        public void SuaNhanVien(NhanVien_DTO nv)
        {
            nvDAL.SuaNhanVien(nv);
        }
        public DataTable TimKiemNhanVien(string tuKhoa) => nvDAL.TimKiemNhanVien(tuKhoa);

    }
}
