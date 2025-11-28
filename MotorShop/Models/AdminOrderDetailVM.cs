using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MotorShop.Models
{
    public class AdminOrderDetailVM
    {
         public DonHang DonHang { get; set; }
        public List<ChiTietDonHang> ChiTiet { get; set; }
    }
}