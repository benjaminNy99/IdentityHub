using IdentityHub.Business.Abstractions.Services;
using Microsoft.AspNetCore.Identity;

namespace IdentityHub.Business.Services
{
    public class PasswordService : IPasswordService
    {
        protected readonly PasswordHasher<object> _hasher = new();

        public string Hash(string password)
            => _hasher.HashPassword(null!, password);

        public bool Verify(string password, string hash)
        {
            var result = _hasher.VerifyHashedPassword(null!, hash, password);
            return result != PasswordVerificationResult.Failed;
        }
    }
}
