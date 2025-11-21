using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebsiteShopQuanAo.Models
{
    public class CheckoutVM
    {
        public List<CartItem> Cart { get; set; }

        [Required(ErrorMessage = "Nhập tên khách hàng")]
        public string TenKH { get; set; }

        [Required(ErrorMessage = "Nhập SĐT")]
        public string SDT { get; set; }

        public string Email { get; set; }

        [Required(ErrorMessage = "Nhập địa chỉ giao hàng")]
        public string DiaChi { get; set; }

        [Required(ErrorMessage = "Chọn phương thức thanh toán")]
        public string PaymentMethod { get; set; }

        public List<SelectListItem> PaymentMethods { get; set; }
    }
}