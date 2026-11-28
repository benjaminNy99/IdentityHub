using IdentityHub.Membership.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace IdentityHub.Membership.Extensions
{
    internal static class QueryExtension
    {
        public static IQueryable<T> ApplyTracking<T>(this IQueryable<T> query, QueryAbstraction abstraction)
            where T : class
            => abstraction.Tracking
                ? query.AsTracking()
                : query.AsNoTracking();
    }
}
