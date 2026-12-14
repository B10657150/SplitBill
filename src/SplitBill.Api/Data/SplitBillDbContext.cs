using Microsoft.EntityFrameworkCore;
using SplitBill.Api.Entities;

namespace SplitBill.Api.Data;
public class SplitBillDbContext : DbContext
{
    public SplitBillDbContext(DbContextOptions<SplitBillDbContext> options) : base(options) { }

    public DbSet<Group> Groups => Set<Group>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<ExpenseShare> ExpenseShares => Set<ExpenseShare>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Group>(e =>
        {
            e.Property(g => g.Name).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Member>(e =>
        {
            e.Property(m => m.Name).HasMaxLength(50).IsRequired();
            e.HasIndex(m => new { m.GroupId, m.Name }).IsUnique();   // 同群組不可重名
            e.HasOne(m => m.Group)
             .WithMany(g => g.Members)
             .HasForeignKey(m => m.GroupId)
             .OnDelete(DeleteBehavior.Cascade);                     // 刪群組 → 成員一起刪
        });

        modelBuilder.Entity<Expense>(e =>
        {
            e.Property(x => x.Description).HasMaxLength(200).IsRequired();
            e.Property(x => x.Amount).HasPrecision(12, 2);
            e.HasOne(x => x.Group)
             .WithMany(g => g.Expenses)
             .HasForeignKey(x => x.GroupId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.PaidBy)
             .WithMany()
             .HasForeignKey(x => x.PaidByMemberId)
             .OnDelete(DeleteBehavior.Restrict);                    // 有付款紀錄的成員不能刪
            e.Property(x => x.Currency).HasMaxLength(3).IsRequired();
            e.Property(x => x.OriginalAmount).HasPrecision(14, 2);
            e.Property(x => x.ExchangeRate).HasPrecision(18, 9);
        });

        modelBuilder.Entity<ExpenseShare>(e =>
        {
            e.Property(s => s.ShareAmount).HasPrecision(12, 2);
            e.HasIndex(s => new { s.ExpenseId, s.MemberId }).IsUnique(); // 同一筆支出每人只分攤一次
            e.HasOne(s => s.Expense)
             .WithMany(x => x.Shares)
             .HasForeignKey(s => s.ExpenseId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(s => s.Member)
             .WithMany()
             .HasForeignKey(s => s.MemberId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}