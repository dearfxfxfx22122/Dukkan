using Domain.Models.ProductModel;
using static Application.Dtos.ProductDtos;

namespace Application.Mapping
{
    public static class ProductMapping
    {
        public static ProductDto ToDto(this Product p) => new(
            p.id, p.Name, p.Description,
            p.Price, p.StockQuantity,
            p.Category.Name);
    }
}