using IdentityHub.Business.Abstractions.Validation;
using IdentityHub.Membership.Models;

namespace IdentityHub.Business.Validation
{
    public sealed class RoleValidator : IValidator<Role>
    {
        public void Validate(Role entity)
        {
            if (entity.RoleId == Guid.Empty)
                throw new ArgumentException("Rol sin identificador");

            if (string.IsNullOrWhiteSpace(entity.Name))
                throw new ArgumentNullException("El nombre del rol es obligatorio");

            if (!string.IsNullOrEmpty(entity.Description) && entity.Description.Length > 150)
                throw new ArgumentException("El texto de la descripción del rol supera los 150 caracteres");
        }
    }
}
