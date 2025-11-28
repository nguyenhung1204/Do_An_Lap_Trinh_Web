using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MotorShop.Models;

namespace MotorShop.Controllers
{
    public class BaseController : Controller
    {
        // Base dùng chung: set ViewBag cho mọi trang (cart, fav, user)
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var cart = Session["cart"] as CartVM;
            var fav = Session["fav"] as FavoritesVM;
            var kh = Session["kh"] as NguoiDung;

            ViewBag.CartCount = cart?.TongSL ?? 0;
            ViewBag.FavCount = fav?.Count ?? 0;
            ViewBag.CurrentUser = kh;

            base.OnActionExecuting(filterContext);
        }
    }
}
