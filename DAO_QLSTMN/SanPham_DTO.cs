using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QLSTMN
{
    public class SanPham_DTO
    {
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public string DonViTinh { get; set; }
        public decimal GiaNhap { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuongTon { get; set; }
        public string MaLoai { get; set; }
        public string MaNCC { get; set; }

        // Hàm khởi tạo không tham số (Constructor)
        public SanPham_DTO() { }

        // Hàm khởi tạo có tham số để gán nhanh dữ liệu
        public SanPham_DTO(string ma, string ten, decimal gianhap, decimal giaban, int sl, string loai, string mancc)
        {
            this.MaSP = ma;
            this.TenSP = ten;
            this.GiaNhap = gianhap;
            this.GiaBan = giaban;
            this.SoLuongTon = sl;
            this.MaLoai = loai;
            this.MaNCC = mancc;
        }
    }
}

