using System.ComponentModel.DataAnnotations;

namespace Shared.DataTransferObject.BasketDTOs
{
    public record BasketItemDTO(
        int Id,
        string MedicinName,
        string PictureUrl,
        [Range(1,3)]
        int Quantity);
    
}