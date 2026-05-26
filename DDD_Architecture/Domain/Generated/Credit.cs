using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DDD_Architecture.Domain;

public partial class Credit
{
    [Key]
    [Column("ID")]
    public Guid Id { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? Amount { get; set; }

    [InverseProperty("Credit")]
    public virtual ICollection<MemberBiddingCreteria> MemberBiddingCreteria { get; set; } = new List<MemberBiddingCreteria>();
}
