using FluentValidation;
using IdentityHub.Membership.Models;
using IdentityHub.Membership.Queries;

namespace IdentityHub.Business.Validators
{
    public class MenuValidator : AbstractValidator<Menu>
    {
        public MenuValidator(MenuQueries menuQueries, string? currentUrl = null)
        {
            RuleFor(x => x.MenuId)
                .NotEmpty()
                .WithName("Identificador de menú");

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(30)
                .WithName("Nombre del menú");

            RuleFor(x => x.Url)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MaximumLength(256)
                .MustAsync(async (url, _) => !await menuQueries.ExistsUrlAsync(url))
                .WithMessage("La URL del {PropertyName} ya se encuentra en uso.")
                .When(menu => menu.Url != currentUrl, ApplyConditionTo.CurrentValidator)
                .WithName("Menú");
        }
    }
}
