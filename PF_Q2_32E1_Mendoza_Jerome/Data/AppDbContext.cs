using Microsoft.EntityFrameworkCore;

namespace PF_Q2_32E1_Mendoza_Jerome.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
    }
}
