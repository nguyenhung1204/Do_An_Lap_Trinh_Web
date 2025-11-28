using System;
using System.Collections.Generic;

namespace MotorShop.Models
{
    public class AdminDashboardVM
    {
        public int TinChoDuyet { get; set; }
        public int SoNguoiDung { get; set; }
        public int TongSanPham { get; set; }

        public List<string> LabelsNgay { get; set; }
        public List<decimal> DoanhThuNgay { get; set; }

        public AdminDashboardVM()
        {
            LabelsNgay = new List<string>();
            DoanhThuNgay = new List<decimal>();
        }
    }

    // ===== LOẠI SẢN PHẨM =====
    public class LoaiSanPhamVM
    {
        public int MaDM { get; set; }
        public string TenDM { get; set; }
        public int SoSanPham { get; set; }
    }

    // ===== VIEWMODEL QUẢN LÝ SẢN PHẨM =====
    public class AdminProductVM
    {
        public int MaSP { get; set; }          // dùng khi sửa/xoá
        public string TenSP { get; set; }

        public int? MaDM { get; set; }         // Danh mục
        public int? MaHang { get; set; }       // Hãng xe
        public int? MaKM { get; set; }         // Khuyến mãi (có thể null)

        public decimal? Gia { get; set; }
        public int? SoLuongTon { get; set; }

        public string TrangThai { get; set; }  // "Còn hàng", "Hết hàng", ...
        public string MoTa { get; set; }

        // Ảnh hiện tại (khi sửa)
        public string HinhAnh { get; set; }
    }

    

    
   

    // ===== TIN NHẮN / HỖ TRỢ (dùng DonHang.GhiChu) =====
    public class HoTroAdminVM
    {
        public int MaDH { get; set; }
        public string TenKhach { get; set; }
        public string Email { get; set; }
        public string GhiChu { get; set; }
        public string TrangThai { get; set; }
        public DateTime? NgayGui { get; set; }
    }
    public class AdminChatSummaryVM
    {
        public int MaND { get; set; }
        public string TenKhach { get; set; }
        public string Email { get; set; }
        public string SoDienThoai { get; set; }
        public string LastMessage { get; set; }
        public DateTime? LastTime { get; set; }
    }

    public class AdminChatMessageVM
    {
        public int MaTin { get; set; }
        public bool LaAdmin { get; set; }
        public string NoiDung { get; set; }
        public DateTime ThoiGian { get; set; }
    }

    public class AdminChatDetailVM
    {
        public int MaND { get; set; }
        public string TenKhach { get; set; }
        public string Email { get; set; }
        public List<AdminChatMessageVM> Messages { get; set; }
    }

    public class AdminChatPageVM
    {
        public List<AdminChatSummaryVM> Conversations { get; set; }
        public AdminChatDetailVM Selected { get; set; }
    }
}
