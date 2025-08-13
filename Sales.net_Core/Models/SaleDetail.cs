using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sales.net_Core.Models
{
    public class SaleDetail
    {
        [Key]
        public long SaleDetailId { get; set; }
        public string ProductName { get; set; }
        public long? SaleId { get; set; }
        public decimal Price { get; set; }
        public decimal Qty { get; set; }
    }
}
