using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Exceptions
{
    public abstract class NotFoundException(string Message) : Exception(Message)
    {

    }

    public sealed class MedicineNotFoundException(int Id) : NotFoundException($"Medicine with id {Id} not found.");

    public sealed class BasketNotFoundException(string Id) : NotFoundException($"Basket with id {Id} not found.");

    
}
