using FluentValidation;
using IdentityHub.Membership.Models;
using IdentityHub.Membership.Queries;

namespace IdentityHub.Business.Validators
{
    public sealed class RoleValidator : AbstractValidator<Role>
    {
        public RoleValidator(RoleQueries roleQueries, string? currentName = null)
        {
            RuleFor(x => x.RoleId)
                .NotEmpty()
                .WithName("Identificador del rol");

            RuleFor(x => x.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MaximumLength(20)
                .MustAsync(async (name, _) => !await roleQueries.ExistsNameAsync(name))
                .WithMessage("El {PropertyName} ya se encuentra en uso.")
                .When(role => role.Name != currentName, ApplyConditionTo.CurrentValidator)
                .WithName("Nombre del rol");

            RuleFor(x => x.Description)
                .Must(description => !string.IsNullOrWhiteSpace(description)
                    && description.Length > 150)
                .WithMessage("La {PropertyName} no puede superar los 150 caracteres")
                .WithName("Descripción del rol");
        }
    }
}
