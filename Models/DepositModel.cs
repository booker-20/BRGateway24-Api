using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace BRGateway24.Models
{
    public class DepositModel
    {
    }

    public class AddFDAccountRequest
    {
        public string PhoneNumber { get; set; }
        public string IDNumber { get; set; }
        public string DepositProductID { get; set; }
        public string OperationalAccountID { get; set; }
        public string    Amount { get; set; }
        public string InterestRate { get; set; }
        public string StartDate { get; set; }
        public string Term { get; set; }
        public string MatureDate { get; set; }
        public string InterestFrequency { get; set; }
        public string DepositRenewalModeID { get; set; }
        public string TypeID { get; set; }

    }
    public class GetFDAccountsRequest
    {
        public string ClientID {  get; set; }

    }

    public class StopFDAccountsRequest
    {
        public string AccountID { get; set; }
        public string ReceiptID { get; set; }
       // public string ClientID { get; set; }
        

    }


    public class FDCalculator
    {
        public string Amount { get; set; }
        public string Rate { get; set; } = string.Empty;
        public string Months { get; set; }
   

    }

    

    public class GoalBasedSavingRequest
    {

        public string AccountID { get; set; }
        public string RDInstFrequencyID { get; set; }
        public string ValueDate { get; set; }
        public string Amount { get; set; }
        public string Interestrate { get; set; }= string.Empty;
        public string MaturityDate { get; set; }
        public string MaturityAmount { get; set; } = string.Empty;
        public string Remarks { get; set; }

    }

       
}
