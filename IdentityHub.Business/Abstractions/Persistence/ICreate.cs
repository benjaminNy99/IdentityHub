namespace IdentityHub.Business.Abstractions.Persistence
{
    public interface ICreate<T>
    {
        Task CreateAsync(T entity);
    }
}
