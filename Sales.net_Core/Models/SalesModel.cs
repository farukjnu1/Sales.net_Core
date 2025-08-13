using Microsoft.EntityFrameworkCore;

namespace Sales.net_Core.Models
{
    public class SalesModel : DbContext
    {
        public SalesModel () { }
        public SalesModel (DbContextOptions options) : base(options) { }
        public DbSet<SaleMaster> SaleMasters { get; set; }
        public DbSet<SaleDetail> SaleDetails { get; set; }
    }
}
