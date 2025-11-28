using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MotorShop.Models;

namespace MotorShop.Controllers
{
    public class CartController : BaseController
    {
        private MotorShopEntities db = new MotorShopEntities();

        private CartVM GetCart()
        {
            var cart = Session["cart"] as CartVM;
            if (cart == null)
            {
                cart = new CartVM();
                Session["cart"] = cart;
            }
            return cart;
        }

        public ActionResult Index()
        {
            // Nếu muốn bắt login ngay khi xem giỏ thì mở comment:
            // if (Session["kh"] == null)
            //     return RedirectToAction("Login", "Account",
            //         new { returnUrl = Url.Action("Index", "Cart") });

            return View(GetCart());
        }

        public ActionResult Add(int id, string returnUrl = null)
        {
            // ====== BẮT BUỘC ĐĂNG NHẬP ======
            if (Session["kh"] == null)
            {
                if (string.IsNullOrEmpty(returnUrl))
                    returnUrl = Request.UrlReferrer?.ToString() ?? Url.Action("Index", "Home");

                return RedirectToAction("Login", "Account", new { returnUrl = returnUrl });
            }
            // =================================

            var p = db.SanPhams.FirstOrDefault(x => x.MaSP == id);
            if (p != null)
            {
                var cart = GetCart();
                var item = cart.Items.FirstOrDefault(i => i.MaSP == id);
                var giaBan = (decimal)(p.Gia ?? 0);

                // Tính giá sau khuyến mãi (nếu có)
                if (p.MaKM != null && p.KhuyenMai != null)
                {
                    var now = DateTime.Now;
                    if (p.KhuyenMai.NgayBatDau <= now &&
                        now <= p.KhuyenMai.NgayKetThuc &&
                        p.KhuyenMai.PhanTramGiam != null)
                    {
                        giaBan = Math.Round(
                            giaBan * (100m - p.KhuyenMai.PhanTramGiam.Value) / 100m,
                            0
                        );
                    }
                }

                if (item != null)
                {
                    item.SoLuong++;
                }
                else
                {
                    cart.Items.Add(new CartItem
                    {
                        MaSP = p.MaSP,
                        TenSP = p.TenSP,
                        HinhAnh = p.HinhAnh,
                        DonGia = giaBan,
                        SoLuong = 1
                    });
                }

                Session["cart"] = cart;
            }

            // Quay lại returnUrl nếu hợp lệ, không thì về trang giỏ
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index");
        }

        public ActionResult Remove(int id)
        {
            // Nếu muốn: chỉ cho user đã login mới sửa giỏ hàng
            if (Session["kh"] == null)
            {
                var returnUrl = Request.UrlReferrer?.ToString() ?? Url.Action("Index", "Cart");
                return RedirectToAction("Login", "Account", new { returnUrl = returnUrl });
            }

            var cart = GetCart();
            cart.Items.RemoveAll(x => x.MaSP == id);
            Session["cart"] = cart;
            return RedirectToAction("Index");
        }

        public ActionResult Clear()
        {
            // Bảo vệ tương tự
            if (Session["kh"] == null)
            {
                var returnUrl = Request.UrlReferrer?.ToString() ?? Url.Action("Index", "Cart");
                return RedirectToAction("Login", "Account", new { returnUrl = returnUrl });
            }

            Session["cart"] = new CartVM();
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout(
    string CustomerName,
    string CustomerPhone,
    string CustomerAddress,
    string OrderNotes,
    string PaymentMethod)
        {
            // 1. Bắt buộc đăng nhập khi thanh toán
            var user = Session["kh"] as NguoiDung;
            if (user == null)
            {
                return RedirectToAction("Login", "Account", new
                {
                    returnUrl = Url.Action("Index", "Cart")
                });
            }

            // 2. Lấy giỏ hàng hiện tại
            var cart = GetCart();
            if (cart == null || cart.Items == null || !cart.Items.Any())
            {
                TempData["msg"] = "Giỏ hàng đang trống, không thể thanh toán.";
                return RedirectToAction("Index");
            }

            // 3. Validate thông tin khách hàng
            if (string.IsNullOrWhiteSpace(CustomerName) ||
                string.IsNullOrWhiteSpace(CustomerPhone) ||
                string.IsNullOrWhiteSpace(CustomerAddress))
            {
                TempData["msg"] = "Vui lòng nhập đầy đủ Họ tên, Số điện thoại và Địa chỉ.";
                return RedirectToAction("Index");
            }

            // 4. Tính tổng tiền (nếu CartVM đã có TongTien thì dùng luôn)
            decimal tongTien = cart.TongTien; // đảm bảo TongTien là decimal

            // 5. Tạo đối tượng DonHang và lưu vào DB
            var order = new DonHang
            {
                NgayDat = DateTime.Now,
                TongTien = tongTien,
                PhuongThucThanhToan = PaymentMethod,
                DiaChiGiaoHang = CustomerAddress,
                TenNguoiNhan = CustomerName,
                SDTNguoiNhan = CustomerPhone,
                TrangThai = "Chờ xử lý",   // để admin dễ lọc "tin chờ duyệt"
                GhiChu = OrderNotes,
                MaND = user.MaND,
                MaKM = null                // chưa áp dụng mã KM cụ thể
            };

            db.DonHangs.Add(order);
            db.SaveChanges(); // sau lệnh này order.MaDH đã có giá trị (identity)

            // 6. Lưu chi tiết đơn hàng
            foreach (var item in cart.Items)
            {
                var ct = new ChiTietDonHang
                {
                    MaDH = order.MaDH,
                    MaSP = item.MaSP,
                    SoLuong = item.SoLuong,
                    ThanhTien = item.ThanhTien
                };

                db.ChiTietDonHangs.Add(ct);

                // OPTIONAL: cập nhật tồn kho
                var sp = db.SanPhams.Find(item.MaSP);
                if (sp != null)
                {
                    // SoLuongTon trong DB cho phép null -> dùng ?? 0
                    sp.SoLuongTon = (sp.SoLuongTon ?? 0) - item.SoLuong;
                    if (sp.SoLuongTon < 0) sp.SoLuongTon = 0; // tránh âm
                }
            }

            db.SaveChanges();

            // 7. Tạo mã hóa đơn hiển thị cho đẹp, dùng MaDH để đồng bộ DB
            var invoiceNumber = "HD" + order.MaDH.ToString();

            // 8. Tạo ViewModel cho hóa đơn để show cho khách
            var model = new InvoiceVM
            {
                CustomerName = CustomerName,
                CustomerPhone = CustomerPhone,
                CustomerAddress = CustomerAddress,
                OrderNotes = OrderNotes,
                PaymentMethod = PaymentMethod,
                Cart = cart,                    // dùng lại giỏ hàng hiện tại
                CreatedDate = order.NgayDat ?? DateTime.Now, // nếu NgayDat là DateTime?
                InvoiceNumber = invoiceNumber
            };

            // 9. Xóa giỏ sau khi thanh toán
            Session["cart"] = new CartVM();

            // 10. Trả về view Hóa đơn
            return View("Invoice", model);
        }




    }
}
