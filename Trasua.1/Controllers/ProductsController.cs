
using System.Linq;
using System.Web.Mvc;
using Trasua._1.Models;

namespace Trasua._1.Controllers
{
    public class ProductsController : Controller
    {
        private RoseEntities db = new RoseEntities();

        // Danh sach san pham
        public ActionResult Index()
        {
            var products = db.Products
                .Where(p => p.IsActive == true)
                .ToList();

            return View(products);
        }

        // Xem chi tiet san pham
        public ActionResult Details(int id)
        {
            var product = db.Products.FirstOrDefault(p =>
                p.ProductId == id && p.IsActive == true);

            if (product == null)
            {
                return HttpNotFound();
            }

            return View(product);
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
