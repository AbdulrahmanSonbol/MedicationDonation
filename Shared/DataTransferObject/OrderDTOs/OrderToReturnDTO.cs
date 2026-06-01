using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DataTransferObject.OrderDTOs
{
    public class OrderToReturnDTO
    {
        public Guid Id { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public ICollection<OrderItemDTO> Items { get; set; } = new List<OrderItemDTO>();
        public AddressDTO Address { get; set; } = null!;
        public string DelivryMethod { get; set; } = string.Empty;
        public string OrderStatus { get; set; } = string.Empty;
        public DateTimeOffset OrderDate { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Total { get; set; }
    }
}
