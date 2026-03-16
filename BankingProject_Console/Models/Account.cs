using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BankingProject_Console.Models
{
	public enum accountStatus
	{
		PENDING_APPROVAL,ACTIVE,REJECTED
	}
	public class Account
	{
		[Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int accountId { get; set; }
		[ForeignKey("Customer")]
		public int customerId { get; set; }
		[Required,MaxLength(50)]
		public string? accountType { get; set; }
		public accountStatus accountStatus { get; set; }
		[Column(TypeName ="date")]
		public DateOnly createdDate { get; set; }
		public Customer? Customer { get; set; }
	}
}
