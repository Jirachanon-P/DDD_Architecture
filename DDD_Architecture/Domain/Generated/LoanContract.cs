using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DDD_Architecture.Domain;

public partial class LoanContract
{
    [Key]
    [Column("ID")]
    public Guid Id { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Number { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Branch { get; set; }

    [InverseProperty("LoanContract")]
    public virtual ICollection<Collateral> Collateral { get; set; } = new List<Collateral>();
}
