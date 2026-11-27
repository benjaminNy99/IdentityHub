using System;

namespace IdentityHub.Membership.Models;

/// <summary>
/// BD [dbo].[MenuPermision]
/// </summary>
public partial class MenuPermision
{
    public Guid MenuId { get; set; }

    public int PermisionCode { get; set; }

    public bool Active { get; set; }

    public virtual Menu Menu { get; set; } = null!;

    public virtual Permision PermisionCodeNavigation { get; set; } = null!;

    public virtual ICollection<RolePermision> RolePermision { get; set; } = new List<RolePermision>();

    public override bool Equals(object? obj)
    {
        return obj is MenuPermision other
            && this.MenuId == other.MenuId
            && this.PermisionCode == other.PermisionCode;
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(this.MenuId);
        hash.Add(this.PermisionCode);
        return hash.ToHashCode();
    }
}
