using System;
using System.Collections.Generic;

namespace IdentityHub.Membership.Models;

public partial class Role
{
    public Guid RoleId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<RolePermision> RolePermision { get; set; } = new List<RolePermision>();

    public virtual ICollection<User> User { get; set; } = new List<User>();
}
