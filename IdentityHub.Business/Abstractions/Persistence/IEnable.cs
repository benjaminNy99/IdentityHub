namespace IdentityHub.Business.Abstractions.Persistence
{
    public interface IEnable<TKey>
    {
        Task EnableAsync(TKey key);
    }
}
