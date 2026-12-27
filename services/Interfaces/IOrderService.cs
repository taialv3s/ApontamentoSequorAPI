using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApontamentoAPI.Models.Contracts;

namespace ApontamentoAPI.services.Interfaces
{
    public interface IOrderService
    {
        Task<OrdersResponse> GetOrdersAsync(CancellationToken ct = default);
        Task<ProductionResponse> GetProductionAsync(string? email, CancellationToken ct = default);
        Task<SetProductionResponse> SetProductionAsync(SetProductionRequest request, CancellationToken ct = default);
    }
}