namespace IdentityHub.Business.Abstractions.Persistence
{
    public interface IDisable<TKey>
    {
        Task DisabledAsync(TKey key);
    }
}
