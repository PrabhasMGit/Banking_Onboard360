using System;
using System.Collections.Generic;
using System.Text;
using BankingProject_Console.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Protocols;
using System.Configuration;

namespace BankingProject_Console.Data
{
	public class BankingProjectDbContext:DbContext
	{
		public DbSet<Customer> Customers { get; set; }
		public DbSet<KycDocument> KycDocuments { get; set; }
		public DbSet<RiskProfile> RiskProfiles { get; set; }
		public DbSet<AuditLog> AuditLogs { get; set; }
		public DbSet<Account> Accounts { get; set; }

		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			base.OnConfiguring(optionsBuilder);
			string conString = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;
			optionsBuilder.UseSqlServer(conString);
		}
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Customer>()
				.Property(c => c.onboardingStatus)
				.HasConversion<string>();
			modelBuilder.Entity<KycDocument>()
				.Property(C => C.verificationStatus)
				.HasConversion<string>();
			modelBuilder.Entity<RiskProfile>()
				.Property(r => r.riskLevel)
				.HasConversion<string>();
			modelBuilder.Entity<Account>()
				.Property(a => a.accountStatus)
				.HasConversion<string>();
		}

	}
}
