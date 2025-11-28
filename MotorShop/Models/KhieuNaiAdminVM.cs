using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MotorShop.Models
{
    public class KhieuNaiAdminVM
    {
        public int MaDanhGia { get; set; }
        public string TenKhach { get; set; }
        public string TenSanPham { get; set; }
        public int? SoSao { get; set; }
        public string NhanXet { get; set; }
        public DateTime? NgayDanhGia { get; set; }
    }
}