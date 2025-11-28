using MotorShop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MotorShop.Controllers
{
    public class ChatController : Controller
    {
        private MotorShopEntities db = new MotorShopEntities();

        // User lấy lịch sử chat của chính mình
        [HttpGet]
        public ActionResult GetMessages()
        {
            var user = Session["kh"] as NguoiDung;
            if (user == null)
            {
                return Json(new { ok = false, error = "not_login" },
                            JsonRequestBehavior.AllowGet);
            }

            // Lấy từ DB -> ToList() -> rồi mới format ToString
            var list = db.ChatMessages
                         .Where(c => c.MaND == user.MaND)
                         .OrderBy(c => c.ThoiGian)
                         .ToList()                      // CHỐT QUAN TRỌNG
                         .Select(c => new
                         {
                             maTin = c.MaTin,
                             noiDung = c.NoiDung,
                             laAdmin = c.LaAdmin,
                             thoiGian = c.ThoiGian.ToString("dd/MM/yyyy HH:mm")
                         })
                         .ToList();

            return Json(new { ok = true, data = list },
                        JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult SendMessage(string message)
        {
            var user = Session["kh"] as NguoiDung;
            if (user == null)
                return Json(new { ok = false, error = "not_login" });

            if (string.IsNullOrWhiteSpace(message))
                return Json(new { ok = false, error = "empty" });

            var m = new ChatMessage
            {
                MaND = user.MaND,
                NoiDung = message,
                LaAdmin = false,
                ThoiGian = DateTime.Now
            };

            db.ChatMessages.Add(m);
            db.SaveChanges();

            return Json(new { ok = true });
        }
    }
}