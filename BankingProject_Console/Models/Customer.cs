using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BankingProject_Console.Models
{
	public enum onboardingStatus
	{
		NEW, IN_PROGRESS, COMPLETED
	}
	public class Customer
	{
		[Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int customerId { get; set; }

		[Required,MaxLength(100)]
		public string? fullName { get; set;}
		[Required,MaxLength(100)]
		public string? email { get; set;}
		[Required,MaxLength(20),RegularExpression(@"[6-9]{1}[0-9]{9}")]
		public string? mobileNumber { get; set; }
		[Required,MaxLength(100)]
		public string? address { get; set; }
		[Column(TypeName ="date")]
		public DateOnly dateOfBirth { get; set; }
		public onboardingStatus onboardingStatus { get; set; }

		//public KycDocument KycDocuments { get; set; }
		//public RiskProfile RiskProfiles { get; set; }
		public ICollection<Account> Accounts { get; set; }
		public ICollection<AuditLog> AuditLogs { get; set; }

	}
}