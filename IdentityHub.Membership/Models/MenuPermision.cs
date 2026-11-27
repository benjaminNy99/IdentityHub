using System;
using System.Collections.Generic;

namespace IdentityHub.Membership.Models;

public partial class MenuPermision
{
    public Guid MenuId { get; set; }

    public int PermisionCode { get; set; }

    public bool Active { get; set; }

    public virtual Menu Menu { get; set; } = null!;

    public virtual Permision PermisionCodeNavigation { get; set; } = null!;

    public virtual ICollection<RolePermision> RolePermision { get; set; } = new List<RolePermision>();
}
