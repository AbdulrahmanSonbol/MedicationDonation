using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.BasketModule
{
    public class CustomerBasket 
    {
        public string Id { get; set; } = default!; // GUID : Created from client [Frontend]

        public ICollection<BasketItem> Items { get; set; } = [];

        public int? DeliveryMethodId { get; set; }
        public string? PaymentIntentId { get; set; }
        public string? ClientSecret { get; set; }
        public decimal? ShippingCost { get; set; }
    }
}
