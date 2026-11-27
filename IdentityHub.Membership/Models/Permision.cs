
namespace IdentityHub.Membership.Models;

/// <summary>
/// BD [dbo].[Permision]
/// </summary>
public partial class Permision
{
    public int PermisionCode { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<MenuPermision> MenuPermision { get; set; } = new List<MenuPermision>();

    public override bool Equals(object? obj)
    {
        return obj is Permision other
            && this.PermisionCode == other.PermisionCode;
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(this.PermisionCode);
        return hash.ToHashCode();
    }
}
