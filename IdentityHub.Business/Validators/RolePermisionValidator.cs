using FluentValidation;
using IdentityHub.Membership.Models;
using IdentityHub.Membership.Queries;

namespace IdentityHub.Business.Validators
{
    public sealed class RolePermisionValidator : AbstractValidator<RolePermision>
    {
        public RolePermisionValidator()
        {
            RuleFor(x => x.RoleId)
                .NotEmpty()
                .WithName("Identificador del rol");

            RuleFor(x => x.MenuId)
                .NotEmpty()
                .WithName("Identificador del menú");

            RuleFor(x => x.PermisionCode)
                .Must(code => Enum.IsDefined((PermisionQueries.PermisionType)code))
                .WithMessage("El {PropertyName} no es válido.")
                .WithName("código de permiso");
        }
    }
}
