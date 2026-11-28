using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO_QLSTMN
{
    public class HoaDon_DTO
    {
        public string MaHD { get; set; }
        public DateTime NgayLap { get; set; }
        public string MaNV { get; set; }
        public string MaKH { get; set; }
        public decimal TongTien { get; set; }

        public HoaDon_DTO() { }
        public HoaDon_DTO(string ma, DateTime ngay, string maNV, string maKH, decimal tong)
        {
            this.MaHD = ma;
            this.NgayLap = ngay;
            this.MaNV = maNV;
            this.MaKH = maKH;
            this.TongTien = tong;
        }
    }
}
