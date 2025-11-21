using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;

namespace WebsiteShopQuanAo.Models
{
    public class ProductController : Controller
    {
        private QL_ShopQuanAoNuEntities db = new QL_ShopQuanAoNuEntities();

        // GET: Product
        public ActionResult Index( string madm, string keyword, decimal? priceMin, decimal? priceMax, int page = 1, int pageSize = 9)
        {
            var query = db.SAN_PHAM
                          .Include(s => s.HINH_ANH_SP)
                          .Include(s => s.CHI_TIET_SP)
                          .Where(s => s.TRANGTHAI == true);
            // 1) Lọc theo danh mục
            if (!string.IsNullOrEmpty(madm))
            {
                query = query.Where(s => s.MADM == madm);
            }
            // 2) Lọc theo từ khóa
            if (!string.IsNullOrEmpty(keyword))
            {
                keyword = keyword.Trim();
                query = query.Where(s => s.TENSP.Contains(keyword));
            }

            // 3) Lọc theo Giá MIN/MAX từ CHI_TIET_SP
            if (priceMin != null)
            {
                query = query.Where(s => s.CHI_TIET_SP.Min(x => x.GIABAN) >= priceMin);
            }

            if (priceMax != null)
            {
                query = query.Where(s => s.CHI_TIET_SP.Min(x => x.GIABAN) <= priceMax);
            }



            
            int total = query.Count();
            var sanpham = query
                .OrderBy(s => s.TENSP)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

        
            // 5) Build view model
            var vm = new ProductListVM
            {
                SanPham = sanpham,
                DanhMuc = db.DANH_MUC.Where(x => x.TRANGTHAI == true).ToList(),

                Total = total,
                Page = page,
                PageSize = pageSize,

                Keyword = keyword,
                MaDM = madm,
                PriceMin = priceMin,
                PriceMax = priceMax

            };
            return View(vm);
        }


        public ActionResult Details(string id)
        {
            if (id == null) return HttpNotFound();

            var sp = db.SAN_PHAM.Find(id);
            if (sp == null) return HttpNotFound();

            var ct = db.CHI_TIET_SP.Where(x => x.MASP == id).ToList();

            // LẤY MÃ MÀU – MÃ SIZE RA TRƯỚC (LIST<string>)
            var listMaMau = ct.Select(x => x.MAMAU).Distinct().ToList();
            var listMaSize = ct.Select(x => x.MASIZE).Distinct().ToList();

            var vm = new ProductDetailVM
            {
                SanPham = sp,
                HinhAnh = db.HINH_ANH_SP.Where(x => x.MASP == id).ToList(),
                ChiTietSP = ct,

                // SỬA ĐÚNG — EF CHẤP NHẬN
                MauSac = db.MAU_SAC.Where(m => listMaMau.Contains(m.MAMAU)).ToList(),
                Size = db.KICH_THUOC.Where(s => listMaSize.Contains(s.MASIZE)).ToList(),

                GiaBanMin = ct.Where(x => x.GIABAN != null).Min(x => x.GIABAN) ?? 0,
                TongTon = ct.Sum(x => x.SOLUONGTON ?? 0),

                Related = db.SAN_PHAM
                             .Where(x => x.MADM == sp.MADM && x.MASP != sp.MASP)
                             .Take(4)
                             .ToList()
            };

            return View(vm);
        }



        // GET: Product/Create
        public ActionResult Create()
        {
            ViewBag.MADM = new SelectList(db.DANH_MUC, "MADM", "TENDM");
            return View();
        }

        // POST: Product/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MASP,TENSP,MADM,MOTA,SOLUONGTON,TRANGTHAI")] SAN_PHAM sAN_PHAM)
        {
            if (ModelState.IsValid)
            {
                db.SAN_PHAM.Add(sAN_PHAM);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.MADM = new SelectList(db.DANH_MUC, "MADM", "TENDM", sAN_PHAM.MADM);
            return View(sAN_PHAM);
        }

        // GET: Product/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SAN_PHAM sAN_PHAM = db.SAN_PHAM.Find(id);
            if (sAN_PHAM == null)
            {
                return HttpNotFound();
            }
            ViewBag.MADM = new SelectList(db.DANH_MUC, "MADM", "TENDM", sAN_PHAM.MADM);
            return View(sAN_PHAM);
        }

        // POST: Product/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MASP,TENSP,MADM,MOTA,SOLUONGTON,TRANGTHAI")] SAN_PHAM sAN_PHAM)
        {
            if (ModelState.IsValid)
            {
                db.Entry(sAN_PHAM).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.MADM = new SelectList(db.DANH_MUC, "MADM", "TENDM", sAN_PHAM.MADM);
            return View(sAN_PHAM);
        }

        // GET: Product/Delete/5
        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SAN_PHAM sAN_PHAM = db.SAN_PHAM.Find(id);
            if (sAN_PHAM == null)
            {
                return HttpNotFound();
            }
            return View(sAN_PHAM);
        }

        // POST: Product/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            SAN_PHAM sAN_PHAM = db.SAN_PHAM.Find(id);
            db.SAN_PHAM.Remove(sAN_PHAM);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
