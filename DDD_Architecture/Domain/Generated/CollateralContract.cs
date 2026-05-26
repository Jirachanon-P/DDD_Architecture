using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DDD_Architecture.Domain;

public partial class CollateralContract
{
    [Key]
    [Column("ID")]
    public Guid Id { get; set; }

    [Unicode(false)]
    public string? DebtorName { get; set; }

    [Unicode(false)]
    public string? CollateralOwnerName { get; set; }

    [InverseProperty("CollateralContract")]
    public virtual ICollection<Collateral> Collateral { get; set; } = new List<Collateral>();

    [InverseProperty("CollateralContract")]
    public virtual ICollection<ProposalCc> ProposalCc { get; set; } = new List<ProposalCc>();
}
