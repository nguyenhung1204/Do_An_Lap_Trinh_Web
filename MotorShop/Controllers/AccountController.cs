using System.Linq;
using System.Web.Mvc;
using MotorShop.Models;

namespace MotorShop.Controllers
{
    public class AccountController : BaseController
    {
        MotorShopEntities db = new MotorShopEntities();

        // ========== LOGIN ==========

        [HttpGet]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string TenDangNhap, string MatKhau, string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (string.IsNullOrWhiteSpace(TenDangNhap) ||
                string.IsNullOrWhiteSpace(MatKhau))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ tên đăng nhập / email và mật khẩu.";
                return View();
            }

            // Cho phép dùng Tên đăng nhập HOẶC Email
            var user = db.NguoiDungs.FirstOrDefault(u =>
                (u.TenDangNhap == TenDangNhap || u.Email == TenDangNhap)
                && u.MatKhau == MatKhau);

            if (user == null)
            {
                ViewBag.Error = "Tên đăng nhập / email hoặc mật khẩu không đúng.";
                return View();
            }

            // Lưu user vào Session
            Session["kh"] = user;

            // Nếu là Admin -> chuyển thẳng vào khu quản trị + thông báo
            if (user.VaiTro == "Admin")
            {
                TempData["AdminLoginSuccess"] =
                    "Đăng nhập quản trị thành công. Chào " + (user.HoTen ?? user.TenDangNhap) + "!";
                return RedirectToAction("Dashboard", "Admin");
            }

            // User thường: nếu có returnUrl thì về đó, không thì về Home
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        // ========== REGISTER ==========

        [HttpGet]
        public ActionResult Register()
        {
            return View(new RegisterVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Check trùng email
            if (db.NguoiDungs.Any(u => u.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Email này đã được sử dụng.");
                return View(model);
            }

            // Tạo tên đăng nhập từ email nếu bạn không có field riêng
            var username = model.Email;
            if (username.Contains("@"))
                username = username.Split('@')[0];

            var user = new NguoiDung
            {
                TenDangNhap = username,
                MatKhau = model.MatKhau,
                HoTen = model.HoTen,
                Email = model.Email,
                SoDienThoai = model.SoDienThoai,
                DiaChi = model.DiaChi,
                VaiTro = "Khách hàng"
            };

            db.NguoiDungs.Add(user);
            db.SaveChanges();

            TempData["RegisterSuccess"] = "Đăng ký thành công! Bạn có thể đăng nhập.";
            return RedirectToAction("Login");
        }
        public ActionResult Profile()
        {
            // Lấy user từ Session
            var sessionUser = Session["kh"] as NguoiDung;
            if (sessionUser == null)
                return RedirectToAction("Login");

            // Lấy lại user từ DB (phòng khi user thay đổi thông tin)
            var dbUser = db.NguoiDungs.Find(sessionUser.MaND);
            if (dbUser == null)
            {
                Session["kh"] = null;
                return RedirectToAction("Login");
            }

            // Lấy danh sách đơn hàng của user hiện tại
            var orders = db.DonHangs
                           .Where(d => d.MaND == dbUser.MaND)
                           .OrderByDescending(d => d.NgayDat)
                           .ToList();

            // Gửi danh sách đơn hàng sang View để hiển thị bảng
            ViewBag.Orders = orders;

            // ====== THỐNG KÊ HOẠT ĐỘNG MUA HÀNG ======
            ViewBag.SoDon = orders.Count();
            ViewBag.SoDonHoanThanh = orders.Count(d => d.TrangThai == "Hoàn thành");
            ViewBag.SoDonDangGiao = orders.Count(d => d.TrangThai == "Đang giao");
            ViewBag.SoDonBiHuy = orders.Count(d => d.TrangThai == "Đã hủy");

            // TongTien có thể là decimal? nên dùng cast (decimal?) rồi ?? 0
            ViewBag.TongTienDaMua = orders.Sum(o => (decimal?)o.TongTien) ?? 0m;

            // Đơn gần nhất (dòng đầu tiên sau khi OrderByDescending NgayDat)
            var donGanNhat = orders.FirstOrDefault();
            ViewBag.DonGanNhat = donGanNhat;

            // Trả về view với model chính là NguoiDung
            return View(dbUser);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult XacNhanDaNhanHang(int id)
        {
            var user = Session["kh"] as NguoiDung;
            if (user == null)
                return RedirectToAction("Login");

            // Lấy đơn hàng theo MaDH
            var order = db.DonHangs.Find(id);
            if (order == null || order.MaND != user.MaND)
                return HttpNotFound();

            // Chỉ cho xác nhận nếu đơn đang giao hoặc chờ xử lý/hoàn thành
            if (order.TrangThai == "Đang giao" || order.TrangThai == "Chờ xử lý")
            {
                // Khi khách xác nhận đã nhận hàng -> coi như đơn đã hoàn thành
                order.TrangThai = "Hoàn thành";
                db.SaveChanges();
            }

            return RedirectToAction("Profile");
        }
        // ========== LOGOUT ==========

        public ActionResult Logout()
        {
            Session["kh"] = null;
            return RedirectToAction("Index", "Home");
        }
        // =============== CẬP NHẬT THÔNG TIN ===============
        [HttpGet]
        public ActionResult EditProfile()
        {
            var sessionUser = Session["kh"] as NguoiDung;
            if (sessionUser == null)
            {
                return RedirectToAction("Login", new { returnUrl = Url.Action("EditProfile", "Account") });
            }

            var user = db.NguoiDungs.Find(sessionUser.MaND);
            if (user == null)
            {
                Session["kh"] = null;
                return RedirectToAction("Login");
            }

            return View(user); // View nhận model NguoiDung
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditProfile(NguoiDung model)
        {
            var sessionUser = Session["kh"] as NguoiDung;
            if (sessionUser == null)
            {
                return RedirectToAction("Login", new { returnUrl = Url.Action("EditProfile", "Account") });
            }

            // chỉ validate đơn giản vài trường
            if (string.IsNullOrWhiteSpace(model.HoTen))
            {
                ModelState.AddModelError("HoTen", "Họ tên không được để trống.");
            }
            if (string.IsNullOrWhiteSpace(model.Email))
            {
                ModelState.AddModelError("Email", "Email không được để trống.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // lấy user thật trong DB
            var user = db.NguoiDungs.Find(sessionUser.MaND);
            if (user == null)
            {
                Session["kh"] = null;
                return RedirectToAction("Login");
            }

            // chỉ cho sửa những thông tin cơ bản, không sửa VaiTro, TenDangNhap, MatKhau...
            user.HoTen = model.HoTen;
            user.Email = model.Email;
            user.SoDienThoai = model.SoDienThoai;
            user.DiaChi = model.DiaChi;

            db.SaveChanges();

            // update lại Session
            Session["kh"] = user;

            TempData["ProfileUpdated"] = "Cập nhật thông tin thành công.";
            return RedirectToAction("Profile");
        }
    }
}
