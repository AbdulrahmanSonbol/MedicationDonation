using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DataTransferObject.OrderDTOs
{
    public record OrderDTO(string BasketId, int DelivryMethodId, AddressDTO Address);
    
    
}
