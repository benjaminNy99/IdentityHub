using IdentityHub.Business.Abstractions.Validation;
using IdentityHub.Membership.Models;

namespace IdentityHub.Business.Validation
{
    public class MenuValidator : IValidator<Menu>
    {
        public void Validate(Menu entity)
        {
            if (entity.MenuId == Guid.Empty)
                throw new ArgumentException("Menu sin identificador");

            if (string.IsNullOrEmpty(entity.Name))
                throw new ArgumentException("El nombre del menu es obligatorio");

            if (!string.IsNullOrEmpty(entity.Name) && entity.Name.Length > 30)
                throw new ArgumentException("El texto del nombre del menu no puede superar los 30 caracteres");

            if (string.IsNullOrWhiteSpace(entity.Url))
                throw new ArgumentException("La url del menu es obligatoria");

            if (!string.IsNullOrEmpty(entity.Url) && entity.Url.Length > 30)
                throw new ArgumentException("La url del menu no puede superar los 256 caracteres");
        }
    }
}
