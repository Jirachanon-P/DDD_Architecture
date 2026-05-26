using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DDD_Architecture.Domain;

public partial class AuctionAmount
{
    [Key]
    [Column("ID")]
    public Guid Id { get; set; }

    public int? Amount { get; set; }

    [InverseProperty("AuctionAmount")]
    public virtual ICollection<MemberBiddingCreteria> MemberBiddingCreteria { get; set; } = new List<MemberBiddingCreteria>();
}
