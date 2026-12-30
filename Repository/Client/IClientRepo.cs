using BRGateway24.Models;

namespace BRGateway24.Repository.Customers
{
    public interface IClientRepo
    {
        public Task<MainResponse> ClientOnboardingAsync(OnBoardingRequest onBoardingRequest);
        public Task<MainResponse> GroupOnboardingAsync(GroupOnBoardingRequest groupOnBoardingRequest);
        public Task<MainResponse> CorprateOnboardingAsync(CorprateOnBoardingRequest corprateOnBoardingRequest);
        public Task<MainResponse> JointOnboardingAsync(JointMemberOnBoardingRequest jointMemberOnBoardingRequest);
        public Task<MainResponse> ClientImagesAsync(PhotoAndSign photoAndSignature);
        public Task<MainResponse> ClientDocsAsync(Documents document);
        public Task<MainResponse> GetClientAsync(ClientSearch clientSearch);

        public Task<MainResponse> clientRelationOnboardingAsync(ClientRelationNew ClientRelationNew);

        public Task<MainResponse> GetClientByUniqueNumberAsync(ClientByUniqueNumber ClientByUniqueNumber);

        public Task<MainResponse> GetClientDetailsAsync(GetClientDetails GetClientDetails);

        public Task<MainResponse> GetClientAccountsAsync(GetClientAccounts GetClientAccounts);

        public Task<MainResponse> GetClientLnEligibilityAsync(GetClientLnEligibility GetClientLnEligibility);
        public Task<MainResponse> GetMemberExitDetailsAsync(GetMemberExitDetails getMemberExitDetails);
        public Task<MainResponse> GetSecurityQuestionAsync(SecurityQuestion SecurityQuestion);
        public Task<MainResponse> ForgotPasswordAsync(ForgotPasswordRequest forgotPasswordRequest);
        public Task<MainResponse> AddChamaAsync(AddChamaRequest AddChamaRequest);
        public Task<MainResponse> AddNonResidentMemberAsync(AddNonResidentMemberRequest addNonResidentMemberRequest);

        public Task<MainResponse> AddEmployeeAsync(OnBoardingRequest onBoardingRequest);

        public Task<MainResponse> AddMinorAsync(MinorOnboarding MinorOnboarding);
   
        public Task<MainResponse> AddIndividalMemberAsync(OnBoardingRequest onBoardingRequest);

        public Task<MainResponse> AddNonIndividalMemberAsync(OnBoardingRequest onBoardingRequest);

        public Task<MainResponse> DMSDocumentsVerificationAsync(DMSDocumentVerificationModel dMSDocumentModel);
        public Task<MainResponse> DMSBoardApprovalAsync(DMSOnBoardApprovalModel dMSOnBoardApprovalModel);
        public Task<MainResponse> AddAccountServiceAsync(AddAccountServiceRequest addAccountServiceRequest);

        public Task<MainResponse> GetSignatoryDetailsAsync(SignatoryDetails signatorydetails);
    }
}
