using Microsoft.EntityFrameworkCore;

namespace DAL.Lib.Entities
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
        {
        }
        public DbSet<Model.FetchedData> FetchedData { get; set; }
    }
}
