using System;
using System.Collections.Generic;

namespace IdentityHub.Membership.Models;

public partial class Permision
{
    public int PermisionCode { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<MenuPermision> MenuPermision { get; set; } = new List<MenuPermision>();
}
