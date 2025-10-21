using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PharmacyManagementSystem.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int BrandId { get; set; }
        public int GroupId { get; set; }
        public int CategoryId { get; set; }
        public int TypeId { get; set; }
        public int UserId { get; set; } 
        public int WarehouseId { get; set; }
        public decimal UnitPrice { get; set; } 
        public int Quantity { get; set; }
        public string Measurement { get; set; }
        public string Description { get; set; }
        public DateTime PurchaseDate { get; set; }
        public DateTime ManufacturingDate { get; set; }
        public DateTime ExpireDate { get; set; }
        

    }
}