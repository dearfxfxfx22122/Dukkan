using System;
using System.Collections.Generic;
using System.Text;
namespace Application.Dtos
{
    public class ProductDtos
    {
        public record ProductDto(int Id, string Name, string? Description,
            decimal Price, int StockQuantity, string CategoryName);

        public record CreateProductDto(string Name, string? Description,
            decimal Price, int StockQuantity, int CategoryId);

        public record UpdateProductDto(int Id, string Name, string? Description,
            decimal Price, int StockQuantity, int CategoryId);
    }
}