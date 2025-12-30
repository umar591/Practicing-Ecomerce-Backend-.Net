using Ecomerce.Data;
using Ecomerce.DTOs.Order;
using Ecomerce.DTOs.Product;
using Ecomerce.Enums;
using Ecomerce.Models;
using Ecomerce.Data;
using Microsoft.EntityFrameworkCore;
using Ecomerce.Services.Interfaces;


namespace Ecomerce.Services
{
    public class OrderService : IOrderService
    {

        
        private readonly AppDbContext _context;

    public OrderService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CreateOrderResponseDto> CreateOrderAsync(CreateOrderRequestDto dto, int userId)
    {
        if (dto == null)
            throw new Exception("Request body is null");

        decimal totalAmount = 0;

        var order = new Order
        {
            UserId = userId,
            OrderDate = DateTime.Now,
            OrderStatus = OrderStatusEnum.Pending.ToString(),
            PaymentStatus = dto.PaymentStatus,
            PaymentType = dto.PaymentType,
            OrderItems = new List<OrderItem>()
        };

        foreach (var item in dto.ProductList)
        {
            if (item.Quantity <= 0)
                throw new Exception("Quantity must be greater than 0");

            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == item.ProductId);

            if (product == null)
                throw new Exception($"Product {item.ProductId} not found");

            if (product.Quantity < item.Quantity)
                throw new Exception($"Insufficient stock for product {product.ProductName}");

            var price = product.ProductPrice * item.Quantity;
            var tax = product.ProductPrice * 0.18m;

            order.OrderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = product.ProductPrice,
                Price = price,
                Tax = tax,
                TotalAmount = price + tax
            });

            totalAmount += price;
        }

        order.TotalAmount = totalAmount + (totalAmount * 0.18m);

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        return new CreateOrderResponseDto
        {
            OrderId = order.Id,
            UserId = order.UserId,
            OrderStatus = order.OrderStatus,
            OrderDate = order.OrderDate,
            PaymentStatus = order.PaymentStatus,
            PaymentType = order.PaymentType,
            TotalAmount = order.TotalAmount,
            ProductList = order.OrderItems.Select(i => new ProductOrderResponseDto
            {
                ProductId = i.ProductId,
                ProductName = _context.Products
                        .Where(p => p.Id == i.ProductId)
                        .Select(p => p.ProductName)
                        .FirstOrDefault(),
                Quantity = i.Quantity,
                ProductPrice = i.Price,
                UnitPrice = i.UnitPrice,
                Tax = i.Tax,
                TotalAmount = i.TotalAmount
            }).ToList()
        };

    }

    public async Task<Order> ApprovedOrderAsync(ApprovedOrderDto dto)
    {
        var order = await _context.Orders
                          .Include(o => o.OrderItems )
                          .ThenInclude(oi => oi.Product)
                          .FirstOrDefaultAsync(o => o.Id == dto.OrderId);

         if (order == null)
                throw new Exception($"Order Id {dto.OrderId} not found");

       if (order.OrderStatus != OrderStatusEnum.Pending.ToString())
                throw new Exception("Only pending orders can be approved");

        foreach (var item in order.OrderItems)
            {
                if (item.Product.Quantity < item.Quantity)
                    throw new Exception($"Insufficient stock for product {item.Product.ProductName}");

                item.Product.Quantity -= item.Quantity;
            }

             order.OrderStatus = OrderStatusEnum.Approved.ToString();

            await _context.SaveChangesAsync();

            return order;                          
      }

      public async Task<List<OrderDto>> GetAllOrders()
    {
        var order = await _context.Orders
                        .Include(o => o.OrderItems)
                        .ThenInclude(oi => oi.Product)
                        .Where(o => o.OrderStatus == "Pending")
                        .ToListAsync();

        var result = order.Select(o => new OrderDto {
                     OrderId = o.Id,
                     UserId = o.UserId,
                OrderDate = o.OrderDate,
                OrderStatus = o.OrderStatus,
                PaymentStatus = o.PaymentStatus,
                PaymentType = o.PaymentType,
                TotalAmount = o.TotalAmount,
                ProductList = o.OrderItems.Select(oi => new UpdateProductDto {
                    ProductId = oi.ProductId,
                    ProductName = oi.Product!.ProductName,
                    ProductPrice = oi.Product!.ProductPrice,
                    Quantity = oi.Quantity,
                    ProductDetail = oi.Product!.ProductDetail,
                    CategoryId = oi.Product!.CategoryId
                }).ToList()       
        } ).ToList();

            return result;               
     }

     public async Task<Order> DispatchOrderAsync(ApprovedOrderDto dto)
     {
        var order = await _context.Orders
                          .Include(o => o.OrderItems )
                          .ThenInclude(oi => oi.Product)
                          .FirstOrDefaultAsync(o => o.Id == dto.OrderId);

         if (order == null)
                throw new Exception($"Order Id {dto.OrderId} not found");

       if (order.OrderStatus != OrderStatusEnum.Approved.ToString())
                throw new Exception("Only Approved orders can be Dispatched");

             order.OrderStatus = OrderStatusEnum.Dispatched.ToString();   
             await _context.SaveChangesAsync();

            return order; 
     }

    }

    

}