using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DDD_Architecture.Domain;

public partial class Employee
{
    [Key]
    [Column("ID")]
    public Guid Id { get; set; }

    [Unicode(false)]
    public string? FirstName { get; set; }

    [Unicode(false)]
    public string? LastName { get; set; }

    [Unicode(false)]
    public string? Position { get; set; }

    [InverseProperty("Employee")]
    public virtual ICollection<Staff> Staff { get; set; } = new List<Staff>();
}
