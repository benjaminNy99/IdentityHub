using FluentValidation;
using IdentityHub.Business.Abstractions.Persistence;
using IdentityHub.Business.Validators;
using IdentityHub.Membership.Contexts;
using IdentityHub.Membership.Models;
using IdentityHub.Membership.Queries;

namespace IdentityHub.Business.Persistences
{
    public sealed class RolePersistence
        : ICreate<Role>, IDelete<Guid>, IUpdate<Role>
    {
        protected readonly Context _context;
        protected readonly RoleQueries _roleQueries;

        public RolePersistence(Context context)
        {
            _context = context;
            _roleQueries = new RoleQueries(context);
        }

        public async Task CreateAsync(Role entity)
        {
            _roleQueries.DisableTraking();
            if (await _roleQueries.ExistsNameAsync(entity.Name))
                throw new InvalidOperationException("El nombre del rol ya se encuentra en uso");

            entity.RoleId = Guid.NewGuid();

            var validator = new RoleValidator();
            validator.ValidateAndThrow(entity);

            _context.Role.Add(entity);
        }

        public async Task DeleteAsync(Guid key)
        {
            _roleQueries.EnableTraking();
            _roleQueries.SetIncludes(x => x.RolePermision);

            var role = await _roleQueries.GetAsync(key);
            if (role is null)
                return;

            _context.RolePermision.RemoveRange(role.RolePermision);
            _context.Role.Remove(role);
        }

        public async Task UpdateAsync(Role entity)
        {
            _roleQueries.EnableTraking();
            var role = await _roleQueries.GetAsync(entity.RoleId);

            if (role is null)
                throw new Exception("No se encontro el rol");

            if (role.Name != entity.Name)
            {
                if (await _roleQueries.ExistsNameAsync(entity.Name))
                    throw new InvalidOperationException("El nombre del rol ya se encuentra en uso");

                role.Name = entity.Name;
            }

            role.Description = entity.Description;

            var validator = new RoleValidator();
            validator.ValidateAndThrow(entity);

            _context.Role.Update(role);
        }
    }
}
