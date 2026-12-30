namespace BRGateway24.Models
{

    public class LoanCalculatorModel
    {
    }

    public class LoanCalculationRequest 
    {
        public string PrincipalAmount { get; set; }
        public string InterestRate { get; set; }
        public string CalculationMethod { get; set; }
        public string PeriodTypeID { get; set; }
        public string FrequencyID { get; set; }
        public string Term { get; set; }
        public string NoOfInstallments { get; set; }
        public string CalculationPeriod { get; set; }
        public string RoundingID { get; set; }
        public string IntRoundingID { get; set; }
        public string LoanDisbursementDate { get; set; }
        public string Rule78 { get; set; }
        public string GracePeriod { get; set; }
        public string TermExcludesGracePeriod { get; set; }
        public string CollectInterestDuringGracePeriod { get; set; }


    }

    public class MiniLoanCalculationRequest 
    {
        public string ClientID { get; set; }
        public string ProductID { get; set; }
        public double InterestRate { get; set; }
        public string LoanAmount { get; set; }
        public string LoanTerm { get; set; }
        public string DisbursementDate { get; set; }

    
    }

}
