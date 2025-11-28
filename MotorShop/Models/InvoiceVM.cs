using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MotorShop.Models
{
    public class InvoiceVM
    {
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerAddress { get; set; }
        public string OrderNotes { get; set; }
        public string PaymentMethod { get; set; }

        public CartVM Cart { get; set; }

        public DateTime? CreatedDate { get; set; }
        public string InvoiceNumber { get; set; }
    }
}