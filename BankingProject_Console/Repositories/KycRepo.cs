using System;
using System.Collections.Generic;
using System.Text;
using BankingProject_Console.Data;
using BankingProject_Console.Models;

namespace BankingProject_Console.Repositories
{
	public class KycRepo
	{
		private readonly BankingProjectDbContext context;
		public KycRepo()
		{
			context = new BankingProjectDbContext();
		}
		AuditRepo auditRepo = new AuditRepo();
		public KycDocument Find(object id1)
		{
			int id = (int)id1;
			KycDocument found = context.KycDocuments.Find(id);
			return found;

		}
		public bool Add(KycDocument documents)
		{
			if (documents == null)
			{
				return false;
			}
			context.KycDocuments.Add(documents);
			Customer customer=context.Customers.Find(documents.customerId);
			if (customer != null)
			{
				customer.onboardingStatus = onboardingStatus.IN_PROGRESS;
			}
			context.SaveChanges();
			return true;
		}
		public void UploadDocuments()
		{
			Console.WriteLine("Please enter document details to upload:");
			Console.WriteLine("Enter Customer Id:");
			int Id = int.Parse(Console.ReadLine()??"");
			CustomerRepo customerRepo = new CustomerRepo();
			//Customer foundId = customerRepo.Find(Id);
			try
			{
				Customer foundId = customerRepo.Find(Id);
				if (foundId == null)
				{
					Console.WriteLine("Customer not found. Please register as a new customer first.");
				}
			}
			catch (Exception e)
			{
				auditRepo.LogComplianceEvent(Id, "Upload Documents", "Failed", $"Exception {e}");
			}
			var doc = context.KycDocuments.FirstOrDefault(x => x.customerId == Id);
			if (doc!= null)
			{
				Console.WriteLine("Documents already exist for this customer. Please wait for verification.");
				auditRepo.LogComplianceEvent(Id, "Upload Documents", "Failed", "Documents Already Exist");
			}
			else
			{
				KycDocument documents = new KycDocument();
				documents.customerId = Id;
				Console.WriteLine("Enter Document Type(Aadhar/Pan)");
				string type = Console.ReadLine() ?? "";
				if(type.ToUpper() == "AADHAR")
				{
					documents.documentType = "Aadhar";
				}
				else if(type.ToUpper() == "PAN")
				{
					documents.documentType = "Pan";
				}
				else
				{
					Console.WriteLine("Invalid document type. Please enter 'Aadhar' or 'Pan'.");
					auditRepo.LogComplianceEvent(Id, "Upload Documents", "Failed", "Invalid Document Type");
					return;
				}
				Console.WriteLine("Upload file");
				documents.filePath = Console.ReadLine() ?? "";
				documents.verificationStatus = verificationStatus.PENDING;
				if (Add(documents))
				{
					Console.WriteLine("Documents Uploded Successfully");
					auditRepo.LogComplianceEvent(Id, "Upload Documents", "Success", "Documents Uploaded Successfully");
				}
				else
				{
					Console.WriteLine("Failed to upload documents. Please try again.");
					auditRepo.LogComplianceEvent(Id, "Upload Documents", "Failed", "Unknown Error");
				}
			}
		}
		public void getKycDetails()
		{
			List<KycDocument> KycList = context.KycDocuments.ToList();
			if(KycList.Count == 0)
			{
				Console.WriteLine("No Kyc Details found.");
				return;
			}
			foreach (var v in KycList)
			{
				Console.WriteLine($"DocumentId:{v.documentId} | CustomerId:{v.customerId} | DocumentType:{v.documentType} | FilePath:{v.filePath} | VerificationStatus:{v.verificationStatus}");
			}
		}
		public void VerifyDocuments()
		{
			Console.WriteLine("Enter Customer Id to verify documents:");
			int id = int.Parse(Console.ReadLine()??"");
			KycDocument doc = context.KycDocuments.FirstOrDefault(x => x.customerId == id);
			if(doc != null)
			{
				var vstatus = context.KycDocuments.FirstOrDefault(x => x.verificationStatus == verificationStatus.PENDING && x.customerId==id);
				if(vstatus == null)
				{
					Console.WriteLine("No pending documents found for this customer.");
					auditRepo.LogComplianceEvent(id, "Document Verification", "Failed", "No Pending Documents Found");
					return;
				}
				Console.WriteLine("Document found. Enter Verification Status(Verified/Rejected)");
				string status = Console.ReadLine() ?? "";
				if(status.ToUpper() == "VERIFIED")
				{
					Console.WriteLine("Document verified successfully.");
					doc.verificationStatus= verificationStatus.VERIFIED;
					auditRepo.LogComplianceEvent(id, "Document Verification", "Success", "Document Verified Successfully");
				}
				else if(status.ToUpper() == "REJECTED")
				{
					Console.WriteLine("Document rejected.");
					doc.verificationStatus = verificationStatus.REJECTED;
					auditRepo.LogComplianceEvent(id, "Document Verification", "Success", "Document Rejected");
				}
				else
				{
					Console.WriteLine("Invalid input. Please enter 'Verified' or 'Rejected'.");
				}
				context.SaveChanges();
			}
			else
			{
				Console.WriteLine("No documents found for this customer.");
				auditRepo.LogComplianceEvent(id, "Document Verification", "Failed", "No Documents Found");

			}

		}
	}
}