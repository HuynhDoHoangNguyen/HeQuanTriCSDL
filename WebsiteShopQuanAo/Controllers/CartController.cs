using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using WebsiteShopQuanAo.Models;

namespace WebsiteShopQuanAo.Controllers
{
    public class CartController : Controller
    {
        QL_ShopQuanAoNuEntities db = new QL_ShopQuanAoNuEntities();

        // ===================== GIỎ HÀNG ===========================
        private List<CartItem> GetCart()
        {
            var cart = Session["CART"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["CART"] = cart;
            }
            return cart;
        }

        private void SaveCart(List<CartItem> cart)
        {
            Session["CART"] = cart;
        }


        // ===================== PAYMENT METHODS ===========================
        private List<SelectListItem> GetPaymentMethods()
        {
            return new List<SelectListItem>
            {
                new SelectListItem{ Value="COD", Text="Thanh toán khi nhận hàng (COD)" },
                new SelectListItem{ Value="BANK", Text="Chuyển khoản ngân hàng" }
            };
        }


        // ===================== ADD TO CART ===========================
        [HttpPost]
        public ActionResult AddToCart(string masp, string mamau, string masize, int qty)
        {
            var ct = db.CHI_TIET_SP
                .FirstOrDefault(x => x.MASP == masp && x.MAMAU == mamau && x.MASIZE == masize);

            if (ct == null)
            {
                TempData["err"] = "Sản phẩm không tồn tại!";
                return RedirectToAction("Details", "Product", new { id = masp });
            }

            if (qty > ct.SOLUONGTON)
            {
                TempData["err"] = $"Chỉ còn {ct.SOLUONGTON} sản phẩm!";
                return RedirectToAction("Details", "Product", new { id = masp });
            }

            var cart = GetCart();
            var existing = cart.FirstOrDefault(x =>
                x.MaSP == masp && x.MaMau == mamau && x.MaSize == masize);

            if (existing == null)
            {
                cart.Add(new CartItem
                {
                    MaSP = masp,
                    TenSP = ct.SAN_PHAM.TENSP,
                    Hinh = ct.SAN_PHAM.HINH_ANH_SP.FirstOrDefault()?.TENHINHANH,
                    MaMau = mamau,
                    TenMau = ct.MAU_SAC.TENMAU,
                    MaSize = masize,
                    TenSize = ct.KICH_THUOC.TENSIZE,
                    Gia = ct.GIABAN ?? 0,
                    SoLuong = qty
                });
            }
            else
            {
                existing.SoLuong += qty;
            }

            SaveCart(cart);
            TempData["ok"] = "Đã thêm vào giỏ hàng!";

            return RedirectToAction("Details", "Product", new { id = masp });
        }


        // ===================== MINI CART ===========================
        public ActionResult MiniCart()
        {
            return PartialView("_MiniCart", GetCart());
        }


        // ===================== UPDATE QTY AJAX ===========================
        [HttpPost]
        public ActionResult UpdateQty(string masp, string mamau, string masize, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x =>
                x.MaSP == masp && x.MaMau == mamau && x.MaSize == masize);

            if (item == null)
                return Json(new { ok = false });

            var ct = db.CHI_TIET_SP.FirstOrDefault(x =>
                x.MASP == masp && x.MAMAU == mamau && x.MASIZE == masize);

            int ton = (int)(ct?.SOLUONGTON ?? 0);

            if (quantity <= 0)
            {
                cart.Remove(item);
            }
            else
            {
                if (quantity > ton) quantity = ton;

                item.SoLuong = quantity;
                item.Gia = ct?.GIABAN ?? item.Gia;
            }

            SaveCart(cart);

            return Json(new
            {
                ok = true,
                lineTotal = item.ThanhTien,
                cartTotal = cart.Sum(x => x.ThanhTien),
                cartCount = cart.Sum(x => x.SoLuong)
            });
        }


        // ===================== REMOVE PRODUCT ===========================
        public ActionResult Remove(string masp, string mamau, string masize)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x =>
                x.MaSP == masp && x.MaMau == mamau && x.MaSize == masize);

            if (item != null)
                cart.Remove(item);

            SaveCart(cart);

            return RedirectToAction("Index");
        }


        public ActionResult Clear()
        {
            Session["CART"] = new List<CartItem>();
            TempData["ok"] = "Đã xóa giỏ hàng!";
            return RedirectToAction("Index");
        }


        // ===================== INDEX ===========================
        public ActionResult Index()
        {
            return View(GetCart());
        }


        // ===================== CHECKOUT GET ===========================
        public ActionResult Checkout()
        {
            var cart = GetCart();

            if (!cart.Any())
            {
                TempData["err"] = "Giỏ hàng trống!";
                return RedirectToAction("Index");
            }

            CheckoutVM vm = new CheckoutVM
            {
                Cart = cart,
                PaymentMethods = GetPaymentMethods()
            };

            return View(vm);
        }


        // ===================== CHECKOUT POST + TRANSACTION ===========================
        [HttpPost]
        public ActionResult Checkout(CheckoutVM model)
        {
            model.Cart = GetCart();
            model.PaymentMethods = GetPaymentMethods();

            if (!ModelState.IsValid)
                return View(model);

            if (!model.Cart.Any())
            {
                TempData["err"] = "Giỏ hàng trống!";
                return RedirectToAction("Index");
            }

            using (var trans = db.Database.BeginTransaction())
            {
                try
                {
                    // ================== 1) TẠO KHÁCH HÀNG BẰNG SP ==================
                    string maKH = db.Database.SqlQuery<string>(
                        "EXEC SP_ThemKhachHang @DiaChi, @Email, @HoTen, @SDT",
                        new SqlParameter("@DiaChi", model.DiaChi),
                        new SqlParameter("@Email", (object)model.Email ?? DBNull.Value),
                        new SqlParameter("@HoTen", model.TenKH),
                        new SqlParameter("@SDT", model.SDT)
                    ).FirstOrDefault();

                    if (string.IsNullOrEmpty(maKH))
                    {
                        trans.Rollback();
                        TempData["err"] = "Không thể tạo khách hàng!";
                        return View(model);
                    }


                    // ================== 2) TẠO ĐƠN HÀNG BẰNG SP ==================
                    string maDH = db.Database.SqlQuery<string>(
                        "EXEC SP_TaoDonHang @DiaChiGiao, @HinhThucTT, @MaKH",
                        new SqlParameter("@DiaChiGiao", model.DiaChi),
                        new SqlParameter("@HinhThucTT", model.PaymentMethod),
                        new SqlParameter("@MaKH", maKH)
                    ).FirstOrDefault();

                    if (string.IsNullOrEmpty(maDH))
                    {
                        trans.Rollback();
                        TempData["err"] = "Không thể tạo đơn hàng!";
                        return View(model);
                    }


                    // ================== 3) THÊM CHI TIẾT ĐƠN HÀNG ==================
                    foreach (var item in model.Cart)
                    {
                        db.Database.ExecuteSqlCommand(
                            "EXEC SP_ThemCTDonHang @MaDH, @MaSP, @Mau, @Size, @SL",
                            new SqlParameter("@MaDH", maDH),
                            new SqlParameter("@MaSP", item.MaSP),
                            new SqlParameter("@Mau", item.MaMau),
                            new SqlParameter("@Size", item.MaSize),
                            new SqlParameter("@SL", item.SoLuong)
                        );

                        // Trừ tồn kho
                        db.Database.ExecuteSqlCommand(
                            @"UPDATE CHI_TIET_SP
                      SET SOLUONGTON = SOLUONGTON - @SL
                      WHERE MASP = @SP AND MAMAU = @Mau AND MASIZE = @Size",
                            new SqlParameter("@SL", item.SoLuong),
                            new SqlParameter("@SP", item.MaSP),
                            new SqlParameter("@Mau", item.MaMau),
                            new SqlParameter("@Size", item.MaSize)
                        );
                    }


                    // ================== 4) COMMIT ==================
                    trans.Commit();

                    Session["CART"] = new List<CartItem>();
                    TempData["ok"] = "Đặt hàng thành công!";

                    return RedirectToAction("Success");
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    TempData["err"] = "Lỗi đặt hàng: " + ex.Message;
                    return View(model);
                }
            }
        }



        // ===================== SUCCESS PAGE ===========================
        public ActionResult Success()
        {
            return View();
        }
    }
}
