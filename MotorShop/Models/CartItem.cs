using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MotorShop.Models
{
    public class CartItem
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public string HinhAnh { get; set; }
        public decimal DonGia { get; set; }   // đã KM nếu có
        public int SoLuong { get; set; }
        public decimal ThanhTien => DonGia * SoLuong;
    }
}