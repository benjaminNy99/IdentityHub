using IdentityHub.Membership.Abstractions;
using IdentityHub.Membership.Contexts;
using IdentityHub.Membership.Extensions;
using IdentityHub.Membership.Models;
using Microsoft.EntityFrameworkCore;

namespace IdentityHub.Membership.Queries
{
    public sealed class UserQueries : QueryAbstraction
    {
        protected Context _context;

        public UserQueries(Context context)
        {
            _context = context;
        }

        public async Task<User?> GetAsync(Guid userId)
        {
            var user = _context.User
                .ApplyTracking(this)
                .SingleOrDefault(x => x.UserId == userId);

            return user;
        }

        public async Task<bool> ExistsUsernameAsync(string username)
            => await _context.User
                .AsNoTracking()
                .AnyAsync(x => x.Username == username);
    }
}
