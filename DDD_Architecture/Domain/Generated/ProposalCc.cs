using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DDD_Architecture.Domain;

[Table("ProposalCC")]
public partial class ProposalCc
{
    [Key]
    [Column("ID")]
    public Guid Id { get; set; }

    [Column("RM1")]
    public int? Rm1 { get; set; }

    [Column("RM2")]
    public int? Rm2 { get; set; }

    [Column("CollateralContractID")]
    public Guid? CollateralContractId { get; set; }

    [ForeignKey("CollateralContractId")]
    [InverseProperty("ProposalCc")]
    public virtual CollateralContract? CollateralContract { get; set; }
}
