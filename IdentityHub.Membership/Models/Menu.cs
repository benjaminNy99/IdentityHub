using System;

namespace IdentityHub.Membership.Models;

/// <summary>
/// BD [dbo].[Menu]
/// </summary>
public partial class Menu
{
    public Guid MenuId { get; set; }

    public string Name { get; set; } = null!;

    public string Url { get; set; } = null!;

    public bool Active { get; set; }

    public virtual ICollection<MenuPermision> MenuPermision { get; set; } = new List<MenuPermision>();

    public override bool Equals(object? obj)
    {
        return obj is Menu other
            && this.MenuId == other.MenuId;
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(this.MenuId);
        return hash.ToHashCode();
    }
}
