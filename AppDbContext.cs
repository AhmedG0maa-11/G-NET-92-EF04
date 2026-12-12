using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Assignment_04
{
    public class AppDbContext : DbContext
    {
        public DbSet<Branch> Branches => Set<Branch>();
        public DbSet<Manager> Managers => Set<Manager>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<CustomerAccount> CustomerAccounts => Set<CustomerAccount>();
        public DbSet<Transaction> Transactions => Set<Transaction>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=.;Database=NationalBankDb;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Branch>(e =>
            {
                e.HasKey(b => b.Code);
                e.Property(b => b.Code).HasMaxLength(20);
                e.Property(b => b.Name).IsRequired().HasMaxLength(150);
                e.Property(b => b.Address).IsRequired().HasMaxLength(250);
                e.Property(b => b.PhoneNumber).IsRequired().HasMaxLength(25);
            });

            modelBuilder.Entity<Manager>(e =>
            {
                e.HasKey(m => m.Id);
                e.Property(m => m.FullName).IsRequired().HasMaxLength(150);
                e.Property(m => m.Email).IsRequired().HasMaxLength(150);
                e.Property(m => m.PhoneNumber).IsRequired().HasMaxLength(25);
                e.Property(m => m.BranchCode).HasMaxLength(20);

                e.HasOne(m => m.Branch)
                 .WithOne(b => b.Manager)
                 .HasForeignKey<Manager>(m => m.BranchCode)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(m => m.BranchCode).IsUnique();
            });

            modelBuilder.Entity<Customer>(e =>
            {
                e.HasKey(c => c.Id);
                e.Property(c => c.FullName).IsRequired().HasMaxLength(150);
                e.Property(c => c.NationalId).IsRequired().HasMaxLength(30);
                e.HasIndex(c => c.NationalId).IsUnique();
                e.Property(c => c.Email).IsRequired().HasMaxLength(150);
                e.Property(c => c.PhoneNumber).IsRequired().HasMaxLength(25);
                e.Property(c => c.Address).IsRequired().HasMaxLength(250);
                e.Property(c => c.CustomerType).HasConversion<string>().HasMaxLength(20);
            });

            modelBuilder.Entity<Account>(e =>
            {
                e.HasKey(a => a.AccountNumber);
                e.Property(a => a.AccountNumber).HasMaxLength(30);
                e.Property(a => a.CurrentBalance).HasColumnType("decimal(18,2)");
                e.Property(a => a.AccountType).HasConversion<string>().HasMaxLength(20);
                e.Property(a => a.BranchCode).HasMaxLength(20);

                e.HasOne(a => a.Branch)
                 .WithMany(b => b.Accounts)
                 .HasForeignKey(a => a.BranchCode)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<CustomerAccount>(e =>
            {
                e.HasKey(ca => new { ca.CustomerId, ca.AccountNumber });
                e.Property(ca => ca.AccountNumber).HasMaxLength(30);
                e.Property(ca => ca.OwnershipType).HasConversion<string>().HasMaxLength(20);
                e.Property(ca => ca.AccountStatus).HasConversion<string>().HasMaxLength(20);

                e.HasOne(ca => ca.Customer)
                 .WithMany(c => c.CustomerAccounts)
                 .HasForeignKey(ca => ca.CustomerId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(ca => ca.Account)
                 .WithMany(a => a.CustomerAccounts)
                 .HasForeignKey(ca => ca.AccountNumber)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Transaction>(e =>
            {
                e.HasKey(t => t.TransactionNumber);
                e.Property(t => t.TransactionNumber).HasMaxLength(40);
                e.Property(t => t.Amount).HasColumnType("decimal(18,2)");
                e.Property(t => t.TransactionType).HasConversion<string>().HasMaxLength(20);
                e.Property(t => t.Note).HasMaxLength(300);
                e.Property(t => t.AccountNumber).HasMaxLength(30);

                e.HasOne(t => t.Account)
                 .WithMany(a => a.Transactions)
                 .HasForeignKey(t => t.AccountNumber)
                 .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
