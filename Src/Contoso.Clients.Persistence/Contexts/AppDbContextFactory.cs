using Contoso.Clients.Persistence.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Contoso.Clients.Persistence.Contexts
{
    public class AppDbContextFactory : DesignTimeDbContextFactoryBase<AppDbContext>
    {
        protected override AppDbContext CreateNewInstance(DbContextOptions<AppDbContext> options)
        {
            return new AppDbContext(options);
        }
    }
}
