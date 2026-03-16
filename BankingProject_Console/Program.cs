using BankingProject_Console.Data;
using BankingProject_Console.Models;
using BankingProject_Console.Repositories;
namespace BankingProject_Console
{
	class Program
	{
		static void Main(string[] args)
		{
			//BankingProjectDbContext context = new BankingProjectDbContext();
			CustomerRepo repo = new CustomerRepo();
			KycRepo kycRepo = new KycRepo();
			RiskRepo riskRepo = new RiskRepo();
			AccountRepo accountRepo = new AccountRepo();
			AuditRepo auditRepo = new AuditRepo();
			Console.WriteLine("==========Welcome to the Banking Project Console Application!===========");
			Console.WriteLine();
			while (true)
			{
				Console.WriteLine("\n--- Main Menu: Select Your Role ---");
				Console.WriteLine("1. Customer");
				Console.WriteLine("2. KYC Officer");
				Console.WriteLine("3. Compliance Officer");
				Console.WriteLine("4. Admin");
				Console.WriteLine("5. Exit");
				Console.Write("Enter choice: ");

				if (!int.TryParse(Console.ReadLine(), out int roleChoice))

				{
					Console.WriteLine("Invalid Input. Please enter a number.");
					continue;
				}
				if (roleChoice == 5)
				{
					Console.WriteLine("Exiting the application. Thank you!");
					break;
				}
				switch (roleChoice)
				{
					case 1: // Customer
						Console.WriteLine("\nCustomer Menu");
						while (true)
						{
							Console.WriteLine("1. Add Customer\n2. Update Customer\n3. Upload KYC\n4. Create Account\n5. Back");
							if (int.TryParse(Console.ReadLine(), out int cChoice))
							{
								if (cChoice == 1) repo.registerCustomer();
								else if (cChoice == 2) repo.updateCustomerDetails();
								else if (cChoice == 3) kycRepo.UploadDocuments();
								else if (cChoice == 4) accountRepo.CreateAccount();
							}
							break;
						}
						break;
					case 2: // KYC Officer
						Console.WriteLine("\nKYC Officer Menu");
						while (true)
						{
							Console.WriteLine("1. KYC Verification\n2. Get KYC Details\n3. Back");
							if (int.TryParse(Console.ReadLine(), out int kChoice))
							{
								if (kChoice == 1) kycRepo.VerifyDocuments();
								//else if (kChoice == 2) kycRepo.VerifyDocuments(); // Use your existing verify/accept logic
								else if (kChoice == 2) kycRepo.getKycDetails();
							}
							break;
						}
						break;
					case 3: 
						Console.WriteLine("\nCompliance Officer Menu");
						while (true)
						{
							Console.WriteLine("1. Calculate Risk\n2. View Risk\n3. Accept Account\n4. Reject Account\n5.Account Details\n6. Back");
							if (int.TryParse(Console.ReadLine(), out int compChoice))
							{
								if (compChoice == 1) riskRepo.calculateRiskProfile();
								else if (compChoice == 2) riskRepo.getRiskResult();
								else if (compChoice == 3) accountRepo.approveAccount();
								else if (compChoice == 4) accountRepo.rejectAccount();
								else if (compChoice == 5) accountRepo.getAccountDetails();
							}
							break;
						}
						break;
					case 4: // Admin
						Console.WriteLine("\nAdmin Menu");
						while (true)
						{
							Console.WriteLine("Please select an option from the menu below:");
							Console.WriteLine("1. Add New Customer");
							Console.WriteLine("2. Update Customer Details");
							Console.WriteLine("3. View Customer Details");
							Console.WriteLine("4. Upload KYC Document");
							Console.WriteLine("5. Verify Document Details");
							Console.WriteLine("6. get Kyc Details");
							Console.WriteLine("7. Calculate Risk Profile");
							Console.WriteLine("8. View Customer Risk Profile");
							Console.WriteLine("9. Create Account");
							Console.WriteLine("10. Approrve Account");
							Console.WriteLine("11. Reject Account");
							Console.WriteLine("12. View Audit Logs");
							Console.WriteLine("13. Account Details");
							Console.WriteLine("14. Exit");
							if (!int.TryParse(Console.ReadLine(), out int a))
							{
								Console.WriteLine("Invalid Options.Please enter a number");
								continue;
							}

							if (a == 1)
							{
								repo.registerCustomer();
							}

							else if (a == 2)
							{
								Console.WriteLine("You selected: Update Customer Details");
								repo.updateCustomerDetails();
							}
							else if (a == 3)
							{
								Console.WriteLine("Displaying Customer Details");
								repo.getCustomerDetails();
							}
							else if (a == 4)
							{
								Console.WriteLine("You selected: Upload KYC Document");
								kycRepo.UploadDocuments();
							}
							else if (a == 5)
							{
								Console.WriteLine("You selected: Verify Document Details");
								kycRepo.VerifyDocuments();
							}

							else if (a == 6)
							{
								Console.WriteLine("Displaying Document Details");
								kycRepo.getKycDetails();
							}

							else if (a == 7)
							{
								Console.WriteLine("You selected: Calculate Risk Profile");
								riskRepo.calculateRiskProfile();
							}
							else if (a == 8)
							{
								Console.WriteLine("Displaying Customer Risk Profile");
								riskRepo.getRiskResult();
							}
							else if (a == 9)
							{
								Console.WriteLine("You selected: Create Account");
								accountRepo.CreateAccount();
							}
							else if (a == 10)
							{
								Console.WriteLine("You selected: Approve account");
								accountRepo.approveAccount();
							}
							else if (a == 11)
							{
								Console.WriteLine("You selected: reject account");
								accountRepo.rejectAccount();
							}
							else if (a == 12)
							{
								Console.WriteLine("Displaying Audit Logs");
								auditRepo.getComplianceReport();
							}
							else if(a==13)
							{
								Console.WriteLine("Displaying Account Details");
								accountRepo.getAccountDetails();
							}
							else if (a == 14)
							{
								Console.WriteLine("Exiting the admin service.");
								break;
							}
							else
							{
								Console.WriteLine("Invalid option. Please try again.");
							}
						}
						break;
					default:
						Console.WriteLine("Invalid role selected.");
						break;
				}

			}

		}

	}

}
