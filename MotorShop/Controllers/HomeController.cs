using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MotorShop.Models;

namespace MotorShop.Controllers
{
    public class HomeController : Controller
    {
        private MotorShopEntities db = new MotorShopEntities();

        public ActionResult Index()
        {
            // Sản phẩm mới nhất (đang có sẵn của bạn)
            var newest = db.SanPhams
                           .OrderByDescending(x => x.MaSP)
                           .Take(12)
                           .ToList();

            // Sản phẩm nổi bật: có khuyến mãi (MaKM != null), nếu ít quá → bổ sung bằng hàng bán/chấm điểm/giá cao
            var featured = db.SanPhams
                             .Where(x => x.MaKM != null)
                             .OrderByDescending(x => x.MaKM)
                             .Take(8)
                             .ToList();

            if (featured.Count < 8)
            {
                var boSung = db.SanPhams
                               .Where(x => x.MaKM == null)
                               .OrderByDescending(x => x.Gia) // hoặc .OrderByDescending(x => x.SoLuongTon)
                               .Take(8 - featured.Count)
                               .ToList();
                featured.AddRange(boSung);
            }

            ViewBag.Featured = featured;
            return View(newest); // Model của Index vẫn là danh sách “mới nhất”
        }
    }

}
