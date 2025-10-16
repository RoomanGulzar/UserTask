using Microsoft.EntityFrameworkCore;
using Task.Data.Entities;

namespace Task.Data
{
    public class ApplicationDbContext :DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            :base(options)
        {
            
        }

        public DbSet<User> Users { get; set; } 


    }
}
