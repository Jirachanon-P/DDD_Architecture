using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DDD_Architecture.Domain;

public partial class DddarchitectureContext : DbContext
{
    public DddarchitectureContext()
    {
    }

    public DddarchitectureContext(DbContextOptions<DddarchitectureContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Auction> Auction { get; set; }

    public virtual DbSet<AuctionAmount> AuctionAmount { get; set; }

    public virtual DbSet<AuctionType> AuctionType { get; set; }

    public virtual DbSet<Collateral> Collateral { get; set; }

    public virtual DbSet<CollateralContract> CollateralContract { get; set; }

    public virtual DbSet<Credit> Credit { get; set; }

    public virtual DbSet<Debit> Debit { get; set; }

    public virtual DbSet<Employee> Employee { get; set; }

    public virtual DbSet<LoanContract> LoanContract { get; set; }

    public virtual DbSet<LotType> LotType { get; set; }

    public virtual DbSet<LotTypeBiddingCriteria> LotTypeBiddingCriteria { get; set; }

    public virtual DbSet<MarginalCredit> MarginalCredit { get; set; }

    public virtual DbSet<MemberBiddingCreteria> MemberBiddingCreteria { get; set; }

    public virtual DbSet<MemberLevel> MemberLevel { get; set; }

    public virtual DbSet<OrgPositionToRoleRule> OrgPositionToRoleRule { get; set; }

    public virtual DbSet<ProposalCc> ProposalCc { get; set; }

    public virtual DbSet<Role> Role { get; set; }

    public virtual DbSet<Staff> Staff { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=LAPTOP-GNA5GCMC;Initial Catalog=DDDarchitecture;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Auction>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Auction)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Auction_AuctionType");
        });

        modelBuilder.Entity<AuctionAmount>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<AuctionType>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<Collateral>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.CollateralContract).WithMany(p => p.Collateral).HasConstraintName("FK_Collateral_CollateralContract");

            entity.HasOne(d => d.LoanContract).WithMany(p => p.Collateral)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Collateral_LoanContract");
        });

        modelBuilder.Entity<CollateralContract>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_CollateralContract_1");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<Credit>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<Debit>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<LoanContract>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<LotType>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<LotTypeBiddingCriteria>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.LotType).WithMany(p => p.LotTypeBiddingCriteria).HasConstraintName("FK_LotTypeBiddingCriteria_LotType");
        });

        modelBuilder.Entity<MarginalCredit>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<MemberBiddingCreteria>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.AuctionAmount).WithMany(p => p.MemberBiddingCreteria).HasConstraintName("FK_MemberBiddingCreteria_AuctionAmount");

            entity.HasOne(d => d.Credit).WithMany(p => p.MemberBiddingCreteria).HasConstraintName("FK_MemberBiddingCreteria_Credit");

            entity.HasOne(d => d.Debit).WithMany(p => p.MemberBiddingCreteria).HasConstraintName("FK_MemberBiddingCreteria_Debit");

            entity.HasOne(d => d.LotBiddingCriteria).WithMany(p => p.MemberBiddingCreteria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MemberBiddingCreteria_LotTypeBiddingCriteria");

            entity.HasOne(d => d.MarginalCredit).WithMany(p => p.MemberBiddingCreteria).HasConstraintName("FK_MemberBiddingCreteria_MarginalCredit");

            entity.HasOne(d => d.MemberLevel).WithMany(p => p.MemberBiddingCreteria).HasConstraintName("FK_MemberBiddingCreteria_MemberBiddingCreteria");
        });

        modelBuilder.Entity<MemberLevel>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<OrgPositionToRoleRule>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.Role).WithMany(p => p.OrgPositionToRoleRule).HasConstraintName("FK_OrgPositionToRoleRule_Role");
        });

        modelBuilder.Entity<ProposalCc>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ProposalCC_1");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.CollateralContract).WithMany(p => p.ProposalCc).HasConstraintName("FK_ProposalCC_CollateralContract");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Role_1");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<Staff>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.Employee).WithMany(p => p.Staff)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Staff_Employee");

            entity.HasOne(d => d.Role).WithMany(p => p.Staff)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Staff_Role");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
