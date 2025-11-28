using MotorShop.Models;
using System;
using System.Collections.Generic;
using System.Data.Common.CommandTrees.ExpressionBuilder;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;


namespace MotorShop.Controllers
{
    public class AdminController : Controller
    {
        // Đúng với EDMX của bạn
        private MotorShopEntities db = new MotorShopEntities();

        // CHỈ ADMIN MỚI VÀO ĐƯỢC
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // Gọi BaseController trước để set ViewBag (CartCount, CurrentUser, ...)
            base.OnActionExecuting(filterContext);

            var user = Session["kh"] as NguoiDung;

            // Chưa đăng nhập hoặc không phải Admin thì đá về trang Login
            if (user == null || user.VaiTro != "Admin")
            {
                filterContext.Result = new RedirectToRouteResult(
                    new System.Web.Routing.RouteValueDictionary(
                        new
                        {
                            controller = "Account",   // đổi đúng tên controller login của bạn (TaiKhoan / Account)
                            action = "Login",
                            returnUrl = filterContext.HttpContext.Request.RawUrl
                        }
                    )
                );
            }
        }
        public ActionResult ChiTietDonHang(int id)
        {
            ViewBag.Title = "Chi tiết đơn hàng";
            ViewBag.ActiveMenu = "DonHang";

            // Lấy đơn hàng + thông tin khách
            var dh = db.DonHangs
                       .Include(d => d.NguoiDung)
                       .FirstOrDefault(d => d.MaDH == id);

            if (dh == null)
                return HttpNotFound();

            // Lấy danh sách chi tiết + sản phẩm
            var ct = db.ChiTietDonHangs
                       .Include(c => c.SanPham)
                       .Where(c => c.MaDH == id)
                       .ToList();

            var model = new AdminOrderDetailVM
            {
                DonHang = dh,
                ChiTiet = ct
            };

            return View(model);
        }


        public ActionResult Dashboard()
        {
            ViewBag.Title = "Dashboard quản trị";
            ViewBag.ActiveMenu = "Dashboard";

            var model = new AdminDashboardVM
            {
                TinChoDuyet = db.DonHangs.Count(d => d.TrangThai == "Chờ xử lý"),
                SoNguoiDung = db.NguoiDungs.Count(),
                TongSanPham = db.SanPhams.Count()
            };

            // ===== LẤY DOANH THU 7 NGÀY TỪ FUNCTION SQL =====
            var ds = db.Database.SqlQuery<DoanhThuNgayVM>(
                "SELECT Ngay, DoanhThu FROM dbo.fn_DoanhThu7NgayGanNhat()"
            ).ToList();

            foreach (var item in ds)
            {
                model.LabelsNgay.Add(item.Ngay.ToString("dd/MM"));
                model.DoanhThuNgay.Add(item.DoanhThu);
            }

            return View(model);
        }

        public ActionResult QuanLyDonHang()
        {
            ViewBag.Title = "Quản lý đơn hàng";
            ViewBag.ActiveMenu = "DonHang";

            var ds = db.DonHangs
                       .OrderByDescending(d => d.NgayDat)
                       .ToList();

            return View(ds);
        }

        public ActionResult QuanLyNguoiDung()
        {
            ViewBag.Title = "Quản lý người dùng";
            ViewBag.ActiveMenu = "NguoiDung";

            var ds = db.NguoiDungs.ToList();
            return View(ds);
        }

        // GET: /Admin/ThemNguoiDung
        [HttpGet]
        public ActionResult ThemNguoiDung()
        {
            ViewBag.Title = "Thêm người dùng";
            ViewBag.ActiveMenu = "NguoiDung";

            return View();
        }

        // POST: /Admin/ThemNguoiDung
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThemNguoiDung(NguoiDung model, string MatKhau)
        {
            ViewBag.ActiveMenu = "NguoiDung";

            if (ModelState.IsValid)
            {
                // TODO: có thể kiểm tra trùng tên đăng nhập
                // if (db.NguoiDungs.Any(x => x.TenDangNhap == model.TenDangNhap)) ...

                model.MatKhau = MatKhau; // demo: lưu plain text
                                         // Thực tế nên hash mật khẩu

                db.NguoiDungs.Add(model);
                db.SaveChanges();

                return RedirectToAction("QuanLyNguoiDung");
            }

            return View(model);
        }

        // POST: /Admin/XoaNguoiDung/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult XoaNguoiDung(int id)
        {
            var u = db.NguoiDungs.Find(id);
            if (u == null)
                return HttpNotFound();

            // Có thể chặn xóa chính tài khoản admin đang đăng nhập
            // var current = Session["admin"] as NguoiDung;
            // if (current != null && current.MaND == u.MaND) ...

            db.NguoiDungs.Remove(u);
            db.SaveChanges();

            return RedirectToAction("QuanLyNguoiDung");
        }

        public ActionResult LoaiSanPham()
        {
            ViewBag.Title = "Loại sản phẩm";
            ViewBag.ActiveMenu = "LoaiSanPham";

            var ds = db.DanhMucs
                       .Select(dm => new LoaiSanPhamVM
                       {
                           MaDM = dm.MaDM,
                           TenDM = dm.TenDM,
                           SoSanPham = dm.SanPhams.Count()
                       })
                       .OrderBy(x => x.TenDM)
                       .ToList();

            return View(ds);
        }
        public ActionResult QuanLySanPham()
        {
            ViewBag.Title = "Quản lý sản phẩm";
            ViewBag.ActiveMenu = "SanPham";

            var ds = db.SanPhams
                       .Include(s => s.DanhMuc)
                       .Include(s => s.HangXe)
                       .OrderByDescending(s => s.MaSP)
                       .ToList();

            return View(ds);
        }

        // GET: Thêm sản phẩm
        public ActionResult ThemSanPham()
        {
            ViewBag.Title = "Đăng tin sản phẩm";
            ViewBag.ActiveMenu = "SanPham";

            ViewBag.MaDM = new SelectList(db.DanhMucs.OrderBy(d => d.TenDM), "MaDM", "TenDM");
            ViewBag.MaHang = new SelectList(db.HangXes.OrderBy(h => h.TenHang), "MaHang", "TenHang");
            ViewBag.MaKM = new SelectList(db.KhuyenMais.OrderBy(k => k.TenKM), "MaKM", "TenKM");

            return View(new AdminProductVM { TrangThai = "Còn hàng" });
        }

        // POST: Thêm sản phẩm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThemSanPham(AdminProductVM model,
                                       HttpPostedFileBase AnhBia,
                                       IEnumerable<HttpPostedFileBase> AnhChiTiet)
        {
            ViewBag.MaDM = new SelectList(db.DanhMucs.OrderBy(d => d.TenDM), "MaDM", "TenDM", model.MaDM);
            ViewBag.MaHang = new SelectList(db.HangXes.OrderBy(h => h.TenHang), "MaHang", "TenHang", model.MaHang);
            ViewBag.MaKM = new SelectList(db.KhuyenMais.OrderBy(k => k.TenKM), "MaKM", "TenKM", model.MaKM);

            if (!ModelState.IsValid)
                return View(model);

            // Tạo entity SanPham
            var sp = new SanPham
            {
                TenSP = model.TenSP,
                MaDM = model.MaDM,
                MaHang = model.MaHang,
                MaKM = model.MaKM,
                Gia = model.Gia ?? 0,
                SoLuongTon = model.SoLuongTon ?? 0,
                TrangThai = string.IsNullOrEmpty(model.TrangThai) ? "Còn hàng" : model.TrangThai,
                MoTa = model.MoTa
            };

            // Lưu ảnh bìa
            if (AnhBia != null && AnhBia.ContentLength > 0)
            {
                var fileName = Path.GetFileName(AnhBia.FileName);
                var path = Path.Combine(Server.MapPath("~/Content/Images"), fileName);
                AnhBia.SaveAs(path);
                sp.HinhAnh = fileName;
            }

            db.SanPhams.Add(sp);
            db.SaveChanges();    // để có MaSP

            // Lưu ảnh chi tiết
            if (AnhChiTiet != null)
            {
                foreach (var file in AnhChiTiet)
                {
                    if (file != null && file.ContentLength > 0)
                    {
                        var fileName = Path.GetFileName(file.FileName);
                        var path = Path.Combine(Server.MapPath("~/Content/Images"), fileName);
                        file.SaveAs(path);

                        db.HinhAnhSanPhams.Add(new HinhAnhSanPham
                        {
                            MaSP = sp.MaSP,
                            DuongDan = fileName
                        });
                    }
                }
                db.SaveChanges();
            }

            TempData["msg"] = "Thêm sản phẩm thành công.";
            return RedirectToAction("QuanLySanPham");
        }

        // GET: Sửa sản phẩm
        public ActionResult SuaSanPham(int id)
        {
            var sp = db.SanPhams.Find(id);
            if (sp == null) return HttpNotFound();

            ViewBag.Title = "Sửa sản phẩm";
            ViewBag.ActiveMenu = "SanPham";

            ViewBag.MaDM = new SelectList(db.DanhMucs.OrderBy(d => d.TenDM), "MaDM", "TenDM", sp.MaDM);
            ViewBag.MaHang = new SelectList(db.HangXes.OrderBy(h => h.TenHang), "MaHang", "TenHang", sp.MaHang);
            ViewBag.MaKM = new SelectList(db.KhuyenMais.OrderBy(k => k.TenKM), "MaKM", "TenKM", sp.MaKM);

            var model = new AdminProductVM
            {
                MaSP = sp.MaSP,
                TenSP = sp.TenSP,
                MaDM = sp.MaDM,
                MaHang = sp.MaHang,
                MaKM = sp.MaKM,
                Gia = sp.Gia,
                SoLuongTon = sp.SoLuongTon,
                TrangThai = sp.TrangThai,
                MoTa = sp.MoTa,
                HinhAnh = sp.HinhAnh
            };

            return View(model);
        }

        // POST: Sửa sản phẩm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SuaSanPham(AdminProductVM model, HttpPostedFileBase AnhBia)
        {
            ViewBag.MaDM = new SelectList(db.DanhMucs.OrderBy(d => d.TenDM), "MaDM", "TenDM", model.MaDM);
            ViewBag.MaHang = new SelectList(db.HangXes.OrderBy(h => h.TenHang), "MaHang", "TenHang", model.MaHang);
            ViewBag.MaKM = new SelectList(db.KhuyenMais.OrderBy(k => k.TenKM), "MaKM", "TenKM", model.MaKM);

            if (!ModelState.IsValid)
                return View(model);

            var sp = db.SanPhams.Find(model.MaSP);
            if (sp == null) return HttpNotFound();

            sp.TenSP = model.TenSP;
            sp.MaDM = model.MaDM;
            sp.MaHang = model.MaHang;
            sp.MaKM = model.MaKM;
            sp.Gia = model.Gia ?? 0;
            sp.SoLuongTon = model.SoLuongTon ?? 0;
            sp.TrangThai = model.TrangThai;
            sp.MoTa = model.MoTa;

            if (AnhBia != null && AnhBia.ContentLength > 0)
            {
                var fileName = Path.GetFileName(AnhBia.FileName);
                var path = Path.Combine(Server.MapPath("~/Content/Images"), fileName);
                AnhBia.SaveAs(path);
                sp.HinhAnh = fileName;
            }

            db.SaveChanges();
            TempData["msg"] = "Cập nhật sản phẩm thành công.";
            return RedirectToAction("QuanLySanPham");
        }

        // GET: Xác nhận xóa
        public ActionResult XoaSanPham(int id)
        {
            var sp = db.SanPhams.Find(id);
            if (sp == null) return HttpNotFound();

            ViewBag.Title = "Xóa sản phẩm";
            ViewBag.ActiveMenu = "SanPham";

            return View(sp);
        }

        // POST: Xóa
        [HttpPost, ActionName("XoaSanPham")]
        [ValidateAntiForgeryToken]
        public ActionResult XacNhanXoaSanPham(int id)
        {
            var sp = db.SanPhams.Find(id);
            if (sp == null) return HttpNotFound();

            // xóa luôn chi tiết & hình ảnh liên quan
            var cts = db.ChiTietDonHangs.Where(c => c.MaSP == id).ToList();
            foreach (var ct in cts)
            {
                db.ChiTietDonHangs.Remove(ct);
            }

            var imgs = db.HinhAnhSanPhams.Where(h => h.MaSP == id).ToList();
            foreach (var img in imgs)
            {
                db.HinhAnhSanPhams.Remove(img);
            }

            db.SanPhams.Remove(sp);
            db.SaveChanges();

            TempData["msg"] = "Đã xóa sản phẩm.";
            return RedirectToAction("QuanLySanPham");
        }

        public ActionResult QuanLyKhieuNai()
        {
            ViewBag.Title = "Quản lý khiếu nại";
            ViewBag.ActiveMenu = "KhieuNai";

            var ds = db.DanhGias
                       .OrderByDescending(g => g.NgayDanhGia)
                       .Select(g => new KhieuNaiAdminVM
                       {
                           MaDanhGia = g.MaDanhGia,
                           TenKhach = g.NguoiDung.HoTen,
                           TenSanPham = g.SanPham.TenSP,
                           SoSao = g.SoSao,
                           NhanXet = g.NhanXet,
                           NgayDanhGia = g.NgayDanhGia
                       })
                       .ToList();

            return View(ds);  // truyền vào QuanLyKhieuNai.cshtml
        }





        public ActionResult TinNhanHoTro()
        {
            ViewBag.Title = "Tin nhắn / Hỗ trợ";
            ViewBag.ActiveMenu = "TinNhan";

            var ds = db.DonHangs
                       .Where(d => d.GhiChu != null && d.GhiChu != "")
                       .OrderByDescending(d => d.NgayDat)
                       .Select(d => new HoTroAdminVM
                       {
                           MaDH = d.MaDH,
                           TenKhach = d.TenNguoiNhan,
                           Email = d.NguoiDung.Email,
                           GhiChu = d.GhiChu,
                           TrangThai = d.TrangThai,
                           NgayGui = d.NgayDat
                       })
                       .ToList();

            return View(ds);
        }
        public ActionResult XacNhanDaGiao(int id)   // id = MaDH
        {
            // DbContext của bạn, ví dụ:
            using (var db = new MotorShopEntities())
            {
                var dh = db.DonHangs.Find(id);
                if (dh == null)
                    return HttpNotFound();

                // Chỉ xử lý khi đơn chưa hoàn thành/hủy
                if (dh.TrangThai == "Chờ xử lý" || dh.TrangThai == "Đang giao")
                {
                    dh.TrangThai = "Đã hoàn thành";   // đổi trạng thái
                                                      // Nếu có cột NgayGiao thì có thể set luôn:
                                                      // dh.NgayGiao = DateTime.Now;
                    db.SaveChanges();
                }
            }

            return RedirectToAction("QuanLyDonHang");
        }
        public ActionResult QuanLyChat()
        {
            ViewBag.Title = "Quản lý chat khách hàng";
            ViewBag.ActiveMenu = "Chat";

            var ds = db.ChatMessages
              .GroupBy(m => m.MaND)
              .ToList()                           // quan trọng
              .Select(g => new AdminChatUserVM
              {
                  MaND = g.Key,
                  TenKhach = g.Max(x => x.NguoiDung.HoTen),
                  Email = g.Max(x => x.NguoiDung.Email),
                  TinCuoi = g.Max(x => x.ThoiGian)
              })
              .OrderByDescending(x => x.TinCuoi)
              .ToList();

            return View(ds);
        }
        [HttpGet]
        public ActionResult ChatVoiKhach(int id)   // <-- dùng int id
        {
            var kh = db.NguoiDungs.Find(id);
            if (kh == null) return HttpNotFound();

            ViewBag.MaND = id; // vẫn truyền MaND sang View để JS dùng
            ViewBag.TenKhach = string.IsNullOrWhiteSpace(kh.HoTen)
                ? kh.TenDangNhap
                : kh.HoTen;

            return View();
        }
        [HttpGet]
        public JsonResult GetMessagesAdmin(int maNd)
        {
            var admin = Session["kh"] as NguoiDung;
            if (admin == null || admin.VaiTro != "Admin")
            {
                return Json(new { ok = false, error = "not_admin" }, JsonRequestBehavior.AllowGet);
            }

            // Lấy tin của khách maNd
            var list = db.ChatMessages
                         .Where(c => c.MaND == maNd)
                         .OrderBy(c => c.ThoiGian)
                         .ToList()                               // chuyển sang LINQ to Objects
                         .Select(c => new
                         {
                             maTin = c.MaTin,
                             noiDung = c.NoiDung,
                             laAdmin = c.LaAdmin,
                             thoiGian = c.ThoiGian.ToString("dd/MM/yyyy HH:mm")
                         })
                         .ToList();

            return Json(new { ok = true, data = list }, JsonRequestBehavior.AllowGet);
        }

        // Admin gửi tin cho khách
        [HttpPost]
        public JsonResult AdminSendMessage(int maNd, string message)
        {
            var admin = Session["kh"] as NguoiDung;
            if (admin == null || admin.VaiTro != "Admin")
            {
                return Json(new { ok = false, error = "not_admin" });
            }

            if (string.IsNullOrWhiteSpace(message))
            {
                return Json(new { ok = false, error = "empty" });
            }

            var chat = new ChatMessage
            {
                MaND = maNd,
                NoiDung = message,
                LaAdmin = true,
                ThoiGian = DateTime.Now
            };

            db.ChatMessages.Add(chat);
            db.SaveChanges();

            return Json(new { ok = true });
        }
    }
       

    


    }


