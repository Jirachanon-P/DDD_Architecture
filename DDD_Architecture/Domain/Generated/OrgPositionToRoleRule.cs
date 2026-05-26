using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DDD_Architecture.Domain;

public partial class OrgPositionToRoleRule
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Unicode(false)]
    public string? OrgPositionName { get; set; }

    [Column("RoleID")]
    public Guid? RoleId { get; set; }

    [ForeignKey("RoleId")]
    [InverseProperty("OrgPositionToRoleRule")]
    public virtual Role? Role { get; set; }
}
