using System;
using System.Collections.Generic;

namespace IdentityHub.Membership.Models;

public partial class Menu
{
    public Guid MenuId { get; set; }

    public string Name { get; set; } = null!;

    public string Url { get; set; } = null!;

    public bool Active { get; set; }

    public virtual ICollection<MenuPermision> MenuPermision { get; set; } = new List<MenuPermision>();
}
