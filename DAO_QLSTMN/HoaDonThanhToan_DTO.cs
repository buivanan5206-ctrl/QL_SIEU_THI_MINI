using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO_QLSTMN
{
    public class HoaDonThanhToan_DTO
    {
        public string MaSP { get; set; }
        public string MaKH { get; set; }
        public string TenSP { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuong { get; set; }
        public HoaDonThanhToan_DTO() { }
        public HoaDonThanhToan_DTO(string ma,string makh, string ten, int giaban,int soluong)
        {
            this.MaSP = ma;
            this.MaKH = makh;
            this.TenSP = ten;
            this.GiaBan = giaban;
            this.SoLuong = soluong;
        }
    }
}
