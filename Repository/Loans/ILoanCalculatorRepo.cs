using BRGateway24.Controllers;
using BRGateway24.Models;

namespace BRGateway24.Repository.Loans
{
    public interface ILoanCalculatorRepo
    {
        //LoanCalculationResponse GetLoanCalculation(LoanCalculationRequest request);
        //public Task<MainResponse> ClientOnboardingAsync(OnBoardingRequest onBoardingRequest);
        public Task<MainResponse> GetLoanCalculationAsync(LoanCalculationRequest request);

        public Task<MainResponse> GetMiniLoanCalculationAsync(MiniLoanCalculationRequest request);


    }
}
