namespace IdentityHub.Business.Abstractions.Persistence
{
    public interface IDelete<TKey>
    {
        Task DeleteAsync(TKey key);
    }
}
