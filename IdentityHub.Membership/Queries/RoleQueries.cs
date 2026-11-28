using IdentityHub.Membership.Abstractions;
using IdentityHub.Membership.Contexts;
using IdentityHub.Membership.Extensions;
using IdentityHub.Membership.Models;
using Microsoft.EntityFrameworkCore;

namespace IdentityHub.Membership.Queries
{
    public sealed class RoleQueries : QueryAbstraction<Role>
    {
        protected readonly Context _context;

        public RoleQueries(Context context)
            => _context = context;

        public Task<Role?> GetAsync(Guid roleId)
            => _context.Role
                .ApplyOptions(this)
                .SingleOrDefaultAsync(x => x.RoleId == roleId);

        public async Task<bool> ExistsNameAsync(string name)
            => await _context.Role
                .AsNoTracking()
                .AnyAsync(x => x.Name == name);
    }
}
