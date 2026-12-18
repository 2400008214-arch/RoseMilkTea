
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Trasua._1.Models;

namespace Trasua._1.Controllers
{
    public class OrdersController : Controller
    {
        private RoseEntities db = new RoseEntities();

        // Hien thi trang xac nhan dat hang
        public ActionResult Checkout()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var cart = Session["Cart"] as List<CartItem>;

            if (cart == null || cart.Count == 0)
            {
                return RedirectToAction("Index", "Cart");
            }

            return View(cart);
        }

        // Xac nhan dat hang va luu vao SQL
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout(FormCollection form)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var cart = Session["Cart"] as List<CartItem>;

            if (cart == null || cart.Count == 0)
            {
                return RedirectToAction("Index", "Cart");
            }

            int userId = Convert.ToInt32(Session["UserId"]);

            // Lay lai gia san pham tu SQL
            decimal totalAmount = 0;

            foreach (var item in cart)
            {
                var product = db.Products.FirstOrDefault(p =>
                    p.ProductId == item.ProductId &&
                    p.IsActive == true);

                if (product == null)
                {
                    return Content("Một sản phẩm trong giỏ hàng không còn kinh doanh.");
                }

                totalAmount += product.Price * item.Quantity;
            }

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    // Tao hoa don
                    var order = new Orders
                    {
                        UserId = userId,
                        OrderDate = DateTime.Now,
                        TotalAmount = totalAmount,
                        OrderStatus = "Cho xac nhan"
                    };

                    db.Orders.Add(order);
                    db.SaveChanges();

                    // Luu chi tiet hoa don
                    foreach (var item in cart)
                    {
                        var product = db.Products.FirstOrDefault(p =>
                            p.ProductId == item.ProductId &&
                            p.IsActive == true);

                        var detail = new OrderDetails
                        {
                            OrderId = order.OrderId,
                            ProductId = product.ProductId,
                            Quantity = item.Quantity,
                            UnitPrice = product.Price
                        };

                        db.OrderDetails.Add(detail);
                    }

                    db.SaveChanges();

                    transaction.Commit();

                    // Xoa gio hang sau khi dat hang thanh cong
                    Session["Cart"] = new List<CartItem>();

                    return RedirectToAction(
                        "Success",
                        new { id = order.OrderId }
                    );
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        // Trang dat hang thanh cong

        public ActionResult Success(int id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(Session["UserId"]);

            var order = db.Orders.FirstOrDefault(o =>
                o.OrderId == id && o.UserId == userId);

            if (order == null)
            {
                return HttpNotFound();
            }

            var details = (from d in db.OrderDetails
                           join p in db.Products
                           on d.ProductId equals p.ProductId
                           where d.OrderId == id
                           select new OrderLineViewModel
                           {
                               ProductName = p.ProductName,
                               ImageUrl = p.ImageUrl,
                               Quantity = d.Quantity,
                               UnitPrice = d.UnitPrice
                           }).ToList();

            var model = new OrderInvoiceViewModel
            {
                Order = order,
                Details = details
            };

            return View(model);
        }


        // Lich su hoa don cua khach hang
        public ActionResult MyOrders()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(Session["UserId"]);

            var orders = db.Orders
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return View(orders);
        }

        // Xem chi tiet hoa don
        public ActionResult Details(int id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(Session["UserId"]);

            var order = db.Orders.FirstOrDefault(o =>
                o.OrderId == id && o.UserId == userId);

            if (order == null)
            {
                return HttpNotFound();
            }

            var details = (from d in db.OrderDetails
                           join p in db.Products
                           on d.ProductId equals p.ProductId
                           where d.OrderId == id
                           select new OrderLineViewModel
                           {
                               ProductName = p.ProductName,
                               ImageUrl = p.ImageUrl,
                               Quantity = d.Quantity,
                               UnitPrice = d.UnitPrice
                           }).ToList();

            var model = new OrderInvoiceViewModel
            {
                Order = order,
                Details = details
            };

            return View(model);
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
