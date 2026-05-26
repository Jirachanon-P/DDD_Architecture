using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DDD_Architecture.Domain;

public partial class LotTypeBiddingCriteria
{
    [Key]
    [Column("ID")]
    public Guid Id { get; set; }

    [Column("LotTypeID")]
    public Guid? LotTypeId { get; set; }

    [ForeignKey("LotTypeId")]
    [InverseProperty("LotTypeBiddingCriteria")]
    public virtual LotType? LotType { get; set; }

    [InverseProperty("LotBiddingCriteria")]
    public virtual ICollection<MemberBiddingCreteria> MemberBiddingCreteria { get; set; } = new List<MemberBiddingCreteria>();
}
