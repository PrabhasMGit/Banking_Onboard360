using System;
using System.Collections.Generic;
using System.Text;
using BankingProject_Console.Data;
using BankingProject_Console.Models;
using static System.Net.Mime.MediaTypeNames;

namespace BankingProject_Console.Repositories
{
	public class AccountRepo
	{
		private readonly BankingProjectDbContext context;
		public AccountRepo()
		{
			context = new BankingProjectDbContext();
		}

		AuditRepo auditRepo = new AuditRepo();
		public bool Add(Account account)
		{
			if (account == null)
			{
				return false;
			}
			context.Accounts.Add(account);
			context.SaveChanges();
			return true;
		}
		public void CreateAccount()
		{
			Console.WriteLine("Please enter account details:");
			Console.WriteLine("Enter Customer Id:");
			if(!int.TryParse(Console.ReadLine(),out int Id))
			{
				Console.WriteLine("Enter valid customer id:");
				return;
			}
			var foundId = context.Customers.Find(Id);
			DateOnly today = DateOnly.FromDateTime(DateTime.Now);
			int age = today.Year - foundId.dateOfBirth.Year;
			if (today < foundId.dateOfBirth.AddYears(age))
			{
				age--;
			}
			if(age<18)
			{
				Console.WriteLine("Customer is underage. Account creation failed.");
				auditRepo.LogComplianceEvent(Id, "account creation", "Failed", "Customer is underage");
				return;
			}
			if (foundId == null)
			{
				Console.WriteLine("Customer not found. Please register as a new customer first.");
				auditRepo.LogComplianceEvent(Id, "account creation", "Failed", "Customer not found");
				return;
			}
			else
			{
				var customer = context.Accounts.FirstOrDefault(a => a.customerId == Id);
				Console.WriteLine("Enter account type(savings/current):");
				string? type = Console.ReadLine();
				if (type.ToUpper() == "SAVINGS" || type.ToUpper() == "CURRENT")
				{
					Account account = new Account();
					if (type.ToUpper() == "SAVINGS" || type.ToUpper() == "CURRENT")
					{

						account.customerId = Id;
						account.accountType = type.ToUpper();
						account.accountStatus = accountStatus.PENDING_APPROVAL;
						account.createdDate = DateOnly.FromDateTime(DateTime.Now);
					}
					else
					{
						Console.WriteLine("Invalid account type. Please enter either 'Savings' or 'Current'.");
						return;
					}
					if (customer == null)
					{
						if (Add(account))
						{
							Console.WriteLine($"Account created successfully with account id:{account.accountId}");
							auditRepo.LogComplianceEvent(Id, "account creation", "Created", "No Remarks");
						}
						else
						{
							Console.WriteLine("Failed to create account. Please try again.");
							auditRepo.LogComplianceEvent(Id, "account creation", "Failed", "Failed to create Account");
						}
						return;
					}

					if (customer.accountType == "SAVINGS")
					{
						if (type.ToUpper() == "CURRENT")
						{
							Add(account);
							Console.WriteLine(" Current Account created successfully.");
							auditRepo.LogComplianceEvent(Id, "multiple accounts creation", "Created", "Created current");
						}
						else
						{
							Console.WriteLine("Customer already has a savings account.You can create an current account");
							auditRepo.LogComplianceEvent(Id, "multiple accounts creation", "Failed", "Customer already has a savings account");
						}
						return;
					}
					else
					{
						if (type.ToUpper() == "SAVINGS")
						{
							Add(account);
							Console.WriteLine("Savings Account created successfully.");
							auditRepo.LogComplianceEvent(Id, "multiple accounts creation", "Created", "Created Savings");
						}
						else
						{
							Console.WriteLine("Customer already has a current account. You can create savings account.");
							auditRepo.LogComplianceEvent(Id, "multiple accounts creation", "Failed", "Customer already has a current account");
						}
						return;
					}
				}
			}
			
		}
		public void getAccountDetails()
		{
			List<Account> accountList = context.Accounts.ToList();
			if (accountList.Count == 0)
			{
				Console.WriteLine("No accounts found.");
				return;
			}
			foreach (var v in accountList)
			{
				Console.WriteLine($"Id:{v.accountId} | CustomerId:{v.customerId} | AccountType:{v.accountType} | AccountStatus:{v.accountStatus} | CreatedDate:{v.createdDate}");
			}
		}
		public void approveAccount()
		{
			Console.WriteLine("Please enter account details to approve:");
			Console.WriteLine("Enter Account Id:");
			int Id = int.Parse(Console.ReadLine() ?? "");
			var foundId = context.Accounts.Find(Id);
			if (foundId == null)
			{
				Console.WriteLine("Account not found. Please create an account first.");
				return;
			}
			else
			{
				if (foundId.accountStatus != accountStatus.PENDING_APPROVAL)
				{
					Console.WriteLine("Account is not pending approval. Please check the account status.");
					return;
				}
				else
				{
					KycDocument? KycStatus = context.KycDocuments.FirstOrDefault(k => k.customerId == foundId.customerId);
					if (KycStatus?.verificationStatus == verificationStatus.VERIFIED)
					{
						var onboardStatus = context.Customers.Find(foundId.customerId);
						foundId.accountStatus = accountStatus.ACTIVE;
						onboardStatus?.onboardingStatus = onboardingStatus.COMPLETED;
						context.SaveChanges();
						Console.WriteLine("Account approved successfully.");
						auditRepo.LogComplianceEvent(onboardStatus.customerId, "Approve Account", "Approved", "Account Approved");
					}
				}
			}
		}
		public void rejectAccount()
		{
			Console.WriteLine("Please enter account details to approve:");
			Console.WriteLine("Enter Account Id:");
			int Id = int.Parse(Console.ReadLine() ?? "");
			var foundId = context.Accounts.Find(Id);
			if (foundId == null)
			{
				Console.WriteLine("Account not found. Please create an account first.");
				return;
			}
			else
			{
				if (foundId.accountStatus != accountStatus.PENDING_APPROVAL)
				{
					Console.WriteLine("Account is not pending approval. Please check the account status.");
					return;
				}
				else
				{
					//KycDocument KycStatus = context.KycDocuments.FirstOrDefault(k => k.customerId == foundId.customerId);
					var onboardStatus = context.Customers.Find(foundId.customerId);
					foundId.accountStatus = accountStatus.REJECTED;
					onboardStatus?.onboardingStatus = onboardingStatus.COMPLETED;
					context.SaveChanges();
					Console.WriteLine("Account rejected successfully.");
					auditRepo.LogComplianceEvent(onboardStatus.customerId , "Approve Account", "Rejected", "Account Rejected");
				}
			}
		}
	}
}
