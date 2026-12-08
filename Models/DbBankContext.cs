using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace app_bank.Models;

public partial class DbBankContext : DbContext
{
    public DbBankContext()
    {
    }

    public DbBankContext(DbContextOptions<DbBankContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Account> Accounts { get; set; }

    public virtual DbSet<Transaction> Transactions { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=Default");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__account__3213E83F72DB0795");

            entity.ToTable("account");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Balance)
                .HasColumnType("decimal(8, 2)")
                .HasColumnName("balance");
            entity.Property(e => e.User).HasColumnName("user");

            entity.HasOne(d => d.UserNavigation).WithMany(p => p.Accounts)
                .HasForeignKey(d => d.User)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__account__user__619B8048");
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__transact__3213E83FB0BCE59A");

            entity.ToTable("transaction");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Amount)
                .HasColumnType("decimal(8, 2)")
                .HasColumnName("amount");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.FromAccount).HasColumnName("fromAccount");
            entity.Property(e => e.ToAccount).HasColumnName("toAccount");

            entity.HasOne(d => d.FromAccountNavigation).WithMany(p => p.TransactionFromAccountNavigations)
                .HasForeignKey(d => d.FromAccount)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__transacti__fromA__6477ECF3");

            entity.HasOne(d => d.ToAccountNavigation).WithMany(p => p.TransactionToAccountNavigations)
                .HasForeignKey(d => d.ToAccount)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__transacti__toAcc__656C112C");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__user__3213E83FA1839A65");

            entity.ToTable("user");

            entity.HasIndex(e => e.Document, "UQ__user__1D810B12FD7FDF76").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__user__AB6E6164EBF72AB9").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.Document)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasColumnName("document");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.IsActive)
                .HasMaxLength(1)
                .IsFixedLength()
                .HasColumnName("isActive");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("passwordHash");
            entity.Property(e => e.TransactionPinHash)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("transactionPinHash");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
