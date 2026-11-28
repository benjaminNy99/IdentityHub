using IdentityHub.Business.Abstractions.Validation;
using IdentityHub.Membership.Models;

namespace IdentityHub.Business.Validation
{
    internal class UserValidator : IValidator<User>
    {
        public void Validate(User entity)
        {
            if (entity.UserId == Guid.Empty)
                throw new ArgumentException("Usuario sin identificador");

            if (string.IsNullOrWhiteSpace(entity.Username))
                throw new ArgumentException("El nombre de usuario es obligatorio");

            if (string.IsNullOrWhiteSpace(entity.Password))
                throw new ArgumentException("La contraseña es obligatoria");

            if (entity.Password.Length != 256)
                throw new ArgumentException("La contraseña no cumple con el estandar de encriptación");
        }
    }
}
