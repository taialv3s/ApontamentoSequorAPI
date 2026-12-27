using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApontamentoAPI.Models.Contracts
{
    public record MaterialDto(string MaterialCode, string MaterialDescription);
    public record OrderDto(
        string Order,
        decimal Quantity,
        string ProductCode,
        string ProductDescription,
        string image,
        decimal CycleTime,
        List<MaterialDto> Materials
    );
    public record OrdersResponse(List<OrderDto> Orders);
    public record ProductionItemDto(
        string Order,
        string MaterialCode,
        string Date,
        decimal Quantity,
        decimal CycleTime
    );
    public record ProductionResponse(List<ProductionItemDto> Productions);
    public record SetProductionRequest(
        string Email,
        string Order,
        string ProductionDate,
        string ProductionTime,
        decimal Quantity,
        string MaterialCode,
        decimal CycleTime
    );
    public record SetProductionResponse(int Status, string Type, string Description);
}