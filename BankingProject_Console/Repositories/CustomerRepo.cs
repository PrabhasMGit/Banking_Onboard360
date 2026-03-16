using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Azure;
using BankingProject_Console.Data;
using BankingProject_Console.Models;
using static System.Net.Mime.MediaTypeNames;

namespace BankingProject_Console.Repositories
{
	public class CustomerRepo
	{
		private readonly BankingProjectDbContext context;
		public CustomerRepo()
		{
			context = new BankingProjectDbContext();
		}
		AuditRepo auditRepo = new AuditRepo();
		public Customer Find(object id1)
		{
			int id = (int)id1;
			Customer? found=context.Customers.Find(id);
			return found!;

		}
		public bool Add(Customer customer)
		{
			if(customer==null)
			{
				return false;
			}
			context.Customers.Add(customer);
			context.SaveChanges();
			return true;
		}
		public  Customer getDetailsFromUser()
		{
			Customer customer = new Customer();
			while (true)
			{
				Console.WriteLine("Enter Customer Full Name:");
				string name = Console.ReadLine() ?? "";
				if (Regex.IsMatch(name, @"^[a-zA-Z.\s]+$") && !string.IsNullOrWhiteSpace(name) && name!=".")
				{
					customer.fullName = name;
					break;
				}
				else
				{
					Console.WriteLine("Invalid name format. Please enter a valid full name.");
				}
			}
			while (true)
			{
				Console.WriteLine("Enter Customer Email(gmail only)");
				string email = Console.ReadLine() ?? "";
				if (Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@gmail\.com$"))
				{
					customer.email = email;
					break;
				}
				else
				{
					Console.WriteLine("Invalid email format. Please enter a valid email address.");
				}
			}
			while (true)
			{
				Console.WriteLine("Enter mobile number (10 digits)");
				string mobileNumber = Console.ReadLine() ?? "";
				if (Regex.IsMatch(mobileNumber, @"[6-9]{1}[0-9]{9}$"))
				{
					customer.mobileNumber = mobileNumber;
					break;
				}
				else
				{
					Console.WriteLine("Invalid mobile number format. Please enter a valid 10-digit mobile number.");
				}
			}
			while (true)
			{
				Console.WriteLine("Enter Customer Address(DoorNo Street City State Pincode)");
				string address = Console.ReadLine() ?? "";
				string pattern = @"^\d+\s[a-zA-Z_]+\s[a-zA-Z]+\s[a-zA-Z]+\s\d{6}$";
				if (Regex.IsMatch(address, pattern))
				{
					customer.address = address;
					break;
				}
				else
				{
					Console.WriteLine("Invalid address format. Please enter a valid address in the format: DoorNo Street City State Pincode");
				}

			}
			while (true)
			{
				Console.WriteLine("Enter Customer DateOfBirth(yyyy-mm-dd)");
				if (DateOnly.TryParse(Console.ReadLine(), out DateOnly dob) && dob<DateOnly.FromDateTime(DateTime.Now))
				{
					customer.dateOfBirth = dob;
					break;
				}
				else
				{
					Console.WriteLine("Invalid date format. Please enter a valid date of birth.");
				}
			}
			customer.onboardingStatus = onboardingStatus.NEW;
			return customer;

		}
		public  void registerCustomer()
		{
			Console.WriteLine("You selected: Add New Customer");
			Console.WriteLine("Please enter customer details:");
			Customer customer = getDetailsFromUser();
			if (Add(customer))
			{
				//Logging Credientails Should be added in credential table with username,password,role. Also Create crendential models
				Console.WriteLine($"Customer Register Successfully with customer id:{customer.customerId}");
				auditRepo.LogComplianceEvent(customer.customerId, "customer registration", "Registered", "Registration Successfully");
			}
			else
			{
				Console.WriteLine("Failed to register customer. Please try again.");
				auditRepo.LogComplianceEvent(customer.customerId, "customer registration", "Failed", "Customer object was null");
			}
		}
		public void getCustomerDetails()
		{
			List<Customer> customerList = context.Customers.ToList();
			if(customerList.Count == 0)
			{
				Console.WriteLine("No customers found.");
				return;
			}
			foreach (var v in customerList)
			{
				Console.WriteLine($"Id:{v.customerId} | Name:{v.fullName} | Email:{v.email} | Mobile:{v.mobileNumber} | Address:{v.address} | DateOfBirth:{v.dateOfBirth}| Status:{v.onboardingStatus}");
			}
		}

		public void updateCustomerDetails()
		{
			Console.WriteLine("Enter customer id to update");
			if(!int.TryParse(Console.ReadLine(),out int id))
			{
				Console.WriteLine("Invalid input. Please enter a valid customer id.");
				return;
			}
			Customer obj = Find(id);
			if(obj!=null)
			{
				Customer customer = getDetailsFromUser();
				obj.fullName = customer.fullName;
				obj.email = customer.email;
				obj.mobileNumber = customer.mobileNumber;
				obj.address = customer.address;
				obj.dateOfBirth = customer.dateOfBirth;
				RiskProfile? repo=context.RiskProfiles.FirstOrDefault(r => r.customerId == id);
				if (repo!=null)
				{
					DateOnly today = DateOnly.FromDateTime(DateTime.Now);
					int age = today.Year - obj.dateOfBirth.Year;
					int score = 0;
					if (today < obj.dateOfBirth.AddYears(age))
					{
						age--;
					}
					if (age <= 25)
					{
						score += 20;
						repo.score = score;
						repo.riskLevel = riskLevel.LOW;
					}
					else if (age <= 50)
					{
						score += 30;
						repo.score = score;
						repo.riskLevel = riskLevel.MEDIUM;
					}
					else
					{
						score += 50;
						repo.score = score;
						repo.riskLevel = riskLevel.HIGH;
					}
					context.SaveChanges();
				}
				context.SaveChanges();
				auditRepo.LogComplianceEvent(obj.customerId, "customer update", "Updated", "Customer details updated");
			}
			else
			{
				Console.WriteLine($"Customer not found with the provided id:{id}");
				auditRepo.LogComplianceEvent(id, "customer update", "Failed", "Customer not found with the provided id");
			}

		}

	}
}
