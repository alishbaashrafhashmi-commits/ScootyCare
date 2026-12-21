
using Scotty_Care.Models;

namespace Scotty_Care.Models.ViewModels
{
    public class OwnerPurchaseRequestViewModel
    {
        public PurchaseRequest Request { get; set; } = new PurchaseRequest();

        public string BuyerEmail { get; set; } = string.Empty;
    }
}
