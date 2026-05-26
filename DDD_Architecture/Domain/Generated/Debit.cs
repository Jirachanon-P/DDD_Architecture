using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DDD_Architecture.Domain;

public partial class Debit
{
    [Key]
    [Column("ID")]
    public Guid Id { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? ValueType { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? Amount { get; set; }

    [InverseProperty("Debit")]
    public virtual ICollection<MemberBiddingCreteria> MemberBiddingCreteria { get; set; } = new List<MemberBiddingCreteria>();
}
