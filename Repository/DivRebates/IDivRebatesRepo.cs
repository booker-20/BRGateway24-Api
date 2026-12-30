using BRGateway24.Models;

namespace BRGateway24.Repository.DivRebatesRepo
{
    public interface IDivRebatesRepo
    {
       public Task<MainResponse> GetCustomerDivRebateAsync(DivRebatesRequest divrebatesrequest);
       //public  Task<MainResponse> PostCustomerDivRebateAsync(DivRebatesPost divrebatesPost);
        public  Task<MainResponse> PostCustomerDivRebateAsync(List<object> metadata, List<object> data);




    }
}


