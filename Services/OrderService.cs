using E_CommerceAPI.DTOs.Order;
using E_CommerceAPI.Interfaces;
using E_CommerceAPI.Interfaces.IServices;
using E_CommerceAPI.models;

namespace E_CommerceAPI.Services
{
    public class OrderService : IOrderService
    {
        private readonly IRepository<int, Order> _orderRepository;

        public OrderService(IRepository<int, Order> orderRepo)
        {
            _orderRepository = orderRepo;
        }

        public async Task<ICollection<Order>> GetAllOrders(int page, int pageSize)
        {
            var orders = await _orderRepository.GetAllAsync();
            return orders.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        }

        public async Task<Order> GetOrderById(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null)
                throw new KeyNotFoundException($"Order with Id: {id} was not found");
            return order;
        }

        public async Task<Order> AddOrder(OrderAddRequestDto dto)
        {
            var order = new Order
            {
                OrderName = dto.OrderName,
                OrderDate = DateTime.UtcNow,
                PaymentType = "Cash",
                Status = "Processing",
                CustomerName = dto.CustomerName,
                CustomerPhone = dto.CustomerPhone,
                CustomerEmail = dto.CustomerEmail,
                CustomerAddress = dto.CustomerAddress
            };
            return await _orderRepository.AddAsync(order);
        }

        public async Task<Order> UpdateOrder(int id, OrderAddRequestDto dto)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null)
                throw new KeyNotFoundException($"Order with Id: {id} was not found");

            order.OrderName = dto.OrderName;

            order.CustomerName = dto.CustomerName;
            order.CustomerPhone = dto.CustomerPhone;
            order.CustomerEmail = dto.CustomerEmail;
            order.CustomerAddress = dto.CustomerAddress;

            return await _orderRepository.UpdateAsync(id, order);
        }

        public async Task DeleteOrder(int id)
        {
            await _orderRepository.DeleteAsync(id);
        }

    }
}