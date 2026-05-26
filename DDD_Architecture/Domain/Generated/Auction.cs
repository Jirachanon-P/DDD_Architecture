using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DDD_Architecture.Domain;

public partial class Auction
{
    [Key]
    [Column("ID")]
    public Guid Id { get; set; }

    [Column("AuctionTypeID")]
    public Guid AuctionTypeId { get; set; }

    [Unicode(false)]
    public string Name { get; set; } = null!;

    public bool IsActive { get; set; }

    [Unicode(false)]
    public string? Description { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    [ForeignKey("Id")]
    [InverseProperty("Auction")]
    public virtual AuctionType IdNavigation { get; set; } = null!;
}
