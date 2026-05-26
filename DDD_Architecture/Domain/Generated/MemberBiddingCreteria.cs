using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DDD_Architecture.Domain;

public partial class MemberBiddingCreteria
{
    [Key]
    [Column("ID")]
    public Guid Id { get; set; }

    [Column("MemberLevelID")]
    public Guid? MemberLevelId { get; set; }

    [Column("DebitID")]
    public Guid? DebitId { get; set; }

    [Column("CreditID")]
    public Guid? CreditId { get; set; }

    [Column("MarginalCreditID")]
    public Guid? MarginalCreditId { get; set; }

    [Column("AuctionAmountID")]
    public Guid? AuctionAmountId { get; set; }

    [Column("LotBiddingCriteriaID")]
    public Guid LotBiddingCriteriaId { get; set; }

    [ForeignKey("AuctionAmountId")]
    [InverseProperty("MemberBiddingCreteria")]
    public virtual AuctionAmount? AuctionAmount { get; set; }

    [ForeignKey("CreditId")]
    [InverseProperty("MemberBiddingCreteria")]
    public virtual Credit? Credit { get; set; }

    [ForeignKey("DebitId")]
    [InverseProperty("MemberBiddingCreteria")]
    public virtual Debit? Debit { get; set; }

    [ForeignKey("LotBiddingCriteriaId")]
    [InverseProperty("MemberBiddingCreteria")]
    public virtual LotTypeBiddingCriteria LotBiddingCriteria { get; set; } = null!;

    [ForeignKey("MarginalCreditId")]
    [InverseProperty("MemberBiddingCreteria")]
    public virtual MarginalCredit? MarginalCredit { get; set; }

    [ForeignKey("MemberLevelId")]
    [InverseProperty("MemberBiddingCreteria")]
    public virtual MemberLevel? MemberLevel { get; set; }
}
