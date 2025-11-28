using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MotorShop.Models
{
    public class AdminChatUserVM
    {

        public int MaND { get; set; }
        public string TenKhach { get; set; }
        public string Email { get; set; }

        // thời gian tin nhắn cuối cùng
        public DateTime TinCuoi { get; set; }

        // Chuỗi để hiển thị ra View
        public string TinCuoiHienThi
        {
            get { return TinCuoi.ToString("dd/MM/yyyy HH:mm"); }
        }
    }
}