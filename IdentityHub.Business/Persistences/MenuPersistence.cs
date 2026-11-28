using FluentValidation;
using IdentityHub.Business.Abstractions.Persistence;
using IdentityHub.Business.Validators;
using IdentityHub.Membership.Contexts;
using IdentityHub.Membership.Models;
using IdentityHub.Membership.Queries;

namespace IdentityHub.Business.Persistences
{
    public class MenuPersistence
        : IActivatable<Guid>, ICreate<Menu>, IDelete<Guid>, IUpdate<Menu>
    {
        protected readonly Context _context;
        protected readonly MenuQueries _menuQueries;

        public MenuPersistence(Context context, MenuQueries menuQueries)
        {
            _context = context;
            _menuQueries = new MenuQueries(context);
        }

        public async Task CreateAsync(Menu entity)
        {
            _menuQueries.DisableTraking();
            if (await _menuQueries.ExistsUrlAsync(entity.Url))
                throw new Exception("La url del menu ya se encuentra en uso");

            entity.MenuId = Guid.NewGuid();
            entity.Active = true;

            var validator = new MenuValidator();
            validator.ValidateAndThrow(entity);

            _context.Menu.Add(entity);
        }

        public async Task DeleteAsync(Guid key)
        {
            _menuQueries.EnableTraking();
            _menuQueries.SetIncludes(x => x.MenuPermision);

            var menu = await _menuQueries.GetAsync(key);
            if (menu is null)
                return;

            _context.MenuPermision.RemoveRange(menu.MenuPermision);
            _context.Menu.Remove(menu);
        }

        public async Task DisabledAsync(Guid key)
        {
            _menuQueries.EnableTraking();

            var menu = await _menuQueries.GetAsync(key);
            if (menu is null)
                throw new Exception("No se encontro el menu");

            menu.Active = false;

            _context.Menu.Update(menu);
        }

        public async Task EnableAsync(Guid key)
        {
            _menuQueries.EnableTraking();

            var menu = await _menuQueries.GetAsync(key);
            if (menu is null)
                throw new Exception("No se encontro el menu");

            menu.Active = true;

            _context.Menu.Update(menu);
        }

        public async Task UpdateAsync(Menu entity)
        {
            _menuQueries.EnableTraking();

            var menu = await _menuQueries.GetAsync(entity.MenuId);

            if (menu is null)
                throw new Exception("No se encontro el menu");

            if (entity.Url != menu.Url)
            {
                if (await _menuQueries.ExistsUrlAsync(entity.Url))
                    throw new Exception("La url del menu ya se encuentra en uso");

                menu.Url = entity.Url;
            }

            menu.Name = entity.Name;

            var validator = new MenuValidator();
            validator.ValidateAndThrow(entity);

            _context.Menu.Update(menu);
        }
    }
}
