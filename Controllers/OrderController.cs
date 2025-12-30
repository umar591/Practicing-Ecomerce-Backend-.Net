using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Ecomerce.Enums;
using Microsoft.AspNetCore.Authorization;
using Ecomerce.Models;
using Ecomerce.Data;
using Ecomerce.DTOs.Product;
using Ecomerce.DTOs.Order;
using Ecomerce.Services.Interfaces;


namespace Ecomerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [Authorize(Roles = nameof(UserRoleEnum.SuperAdmin))]
    [HttpGet("get-allOrders")]
    public async Task<IActionResult> GetAllOrders ()
    {
         if (!ModelState.IsValid)
    {
        return BadRequest(ModelState); 
    }

    var result = await _orderService.GetAllOrders();
    return Ok(result);


    }

    [Authorize(Roles = nameof(UserRoleEnum.User))]
    [HttpPost("create-order")]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequestDto dto)
    {
        if (!ModelState.IsValid)
    {
        return BadRequest(ModelState); 
    }

    if (dto == null || dto.ProductList.Count == 0)
    {
        return BadRequest("Order body is empty or product list is empty.");
    }

        var userId = int.Parse(User.FindFirst("nameidentifier")!.Value);

        var result = await _orderService.CreateOrderAsync(dto, userId);
        return Ok(result);
    }

        [Authorize(Roles = nameof(UserRoleEnum.SuperAdmin))]
        [HttpPatch("approve-order")]
        public async Task<IActionResult> ApprovedOrder([FromQuery] ApprovedOrderDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var order = await _orderService.ApprovedOrderAsync(dto);
                return Ok(new {
                    order.Id,
                    order.OrderStatus,
                    order.TotalAmount,
                    Products = order.OrderItems.Select(oi => new {
                        oi.ProductId,
                        oi.Product.ProductName,
                        oi.Quantity
                    })
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [Authorize(Roles = nameof(UserRoleEnum.SuperAdmin))]
        [HttpPatch("dispatch-order")]
        public async Task<IActionResult> dispatchOrder ([FromQuery] ApprovedOrderDto dto )
        {
             if (!ModelState.IsValid)
                return BadRequest(ModelState);

                try
            {
                var order = await _orderService.DispatchOrderAsync(dto);
                return Ok(new {
                    order.Id,
                    order.OrderStatus
                    
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

    }
}