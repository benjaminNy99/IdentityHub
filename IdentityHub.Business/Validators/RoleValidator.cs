using FluentValidation;
using IdentityHub.Membership.Models;

namespace IdentityHub.Business.Validators
{
    public sealed class RoleValidator : AbstractValidator<Role>
    {
        public RoleValidator()
        {
            RuleFor(x => x.RoleId)
                .NotEmpty()
                .WithName("Identificador del rol");

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(20)
                .WithName("Nombre");

            RuleFor(x => x.Description)
                .Must(description => !string.IsNullOrWhiteSpace(description)
                    && description.Length > 150)
                .WithMessage("La {PropertyName} no puede superar los 150 caracteres")
                .WithName("Descripción");
        }
    }
}
