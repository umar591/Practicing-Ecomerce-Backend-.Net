using Ecomerce.DTOs.Order;
using Ecomerce.Models;
using Ecomerce.DTOs.Order;

namespace Ecomerce.Services.Interfaces
{
    public interface IOrderService
    {
        Task<CreateOrderResponseDto> CreateOrderAsync(CreateOrderRequestDto dto, int userId);
        Task<Order> ApprovedOrderAsync(ApprovedOrderDto  dto);
        Task<List<OrderDto>> GetAllOrders();
        Task<Order> DispatchOrderAsync(ApprovedOrderDto  dto);
    }
}
