using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MotorShop.Models;

namespace MotorShop.Controllers
{
    public class SanPhamController : Controller
    {
        MotorShopEntities db = new MotorShopEntities();
        public ActionResult ChiTiet(int id)
        {
            var sp = (from s in db.SanPhams
                      join dm in db.DanhMucs on s.MaDM equals dm.MaDM
                      join h in db.HangXes on s.MaHang equals h.MaHang
                      join ts in db.ThongSoKTs on s.MaSP equals ts.MaSP into tsJoin
                      from ts in tsJoin.DefaultIfEmpty()
                      where s.MaSP == id
                      select new SanPhamChiTietVM
                      {
                          MaSP = s.MaSP,
                          TenSP = s.TenSP,
                          Gia = (decimal)(s.Gia ?? 0),
                          MoTa = s.MoTa,
                          TrangThai = s.TrangThai,
                          TenHang = h.TenHang,
                          TenDM = dm.TenDM,

                          DongXe = ts != null ? ts.DongXe : null,
                          DungTich = ts != null ? ts.DungTich : null,
                          CongSuat = ts != null ? ts.CongSuat : null,
                          MoMenXoan = ts != null ? ts.MoMenXoan : null,
                          HopSo = ts != null ? ts.HopSo : null,
                          TrongLuong = ts != null ? ts.TrongLuong : null,
                          BaoHanh = ts != null ? ts.BaoHanh : null
                      }).FirstOrDefault();

            if (sp == null)
                return HttpNotFound();

            // Lấy list hình ảnh
            sp.HinhAnhList = db.HinhAnhSanPhams
                               .Where(x => x.MaSP == id)
                               .Select(x => x.DuongDan)
                               .ToList();

            // Nếu chưa có bảng HinhAnhSanPham thì fallback dùng HinhAnh gốc của SanPham
            if (!sp.HinhAnhList.Any())
            {
                var hinhGoc = db.SanPhams.Where(s => s.MaSP == id)
                                         .Select(s => s.HinhAnh)
                                         .FirstOrDefault();
                if (!string.IsNullOrEmpty(hinhGoc))
                    sp.HinhAnhList.Add(hinhGoc);
            }

            return View(sp);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GuiDanhGia(int MaSP, int SoSao, string NhanXet)
        {
            var user = Session["kh"] as NguoiDung;
            if (user == null)
            {
                // Bắt đăng nhập rồi quay lại trang chi tiết
                return RedirectToAction(
                    "Login",
                    "Account",
                    new { returnUrl = Url.Action("ChiTiet", "SanPham", new { id = MaSP }) }
                );
            }

            if (SoSao < 1 || SoSao > 5 || string.IsNullOrWhiteSpace(NhanXet))
            {
                TempData["ReviewError"] = "Vui lòng chọn số sao và nhập nội dung đánh giá/khiếu nại.";
                return RedirectToAction("ChiTiet", "SanPham", new { id = MaSP });
            }

            var dg = new DanhGia
            {
                MaSP = MaSP,
                MaND = user.MaND,
                SoSao = SoSao,
                NhanXet = NhanXet,
                NgayDanhGia = DateTime.Now
            };

            db.DanhGias.Add(dg);
            db.SaveChanges();

            TempData["ReviewSuccess"] = "Đã gửi đánh giá/khiếu nại, quản trị viên sẽ xem trong mục Quản lý khiếu nại.";
            return RedirectToAction("ChiTiet", "SanPham", new { id = MaSP });
        }



    }
}