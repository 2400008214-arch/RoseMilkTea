
using System.Collections.Generic;

namespace Trasua._1.Models
{
    public class OrderLineViewModel
    {
        public string ProductName { get; set; }

        public string ImageUrl { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal Total
        {
            get { return Quantity * UnitPrice; }
        }
    }

    public class OrderInvoiceViewModel
    {
        public Orders Order { get; set; }

        public List<OrderLineViewModel> Details { get; set; }
    }
}

