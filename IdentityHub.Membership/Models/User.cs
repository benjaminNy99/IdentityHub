using System;
using System.Collections.Generic;

namespace IdentityHub.Membership.Models;

public partial class User
{
    public Guid UserId { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public bool Active { get; set; }

    public DateOnly CreationDate { get; set; }

    public DateTime LastSession { get; set; }

    public virtual ICollection<Role> Role { get; set; } = new List<Role>();
}
