using System;
using System.Collections.Generic;
using System.Text;
using BankingProject_Console.Data;
using BankingProject_Console.Models;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace BankingProject_Console.Repositories
{
	public class AuditRepo
	{
		private readonly BankingProjectDbContext context;
		public AuditRepo()
		{
			context = new BankingProjectDbContext();
		}
		public void LogComplianceEvent(int id,string action,string status,string remarks)
		{
			AuditLog audit= new AuditLog();
			audit.customerId=id;
			audit.action=action;
			audit.status=status;
			audit.remarks=remarks;
			audit.timestamp=DateTime.Now;
			context.AuditLogs.Add(audit);
			context.SaveChanges();
		}
		public void getComplianceReport()
		{
			List<AuditLog> logs=context.AuditLogs.ToList();
			if (logs.Count == 0)
			{
				Console.WriteLine("No compliance events logged.");
				return;
			}
			foreach (AuditLog audit in logs)
			{
				Console.WriteLine($"Log ID: {audit.logId} | Customer ID: {audit.customerId} | Action: {audit.action} | Status: {audit.status} | Remarks: {audit.remarks} | Timestamp: {audit.timestamp}");
			}
		}
	}
}
