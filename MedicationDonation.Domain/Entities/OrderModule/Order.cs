using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.OrderModule
{
    public class Order : BaseEntity<Guid>
    {
        public string UserEmail { get; set; } = default!;
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;
        public OrderStatus OrderStatus { get; set; } = OrderStatus.Pending;
        public OrderAdderess Adderess { get; set; } = default!;
        public decimal SubTotal { get; set; } // Total Price Of Item
        public bool IsDeleted { get; set; } = false;

        //public decimal Total { get; set; } // SubTotal + DelivryMethodCost
        public decimal GetTotal () => SubTotal + DelivryMethod.Price; // Method To Get Total Price Of Order

        // Relations
        public DelivryMethod DelivryMethod { get; set; } = default!;
        public int DelivryMethodId { get; set; }// FI

        public ICollection<OrderItem> Items { get; set; } = [];



        public string? PaymentIntentId { get; set; }




    }
}
