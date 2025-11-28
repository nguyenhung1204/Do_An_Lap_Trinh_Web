using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MotorShop.Models
{
    public class LoginVM
    {
        [Required] public string TenDangNhap { get; set; }
        [Required, DataType(DataType.Password)] public string MatKhau { get; set; }
        public string ReturnUrl { get; set; }
    }
}