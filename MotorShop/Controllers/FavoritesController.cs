using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.Mvc;
using MotorShop.Models;

namespace MotorShop.Controllers
{
    public class FavoritesController : BaseController
    {
        MotorShopEntities db = new MotorShopEntities();

        FavoritesVM Fav
        {
            get
            {
                var f = Session["fav"] as FavoritesVM;
                if (f == null)
                {
                    f = new FavoritesVM();
                    Session["fav"] = f;
                }
                return f;
            }
        }

        public ActionResult Index()
        {
            // Nếu muốn: chỉ người đã login mới xem yêu thích
            if (Session["kh"] == null)
            {
                var returnUrl = Url.Action("Index", "Favorites");
                return RedirectToAction("Login", "Account", new { returnUrl = returnUrl });
            }

            ViewBag.CartCount = (Session["cart"] as CartVM)?.TongSL ?? 0;
            ViewBag.FavCount = Fav.Count;
            return View(Fav);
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

            var sp = db.SanPhams.FirstOrDefault(x => x.MaSP == id);
            if (sp != null && !Fav.Contains(id))
            {
                Fav.Add(new FavoriteItemVM
                {
                    MaSP = sp.MaSP,
                    TenSP = sp.TenSP,
                    HinhAnh = sp.HinhAnh,
                    GiaBan = (decimal)(sp.Gia ?? 0),
                    TenHang = sp.HangXe?.TenHang,
                    TenDM = sp.DanhMuc?.TenDM
                });
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index");
        }

        public ActionResult Remove(int id, string returnUrl = null)
        {
            if (Session["kh"] == null)
            {
                if (string.IsNullOrEmpty(returnUrl))
                    returnUrl = Request.UrlReferrer?.ToString() ?? Url.Action("Index", "Favorites");

                return RedirectToAction("Login", "Account", new { returnUrl = returnUrl });
            }

            Fav.Remove(id);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index");
        }

        public ActionResult Clear(string returnUrl = null)
        {
            if (Session["kh"] == null)
            {
                if (string.IsNullOrEmpty(returnUrl))
                    returnUrl = Request.UrlReferrer?.ToString() ?? Url.Action("Index", "Favorites");

                return RedirectToAction("Login", "Account", new { returnUrl = returnUrl });
            }

            Fav.Clear();

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index");
        }
    }
}
