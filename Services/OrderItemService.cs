using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using ReactPharmacyPortal.DTOs;
using ReactPharmacyPortal.Interfaces.Repositories;
using ReactPharmacyPortal.Interfaces.Services;
using ReactPharmacyPortal.Models;

namespace ReactPharmacyPortal.Services
{
    public class OrderItemService : IOrderItemService
    {
        private readonly IOrderItemRepository _repo;
        private readonly IOrderRepository _orderRepo;
        private readonly IMedicineRepository _medicineRepo;
        private readonly IMapper _mapper;

        public OrderItemService(IOrderItemRepository repo, IOrderRepository orderRepo, IMedicineRepository medicineRepo, IMapper mapper)
        {
            _repo = repo;
            _orderRepo = orderRepo;
            _medicineRepo = medicineRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<OrderItemDTO>> GetAllAsync()
        {
            var orderItems = await _repo.GetAllAsync();
            var sortedOrderItems = orderItems.OrderByDescending(oi => oi.OrderItemId);
            return _mapper.Map<IEnumerable<OrderItemDTO>>(sortedOrderItems);
        }

        public async Task<OrderItemDTO> GetByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Order item ID must be greater than zero");

            var orderItem = await _repo.GetByIdAsync(id);
            if (orderItem == null)
                return null;

            return _mapper.Map<OrderItemDTO>(orderItem);
        }

        public async Task<IEnumerable<OrderItemDTO>> GetByOrderIdAsync(int orderId)
        {
            if (orderId <= 0)
                throw new ArgumentException("Order ID must be greater than zero");

            var order = await _orderRepo.GetByIdAsync(orderId);
            if (order == null)
                throw new ArgumentException($"Order with ID {orderId} not found");

            var orderItems = await _repo.GetByOrderIdAsync(orderId);
            var sortedOrderItems = orderItems.OrderBy(oi => oi.OrderItemId);
            return _mapper.Map<IEnumerable<OrderItemDTO>>(sortedOrderItems);
        }

        public async Task<OrderItemDTO> CreateAsync(CreateOrderItemDto orderItemDto)
        {
            var order = await _orderRepo.GetByIdAsync(orderItemDto.OrderId);
            if (order == null)
                throw new ArgumentException($"Order with ID {orderItemDto.OrderId} not found");

            var medicine = await _medicineRepo.GetByIdAsync(orderItemDto.MedicineId);
            if (medicine == null)
                throw new ArgumentException($"Medicine with ID {orderItemDto.MedicineId} not found");

            if (orderItemDto.Quantity < 0)
                throw new ArgumentException("Quantity cannot be negative");

            if (orderItemDto.Quantity > 100)
                throw new ArgumentException("Maximum quantity of 100 per item allowed");

            if (medicine.Stock < orderItemDto.Quantity)
                throw new InvalidOperationException($"Insufficient stock for {medicine.Name}. Available: {medicine.Stock}, Requested: {orderItemDto.Quantity}");

            var orderItem = _mapper.Map<OrderItem>(orderItemDto);
            orderItem.Price = medicine.Price;
            
            var createdOrderItem = await _repo.CreateAsync(orderItem);
            return _mapper.Map<OrderItemDTO>(createdOrderItem);
        }

        public async Task UpdateAsync(int id, UpdateOrderItemDto orderItemDto)
        {
            var existingOrderItem = await _repo.GetByIdAsync(id);
            if (existingOrderItem == null)
                throw new ArgumentException("Order item not found");

            if (orderItemDto.Quantity < 0)
                throw new ArgumentException("Quantity cannot be negative");

            var medicine = await _medicineRepo.GetByIdAsync(existingOrderItem.MedicineId);
            if (medicine != null && medicine.Stock < orderItemDto.Quantity)
                throw new InvalidOperationException($"Insufficient stock. Available: {medicine.Stock}, Requested: {orderItemDto.Quantity}");

            existingOrderItem.Quantity = orderItemDto.Quantity;
            if (medicine != null)
                existingOrderItem.Price = medicine.Price;

            await _repo.UpdateAsync(existingOrderItem);
        }

        public async Task DeleteAsync(int id)
        {
            var orderItem = await _repo.GetByIdAsync(id);
            if (orderItem == null)
                throw new ArgumentException("Order item not found");

            await _repo.DeleteAsync(id);
        }
    }
}