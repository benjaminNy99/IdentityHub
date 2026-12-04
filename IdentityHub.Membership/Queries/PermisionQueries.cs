using IdentityHub.Membership.Abstractions;
using IdentityHub.Membership.Contexts;
using IdentityHub.Membership.Extensions;
using IdentityHub.Membership.Models;
using Microsoft.EntityFrameworkCore;

namespace IdentityHub.Membership.Queries
{
    public sealed class PermisionQueries : QueryAbstraction<Permision>
    {
        public enum PermisionType
        {
            Access = 0,
            Create = 1,
            Read = 2,
            Update = 3,
            Delete = 4,
        }

        protected readonly Context _context;

        public PermisionQueries(Context context)
            => _context = context;

        public async Task<Permision> GetAccessAsync() => await this.GetPermisionType(PermisionType.Access);
        public async Task<Permision> GetCreateAsync() => await this.GetPermisionType(PermisionType.Create);
        public async Task<Permision> GetReadAsync() => await this.GetPermisionType(PermisionType.Read);
        public async Task<Permision> GetUpdateAsync() => await this.GetPermisionType(PermisionType.Update);
        public async Task<Permision> GetDeleteAsync() => await this.GetPermisionType(PermisionType.Delete);

        public async Task<ICollection<Permision>> GetAllAsync()
        {
            var permisions = await _context.Permision
                .ApplyOptions(this)
                .ToListAsync();

            return permisions;
        }

        private Task<Permision> GetPermisionType(PermisionType type)
            => _context.Permision
                .SingleAsync(x => x.PermisionCode == (int)type);
    }
}
