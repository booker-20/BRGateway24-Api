namespace BRGateway24.Models
{
    public class LoanModel
    {
    }
    public class LoanApplicationRequest
    {
        public string MobileNumber { get; set; }
        public string AccountID { get; set; }	
        public string LoanProductID { get; set; }	
        public int LoanAmount { get; set; }	
        public short LoanTerm { get; set; }	
        public string UniqueID { get; set; }
    }
    public class LoanRepaymentRequest
    {
        public string MobileNumber { get; set; }
        public string RepaymentAccountID { get; set; }
        public string LoanProductID { get; set; }
        public int Amount { get; set; }
        public string UniqueID { get; set; }
    }

    public class LoanBalanceRequest
    {
        public string MobileNumber { get; set; }
        public string LoanProductID { get; set; }
        public string UniqueRefID { get; set; }

    }
    public class CLientBasedOnAccountRequest
    {
        public string AccountID { get; set; }
    }
    public class LoanDetailsRequest
    {

    }

    public class LoanOnPhonePaymentRequest
    {
        public string MobileNumber { get; set; }
        public string AccountID { get; set; }
        public string LoanProductID { get; set; }
        public int Amount { get; set; }
        public string UniqueRefID { get; set; }
        public string TrxSource { get; set; }
    }
    public class LoanOnPhoneRequest
    {
        public string MobileNumber { get; set; }
        public string AccountID { get; set; }
        public string LoanProductID { get; set; }
        public int LoanAmount { get; set; }
        public short LoanTerm { get; set; }
        public string UniqueRefID { get; set; }
        public string TrxSource { get; set; }

    }
    public class WFLoanApplicationRequest
    {
        public string WFLoanApplication { get; set; }
        public string strAction { get; set; }
        public string UniqueTrxID { get; set; }
    }
    public class RejectLoanApplicationRequest
    {
        public string ClientID { get; set; }
        public string ApplicationID { get; set; }
        public string RejectReason { get; set; }
        public string UniqueID { get; set; }

    }

    public class LoanRefinance
    {
        public string MySessionID { get; set; }
        public string MyUserID { get; set; }
        public string MySystem { get; set; }
        public string AccountID { get; set; }
        public long LimitAmount { get; set; }
        public string AdditionalLoanAmount { get; set; }
        public string NewLoanTerm { get; set; }
        public string MyLoanAccountsToRefinance { get; set; }
        public long GrossIncome { get; set; }
        public long NetIncome { get; set; }
    }

    public class LoanInitiationDetail
    {
        public string StrAccountID { get; set; }
        public string LoanSeries { get; set; }
        public string ModuleID { get; set; }
        public string EventID { get; set; }
    }

    public class CustomerLoansQuery
    {
        public required string ClientID { get; set; }
    }
    public class LoanRequestCode
    {
        public required string LoanID { get; set; }
    }

    public class LoanVerifyRequestCode
    {
        public required string VerificationCode { get; set; }
    }
    public class LoanEmployementDetailsRequest
    {
        public string ApplicationID { get; set; }
        public string EmployerID { get; set; }
        public string EmployerName { get; set; }
        public string EventID { get; set; }
        public string UniqueID { get; set; }
    }

    public class GetWFLoanGuarantorsRequest
    {
        public string ApplicationID { get; set; }
        public string UniqueRefID {  get; set; }
    }

    public class GetWFLoanGuaranteedRequest
    {
        public string ClientID { get; set; }
        public string UniqueRefID { get; set; }

    }
    public class LoanOnPhoneBalance
    {
        public string MobileNumber { get; set; }
        public string LoanProductID { get; set; }
        public string UniqueRefID { get; set; }
    
    }


    public class LoanOnPhoneLimit
    {
        public string MobileNumber { get; set; }
        public string LoanProductID { get; set; }
        public string UniqueRefID { get; set; }

    }

    public class GetGuarantorEligibilityRequest
    {
        public string ApplicationID { get; set; }
        public string IDNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string UniqueRefID { get; set; }
    }

    public class MaintainLoanDocumentsRequest
    {
        public string? ApplicationID { get;set; }
        public string? DocumentID { get; set; }
        public string? strImage { get; set; }
        public string? Remarks {  get; set; }
        public string? ImageID {  get; set; }
        public string? MimeType {  get; set; }
        public string? EventID {  get; set; }
        public string? UniqueID {  get; set; }
    }


    public class MaintainGuarantorsRequest
    {
        public string ApplicationID { get; set; }         
        public string EventID { get; set; }
        public string UniqueID { get; set; }
        public List<Guarators> guarators { get; set; }
    }


    public class Guarators
    {        
        public string GuarantorID { get; set; }
        public string GuarantorType { get; set; }
        public string GuarantorVerified { get; set; }
        public string AdvGuarantorStatusID { get; set; }
        public double GuaranteeAmount { get; set; }
        public string Remarks { get; set; }
        public string ReplacedGuarantorID { get; set; }
    }

    public class ConsolidatedLoans
    {
        public string ClientID { get; set; }
        public string ProductID { get; set; }
        public int LimitAmount { get; set; }
        public int LoanAmount { get; set; }
        public string AdditionalLoanAmount { get; set; }
        public string NewLoanTerm { get; set; }
        public string MyLoanAccountsToRefinance { get; set; }
        public int GrossIncome { get; set; }
        public int NetIncome { get; set; }
        public string LoanSector { get; set; }
        public string LoanSubSector { get; set; }
        public string LoanSubSectorItem { get; set; }
        public string TrxSource { get; set; }
        public string UniqueID { get; set; }
    }

}
