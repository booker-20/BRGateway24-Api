namespace BRGateway24.Models
{
    public class AccountBalanceModel
    {
        public string OurBranchID { get; set; } 
        public string AccountID { get; set; }
        public string IdentityTypeID { get; set; }
        public string IdentityValue { get; set; }
        public string SourceID { get; set; }

    }
    public class AccountVerificationDetails
    {
        public string AccountID { get; set; }
        public string SessionID { get; set; } = "";
       // public string IdentityValue { get; set; }
      //  public string SourceID { get; set; }

    }
    public class AccountTransactionHistory
    {
        public string AccountID { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        // public string IdentityValue { get; set; }
        //  public string SourceID { get; set; }

    }
    public class GeneralCall
    {
      
        public string SessionID { get; set; } = "";
        // public string IdentityValue { get; set; }
        //  public string SourceID { get; set; }

    }
    public class AccountDetailsModel
    {
        public string AccountID { get; set; }
        public string IdentityTypeID { get; set; }
        public string IdentityValue { get; set; }
        public string SourceID { get; set; }

    }

    public class AccountSignatories
    {
        public string AccountID { get; set; }

    }



}
