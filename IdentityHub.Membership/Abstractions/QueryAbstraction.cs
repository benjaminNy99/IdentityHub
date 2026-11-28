using System.Linq.Expressions;

namespace IdentityHub.Membership.Abstractions
{
    public abstract class QueryAbstraction<T> where T : class
    {
        internal bool Tracking { get; private set; } = false;
        internal IReadOnlyList<Expression<Func<T, object>>> Includes { get; private set; } = [];

        public void EnableTraking() => Tracking = true;
        public void DisableTraking() => Tracking = false;

        public void SetIncludes(params Expression<Func<T, object>>[] includes)
            => Includes = includes;
    }
}
