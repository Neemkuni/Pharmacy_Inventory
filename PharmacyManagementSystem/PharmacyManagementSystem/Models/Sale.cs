using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PharmacyManagementSystem.Models
{
    public class Sale
    {
        public int SaleId { get; set; }
        public string BillNo { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalAmount { get; set; }  
        public decimal DiscountAmount { get; set; }
        public string BuyFor { get; set; }
        public string CustomerName { get; set; }
        public string CustomerContact { get; set; }
        public DateTime SaleDate { get; set; }
      

    }
}