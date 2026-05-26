using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DDD_Architecture.Domain;

public partial class Staff
{
    [Key]
    [Column("ID")]
    public Guid Id { get; set; }

    [Column("EmployeeID")]
    public Guid EmployeeId { get; set; }

    [Column("RoleID")]
    public Guid RoleId { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("Staff")]
    public virtual Employee Employee { get; set; } = null!;

    [ForeignKey("RoleId")]
    [InverseProperty("Staff")]
    public virtual Role Role { get; set; } = null!;
}
