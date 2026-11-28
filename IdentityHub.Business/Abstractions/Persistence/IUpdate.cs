namespace IdentityHub.Business.Abstractions.Persistence
{
    public interface IUpdate<T>
    {
        Task UpdateAsync(T entity);
    }
}
