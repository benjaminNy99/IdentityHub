using System;

namespace IdentityHub.Membership.Models;

/// <summary>
/// BD [dbo].[RolePermision]
/// </summary>
public partial class RolePermision
{
    public Guid RoleId { get; set; }

    public Guid MenuId { get; set; }

    public int PermisionCode { get; set; }

    public bool Active { get; set; }

    public virtual MenuPermision MenuPermision { get; set; } = null!;

    public virtual Role Role { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        return obj is RolePermision other
            && this.RoleId == other.RoleId
            && this.MenuId == other.MenuId
            && this.PermisionCode == other.PermisionCode;
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(this.RoleId);
        hash.Add(this.MenuId);
        hash.Add(this.PermisionCode);
        return hash.ToHashCode();
    }
}
