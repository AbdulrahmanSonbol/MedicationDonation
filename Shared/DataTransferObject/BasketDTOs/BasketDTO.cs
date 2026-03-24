using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DataTransferObject.BasketDTOs
{
    public record BasketDTO(string Id, ICollection<BasketItemDTO> Items);

    //public class BasketDTO
    //{
    //    public string Id { get; set; } = default!;
    //    public ICollection<BasketItemDTO> Items { get; set; } = new List<BasketItemDTO>();
    //}
}
