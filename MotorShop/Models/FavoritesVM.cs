using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MotorShop.Models
{
    public class FavoriteItemVM
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public string HinhAnh { get; set; }
        public decimal GiaBan { get; set; }
        public string TenHang { get; set; }
        public string TenDM { get; set; }
    }
    public class FavoritesVM
    {
        public List<FavoriteItemVM> Items { get; set; } = new List<FavoriteItemVM>();
        public int Count => Items.Count;
        public bool Contains(int id) => Items.Any(x => x.MaSP == id);
        public void Add(FavoriteItemVM x) { if (!Contains(x.MaSP)) Items.Add(x); }
        public void Remove(int id) => Items.RemoveAll(x => x.MaSP == id);
        public void Clear() => Items.Clear();
    }
}