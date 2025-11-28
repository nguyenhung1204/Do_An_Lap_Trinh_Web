using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MotorShop.Models
{
    public class CartVM
    {
        public List<CartItem> Items { get; set; } = new List<CartItem>();
        public int TongSL => Items.Sum(x => x.SoLuong);
        public decimal TongTien => Items.Sum(x => x.DonGia * x.SoLuong);
    }
}