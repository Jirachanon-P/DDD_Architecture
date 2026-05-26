using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DDD_Architecture.Domain;

public partial class MemberLevel
{
    [Key]
    [Column("ID")]
    public Guid Id { get; set; }

    [Unicode(false)]
    public string? Name { get; set; }

    [InverseProperty("MemberLevel")]
    public virtual ICollection<MemberBiddingCreteria> MemberBiddingCreteria { get; set; } = new List<MemberBiddingCreteria>();
}
