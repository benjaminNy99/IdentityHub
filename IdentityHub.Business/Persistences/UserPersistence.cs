using IdentityHub.Business.Abstractions.Persistence;
using IdentityHub.Membership.Contexts;
using IdentityHub.Membership.Models;
using IdentityHub.Membership.Queries;

namespace IdentityHub.Business.Persistences
{
    public class UserPersistence
        : ICreate<User>, IDisable<Guid>, IEnable<Guid>, IUpdate<User>
    {
        protected Context _context;
        protected UserQueries _userQueries;

        public UserPersistence(Context context)
        {
            _context = context;
            _userQueries = new UserQueries(context);
        }

        public async Task CreateAsync(User entity)
        {
            if (await _userQueries.ExistsUsernameAsync(entity.Username))
                throw new InvalidOperationException("El nombre de usuario ya se encuentra en uso");

            _context.User.Add(entity);
        }

        public async Task DisabledAsync(Guid key)
        {
            _userQueries.DisableTraking();
            var user = await _userQueries.GetAsync(key);

            if (user is null)
                throw new Exception("No se encontro al usuario");

            user.Active = false;

            _context.User.Add(user);
        }

        public async Task EnableAsync(Guid key)
        {
            _userQueries.DisableTraking();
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

            // TODO: actualizar campos

            _context.User.Add(user);
        }
    }
}
