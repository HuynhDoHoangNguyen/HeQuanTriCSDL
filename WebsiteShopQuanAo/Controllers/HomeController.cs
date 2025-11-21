using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebsiteShopQuanAo.Models;

namespace WebsiteShopQuanAo.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        private QL_ShopQuanAoNuEntities db = new QL_ShopQuanAoNuEntities();

        public ActionResult Index()
        {
            // 1. Lấy danh mục đang hoạt động
            var danhMuc = db.DANH_MUC
                            .Where(dm => dm.TRANGTHAI == true)
                            .OrderBy(dm => dm.TENDM)
                            .ToList();

            // 2. Lấy toàn bộ sản phẩm đang bán (kèm hình + chi tiết giá)
            var spAll = db.SAN_PHAM
                          .Where(sp => sp.TRANGTHAI == true)
                          .Include(sp => sp.HINH_ANH_SP)
                          .Include(sp => sp.CHI_TIET_SP)
                          .ToList();

            // 3. Lấy sản phẩm bán chạy: group theo MASP
            var topMaSP = db.CT_DON_HANG
                            .GroupBy(ct => ct.MASP)
                            .OrderByDescending(g => g.Sum(x => x.SOLUONG))
                            .Select(g => g.Key)      // chỉ lấy MASP
                            .Take(8)
                            .ToList();

            // 4. Lấy entity SAN_PHAM tương ứng topMaSP
            var spBanChay = spAll
                            .Where(sp => topMaSP.Contains(sp.MASP))
                            .ToList();

            // 5. Gộp vào ViewModel
            var vm = new HomeIndexVM
            {
                DanhMuc = danhMuc,
                SanPhamAll = spAll,
                SanPhamBanChay = spBanChay
            };

            return View(vm);
        }
    }
}