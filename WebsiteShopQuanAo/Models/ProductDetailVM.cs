using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebsiteShopQuanAo.Models
{
    public class ProductDetailVM
    {
        public SAN_PHAM SanPham { get; set; }
        public List<HINH_ANH_SP> HinhAnh { get; set; }

        public List<MAU_SAC> MauSac { get; set; }
        public List<KICH_THUOC> Size { get; set; }

        public string MauDangChon { get; set; }
        public string SizeDangChon { get; set; }

        public decimal GiaBanMin { get; set; }
        public int TongTon { get; set; }
        public List<CHI_TIET_SP> ChiTietSP { get; set; }

        public List<SAN_PHAM> Related { get; set; }
    }


}