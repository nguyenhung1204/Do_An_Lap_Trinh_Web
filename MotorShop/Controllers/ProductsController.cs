using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MotorShop.Models;

namespace MotorShop.Controllers
{
    public class ProductsController : BaseController
    {
        private MotorShopEntities db = new MotorShopEntities();

        // Tính giá đã khuyến mãi nếu đang trong thời gian
        private decimal GiaSauKM(SanPham sp)
        {
            if (sp == null || sp.Gia == null) return 0m;
            var gia = (decimal)sp.Gia;

            if (sp.MaKM != null && sp.KhuyenMai != null)
            {
                var km = sp.KhuyenMai;
                var now = DateTime.Now;
                if (km.NgayBatDau <= now && now <= km.NgayKetThuc && km.PhanTramGiam != null)
                {
                    var p = (decimal)km.PhanTramGiam.Value;
                    gia = Math.Round(gia * (100m - p) / 100m, 0);
                }
            }
            return gia;
        }

        // /Products?q=&dm=&hang=&sort=&price=
        public ActionResult Index(string q = null, int? dm = null, int? hang = null, string sort = null, string price = null)
        {
            var sp = db.SanPhams.AsQueryable();
          
            if (!string.IsNullOrWhiteSpace(q)) sp = sp.Where(x => x.TenSP.Contains(q));
            if (dm.HasValue) sp = sp.Where(x => x.MaDM == dm.Value);
            if (hang.HasValue) sp = sp.Where(x => x.MaHang == hang.Value);

            if (!string.IsNullOrWhiteSpace(price))
            {
                switch (price)   // ví dụ theo mốc VND
                {
                    case "1": sp = sp.Where(x => (x.Gia ?? 0) <= 100_000_000); break;
                    case "2": sp = sp.Where(x => (x.Gia ?? 0) > 100_000_000 && (x.Gia ?? 0) <= 300_000_000); break;
                    case "3": sp = sp.Where(x => (x.Gia ?? 0) > 300_000_000 && (x.Gia ?? 0) <= 700_000_000); break;
                    case "4": sp = sp.Where(x => (x.Gia ?? 0) > 700_000_000); break;
                }
            }



            // sắp xếp
            // Mặc định: xe (không phải phụ kiện) hiển thị trước, phụ kiện sau
            const int accessoryCatId = 9; // ID danh mục phụ kiện trong DB

            switch (sort)
            {
                case "price_asc":
                    sp = sp.OrderBy(x => x.MaDM == accessoryCatId ? 1 : 0)
                           .ThenBy(x => x.Gia ?? 0);
                    break;

                case "price_desc":
                    sp = sp.OrderBy(x => x.MaDM == accessoryCatId ? 1 : 0)
                           .ThenByDescending(x => x.Gia ?? 0);
                    break;

                default:
                    sp = sp.OrderBy(x => x.MaDM == accessoryCatId ? 1 : 0)
                           .ThenBy(x => x.TenSP);
                    break;
            }

            var list = sp.Select(x => new ProductCardVM
            {
                MaSP = x.MaSP,
                TenSP = x.TenSP,
                GiaGoc = (decimal)(x.Gia ?? 0),
                PhanTramGiam = x.KhuyenMai.PhanTramGiam,
                TenDM = x.DanhMuc.TenDM,
                TenHang = x.HangXe.TenHang,
                HinhAnh = x.HinhAnh,
                ConHang = (x.SoLuongTon ?? 0) > 0,
                TrangThai = x.TrangThai
            }).ToList();

            // áp giá khuyến mãi
            foreach (var m in list)
            {
                var spRaw = db.SanPhams.First(s => s.MaSP == m.MaSP);
                m.GiaBan = GiaSauKM(spRaw);
            }

            ViewBag.DanhMuc = db.DanhMucs.OrderBy(x => x.TenDM).ToList();
            ViewBag.HangXe = db.HangXes.OrderBy(x => x.TenHang).ToList();
            ViewBag.CartCount = (Session["cart"] as CartVM)?.TongSL ?? 0;

            return View(list);
        }

        public ActionResult Details(int id)
        {
            var x = db.SanPhams.FirstOrDefault(p => p.MaSP == id);
            if (x == null) return HttpNotFound();

            var vm = new ProductCardVM
            {
                MaSP = x.MaSP,
                TenSP = x.TenSP,
                GiaGoc = (decimal)(x.Gia ?? 0),
                GiaBan = GiaSauKM(x),
                PhanTramGiam = x.KhuyenMai?.PhanTramGiam,
                TenDM = x.DanhMuc?.TenDM,
                TenHang = x.HangXe?.TenHang,
                HinhAnh = x.HinhAnh,
                ConHang = (x.SoLuongTon ?? 0) > 0,
                TrangThai = x.TrangThai
            };

            ViewBag.ThongSo = db.ThongSoKTs.Where(t => t.MaSP == id).ToList();
            ViewBag.CartCount = (Session["cart"] as CartVM)?.TongSL ?? 0;
            return View(vm);
        }
       
    }
}