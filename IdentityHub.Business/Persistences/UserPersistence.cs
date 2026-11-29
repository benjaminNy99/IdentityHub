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
            entity.UserId = Guid.NewGuid();
            entity.Active = true;
            entity.CreationDate = DateOnly.FromDateTime(DateTime.Now);
            entity.LastSession = DateTime.Now;

            var validator = new UserValidator(_userQueries);
            await validator.ValidateAndThrowAsync(entity);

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

            var validator = new UserValidator(_userQueries, user.Username);
            await validator.ValidateAndThrowAsync(entity);

            user.Username = entity.Username;
            _context.User.Update(user);
        }
    }
}
