
using System.Net;
using System.Net.Http.Json;
using Reporting.API.DTOs.Products;

namespace Reporting.API.Services
{
    public class ProductServiceClient
    {
        private readonly HttpClient _httpClient;

        public ProductServiceClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ProductResponseDto?> GetProductByIdAsync(
            int productId
        )
        {
            var response = await _httpClient.GetAsync(
                $"/api/products/{productId}"
            );

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadFromJsonAsync<ProductResponseDto>();
        }

        public async Task<List<ProductResponseDto>> GetAllProductsAsync()
        {
            var response = await _httpClient.GetAsync("/api/products");

            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadFromJsonAsync<List<ProductResponseDto>>()
                ?? new List<ProductResponseDto>();
        }
    }
}
