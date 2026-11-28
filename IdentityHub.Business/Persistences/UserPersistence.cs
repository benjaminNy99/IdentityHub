using FluentValidation;
using IdentityHub.Business.Abstractions.Persistence;
using IdentityHub.Business.Validators;
using IdentityHub.Membership.Contexts;
using IdentityHub.Membership.Models;
using IdentityHub.Membership.Queries;

namespace IdentityHub.Business.Persistences
{
    public sealed class UserPersistence
        : IActivatable<Guid>, ICreate<User>, IUpdate<User>
    {
        protected readonly Context _context;
        protected readonly UserQueries _userQueries;

        public UserPersistence(Context context)
        {
            _context = context;
            _userQueries = new UserQueries(context);
        }

        public async Task CreateAsync(User entity)
        {
            if (await _userQueries.ExistsUsernameAsync(entity.Username))
                throw new InvalidOperationException("El nombre de usuario ya se encuentra en uso");

            entity.UserId = Guid.NewGuid();
            entity.Active = true;
            entity.CreationDate = DateOnly.FromDateTime(DateTime.Now);
            entity.LastSession = DateTime.Now;

            var validator = new UserValidator();
            validator.ValidateAndThrow(entity);

            _context.User.Add(entity);
        }

        public async Task DisabledAsync(Guid key)
        {
            _userQueries.EnableTraking();
            var user = await _userQueries.GetAsync(key);

            if (user is null)
                throw new Exception("No se encontro al usuario");

            user.Active = false;

            _context.User.Add(user);
        }

        public async Task EnableAsync(Guid key)
        {
            _userQueries.EnableTraking();
            var user = await _userQueries.GetAsync(key);

            if (user is null)
                throw new Exception("No se encontro al usuario");

            user.Active = true;

            _context.User.Add(user);
        }

        public async Task UpdateAsync(User entity)
        {
            _userQueries.EnableTraking();
            var user = await _userQueries.GetAsync(entity.UserId);

            if (user is null)
                throw new Exception("No se encontro al usuario");

            if (user.Username != entity.Username)
            {
                if (await _userQueries.ExistsUsernameAsync(entity.Username))
                    throw new InvalidOperationException("El nombre de usuario ya se encuentra en uso");

                user.Username = entity.Username;
            }

            var validator = new UserValidator();
            validator.ValidateAndThrow(entity);

            _context.User.Update(user);
        }
    }
}
