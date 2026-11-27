using Microsoft.EntityFrameworkCore;

namespace IdentityHub.Membership.Contexts
{
    public partial class Context : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder.UseSqlServer("Data Source=(local); Initial Catalog=IdentityHub; Connection Timeout=30;Integrated Security=true;TrustServerCertificate=True");
            base.OnConfiguring(optionsBuilder);
        }
    }
}
