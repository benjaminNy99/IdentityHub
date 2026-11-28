namespace IdentityHub.Business.Abstractions.Persistence
{
    public interface IActivatable<TKey>
    {
        Task EnableAsync(TKey key);
        Task DisabledAsync(TKey key);
    }
}
