using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace B2BManager.Data
{
    public class B2BDbContextFactory : IDesignTimeDbContextFactory<B2BDbContext>
    {
        public B2BDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<B2BDbContext>();

            // Veritabanı bağlantımızı aracıya doğrudan veriyoruz
            optionsBuilder.UseSqlServer("Server=YOUR_SERVER_NAME;Database=B2BManagerDb;Trusted_Connection=True;TrustServerCertificate=True;");
            return new B2BDbContext(optionsBuilder.Options);
        }
    }
}