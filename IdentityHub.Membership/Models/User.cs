using System;

namespace IdentityHub.Membership.Models;

/// <summary>
/// BD [dbo].[User]
/// </summary>
public partial class User
{
    public Guid UserId { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public bool Active { get; set; }

    public DateOnly CreationDate { get; set; }

    public DateTime LastSession { get; set; }

    public virtual ICollection<Role> Role { get; set; } = new List<Role>();

    public override bool Equals(object? obj)
    {
        return obj is User other
            && this.UserId == other.UserId;
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(this.UserId);
        return hash.ToHashCode();
    }
}
