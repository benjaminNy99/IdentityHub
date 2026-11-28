using FluentValidation;
using IdentityHub.Membership.Models;

namespace IdentityHub.Business.Validators
{
    public class MenuValidator : AbstractValidator<Menu>
    {
        public MenuValidator()
        {
            RuleFor(x => x.MenuId)
                .NotEmpty()
                .WithName("Identificador de menú");

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(30)
                .WithName("Nombre del menú");

            RuleFor(x => x.Url)
                .NotEmpty()
                .MaximumLength(256)
                .WithName("Menú");
        }
    }
}
