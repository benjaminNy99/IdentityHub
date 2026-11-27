using System;

namespace IdentityHub.Membership.Models;

/// <summary>
/// BD [dbo].[Role]
/// </summary>
public partial class Role
{
    public Guid RoleId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<RolePermision> RolePermision { get; set; } = new List<RolePermision>();

    public virtual ICollection<User> User { get; set; } = new List<User>();

    public override bool Equals(object? obj)
    {
        return obj is Role other
            && this.RoleId == other.RoleId;
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(this.RoleId);
        return hash.ToHashCode();
    }
}
