using IdentityHub.Membership.Abstractions;
using IdentityHub.Membership.Contexts;
using IdentityHub.Membership.Extensions;
using IdentityHub.Membership.Models;
using Microsoft.EntityFrameworkCore;

namespace IdentityHub.Membership.Queries
{
    public sealed class MenuQueries : QueryAbstraction<Menu>
    {
        protected readonly Context _context;

        public MenuQueries(Context context)
            => _context = context;

        public async Task<Menu?> GetAsync(Guid menuId)
        {
            var menu = await _context.Menu
                .ApplyOptions(this)
                .SingleOrDefaultAsync(x => x.MenuId == menuId);

            return menu;
        }

        public async Task<bool> ExistsUrlAsync(string url)
            => await _context.Menu
                .AsNoTracking()
                .AnyAsync(x => x.Url == url);
    }
}
