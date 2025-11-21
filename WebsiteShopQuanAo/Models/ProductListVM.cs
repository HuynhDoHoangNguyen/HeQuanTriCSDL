using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebsiteShopQuanAo.Models
{
    public class ProductListVM
    {

        public List<DANH_MUC> DanhMuc = new List<DANH_MUC>();
        public List<SAN_PHAM> SanPham = new List<SAN_PHAM>();

        public int Total { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }

        public string MaDM { get; set; }
        public string Keyword { get; set; }

        public decimal? PriceMin { get; set; }
        public decimal? PriceMax { get; set; }



    }
}