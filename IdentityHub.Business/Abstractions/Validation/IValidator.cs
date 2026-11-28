namespace IdentityHub.Business.Abstractions.Validation
{
    public interface IValidator<T> where T : class
    {
        void Validate(T entity);
    }
}
