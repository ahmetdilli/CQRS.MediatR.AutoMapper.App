namespace CQRS.MediatR.AutoMapper.Application.Dtos
{
    public sealed class ProductDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
