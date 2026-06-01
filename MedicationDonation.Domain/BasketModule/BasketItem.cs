using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.BasketModule
{
    public class BasketItem
    {
        public int Id { get; set; }
        public decimal Price { get; set; } = 10;
        public string MedicinName { get; set; } = default!;

        public string PictureUrl { get; set; } = default!;

        public int Quantity { get; set; }
    }
}
