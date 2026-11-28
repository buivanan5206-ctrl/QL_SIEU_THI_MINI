using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO_QLSTMN
{
   public class KhachHang_DTO
    {
        public string MaKH { get; set; }
        public string TenKH { get; set; }
        public string SDT { get; set; }
        public string hangkh { get; set; }
        public int diem { get; set; }
        public KhachHang_DTO() { }
        public KhachHang_DTO(string ma, string ten, string sdt,string hang,int diemm)
        {
            this.MaKH = ma;
            this.TenKH = ten;
            this.SDT = sdt;
            this.hangkh = hang;
            this.diem = diemm;
        }
    }
}
