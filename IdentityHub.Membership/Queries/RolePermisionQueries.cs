using IdentityHub.Membership.Abstractions;
using IdentityHub.Membership.Contexts;
using IdentityHub.Membership.Extensions;
using IdentityHub.Membership.Models;
using Microsoft.EntityFrameworkCore;

namespace IdentityHub.Membership.Queries
{
    public sealed class RolePermisionQueries : QueryAbstraction<RolePermision>
    {
        protected readonly Context _context;

        public RolePermisionQueries(Context context)
            => _context = context;

        public async Task<RolePermision?> GetAsync(Guid roleId, Guid menuId)
        {
            var rolePermision = await _context.RolePermision
                .ApplyOptions(this)
                .SingleOrDefaultAsync(x =>
                    x.RoleId == roleId &&
                    x.MenuId == menuId);

            return rolePermision;
        }

        public async Task<RolePermision?> GetAsync(Guid roleId, Guid menuId, int permisionCode)
        {
            var rolePermision = await _context.RolePermision
                .ApplyOptions(this)
                .SingleOrDefaultAsync(x =>
                    x.RoleId == roleId &&
                    x.MenuId == menuId &&
                    x.PermisionCode == permisionCode);

            return rolePermision;
        }

        public async Task<ICollection<RolePermision>> GetAllAsync(Guid roleId, Guid menuId)
        {
            var rolePermision = await _context.RolePermision
                .ApplyOptions(this)
                .Where(x =>
                    x.RoleId == roleId &&
                    x.MenuId == menuId)
                .ToListAsync();

            return rolePermision;
        }
    }
}
