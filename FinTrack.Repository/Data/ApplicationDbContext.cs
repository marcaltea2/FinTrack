 using FinTrack.Domain.Entities.Account;
using FinTrack.Domain.Entities.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Repository.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    { 
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<User>().ToTable("Users", "Identity");
            builder.Entity<IdentityRole>().ToTable("Roles", "Identity");
            builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles", "Identity");
            builder.Entity<IdentityUserClaim<string>>().ToTable("UserClaims", "Identity");
            builder.Entity<IdentityUserLogin<string>>().ToTable("UserLogins", "Identity");
            builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims", "Identity");
            builder.Entity<IdentityUserToken<string>>().ToTable("UserTokens", "Identity");
            builder.Entity<Budget>().ToTable("Budgets", "Fintrack");
            builder.Entity<Category>().ToTable("Categories", "Fintrack");
            builder.Entity<Transaction>().ToTable("Transactions", "Fintrack");
            builder.Entity<Wallet>().ToTable("Wallets", "Fintrack");
            builder.Entity<Savings>().ToTable("Savings", "Fintrack");
            builder.Entity<Transfer>().ToTable("Transfers", "Fintrack");
            builder.Entity<ScheduleTransaction>().ToTable("ScheduleTransactions", "Fintrack");


            builder.Entity<User>(entity =>
            {
                entity.OwnsOne(e => e.TimeStamp);
                entity.OwnsOne(e => e.AuditStamp);

                // one user -> many budgets
                entity.HasMany(u => u.Budgets)
                      .WithOne(b => b.User)
                      .HasForeignKey(b => b.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(u => u.Categories)
                      .WithOne(c => c.User)
                      .HasForeignKey(c => c.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(u => u.Wallets)
                      .WithOne(w => w.User)
                      .HasForeignKey(w => w.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(u => u.Savings)
                      .WithOne(s => s.User)
                      .HasForeignKey(s => s.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(u => u.Transfers)
                      .WithOne(t => t.User)
                      .HasForeignKey(t => t.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(u => u.Transactions)
                      .WithOne(t => t.User)
                      .HasForeignKey(t => t.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(u => u.ScheduleTransactions)
                      .WithOne(s =>s.User)
                      .HasForeignKey(s => s.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Budget>(entity =>
            {
                entity.OwnsOne(e => e.TimeStamp);
                entity.OwnsOne(e => e.AuditStamp);
            });

            builder.Entity<Category>(entity =>
            {
                entity.OwnsOne(e => e.TimeStamp);
                entity.OwnsOne(e => e.AuditStamp);

                entity.HasMany(c => c.Budgets)
                      .WithOne(b => b.Category)
                      .HasForeignKey(b => b.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(c => c.Transactions)
                      .WithOne(t => t.Category)
                      .HasForeignKey(t => t.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(c => c.ScheduleTransactions)
                      .WithOne(s => s.Category)
                      .HasForeignKey(s => s.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<ScheduleTransaction>(entity =>
            {
                entity.OwnsOne(e => e.TimeStamp);
                entity.OwnsOne(e => e.AuditStamp);
            });

            builder.Entity<Savings>(entity =>
            {
                entity.OwnsOne(e => e.TimeStamp);
                entity.OwnsOne(e => e.AuditStamp);
            });

            builder.Entity<Transaction>(entity =>
            {
                entity.OwnsOne(e => e.TimeStamp);
                entity.OwnsOne(e => e.AuditStamp);
            });

            builder.Entity<Wallet>(entity =>
            {
                entity.OwnsOne(e => e.TimeStamp);
                entity.OwnsOne(e => e.AuditStamp);

                entity.HasMany(w => w.Transactions)
                      .WithOne(t => t.Wallet)
                      .HasForeignKey(t => t.WalletId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(w => w.ScheduleTransactions)
                      .WithOne(t => t.Wallet)
                      .HasForeignKey(t => t.WalletId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Transfer>(entity =>
            {
                entity.OwnsOne(e => e.TimeStamp);
                entity.OwnsOne(e => e.AuditStamp);
            });
        }

        public DbSet<Budget> Budgets { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<Savings> Savings { get; set; }
        public DbSet<Transfer> Transfers { get; set; }
        public DbSet<ScheduleTransaction> ScheduleTransactions { get; set; }
    }
}
