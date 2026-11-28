namespace IdentityHub.Membership.Abstractions
{
    public abstract class QueryAbstraction
    {
        public bool Tracking { get; private set; } = false;

        public void EnableTraking() => Tracking = true;
        public void DisableTraking() => Tracking = false;
    }
}
