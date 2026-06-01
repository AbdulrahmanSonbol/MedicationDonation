using Shared.CommonResult;
using Shared.DataTransferObject.BasketDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface IPaymentService
    {
        Task<Result<BasketDTO>> CreatePlatementIntentAsync(String BasketId);
    }
}
