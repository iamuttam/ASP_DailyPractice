using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace RestaurentApi.Models
{
    public class OrderMaster
    {
        [Key]
        public long OrderMasterId { get; set; }
        [Column(TypeName ="nvarchar(70)")]
        public string OrderName {get;set;}
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        [Column(TypeName = "nvarchar(10)")]
        public String PMethod { get; set; }
        public double GTotal { get; set; }
        public List<OrderDetail> OrderDetails { get; set; }
    }
}
