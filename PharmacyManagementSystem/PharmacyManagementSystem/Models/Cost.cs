using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PharmacyManagementSystem.Models
{
    public class Cost
    {
        public int CostId { get; set; }
        public string CostType { get; set; }
        public int ProductId { get; set; }
        public string CostDescription { get; set; }  
        public DateTime CostDate { get; set; }


    }
}