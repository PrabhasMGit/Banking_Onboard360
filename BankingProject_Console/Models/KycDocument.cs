using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BankingProject_Console.Models
{
	public enum verificationStatus
	{
			PENDING, VERIFIED, REJECTED
	}
	public class KycDocument
	{
		[Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int documentId { get; set; }
		[ForeignKey("Customer")]
		public int customerId { get; set; }
		[Required,MaxLength(50)]
		public string documentType { get; set; }
		[Required,MaxLength(255)]
		public string filePath { get; set; }
		public verificationStatus verificationStatus { get; set; }
		public Customer Customer { get; set; }

	}
}
