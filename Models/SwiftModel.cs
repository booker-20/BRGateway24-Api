namespace BRGateway24.Models
{
    public class SwiftModel
    {

    }

    public class SwiftOutgoingRequest
    {

        //public string UniqueRefeferenceNo { get; set; }

    public string OurBranchID { get; set; } 

public string IsBranchLevel  { get; set; }

public string AmlPass { get; set; }

public string AccountID { get; set; }

public string TrxAmount { get; set; }

public string drTransactionDescription { get; set; }


    public string CurrencyID { get; set; }
    public string MessageID { get; set; }
    //public string stringUniqueReferenceNo { get; set; }
    //public string CreatedBy { get; set; }
    public string Email { get; set; }
    public string Amount { get; set; }
    public string BeneficiaryName { get; set; }
    public string BeneficiaryAccountID { get; set; }
    public string BeneficiaryBranchID {  get; set; }
    public string Bank { get; set; }

    public string CustomerAccountType { get; set; }
    public string CustomerAccountName { get; set; }
    public string CustomerBranchID { get; set; }
    public string Remarks { get; set; }
    public string WaveCharges { get; set; }
    public string BeneficiaryAmount { get; set; }
    public string TrxDescription { get; set; }

    public string SwiftCode { get; set; }
    public string ExchangeRate { get; set; }
    public string SwiftInstrumentType { get; set; }

    public string ForeignAmount { get; set; }

    public string AccountCurrencyID { get; set; }

    }
}
