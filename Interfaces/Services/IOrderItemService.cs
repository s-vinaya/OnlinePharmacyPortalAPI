using ReactPharmacyPortal.DTOs;

namespace ReactPharmacyPortal.Interfaces.Services
{
    public interface IOrderItemService
    {
        Task<IEnumerable<OrderItemDTO>> GetAllAsync();
        Task<OrderItemDTO> GetByIdAsync(int id);
        Task<IEnumerable<OrderItemDTO>> GetByOrderIdAsync(int orderId);
        Task<OrderItemDTO> CreateAsync(CreateOrderItemDto orderItemDto);
        Task UpdateAsync(int id, UpdateOrderItemDto orderItemDto);
        Task DeleteAsync(int id);
    }
}
