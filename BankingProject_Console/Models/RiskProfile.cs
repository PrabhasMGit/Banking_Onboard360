using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BankingProject_Console.Models
{
	public enum riskLevel
	{
		LOW, MEDIUM, HIGH
	}
	public class RiskProfile
	{
		[Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int riskId { get; set; }
		[ForeignKey("Customer")]
		public int customerId { get; set; }
		public int score { get; set; }
		public riskLevel riskLevel { get; set; }
		public Customer Customer { get; set; }
	}
}
