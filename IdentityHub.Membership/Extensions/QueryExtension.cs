using IdentityHub.Membership.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace IdentityHub.Membership.Extensions
{
    internal static class QueryExtension
    {
        public static IQueryable<T> ApplyOptions<T>(this IQueryable<T> query, QueryAbstraction<T> abstraction)
            where T : class
        {
            query = abstraction.Tracking ? query.AsTracking() : query.AsNoTracking();

            foreach (var include in abstraction.Includes)
                query = query.Include(include);

            return query;
        }
    }
}
