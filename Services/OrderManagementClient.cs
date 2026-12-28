
using System.Net;
using System.Net.Http.Json;
using Reporting.API.DTOs.Orders;

namespace Reporting.API.Services
{
    public class OrderManagementClient
    {
        private readonly HttpClient _httpClient;

        public OrderManagementClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<OrderResponseDto?> GetOrderByIdAsync(
            int orderId
        )
        {
            var response = await _httpClient.GetAsync(
                $"/api/orders/{orderId}"
            );

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadFromJsonAsync<OrderResponseDto>();
        }
    }
}
