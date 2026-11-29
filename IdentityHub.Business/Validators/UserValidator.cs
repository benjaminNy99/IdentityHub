using FluentValidation;
using IdentityHub.Membership.Models;
using IdentityHub.Membership.Queries;

namespace IdentityHub.Business.Validators
{
    internal sealed class UserValidator : AbstractValidator<User>
    {
        public UserValidator(UserQueries userQueries, string? currentUsername = null)
        {
            RuleFor(x => x.UserId)
                .NotEmpty()
                .WithName("Identificador del usuario");

            RuleFor(x => x.Username)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MaximumLength(20)
                .Must(username => !string.IsNullOrWhiteSpace(username)
                    && !username.Contains(' '))
                .WithMessage("El {PropertyName} no puede contener espacios.")
                .MustAsync(async (username, _) =>
                    !await userQueries.ExistsUsernameAsync(username))
                .WithMessage("El {PropertyName} ya se encuentra en uso.")
                .When(user => user.Username != currentUsername, ApplyConditionTo.CurrentValidator)
                .WithName("Nombre de usuario");

            RuleFor(x => x.Password)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                    .WithMessage("La {PropertyName} es obligatoria.")
                .Length(256)
                    .WithMessage("La {PropertyName} no cumple con el estándar de encriptación.")
                .WithName("Contraseña");
        }
    }
}
