using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BankingProject_Console.Models
{
	public class AuditLog
	{
		[Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int logId { get; set; }
		[ForeignKey("Customer")]
		public int customerId { get; set; }

		[Required,MaxLength(100)]
		public string action { get; set; }
		[Required,MaxLength(100)]
		public string status { get; set; }
		[MaxLength(100)]
		public string remarks { get; set; }
		public DateTime timestamp { get; set; }
		public Customer Customer { get; set; }

	}
}
