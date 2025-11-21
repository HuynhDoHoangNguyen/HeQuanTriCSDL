using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebsiteShopQuanAo.Models
{
    public class HomeIndexVM
    {
        public List<SAN_PHAM> SanPhamAll { get; set; }
        public List<SAN_PHAM> SanPhamBanChay { get; set; }
        public List<DANH_MUC> DanhMuc { get; set; }
    }
}