using FluentValidation;
using IdentityHub.Membership.Models;

namespace IdentityHub.Business.Validators
{
    internal sealed class UserValidator : AbstractValidator<User>
    {
        public UserValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty()
                .WithName("Identificador del usuario");

            RuleFor(x => x.Username)
                .NotEmpty()
                .MaximumLength(20)
                .Must(username => !string.IsNullOrWhiteSpace(username)
                    && !username.Contains(' '))
                .WithMessage("El {PropertyName} no puede contener espacios.")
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
