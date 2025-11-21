using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebsiteShopQuanAo.Models
{
    public class CartItem
    {
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public string Hinh { get; set; }

        public string MaMau { get; set; }
        public string TenMau { get; set; }

        public string MaSize { get; set; }
        public string TenSize { get; set; }

        public int SoLuong { get; set; }
        public decimal Gia { get; set; }

        public decimal ThanhTien => SoLuong * Gia;
    }
}