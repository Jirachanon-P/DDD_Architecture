using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DDD_Architecture.Domain;

public partial class Collateral
{
    [Key]
    [Column("ID")]
    public Guid Id { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? AssetType { get; set; }

    [Column("LoanContractID")]
    public Guid LoanContractId { get; set; }

    [Column("CollateralContractID")]
    public Guid? CollateralContractId { get; set; }

    [ForeignKey("CollateralContractId")]
    [InverseProperty("Collateral")]
    public virtual CollateralContract? CollateralContract { get; set; }

    [ForeignKey("LoanContractId")]
    [InverseProperty("Collateral")]
    public virtual LoanContract LoanContract { get; set; } = null!;
}
