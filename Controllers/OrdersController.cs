using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using ApontamentoAPI.Data;
using ApontamentoAPI.Models.Contracts;
using ApontamentoAPI.services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ApontamentoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        
        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet("GetOrders")]
        public async Task<ActionResult<OrdersResponse>> GetOrders(CancellationToken ct)
        {
            var response = await _orderService.GetOrdersAsync(ct);
            return Ok(response);
        }

        [HttpGet("GetProduction")]
        public async Task<ActionResult<ProductionResponse>> GetProduction([FromQuery] string? email, CancellationToken ct)
        {
            var response = await _orderService.GetProductionAsync(email, ct);
            return Ok(response);
        }

        [HttpPost("SetProduction")]
        public async Task<ActionResult<SetProductionResponse>> SetProduction(SetProductionRequest request, CancellationToken ct)
        {
            var response = await _orderService.SetProductionAsync(request, ct);
            return Ok(response);
        }

    
    }   
}