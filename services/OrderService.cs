using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using ApontamentoAPI.Data;
using ApontamentoAPI.Models;
using ApontamentoAPI.Models.Contracts;
using ApontamentoAPI.services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApontamentoAPI.services
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _db;
        private readonly CultureInfo EnUs = CultureInfo.GetCultureInfo("en-US");
        
        public OrderService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<OrdersResponse> GetOrdersAsync(CancellationToken ct = default)
        {
           var orders = await _db.Orders
                .AsNoTracking()
                .Include(o => o.Product)
                    .ThenInclude(p=> p.ProductMaterials)
                        .ThenInclude(pm => pm.Material)
                .Select(o => new OrderDto(
                    o.Order,
                    o.Quantity,
                    o.ProductCode,
                    o.Product.ProductDescription,
                    o.Product.Image,
                    o.Product.CycleTime,
                    o.Product.ProductMaterials
                        .Select(pm => new MaterialDto(pm.MaterialCode, pm.Material.MaterialDescription))
                        .ToList()))
                    .ToListAsync(ct);
                return new OrdersResponse(orders);
        }

        public async Task<ProductionResponse> GetProductionAsync(string? email, CancellationToken ct = default)
        {
            if(string.IsNullOrWhiteSpace(email))
                return new ProductionResponse(new List<ProductionItemDto>());
            
            string normalized = email.Trim().ToLowerInvariant();

            var rows = await _db.Productions
                .AsNoTracking()
                .Where(p => p.Email.ToLower() == normalized)
                .OrderByDescending(p => p.Date)
                .ToListAsync(ct);

            var items = rows.Select(p => new ProductionItemDto(
                p.Order,
                p.MaterialCode,
                p.Date.ToString("M-d-yyyy h:mm:ss tt", EnUs),
                p.Quantity,
                p.CycleTime
            )).ToList();

            return new ProductionResponse(items);
        }

        public async Task<SetProductionResponse> SetProductionAsync(SetProductionRequest request, CancellationToken ct = default)
        {
            if (request is null)
                return new SetProductionResponse(201,"E", "Falha no apontamento - Requisição inválida");

            string email = (request.Email ?? string.Empty).Trim().ToLowerInvariant();

            var user = await _db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email, ct);

            if (user is null)
                return new SetProductionResponse(201,"E", "Falha no apontamento - Usuário não encontrado");
            
            var order = await _db.Orders
            .AsNoTracking()
            .Include(o => o.Product)
                .ThenInclude(p => p.ProductMaterials)
            .FirstOrDefaultAsync(o => o.Order == request.Order, ct);

            if (order is null)
                return new SetProductionResponse(201, "E", "Falha no apontamento - Ordem não cadastrada!");

            bool materialValido = order.Product.ProductMaterials.Any(pm => pm.MaterialCode == request.MaterialCode);
            
            if(!materialValido)
                return new SetProductionResponse(201,"E", "Falha no apontamento - Material não cadastrado para o produto da ordem");

            if(!TryCombineDateTime(request.ProductionDate, request.ProductionTime, out DateTime productionDateTime))
                return new SetProductionResponse(201,"E", "Falha no apontamento - Data e hora inválidas");

            if(productionDateTime.Date < user.InitialDate.Date || productionDateTime.Date > user.EndDate.Date)
                return new SetProductionResponse(201,"E", "Falha no apontamento - Data fora do período permitido");

            if(request.Quantity <= 0 || request.Quantity > order.Quantity)
                return new SetProductionResponse(201,"E", "Falha no apontamento - Quantidade inválida");

            var entity = new ProductionEntity
            {
                Order = order.Order,
                MaterialCode = request.MaterialCode,
                Date = productionDateTime,
                Quantity = request.Quantity,
                CycleTime = request.CycleTime,
                Email = email
            };
            
            _db.Productions.Add(entity);
            await _db.SaveChangesAsync(ct);

            string description = request.CycleTime < order.Product.CycleTime
                ? "Apontamento realizado com sucesso - Ciclo menor que o padrão cadastrado"
                : "Apontamento realizado com sucesso";

            return new SetProductionResponse(200, "S", description);
        }

        private static bool TryCombineDateTime(string? dateStr, string? timeStr, out DateTime result)
        {
            result = default;
            if (string.IsNullOrWhiteSpace(dateStr) || string.IsNullOrWhiteSpace(timeStr))
                return false;

            if (!DateTime.TryParseExact(dateStr.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime d))
                return false;

            TimeSpan time = TimeSpan.Zero;
            if (!string.IsNullOrWhiteSpace(timeStr))
            {
                string[] timeFormats = { "hh\\:mm\\:ss", "h\\:mm\\:ss", "hh\\:mm", "h\\:mm" };
                if (!TimeSpan.TryParseExact(timeStr.Trim(), timeFormats, CultureInfo.InvariantCulture, out time))
                    return false;
            }

            result = d.Date + time;
            return true;
        }
    }
}