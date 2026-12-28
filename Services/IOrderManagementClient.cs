using Reporting.API.DTOs.Orders;

namespace Reporting.API.Services
{
    public interface IOrderManagementClient
    {
        Task<OrderManagementOrderDto?> GetOrderByIdAsync(
            int orderId,
            CancellationToken cancellationToken = default
        );
    }
}