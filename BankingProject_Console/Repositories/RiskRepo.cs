using System;
using System.Collections.Generic;
using System.Text;
using BankingProject_Console.Data;
using BankingProject_Console.Models;

namespace BankingProject_Console.Repositories
{
	public class RiskRepo
	{
		private readonly BankingProjectDbContext context;
		public RiskRepo()
		{
			context = new BankingProjectDbContext();
		}
		AuditRepo auditRepo = new AuditRepo();
		public bool Add(RiskProfile risk)
		{
			if (risk != null)
			{
				context.RiskProfiles.Add(risk);
				context.SaveChanges();
				return true;

			}
			else
			{
				return false;
			}
		}
		public RiskProfile Find(object id)
		{
			RiskProfile? found=context.RiskProfiles.Find((int)id);
			return found!;
		}
		public void calculateRiskProfile()
		{
			Console.WriteLine("Enter Customer Id to calculate risk profile:");
			int id = int.Parse(Console.ReadLine() ?? "");
			Customer? found = context.Customers.Find(id);
			if (found != null)
			{
				RiskProfile? rstatus = context.RiskProfiles.FirstOrDefault(x => x.customerId == id);
				if (rstatus == null)
				{
					DateOnly today = DateOnly.FromDateTime(DateTime.Now);
					int age = today.Year - found.dateOfBirth.Year;
					RiskProfile r=new RiskProfile();
					r.customerId = id;
					int score = 0;
					if(today< found.dateOfBirth.AddYears(age))
					{
						age--;
					}
					if(age<=25)
					{
						score += 20;
						r.score = score;
						r.riskLevel = riskLevel.LOW;
					}
					else if(age<=50)
					{
						score += 30;
						r.score = score;
						r.riskLevel=riskLevel.MEDIUM;
					}
					else
					{
						score += 50;
						r.score = score;
						r.riskLevel = riskLevel.HIGH;
					}
					if(Add(r))
					{
						Console.WriteLine("risk profile calculated and added to database successfully");
						auditRepo.LogComplianceEvent(id, "Risk Profile Calculation", "Calculated", $"Risk Score Calculation");
					}
					else
					{
						Console.WriteLine("Failed to add risk profile to database");
						auditRepo.LogComplianceEvent(id, "Risk Profile Calculation", "Failed", "Failed to add risk profile to database");
					}
					context.SaveChanges();
				}
				else
				{
					Console.WriteLine("Risk profile already exists for this customer");
					auditRepo.LogComplianceEvent(id, "Risk Profile Calculation", "Failed", "Risk profile already exists for this customer");

				}

			}
	
		}
		public void getRiskResult()
		{
			List<RiskProfile> list = context.RiskProfiles.ToList();
			if (list.Count()!=0)
			{
				foreach (var v in list)
				{
					Console.WriteLine($"RiskId:{v.riskId} | CustomerId:{v.customerId} | RiskScore:{v.score} | RiskLevel:{v.riskLevel}");
				}
			}
			else
			{
				Console.WriteLine("No risk profiles found in the database.");
			}
		}
	}
}
