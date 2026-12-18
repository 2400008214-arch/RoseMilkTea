
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Trasua._1.Models;

namespace Trasua._1.Controllers
{
    public class CartController : Controller
    {
        private RoseEntities db = new RoseEntities();

        // Lay gio hang tu Session
        private List<CartItem> GetCart()
        {
            if (Session["Cart"] == null)
            {
                Session["Cart"] = new List<CartItem>();
            }

            return (List<CartItem>)Session["Cart"];
        }

        // Hien thi gio hang
        public ActionResult Index()
        {
            var cart = GetCart();
            return View(cart);
        }

        // Them san pham vao gio hang
        [HttpPost]
        public ActionResult Add(int id)
        {
            var product = db.Products.FirstOrDefault(p =>
                p.ProductId == id && p.IsActive == true);

            if (product == null)
            {
                return HttpNotFound();
            }

            var cart = GetCart();

            var item = cart.FirstOrDefault(p =>
                p.ProductId == id);

            if (item != null)
            {
                item.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    Price = product.Price,
                    ImageUrl = product.ImageUrl,
                    Quantity = 1
                });
            }

            Session["Cart"] = cart;

            return RedirectToAction("Index");
        }

        // Cap nhat so luong
        [HttpPost]
        public ActionResult Update(int id, int quantity)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(p =>
                p.ProductId == id);

            if (item != null)
            {
                if (quantity <= 0)
                {
                    cart.Remove(item);
                }
                else
                {
                    item.Quantity = quantity;
                }
            }

            Session["Cart"] = cart;

            return RedirectToAction("Index");
        }

        // Xoa san pham
        [HttpPost]
        public ActionResult Remove(int id)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(p =>
                p.ProductId == id);

            if (item != null)
            {
                cart.Remove(item);
            }

            Session["Cart"] = cart;

            return RedirectToAction("Index");
        }

        // Xoa toan bo gio hang
        [HttpPost]
        public ActionResult Clear()
        {
            Session["Cart"] = new List<CartItem>();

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
