using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MotorShop.Models
{
    public class SanPhamChiTietVM
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public decimal Gia { get; set; }
        public string MoTa { get; set; }
        public string TrangThai { get; set; }
        public string TenHang { get; set; }
        public string TenDM { get; set; }
        public string HinhAnh { get; set; }
        // Hình ảnh
        public List<string> HinhAnhList { get; set; } = new List<string>();

        // Thông số kỹ thuật (từ bảng ThongSoKT)
        public string DongXe { get; set; }
        public string DungTich { get; set; }
        public string CongSuat { get; set; }
        public string MoMenXoan { get; set; }
        public string HopSo { get; set; }
        public string TrongLuong { get; set; }
        public string BaoHanh { get; set; }
    }
}