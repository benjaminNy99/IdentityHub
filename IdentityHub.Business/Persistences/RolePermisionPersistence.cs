using FluentValidation;
using IdentityHub.Business.Abstractions.Persistence;
using IdentityHub.Business.Validators;
using IdentityHub.Membership.Contexts;
using IdentityHub.Membership.Models;
using IdentityHub.Membership.Queries;

namespace IdentityHub.Business.Persistences
{
    public class RolePermisionPersistence
        : IActivatable<(Guid roleId, Guid menuId)>, ICreate<RolePermision>, IDelete<(Guid roleId, Guid menuId)>, IUpdate<RolePermision>
    {
        private readonly Context _context;
        private readonly RolePermisionQueries _queries;

        public RolePermisionPersistence(Context context)
        {
            _context = context;
            _queries = new RolePermisionQueries(context);
        }

        public async Task CreateAsync(RolePermision entity)
        {
            new RolePermisionValidator().ValidateAndThrow(entity);

            _queries.DisableTraking();
            var existing = await _queries.GetAsync(entity.RoleId, entity.MenuId, entity.PermisionCode);
            if (existing is not null)
                throw new InvalidOperationException("El permiso ya está asociado al rol y al menú.");

            entity.Active = true;
            _context.RolePermision.Add(entity);
        }

        public async Task DeleteAsync((Guid roleId, Guid menuId) key)
        {
            _queries.EnableTraking();
            
            var permissions = await _queries.GetAsync(key.roleId, key.menuId);
            if (permissions is null)
                return;

            _context.RolePermision.Remove(permissions);
        }

        public Task DisabledAsync((Guid roleId, Guid menuId) key)
            => SetActiveAsync(key, false);

        public Task EnableAsync((Guid roleId, Guid menuId) key)
            => SetActiveAsync(key, true);

        public async Task UpdateAsync(RolePermision entity)
        {
            new RolePermisionValidator().ValidateAndThrow(entity);

            _queries.EnableTraking();
            var permission = await _queries.GetAsync(entity.RoleId, entity.MenuId, entity.PermisionCode);
            if (permission is null)
                throw new InvalidOperationException("No se encontró el permiso del rol para este menú.");

            permission.Active = entity.Active;
        }

        private async Task SetActiveAsync((Guid roleId, Guid menuId) key, bool active)
        {
            _queries.EnableTraking();
            var permissions = await _queries.GetAllAsync(key.roleId, key.menuId);
            if (permissions.Count == 0)
                throw new InvalidOperationException("No se encontraron permisos del rol para este menú.");

            foreach (var permission in permissions)
                permission.Active = active;
        }
    }
}
