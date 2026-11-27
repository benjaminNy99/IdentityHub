using System;
using System.Collections.Generic;

namespace IdentityHub.Membership.Models;

public partial class RolePermision
{
    public Guid RoleId { get; set; }

    public Guid MenuId { get; set; }

    public int PermisionCode { get; set; }

    public bool Active { get; set; }

    public virtual MenuPermision MenuPermision { get; set; } = null!;

    public virtual Role Role { get; set; } = null!;
}
