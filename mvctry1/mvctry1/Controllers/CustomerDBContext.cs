using Microsoft.EntityFrameworkCore;
using mvctry1.Models;

namespace mvctry1.Controllers
{
    public class CustomerDBContext : DbContext
    {

        public DbSet<Customers> customersList { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=MvcMiniProject;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
        }
    }
}
