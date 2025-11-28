using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MotorShop.Models
{
    public class ProductCardVM
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public decimal GiaGoc { get; set; }
        public decimal GiaBan { get; set; }   // đã tính khuyến mãi nếu có
        public int? PhanTramGiam { get; set; }
        public string TenDM { get; set; }
        public string TenHang { get; set; }
        public string HinhAnh { get; set; }
        public bool ConHang { get; set; }
        public string TrangThai { get; set; }

    }
}