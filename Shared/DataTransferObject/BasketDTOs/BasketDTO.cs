using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DataTransferObject.BasketDTOs
{
    public record BasketDTO(string Id, ICollection<BasketItemDTO> Items,
          int? DeliveryMethodId,
          string? PaymentIntentId,
          string? ClientSecret,
          decimal? ShippingCost);
}

