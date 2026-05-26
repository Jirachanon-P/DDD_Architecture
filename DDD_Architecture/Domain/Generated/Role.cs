using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DDD_Architecture.Domain;

public partial class Role
{
    [Key]
    [Column("ID")]
    public Guid Id { get; set; }

    [Unicode(false)]
    public string? Name { get; set; }

    [InverseProperty("Role")]
    public virtual ICollection<OrgPositionToRoleRule> OrgPositionToRoleRule { get; set; } = new List<OrgPositionToRoleRule>();

    [InverseProperty("Role")]
    public virtual ICollection<Staff> Staff { get; set; } = new List<Staff>();
}
